using GraduationProject.Application.Common.Results;
using GraduationProject.Application.Contracts.Identity;
using GraduationProject.Application.Contracts.Repositories;
using GraduationProject.Application.Contracts.Services;
using GraduationProject.Application.Features.Appointments.Dtos;
using GraduationProject.Data.Enums;
using GraduationProject.Data.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Patients.commands.RescheduleAppointment
{
    public class RescheduleAppointmentCommandHandler : IRequestHandler<RescheduleMyAppointmentCommand, Result<string>>
    {
        private readonly INotificationService notificationService;
        private readonly IUnitOfWork unitOfWork;
        private readonly ICurrentUserService currentUserService;

        public RescheduleAppointmentCommandHandler(INotificationService notificationService,
            IUnitOfWork unitOfWork, ICurrentUserService currentUserService)
        {
            this.notificationService = notificationService;
            this.unitOfWork = unitOfWork;
            this.currentUserService = currentUserService;
        }
        public async Task<Result<string>> Handle(RescheduleMyAppointmentCommand request, CancellationToken cancellationToken)
        {
            if (!currentUserService.IsAuthenticated)
            {
                return Result<string>.Failure(
                    ResultStatus.Unauthorized,
                    "User is not authenticated");
            }


            var appointment = await unitOfWork.Appointments.Query()
                .Include(x => x.Patient)
                .Include(x => x.ScheduleSlot)
                .Include(c => c.Doctor)
                .ThenInclude(c => c.User)
                .Include(c => c.Patient)
                .ThenInclude(c => c.User)
                .FirstOrDefaultAsync(x =>
                    x.AppointmentId == request.AppointmentId &&
                    x.Patient.UserId == currentUserService.UserId,
                    cancellationToken);

            if (appointment is null)
            {
                return Result<string>.Failure(
                    ResultStatus.NotFound,
                    "Appointment not found");
            }


            if (appointment.AppointmentStatus ==
                AppointmentStatus.Completed)
            {
                return Result<string>.Failure(
                    ResultStatus.Conflict,
                    "Completed appointments cannot be rescheduled");
            }

            if (appointment.AppointmentStatus ==
                AppointmentStatus.Cancelled)
            {
                return Result<string>.Failure(
                    ResultStatus.Conflict,
                    "Cancelled appointments cannot be rescheduled");
            }


            var today1 = DateOnly.FromDateTime(DateTime.Now);
            var currentTime = TimeOnly.FromDateTime(DateTime.Now);
            var hasAnySlots = await unitOfWork.DoctorSchedules.Query()
                            .SelectMany(x => x.Slots)
                            .AnyAsync(s =>
                                        s.Status == SlotStatus.Available &&

                                        (
                                            s.Date > today1 ||

                                            (s.Date == today1 &&
                                             s.StartTime >= currentTime)
                                        )
                                    );
            if (!hasAnySlots)
            {
                var waiting = new DoctorWaitingList
                {
                    PatientId = appointment.PatientId,
                    DoctorId = appointment.DoctorId,
                    CreatedAt = DateTime.Now,
                    IsNotified = false
                };

                await unitOfWork.DoctorWaitingLists.AddAsync(waiting);
                await unitOfWork.SaveAsync();

                return Result<string>.Failure(
                    ResultStatus.Conflict,
                    "No available slots. You have been added to waiting list.");
            }






            if (appointment.ScheduleSlotId == request.NewSlotId)
            {
                return Result<string>.Failure(
                    ResultStatus.Conflict,
                    "This is already your current appointment slot");
            }


            var oldSlot = appointment.ScheduleSlot;

            if (oldSlot is null)
            {
                return Result<string>.Failure(
                    ResultStatus.NotFound,
                    "Current appointment slot not found");
            }


            var newSlot = await unitOfWork.ScheduleSlots.Query()
                .Include(x => x.DoctorSchedule)
                .FirstOrDefaultAsync(
                    x => x.Id == request.NewSlotId,
                    cancellationToken);

            if (newSlot is null)
            {
                return Result<string>.Failure(
                    ResultStatus.NotFound,
                    "New slot not found");
            }


            if (newSlot.Status != SlotStatus.Available)
            {
                return Result<string>.Failure(
                    ResultStatus.Conflict,
                    "Selected slot is not available");
            }


            if (newSlot.DoctorSchedule.DoctorId !=
                appointment.DoctorId)
            {
                return Result<string>.Failure(
                    ResultStatus.Conflict,
                    "Invalid slot for this doctor");
            }


            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            var now = TimeOnly.FromDateTime(DateTime.UtcNow);

            if (newSlot.Date < today ||
                (newSlot.Date == today &&
                 newSlot.StartTime <= now))
            {
                return Result<string>.Failure(
                    ResultStatus.Conflict,
                    "Cannot reschedule to past time");
            }


            oldSlot.Status = SlotStatus.Available;

            newSlot.Status = SlotStatus.Booked;


            appointment.ScheduleSlotId = newSlot.Id;


            appointment.RescheduleReason = request.Reason;
            appointment.AppointmentStatus = AppointmentStatus.Rescheduled;
            appointment.UpdatedAt = DateTime.Now;

            await unitOfWork.SaveAsync();
            await notificationService.SendToUserAsync(
    appointment.Patient.UserId,
    "Appointment Rescheduled",
    $"Your appointment has been moved successfully to a new time slot.",
    NotificationType.Info
);

        
            await notificationService.SendToUserAsync(
                appointment.Doctor.UserId,
                "Appointment Rescheduled",
                $"Patient rescheduled appointment #{appointment.AppointmentId}.",
                NotificationType.Info
            );
            var receptionist = await unitOfWork.Receptionists.Query()
    .Include(x => x.User)
    .FirstOrDefaultAsync(x => x.DoctorId == appointment.DoctorId, cancellationToken);
            if (receptionist != null)
            {
                await notificationService.SendToUserAsync(
                    receptionist.UserId,
                    "Appointment Rescheduled",
                    $"Appointment #{appointment.AppointmentId} for Dr. {appointment.Doctor.User.FullName} has been rescheduled.",
                    NotificationType.Info
                );
            }
            return Result<string>.Success(
                "Appointment rescheduled successfully");
        }
    }
}


