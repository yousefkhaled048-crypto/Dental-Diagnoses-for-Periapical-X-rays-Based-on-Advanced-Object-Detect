using GraduationProject.Application.Contracts.ExternalServices;
using GraduationProject.Application.Contracts.Repositories;
using GraduationProject.Application.Contracts.Services;
using GraduationProject.Data.Enums;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.BackgroundJobs.GeneralServices
{
   
    public class WaitingListJobService : IWaitingListJobService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly INotificationService _notificationService;
        private readonly IEmailService emailService;

        public WaitingListJobService(
            IUnitOfWork unitOfWork,
            INotificationService notificationService , IEmailService emailService)
        {
            _unitOfWork = unitOfWork;
            _notificationService = notificationService;
            this.emailService = emailService;
        }

        public async Task ProcessWaitingListForAllDoctors()
        {
            var waitingLists = await _unitOfWork.DoctorWaitingLists
                .Query()
                .Where(x => !x.IsNotified)
                .ToListAsync();

            foreach (var item in waitingLists)
            {
                var availableSlotsCount =
                    await _unitOfWork.ScheduleSlots
                    .Query()
                    .CountAsync(x =>
                        x.DoctorSchedule.DoctorId == item.DoctorId &&
                        x.Status == SlotStatus.Available &&
                        x.Date >= DateOnly.FromDateTime(DateTime.Today));

                if (availableSlotsCount > 0)
                {
                    var patient = await _unitOfWork.Patients
                        .Query()
                        .Include(x => x.User)
                        .FirstOrDefaultAsync(x => x.PatientId == item.PatientId);

                    if (patient == null)
                        continue;

                    await _notificationService.SendToUserAsync(
                        patient.UserId,
                        "Doctor Available",
                        $"There are {availableSlotsCount} available slots now.",
                        NotificationType.SlotAvailable);
                    await emailService.SendEmailAsync(
    patient.User.Email,
    "Doctor Available - Slots Open",
    $"Hello {patient.User.FullName},\n\n" +
    $"Good news! A slot has become available for your doctor.\n" +
    $"Currently available slots: {availableSlotsCount}\n\n" +
    $"Please login to book your appointment as soon as possible."
);
                    item.IsNotified = true;
                }
            }

            await _unitOfWork.SaveAsync();
        }
    }
}
