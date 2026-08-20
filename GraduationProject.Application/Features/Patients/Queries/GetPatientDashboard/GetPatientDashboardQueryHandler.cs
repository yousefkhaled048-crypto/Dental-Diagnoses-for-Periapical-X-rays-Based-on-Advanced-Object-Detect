using GraduationProject.Application.Common.Results;
using GraduationProject.Application.Contracts.Identity;
using GraduationProject.Application.Contracts.Repositories;
using GraduationProject.Data.Enums;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Patients.Queries.GetPatientDashboard
{
    public class GetPatientDashboardQueryHandler : IRequestHandler<GetPatientDashboardQuery, Result<PatientDashboardDto>>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly ICurrentUserService currentUserService;
        private readonly IHttpContextAccessor httpContextAccessor;
        public GetPatientDashboardQueryHandler(IUnitOfWork unitOfWork,
            IHttpContextAccessor httpContextAccessor
            , ICurrentUserService currentUserService)
        {
            this.unitOfWork = unitOfWork;
            this.httpContextAccessor = httpContextAccessor;
            this.currentUserService = currentUserService;
        }
        public async Task<Result<PatientDashboardDto>> Handle(GetPatientDashboardQuery request, CancellationToken cancellationToken)
        {
            if (!currentUserService.IsAuthenticated)
                return Result<PatientDashboardDto>.Failure(
                    ResultStatus.Unauthorized,
                    "User is not authenticated");
            var userId = currentUserService.UserId;
            var currentDate = DateOnly.FromDateTime(DateTime.Now);
            var currentTime = TimeOnly.FromDateTime(DateTime.Now);
            var patient = await unitOfWork.Patients.Query()
                .Include(x => x.Appointments)
                .ThenInclude(a => a.Doctor)
                .ThenInclude(x => x.User)
             .Where(x => x.UserId == userId)
             .Select(x => new PatientDashboardDto
             {
                 Stats = new DashboardStatsDto
                 {
                     UpcomingAppointments = x.Appointments.Count(i => i.PatientId ==
                     x.PatientId && (i.AppointmentStatus == AppointmentStatus.Confirmed
                     || i.AppointmentStatus == AppointmentStatus.Pending)),
                     LabResults = x.Scans.Count(i => i.PatientId 
                     == x.PatientId),
                     MedicalRecords = x.Appointments.Count(i => i.PatientId == x.PatientId && i.AppointmentStatus == AppointmentStatus.Completed),
                     Prescriptions = x.Prescriptions.Count(i => i.PatientId == x.PatientId),
                   
                 },
                 HealthReminder = new HealthReminderDto
                 {
                     Message = "Don't forget to brush your teeth twice daily and floss regularly.",
                     ReminderTime = DateTime.Now,
                 },
                 HealthTip = "Brush your teeth twice daily with fluoride toothpaste and floss once a day.",
                UpcomingAppointments = x.Appointments
                .Where(i => i.PatientId == x.PatientId && (i.AppointmentStatus == AppointmentStatus.Confirmed || i.AppointmentStatus == AppointmentStatus.Pending))
                 .Select(i => new UpcomingAppointmentDto
                 {
                    Id = i.AppointmentId,
                    DoctorId = i.DoctorId,
                     DoctorName = i.Doctor.User.FullName,
                     DoctorImage = $"{httpContextAccessor.HttpContext!.Request.Scheme}" +
                     $"://{httpContextAccessor.HttpContext!.Request.Host}/" +
                     $"{i.Doctor.User.ImageUrl}",
                     Specialization = i.Doctor.Specialization.Name,
                     Date = i.ScheduleSlot.Date,
                     StartTime = i.ScheduleSlot.StartTime,
                     Status = i.AppointmentStatus.ToString()
                 }).ToList(),
                AvailableDoctors = unitOfWork.Doctors.Query()
                .Where(x => x.DoctorSchedules.SelectMany(x => x.Slots)
                .Any((slot =>
            slot.Status == SlotStatus.Available &&
            (
                slot.Date > currentDate ||
                (slot.Date == currentDate &&
                 slot.StartTime >= currentTime)
            ))))
     .Select(d => new DoctorCardDto
     {
         Id = d.DoctorId,
         Name = d.User.FullName,
         Specialization = d.Specialization.Name,
         ImageUrl = d.User.ImageUrl == null
        ? null
        : $"{httpContextAccessor.HttpContext!.Request.Scheme}://{httpContextAccessor.HttpContext!.Request.Host}/{d.User.ImageUrl}",

         Rating = d.Feedbacks.Any()
             ? d.Feedbacks.Average(r => r.Rating)
             : 0,

         ExperienceYears = d.YearsOfExperience,

        
     }).OrderByDescending(d => d.Rating)
     .Take(3)
     .ToList(),
               RecentActivities = unitOfWork.Notifications.Query()
               .Where(x => x.UserId == userId)
               .Select(x => new RecentActivityDto
               {
                   Title = x.Title,
                   CreatedAt = GetTimeAgo(x.CreatedAt),
               })
               .Take(5)
               .ToList(),

             }).FirstOrDefaultAsync(cancellationToken);

            if (patient is null)
                return Result<PatientDashboardDto>.Failure(ResultStatus.Forbidden, "You are not authorized to perform this action");

            return Result<PatientDashboardDto>.Success(patient);
        }

        private static string GetTimeAgo(DateTime dateTime)
        {
            var span = DateTime.Now - dateTime;

            if (span.TotalMinutes < 1)
                return "Just now";

            if (span.TotalMinutes < 60)
                return $"{(int)span.TotalMinutes} min ago";

            if (span.TotalHours < 24)
                return $"{(int)span.TotalHours} hours ago";

            return $"{(int)span.TotalDays} days ago";
        }
    }
  
}
