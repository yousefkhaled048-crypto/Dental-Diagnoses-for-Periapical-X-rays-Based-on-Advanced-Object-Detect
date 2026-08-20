using GraduationProject.Application.Common.PaginatedResults;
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

namespace GraduationProject.Application.Features.Doctors.Queries.GetDoctorAppointmentsDashboard
{
    public class GetDoctorAppointmentsDashboardQueryHandler
       : IRequestHandler<
           GetDoctorAppointmentsDashboardQuery,
           Result<DoctorAppointmentsDashboardDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUserService;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public GetDoctorAppointmentsDashboardQueryHandler(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService,
            IHttpContextAccessor httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _currentUserService = currentUserService;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<Result<DoctorAppointmentsDashboardDto>> Handle(
            GetDoctorAppointmentsDashboardQuery request,
            CancellationToken cancellationToken)
        {
            if (!_currentUserService.IsAuthenticated)
            {
                return Result<DoctorAppointmentsDashboardDto>.Failure(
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
                return Result<DoctorAppointmentsDashboardDto>.Failure(
                    ResultStatus.NotFound,
                    "Doctor not found");
            }

            var query = _unitOfWork.Appointments.Query()
                .Include(x => x.Patient)
                    .ThenInclude(p => p.User)
                .Include(x => x.ScheduleSlot)
                .Where(x => x.DoctorId == doctor.DoctorId);

           
            var total = await query.CountAsync(cancellationToken);

            var upcoming = await query.CountAsync(x =>
                x.AppointmentStatus == AppointmentStatus.Pending ||
                x.AppointmentStatus == AppointmentStatus.Confirmed,
                cancellationToken);

            var completed = await query.CountAsync(x =>
                x.AppointmentStatus == AppointmentStatus.Completed,
                cancellationToken);

            var cancelled = await query.CountAsync(x =>
                x.AppointmentStatus == AppointmentStatus.Cancelled,
                cancellationToken);

            var missed = await query.CountAsync(x =>
                x.AppointmentStatus == AppointmentStatus.NoShow,
                cancellationToken);
            var rescheduled = await query.CountAsync(
    x => x.AppointmentStatus == AppointmentStatus.Rescheduled,
    cancellationToken);

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                query = query.Where(x =>
                    x.Patient.User.FirstName.Contains(request.Search) ||
                    x.Patient.User.LastName.Contains(request.Search));
            }

            
            if (request.BookingType.HasValue)
            {
                query = query.Where(x =>
                    x.BookingType == request.BookingType.Value);
            }

           
            if (request.AppointmentStatus.HasValue)
            {
                switch (request.AppointmentStatus.Value)
                {
                    case DoctorAppointmentStatus.Upcoming:
                        query = query.Where(x =>
                            x.AppointmentStatus == AppointmentStatus.Pending ||
                            x.AppointmentStatus == AppointmentStatus.Confirmed);
                        break;

                    case DoctorAppointmentStatus.Completed:
                        query = query.Where(x =>
                            x.AppointmentStatus == AppointmentStatus.Completed);
                        break;

                    case DoctorAppointmentStatus.Cancelled:
                        query = query.Where(x =>
                            x.AppointmentStatus == AppointmentStatus.Cancelled);
                        break;

                    case DoctorAppointmentStatus.Missed:
                        query = query.Where(x =>
                            x.AppointmentStatus == AppointmentStatus.NoShow);
                        break;
                    case DoctorAppointmentStatus.Rescheduled:
                        query = query.Where(x =>
                            x.AppointmentStatus == AppointmentStatus.Rescheduled);
                        break;
                }
            }

            var totalFilteredCount =
                await query.CountAsync(cancellationToken);

            var appointments = await query
                .OrderByDescending(x => x.CreatedAt)
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(x => new DoctorAppointmentItemDto
                {
                    AppointmentId = x.AppointmentId,

                    PatientId = x.PatientId,

                    PatientName =
                        x.Patient.User.FirstName + " " +
                        x.Patient.User.LastName,

                    PatientImage =
                        x.Patient.User.ImageUrl == null
                            ? null
                            : $"{_httpContextAccessor.HttpContext!.Request.Scheme}" +
                              $"://{_httpContextAccessor.HttpContext!.Request.Host}" +
                              $"/{x.Patient.User.ImageUrl}",

                    Gender = x.Patient.Gender.ToString(),

                    Age =
                        DateTime.Today.Year -
                        x.Patient.DateOfBirth.Year,

                    Type = x.AppointmentType.ToString(),

                    Date = x.ScheduleSlot.Date,

                    Time = x.ScheduleSlot.StartTime,

                    Status = x.AppointmentStatus.ToString(),

                    Mode = x.BookingType.ToString(),

                    Reason = x.Reason,

                    IsCheckedIn = x.IsCheckedIn
                })
                .ToListAsync(cancellationToken);

            var paginatedAppointments =
                new PaginatedResult<DoctorAppointmentItemDto>(
                    appointments,
                    request.PageNumber,
                    request.PageSize,
                    totalFilteredCount);

            return Result<DoctorAppointmentsDashboardDto>.Success(
                new DoctorAppointmentsDashboardDto
                {
                    Total = total,
                    Upcoming = upcoming,
                    Completed = completed,
                    Cancelled = cancelled,
                    MissedAppointments = missed,
                    RescheduledAppointments = rescheduled,
                    Appointments = paginatedAppointments,
                  
                });
        }
    }
}
