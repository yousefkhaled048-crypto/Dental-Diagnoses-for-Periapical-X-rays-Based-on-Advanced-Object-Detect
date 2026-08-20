using GraduationProject.Application.Common.Results;
using GraduationProject.Application.Contracts.Identity;
using GraduationProject.Application.Contracts.Repositories;
using GraduationProject.Data.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.StudentDoctors.Queries.GetStudentDoctorAppointmentsDashboard
{
    public class GetStudentDoctorAppointmentsDashboardQueryHandler
          : IRequestHandler<GetStudentDoctorAppointmentsDashboardQuery,
              Result<StudentDoctorAppointmentsDashboardDto>>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly ICurrentUserService currentUserService;

        public GetStudentDoctorAppointmentsDashboardQueryHandler(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService)
        {
            this.unitOfWork = unitOfWork;
            this.currentUserService = currentUserService;
        }


        public async Task<Result<StudentDoctorAppointmentsDashboardDto>> Handle(
    GetStudentDoctorAppointmentsDashboardQuery request,
    CancellationToken cancellationToken)
        {
            if (!currentUserService.IsAuthenticated)
            {
                return Result<StudentDoctorAppointmentsDashboardDto>.Failure(
                    ResultStatus.Unauthorized,
                    "Unauthorized");
            }

            var userId = currentUserService.UserId;

            var studentDoctor = await unitOfWork.StudentDoctors.Query()
                .FirstOrDefaultAsync(x => x.UserId == userId, cancellationToken);

            if (studentDoctor is null)
            {
                return Result<StudentDoctorAppointmentsDashboardDto>.Failure(
                    ResultStatus.NotFound,
                    "Student doctor not found");
            }

            var query = unitOfWork.PatientCaseAssignments.Query()
                .Include(x => x.Patient)
                    .ThenInclude(p => p.User)
                .Where(x => x.StudentDoctorId == studentDoctor.StudentDoctorId);

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                query = query.Where(x =>
                    x.Patient.User.FirstName.Contains(request.Search) ||
                    x.Patient.User.LastName.Contains(request.Search));
            }

            var appointmentIds = await query
                .Select(x => x.AppointmentId)
                .Distinct()
                .ToListAsync(cancellationToken);

            var appointmentsQuery = unitOfWork.Appointments.Query()
                .Include(x => x.Patient)
                    .ThenInclude(x => x.User)
                .Include(x => x.ScheduleSlot)
                .Where(x => appointmentIds.Contains(x.AppointmentId));

            var total = await appointmentsQuery.CountAsync(cancellationToken);

            var upcoming = await appointmentsQuery.CountAsync(x =>
                x.AppointmentStatus == AppointmentStatus.Pending ||
                x.AppointmentStatus == AppointmentStatus.Confirmed,
                cancellationToken);

            var completed = await appointmentsQuery.CountAsync(x =>
                x.AppointmentStatus == AppointmentStatus.Completed,
                cancellationToken);

            var cancelled = await appointmentsQuery.CountAsync(x =>
                x.AppointmentStatus == AppointmentStatus.Cancelled,
                cancellationToken);
            var missed = await appointmentsQuery.CountAsync(x =>
              x.AppointmentStatus == AppointmentStatus.NoShow,
              cancellationToken);

            if (request.BookingType.HasValue)
            {
                appointmentsQuery = appointmentsQuery
                    .Where(x => x.BookingType == request.BookingType.Value);
            }

         
            if (request.AppointmentStatus.HasValue)
            {
                appointmentsQuery = request.AppointmentStatus.Value switch
                {
                    StudentAppointmentStatus.Upcoming =>
                        appointmentsQuery.Where(x =>
                            x.AppointmentStatus == AppointmentStatus.Pending ||
                            x.AppointmentStatus == AppointmentStatus.Confirmed),

                    StudentAppointmentStatus.Completed =>
                        appointmentsQuery.Where(x =>
                            x.AppointmentStatus == AppointmentStatus.Completed),

                    StudentAppointmentStatus.Cancelled =>
                        appointmentsQuery.Where(x =>
                            x.AppointmentStatus == AppointmentStatus.Cancelled),

                    StudentAppointmentStatus.Missed =>
                        appointmentsQuery.Where(x =>
                            x.AppointmentStatus == AppointmentStatus.NoShow),

                    _ => appointmentsQuery
                };
            }

            var appointments = await appointmentsQuery
                .OrderByDescending(x => x.CreatedAt)
                .Take(20)
                .Select(x => new StudentDoctorAppointmentItemDto
                {
                    Id = x.AppointmentId,
                    PatientName = x.Patient.User.FirstName + " " +
                                  x.Patient.User.LastName,
                    Type = x.AppointmentType.ToString(),
                    Date = x.ScheduleSlot.Date,
                    Time = x.ScheduleSlot.StartTime,
                    Status = x.AppointmentStatus.ToString(),
                    Mode = x.BookingType.ToString()
                })
                .ToListAsync(cancellationToken);

            return Result<StudentDoctorAppointmentsDashboardDto>.Success(
                new StudentDoctorAppointmentsDashboardDto
                {
                    Total = total,
                    Upcoming = upcoming,
                    Completed = completed,
                    Cancelled = cancelled,
                    Missed = missed,
                    Appointments = appointments
                });
        }
    }
}
