using GraduationProject.Application.Common.Results;
using GraduationProject.Application.Contracts.Identity;
using GraduationProject.Application.Contracts.Repositories;
using GraduationProject.Application.Contracts.Services;
using GraduationProject.Data.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Doctors.Commands.CancelAppointment
{
    public class CancelAppointmentCommandHandler
        : IRequestHandler<
            DoctorCancelAppointmentCommand,
            Result<string>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUserService;
        private readonly INotificationService _notificationService;

        public CancelAppointmentCommandHandler(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService,
            INotificationService notificationService)
        {
            _unitOfWork = unitOfWork;
            _currentUserService = currentUserService;
            _notificationService = notificationService;
        }

        public async Task<Result<string>> Handle(
            DoctorCancelAppointmentCommand request,
            CancellationToken cancellationToken)
        {
            if (!_currentUserService.IsAuthenticated)
            {
                return Result<string>.Failure(
                    ResultStatus.Unauthorized,
                    "Unauthorized");
            }

            var doctor = await _unitOfWork.Doctors.Query()
                .FirstOrDefaultAsync(
                    x => x.UserId == _currentUserService.UserId,
                    cancellationToken);

            if (doctor is null)
            {
                return Result<string>.Failure(
                    ResultStatus.NotFound,
                    "Doctor not found");
            }

            var appointment = await _unitOfWork.Appointments.Query()
                .Include(c => c.ScheduleSlot)
                .Include(x => x.Patient)
                .ThenInclude(x => x.User)
                .FirstOrDefaultAsync(
                    x => x.AppointmentId == request.AppointmentId
                      && x.DoctorId == doctor.DoctorId,
                    cancellationToken);

            if (appointment is null)
            {
                return Result<string>.Failure(
                    ResultStatus.NotFound,
                    "Appointment not found");
            }

            if (appointment.AppointmentStatus
                == AppointmentStatus.Completed)
            {
                return Result<string>.Failure(
                    ResultStatus.Failure,
                    "Completed appointment cannot be cancelled.");
            }

            if (appointment.AppointmentStatus
                == AppointmentStatus.Cancelled)
            {
                return Result<string>.Failure(
                    ResultStatus.Failure,
                    "Appointment already cancelled.");
            }

            if (appointment.AppointmentStatus
                == AppointmentStatus.NoShow)
            {
                return Result<string>.Failure(
                    ResultStatus.Failure,
                    "NoShow appointment cannot be cancelled.");
            }

            appointment.AppointmentStatus =
                AppointmentStatus.Cancelled;

            appointment.CancellationReason =
                request.Reason;
            appointment.ScheduleSlot.Status = SlotStatus.Blocked;
            appointment.UpdatedAt =
                DateTime.Now;

            await _unitOfWork.SaveAsync();

            await _notificationService.SendToUserAsync(
     appointment.Patient.UserId,
     "Appointment Cancelled",
     $"Unfortunately, your appointment has been cancelled by the doctor. Reason: {request.Reason}. Kindly book another appointment through the system.",
     NotificationType.Appointment);

            return Result<string>.Success("Appointment cancelled successfully.");
        }
    }
}
