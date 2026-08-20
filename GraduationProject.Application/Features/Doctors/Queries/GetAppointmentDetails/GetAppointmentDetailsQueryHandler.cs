using GraduationProject.Application.Common.Results;
using GraduationProject.Application.Contracts.Identity;
using GraduationProject.Application.Contracts.Repositories;
using GraduationProject.Data.Enums;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Doctors.Queries.GetAppointmentDetails
{
    public class GetAppointmentDetailsQueryHandler
      : IRequestHandler<
          GetDoctorAppointmentDetailsQuery,
          Result<AppointmentDetailsDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUserService;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public GetAppointmentDetailsQueryHandler(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService,
            IHttpContextAccessor httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _currentUserService = currentUserService;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<Result<AppointmentDetailsDto>> Handle(
            GetDoctorAppointmentDetailsQuery request,
            CancellationToken cancellationToken)
        {
            if (!_currentUserService.IsAuthenticated)
            {
                return Result<AppointmentDetailsDto>.Failure(
                    ResultStatus.Unauthorized,
                    "Unauthorized");
            }

            var userId = _currentUserService.UserId;

            var doctor = await _unitOfWork.Doctors.Query()
                .FirstOrDefaultAsync(
                    x => x.UserId == userId,
                    cancellationToken);

            if (doctor is null)
            {
                return Result<AppointmentDetailsDto>.Failure(
                    ResultStatus.NotFound,
                    "Doctor not found");
            }

            var appointment = await _unitOfWork.Appointments.Query()
                .Include(x => x.Patient)
                    .ThenInclude(x => x.User)
                .Include(x => x.ScheduleSlot)
                .FirstOrDefaultAsync(
                    x => x.AppointmentId == request.AppointmentId
                      && x.DoctorId == doctor.DoctorId,
                    cancellationToken);

            if (appointment is null)
            {
                return Result<AppointmentDetailsDto>.Failure(
                    ResultStatus.NotFound,
                    "Appointment not found");
            }

            object? statusDetails = null;

            switch (appointment.AppointmentStatus)
            {
                case AppointmentStatus.Pending:
                case AppointmentStatus.Confirmed:

                    statusDetails = new CheckInAppointmentDetailsDto
                    {
                        IsCheckedIn = appointment.IsCheckedIn,
                        ArrivedAt = appointment.ArrivedAt
                    };

                    break;

                case AppointmentStatus.Completed:

                    statusDetails = new CompletedAppointmentDetailsDto
                    {
                        IsCheckedIn = appointment.IsCheckedIn,
                        ArrivedAt = appointment.ArrivedAt,
                        QueueNumber = appointment.QueueNumber,
                       
                    };

                    break;

                case AppointmentStatus.Cancelled:

                    statusDetails = new CancelledAppointmentDetailsDto
                    {
                        CancellationReason =
                            appointment.CancellationReason
                    };

                    break;

                case AppointmentStatus.Rescheduled:

                    statusDetails = new RescheduledAppointmentDetailsDto
                    {
                        RescheduleReason =
                            appointment.RescheduleReason
                    };

                    break;

                case AppointmentStatus.NoShow:

                    statusDetails = null;

                    break;
            }

            var age = DateTime.Today.Year -
                      appointment.Patient.DateOfBirth.Year;

            if (appointment.Patient.DateOfBirth.Date >
                DateTime.Today.AddYears(-age))
            {
                age--;
            }

            var dto = new AppointmentDetailsDto
            {
                AppointmentId = appointment.AppointmentId,

                PatientId = appointment.PatientId,

                PatientName =
                    $"{appointment.Patient.User.FirstName} {appointment.Patient.User.LastName}",

                PatientImage =
                    string.IsNullOrWhiteSpace(
                        appointment.Patient.User.ImageUrl)
                        ? null
                        : $"{_httpContextAccessor.HttpContext!.Request.Scheme}" +
                          $"://{_httpContextAccessor.HttpContext!.Request.Host}" +
                          $"/{appointment.Patient.User.ImageUrl}",

                Gender = appointment.Patient.Gender.ToString(),

                Age = age,

                Address = appointment.Patient.Address,

                AppointmentStatus =
                    appointment.AppointmentStatus.ToString(),

                AppointmentType =
                    appointment.AppointmentType.ToString(),

                BookingType =
                    appointment.BookingType.ToString(),

                PaymentMethod =
                    appointment.PaymentMethod.ToString(),

                PaymentStatus =
                    appointment.PaymentStatus.ToString(),

                Date = appointment.ScheduleSlot.Date,

                StartTime = appointment.ScheduleSlot.StartTime,

                EndTime = appointment.ScheduleSlot.EndTime,

                Reason = appointment.Reason,

                Notes = appointment.Notes,

                StatusDetails = statusDetails
            };

            return Result<AppointmentDetailsDto>.Success(dto);
        }
    }
}
