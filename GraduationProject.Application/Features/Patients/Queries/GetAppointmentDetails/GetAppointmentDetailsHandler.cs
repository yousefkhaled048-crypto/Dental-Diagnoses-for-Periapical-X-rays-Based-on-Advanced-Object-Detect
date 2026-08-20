using GraduationProject.Application.Common.Results;
using GraduationProject.Application.Contracts.Identity;
using GraduationProject.Application.Contracts.Repositories;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Patients.Queries.GetAppointmentDetails
{
    public class GetAppointmentDetailsHandler : IRequestHandler<GetAppointmentDetailsQuery, Result<AppointmentDetailsDto>>
    {
        private readonly IHttpContextAccessor httpContextAccessor;
        private readonly IUnitOfWork unitOfWork;
        private readonly ICurrentUserService currentUserService;

        public GetAppointmentDetailsHandler(IHttpContextAccessor httpContextAccessor
            ,IUnitOfWork unitOfWork,ICurrentUserService currentUserService)
        {
            this.httpContextAccessor = httpContextAccessor;
            this.unitOfWork = unitOfWork;
            this.currentUserService = currentUserService;
        }
        public async Task<Result<AppointmentDetailsDto>> Handle(GetAppointmentDetailsQuery request, CancellationToken cancellationToken)
        {
            if(!currentUserService.IsAuthenticated)
                return Result<AppointmentDetailsDto>.Failure(
                    ResultStatus.Unauthorized,
                    "User is not authenticated");
            var appointment = await unitOfWork.Appointments.Query()
                .Include(x => x.Patient)
                .Include(x => x.ScheduleSlot)
           .Include(x => x.Doctor).ThenInclude(d => d.User)
           .Include(x => x.Doctor).ThenInclude(x => x.Feedbacks)
           .Include(x => x.Doctor).ThenInclude(d => d.Specialization)

           .FirstOrDefaultAsync(x => x.AppointmentId == request.AppointmentId
           && x.Patient.UserId == currentUserService.UserId)
          ;
            if (appointment == null)
                return Result<AppointmentDetailsDto>.Failure(
                    ResultStatus.NotFound,
                    "Appointment not found");
            var appointmentDetails = new AppointmentDetailsDto
            {
                Id = appointment.AppointmentId,
                Status = appointment.AppointmentStatus.ToString(),
                Date = appointment.ScheduleSlot.Date,
                Time = appointment.ScheduleSlot.StartTime,
                Location = appointment.Doctor.ClinicLocation!,
                Type = appointment.AppointmentType.ToString(),
                Doctor = new DoctorInfoDto
                {
                    Id = appointment.DoctorId,
                    Name = appointment.Doctor.User.FullName,
                    Specialization = appointment.Doctor.Specialization.Name,
                    ImageUrl = appointment.Doctor.User.ImageUrl == null
        ? null
        : $"{httpContextAccessor.HttpContext!.Request.Scheme}://{httpContextAccessor.HttpContext!.Request.Host}/{appointment.Doctor.User.ImageUrl}",
                    Rating = appointment.Doctor.Feedbacks.Any()
                    ? appointment.Doctor.Feedbacks.Average(x => x.Rating)
                    : 0,
                    ExperienceYears = appointment.Doctor.YearsOfExperience ,
                    Governments = appointment.Doctor.myGovernments
                },
                Clinic = new ClinicInfoDto
                {
                  ClinicEmail = appointment.Doctor.ClinicEmail,
                  ClinicHours = appointment.Doctor.ClinicHours,
                  ClinicLocation = appointment.Doctor.ClinicLocation,
                  ClinicName = appointment.Doctor.ClinicName,
                  ClinicPhoneNumber = appointment.Doctor.ClinicPhoneNumber,
                  ClinicWebsite = appointment.Doctor.ClinicWebsite,

                },
                Notes = appointment.Notes,
                Instructions = "Please arrive 15 minutes early. Bring your previous medical records and current medication list."
            };
            return Result<AppointmentDetailsDto>.Success(appointmentDetails);
        }
    }
}
