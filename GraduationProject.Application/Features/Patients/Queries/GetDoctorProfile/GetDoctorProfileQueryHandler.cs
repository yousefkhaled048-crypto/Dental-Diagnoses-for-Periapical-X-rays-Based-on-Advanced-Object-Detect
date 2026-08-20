using GraduationProject.Application.Common.Results;
using GraduationProject.Application.Contracts.Repositories;
using GraduationProject.Application.Features.Doctors.Dtos;
using GraduationProject.Application.Features.Doctors.Queries.GetDoctorProfile;
using GraduationProject.Data.Enums;
using GraduationProject.Data.Models;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Patients.Queries.GetDoctorProfile
{
    public class GetDoctorProfileQueryHandler
        : IRequestHandler<GetDoctorProfileQuery, Result<DoctorProfileToPatientDto>>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public GetDoctorProfileQueryHandler(IUnitOfWork unitOfWork,
            IHttpContextAccessor httpContextAccessor)
        {
            this.unitOfWork = unitOfWork;
            this._httpContextAccessor = httpContextAccessor;
        }

        public async Task<Result<DoctorProfileToPatientDto>> Handle(
            GetDoctorProfileQuery request,
            CancellationToken cancellationToken)
        {
            var today = DateOnly.FromDateTime(DateTime.Now);
            var currentTime = TimeOnly.FromDateTime(DateTime.Now);

            var doctor = await unitOfWork.Doctors.Query()
                .Include(x => x.User)
                .Where(x => x.DoctorId == request.DoctorId)
                .Select(x => new DoctorProfileToPatientDto
                {
                    Id = x.DoctorId,
                    DoctorImage = $"{_httpContextAccessor.HttpContext!.Request.Scheme}" +
                $"://{_httpContextAccessor.HttpContext!.Request.Host}" +
                $"/{x.User.ImageUrl}",

                    Name = x.FullName ?? string.Empty,

                    Specialty = x.Specialization != null
                        ? x.Specialization.Name
                        : string.Empty,

                    About = x.About ?? string.Empty,

                  
                    Education = x.Education ?? string.Empty,

                    Rating = x.Rating,

                    IsAvailable = x.DoctorSchedules
                        .SelectMany(d => d.Slots)
                        .Any(s =>
                            s.Status == SlotStatus.Available &&

                            (
                                s.Date > today ||

                                (s.Date == today &&
                                 s.StartTime >= currentTime)
                            )
                        ),

                    Languages = x.Languages ?? null!,


                    ConsultationPrice = x.price ?? 0,

                    YearsOfExperience = x.YearsOfExperience,
                    ClinicName = x.ClinicName ?? string.Empty,

                    ClinicLocation = x.ClinicLocation ?? string.Empty,
                    ClinicEmail = x.ClinicEmail ?? string.Empty,
                    ClinicHours = x.ClinicHours ?? string.Empty,
                    ClinicPhoneNumber = x.ClinicPhoneNumber ?? string.Empty,
                    ClinicWebsite = x.ClinicWebsite ?? string.Empty,
                    Government = x.myGovernments ?? null!,
                    ReviewsCount = x.Feedbacks.Count,

                    TimeSlots = x.DoctorSchedules
                        .SelectMany(d => d.Slots)

                        .Where(s =>
                            s.Status == SlotStatus.Available &&

                            (
                                s.Date > today ||

                                (s.Date == today &&
                                 s.StartTime >= currentTime)
                            )
                        )

                        .GroupBy(s => s.Date)

                        .OrderBy(g => g.Key)

                        .Select(g => new TimeSlotDto
                        {
                            Date = g.Key,

                            Times = g
                                .OrderBy(s => s.StartTime)

                                .Select(s => new SlotTimeDto
                                {
                                    Id = s.Id,

                                    StartTime = s.StartTime,

                                    EndTime = s.EndTime,

                                  
                                })
                                .ToList()
                        })
                        .ToList(),

                    Reviews = x.Feedbacks
                        .Select(f => new ReviewDto
                        {
                            PatientName =
                                (f.Patient != null && f.Patient.User != null)
                                ? (f.Patient.User.FirstName + " " + f.Patient.User.LastName)
                                : "Anonymous",

                            Comment = f.Comment ?? string.Empty,

                            Rating = f.Rating,

                            CreatedAt = f.CreatedAt
                        })
                        .ToList()
                })
                .FirstOrDefaultAsync(cancellationToken);

            return doctor == null
                ? Result<DoctorProfileToPatientDto>.Failure(
                    ResultStatus.NotFound,
                    "Doctor not found")

                : Result<DoctorProfileToPatientDto>.Success(
                    doctor,
                    "Doctor profile retrieved successfully");
        }
    }
}
