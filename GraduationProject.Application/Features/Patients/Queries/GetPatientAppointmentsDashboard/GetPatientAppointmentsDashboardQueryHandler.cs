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

namespace GraduationProject.Application.Features.Patients.Queries.GetPatientAppointmentsDashboard
{
    public class GetPatientAppointmentsDashboardQueryHandler
      : IRequestHandler<
          GetPatientAppointmentsDashboardQuery,
          Result<PatientAppointmentsDashboardDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUserService;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public GetPatientAppointmentsDashboardQueryHandler(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService,
            IHttpContextAccessor httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _currentUserService = currentUserService;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<Result<PatientAppointmentsDashboardDto>> Handle(
            GetPatientAppointmentsDashboardQuery request,
            CancellationToken cancellationToken)
        {
            if (!_currentUserService.IsAuthenticated)
            {
                return Result<PatientAppointmentsDashboardDto>.Failure(
                    ResultStatus.Unauthorized,
                    "Unauthorized");
            }

            var userId = _currentUserService.UserId;

            var patient = await _unitOfWork.Patients.Query()
                .FirstOrDefaultAsync(
                    x => x.UserId == userId,
                    cancellationToken);

            if (patient is null)
            {
                return Result<PatientAppointmentsDashboardDto>.Failure(
                    ResultStatus.NotFound,
                    "Patient not found");
            }

            var query = _unitOfWork.Appointments.Query()
                .Include(x => x.Doctor)
                    .ThenInclude(x => x.User)
                .Include(x => x.Doctor.Specialization)
                .Include(x => x.ScheduleSlot)
                .Where(x => x.PatientId == patient.PatientId);

            // Dashboard Counters
            var total = await query.CountAsync(cancellationToken);

            var upcoming = await query.CountAsync(
                x => x.AppointmentStatus == AppointmentStatus.Pending
                  || x.AppointmentStatus == AppointmentStatus.Confirmed,
                cancellationToken);

            var completed = await query.CountAsync(
                x => x.AppointmentStatus == AppointmentStatus.Completed,
                cancellationToken);

            var cancelled = await query.CountAsync(
                x => x.AppointmentStatus == AppointmentStatus.Cancelled,
                cancellationToken);

            var missed = await query.CountAsync(
                x => x.AppointmentStatus == AppointmentStatus.NoShow,
                cancellationToken);

            // Search
            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                query = query.Where(x =>
                    x.Doctor.User.FirstName.Contains(request.Search) ||
                    x.Doctor.User.LastName.Contains(request.Search));
            }

            // Booking Type Filter
            if (request.BookingType.HasValue)
            {
                query = query.Where(x =>
                    x.BookingType == request.BookingType.Value);
            }

            // Status Filter
            if (request.AppointmentStatus.HasValue)
            {
                switch (request.AppointmentStatus.Value)
                {
                    case PatientAppointmentStatus.Upcoming:
                        query = query.Where(x =>
                            x.AppointmentStatus == AppointmentStatus.Pending ||
                            x.AppointmentStatus == AppointmentStatus.Confirmed);
                        break;

                    case PatientAppointmentStatus.Completed:
                        query = query.Where(x =>
                            x.AppointmentStatus == AppointmentStatus.Completed);
                        break;

                    case PatientAppointmentStatus.Cancelled:
                        query = query.Where(x =>
                            x.AppointmentStatus == AppointmentStatus.Cancelled);
                        break;

                    case PatientAppointmentStatus.Missed:
                        query = query.Where(x =>
                            x.AppointmentStatus == AppointmentStatus.NoShow);
                        break;
                }
            }

            // Total After Filters
            var filteredCount = await query.CountAsync(cancellationToken);

            var appointments = await query
                .OrderByDescending(x => x.CreatedAt)
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(x => new PatientAppointmentItemDto
                {
                    Id = x.AppointmentId,
                    DoctorId = x.DoctorId,

                    DoctorName =
                        "Dr. " +
                        x.Doctor.User.FirstName + " " +
                        x.Doctor.User.LastName,

                    DoctorImage =
                        $"{_httpContextAccessor.HttpContext!.Request.Scheme}" +
                        $"://{_httpContextAccessor.HttpContext!.Request.Host}" +
                        $"/{x.Doctor.User.ImageUrl}",

                    Specialty = x.Doctor.Specialization.Name,

                    Type = x.AppointmentType.ToString(),

                    Date = x.ScheduleSlot.Date,

                    Time = x.ScheduleSlot.StartTime,

                    Status = x.AppointmentStatus.ToString(),

                    Mode = x.BookingType.ToString(),

                    IsFeedbackGiven = x.IsFeedbackGiven
                })
                .ToListAsync(cancellationToken);

            var paginatedAppointments =
                new PaginatedResult<PatientAppointmentItemDto>(
                    appointments,
                    request.PageNumber,
                    request.PageSize,
                    filteredCount);

            return Result<PatientAppointmentsDashboardDto>.Success(
                new PatientAppointmentsDashboardDto
                {
                    Total = total,
                    Upcoming = upcoming,
                    Completed = completed,
                    Cancelled = cancelled,
                    MissedAppointments = missed,
                    Appointments = paginatedAppointments
                });
        }
    }
    //public class GetPatientAppointmentsDashboardQueryHandler
    //  : IRequestHandler<
    //      GetPatientAppointmentsDashboardQuery,
    //      Result<PatientAppointmentsDashboardDto>>
    //{
    //    private readonly IUnitOfWork _unitOfWork;
    //    private readonly ICurrentUserService _currentUserService;
    //    private readonly IHttpContextAccessor _httpContextAccessor;

    //    public GetPatientAppointmentsDashboardQueryHandler(
    //        IUnitOfWork unitOfWork,
    //        ICurrentUserService currentUserService,
    //        IHttpContextAccessor httpContextAccessor)
    //    {
    //        _unitOfWork = unitOfWork;
    //        _currentUserService = currentUserService;
    //        this._httpContextAccessor = httpContextAccessor;
    //    }

    //    public async Task<Result<PatientAppointmentsDashboardDto>> Handle(
    //        GetPatientAppointmentsDashboardQuery request,
    //        CancellationToken cancellationToken)
    //    {
    //        if (!_currentUserService.IsAuthenticated)
    //        {
    //            return Result<PatientAppointmentsDashboardDto>.Failure(
    //                ResultStatus.Unauthorized,
    //                "Unauthorized");
    //        }

    //        var userId = _currentUserService.UserId;

    //        var patient = await _unitOfWork.Patients.Query()
    //            .FirstOrDefaultAsync(
    //                x => x.UserId == userId,
    //                cancellationToken);

    //        if (patient is null)
    //        {
    //            return Result<PatientAppointmentsDashboardDto>.Failure(
    //                ResultStatus.NotFound,
    //                "Patient not found");
    //        }

    //        var query = _unitOfWork.Appointments.Query()
    //            .Include(x => x.Doctor)
    //                .ThenInclude(d => d.User)
    //            .Include(x => x.Doctor.Specialization)
    //            .Include(x => x.ScheduleSlot)
    //            .Where(x => x.PatientId == patient.PatientId);
    //        var total = await query.CountAsync(cancellationToken);

    //        var upcoming = await query.CountAsync(x =>
    //            x.AppointmentStatus == AppointmentStatus.Pending ||
    //            x.AppointmentStatus == AppointmentStatus.Confirmed,
    //            cancellationToken);

    //        var completed = await query.CountAsync(x =>
    //            x.AppointmentStatus == AppointmentStatus.Completed,
    //            cancellationToken);

    //        var cancelled = await query.CountAsync(x =>
    //            x.AppointmentStatus == AppointmentStatus.Cancelled,
    //            cancellationToken);
    //        var missed = await query.CountAsync(x =>
    //            x.AppointmentStatus == AppointmentStatus.NoShow,
    //            cancellationToken);







    //        if (!string.IsNullOrWhiteSpace(request.Search))
    //        {
    //            query = query.Where(x =>
    //                x.Doctor.User.FirstName.Contains(request.Search) ||
    //                x.Doctor.User.LastName.Contains(request.Search));
    //        }


    //        if (request.BookingType.HasValue)
    //        {
    //            query = query.Where(x =>
    //                x.BookingType == request.BookingType.Value);
    //        }


    //        if (request.AppointmentStatus.HasValue)
    //        {
    //            if (request.AppointmentStatus.Value
    //                == PatientAppointmentStatus.Upcoming)
    //            {
    //                query = query.Where(x =>
    //                    x.AppointmentStatus == AppointmentStatus.Pending ||
    //                    x.AppointmentStatus == AppointmentStatus.Confirmed);
    //            }
    //            else if (request.AppointmentStatus.Value
    //                == PatientAppointmentStatus.Completed)
    //            {
    //                query = query.Where(x =>
    //                    x.AppointmentStatus == AppointmentStatus.Completed);
    //            }
    //            else if (request.AppointmentStatus.Value
    //                == PatientAppointmentStatus.Cancelled)
    //            {
    //                query = query.Where(x =>
    //                    x.AppointmentStatus == AppointmentStatus.Cancelled);
    //            }
    //            else if (request.AppointmentStatus.Value
    //               == PatientAppointmentStatus.Missed)
    //            {
    //                query = query.Where(x =>
    //                    x.AppointmentStatus == AppointmentStatus.NoShow);
    //            }
    //        }



    //        var appointments = await query
    //            .OrderByDescending(x => x.CreatedAt)
    //            .Take(20)
    //            .Select(x => new PatientAppointmentItemDto
    //            {
    //                Id = x.AppointmentId,
    //                DoctorId = x.DoctorId,
    //                DoctorName =
    //                    "Dr. " +
    //                    x.Doctor.User.FirstName + " " +
    //                    x.Doctor.User.LastName,
    //                DoctorImage = $"{_httpContextAccessor.HttpContext!.Request.Scheme}" +
    //            $"://{_httpContextAccessor.HttpContext!.Request.Host}" +
    //            $"/{x.Doctor.User.ImageUrl}",

    //                Specialty = x.Doctor.Specialization.Name,

    //                Type = x.AppointmentType.ToString(),

    //                Date = x.ScheduleSlot.Date,

    //                Time = x.ScheduleSlot.StartTime,

    //                Status = x.AppointmentStatus.ToString(),

    //                Mode = x.BookingType.ToString(),
    //                IsFeedbackGiven = x.IsFeedbackGiven,
    //            })
    //            .ToListAsync(cancellationToken);

    //        return Result<PatientAppointmentsDashboardDto>.Success(
    //            new PatientAppointmentsDashboardDto
    //            {
    //                Total = total,
    //                Upcoming = upcoming,
    //                Completed = completed,
    //                Cancelled = cancelled,
    //                MissedAppointments = missed,    
    //                Appointments = appointments
    //            });
    //    }
    //}

}
