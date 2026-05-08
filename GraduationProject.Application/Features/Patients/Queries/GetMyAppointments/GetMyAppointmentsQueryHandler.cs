using GraduationProject.Application.Common.PaginatedResults;
using GraduationProject.Application.Common.Results;
using GraduationProject.Application.Contracts.Identity;
using GraduationProject.Application.Contracts.Repositories;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Patients.Queries.GetMyAppointments
{
    public class GetMyAppointmentsQueryHandler
       : IRequestHandler<GetMyAppointmentsQuery,
           Result<PaginatedResult<AppointmentDetailsDto>>>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly ICurrentUserService currentUserService;

        public GetMyAppointmentsQueryHandler(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService)
        {
            this.unitOfWork = unitOfWork;
            this.currentUserService = currentUserService;
        }

        public async Task<Result<PaginatedResult<AppointmentDetailsDto>>> Handle(
            GetMyAppointmentsQuery request,
            CancellationToken cancellationToken)
        {
            if (!currentUserService.IsAuthenticated)
                return Result<PaginatedResult<AppointmentDetailsDto>>
                    .Failure(ResultStatus.Unauthorized, "Unauthorized");

            var userId = currentUserService.UserId;

            var patientId = await unitOfWork.Patients.Query()
                .Where(x => x.UserId == userId)
                .Select(x => x.PatientId)
                .FirstOrDefaultAsync(cancellationToken);

            if (patientId == 0)
                return Result<PaginatedResult<AppointmentDetailsDto>>
                    .Failure(ResultStatus.NotFound, "Patient not found");

            var query = unitOfWork.Appointments.Query()
                .AsNoTracking()

                // ===== NAVIGATION PROPERTIES =====
                .Include(x => x.ScheduleSlot)
                    .ThenInclude(x => x.DoctorSchedule)

                .Include(x => x.Doctor)
                    .ThenInclude(x => x.User)

                .Include(x => x.Doctor)
                    .ThenInclude(x => x.Specialization)

                .Include(x => x.Patient)
                    .ThenInclude(x => x.User)

                .Include(x => x.Patient)
                    .ThenInclude(x => x.PatientAllergies)
                        .ThenInclude(x => x.Allergy)

                .Include(x => x.Patient)
                    .ThenInclude(x => x.Prescriptions)
                        .ThenInclude(x => x.Items)

                .Where(x => x.PatientId == patientId);

            // ===== FILTERS =====

            if (request.Status.HasValue)
                query = query.Where(x =>
                    x.AppointmentStatus == request.Status);

            if (!string.IsNullOrWhiteSpace(request.DoctorName))
                query = query.Where(x =>
                    x.Doctor.User.FullName.Contains(request.DoctorName));

            if (!string.IsNullOrWhiteSpace(request.PhoneNumber))
                query = query.Where(x =>
                    x.Doctor.User.PhoneNumber.Contains(request.PhoneNumber));

            // ===== COUNT =====
            var totalCount = await query.CountAsync(cancellationToken);

            // ===== PAGINATION + PROJECTION =====
            var data = await query
                .OrderByDescending(x => x.CreatedAt)
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)

                .Select(x => new AppointmentDetailsDto
                {
                    Id = x.AppointmentId,

                    Date = x.ScheduleSlot.Date,
                    Time = x.ScheduleSlot.StartTime,

                    Duration =
                        ((int)(x.ScheduleSlot.EndTime.ToTimeSpan()
                        - x.ScheduleSlot.StartTime.ToTimeSpan())
                        .TotalMinutes).ToString() + " min",

                    Status = x.AppointmentStatus.ToString(),
                    Type = x.AppointmentType.ToString(),

                    Location = x.ScheduleSlot.DoctorSchedule.Location,
                    Notes = x.Notes,
                    Reason = x.Reason,

                    Doctor = new DoctorDtoo
                    {
                        Name = x.Doctor.User.FullName,
                        Specialty = x.Doctor.Specialization != null
                            ? x.Doctor.Specialization.Name
                            : null,

                        Phone = x.Doctor.User.PhoneNumber,
                        Email = x.Doctor.User.Email,
                        Image = x.Doctor.ImageUrl,

                        Rating = x.Doctor.Rating,
                        Reviews = x.Doctor.RatingCount,

                        Languages = x.Doctor.Languages ?? new List<string>()
                    },

                    Clinic = new ClinicDto
                    {
                        Name = x.Doctor.ClinicName,
                        Address = x.Doctor.ClinicLocation,
                        City = x.Doctor.City,
                        Phone = x.Doctor.ClinicPhoneNumber
                    },

                    Patient = new PatientDtoo
                    {
                        Name = x.Patient.User.FullName,
                        Gender = x.Patient.Gender.ToString(),
                        Phone = x.Patient.User.PhoneNumber,
                        Email = x.Patient.User.Email,
                        Image = x.Patient.User.ImageUrl,

                        Age = DateTime.Now.Year - x.Patient.DateOfBirth.Year,

                        BloodType = x.Patient.BloodType.HasValue
                            ? x.Patient.BloodType.ToString()
                            : null,

                        Allergies = x.Patient.PatientAllergies != null
                            ? x.Patient.PatientAllergies
                                .Select(pa => pa.Allergy.Name)
                                .Distinct()
                                .ToList()
                            : new List<string>(),

                        CurrentMedications = x.Patient.Prescriptions
                            .SelectMany(p => p.Items)
                            .Select(i => i.MedicationName)
                            .Distinct()
                            .ToList(),

                        LastVisit = x.Patient.Appointments
                            .OrderByDescending(a => a.CreatedAt)
                            .Select(a => a.CreatedAt.ToString("MMMM dd, yyyy"))
                            .FirstOrDefault()
                    }
                })
                .ToListAsync(cancellationToken);

           

            return Result<PaginatedResult<AppointmentDetailsDto>>
                .Success(new PaginatedResult<AppointmentDetailsDto>(data,
                request.PageNumber,
                request.PageSize,
                totalCount  ));
        }
    }
}
