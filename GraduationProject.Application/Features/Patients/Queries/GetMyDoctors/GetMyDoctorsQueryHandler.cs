using GraduationProject.Application.Common.PaginatedResults;
using GraduationProject.Application.Common.Results;
using GraduationProject.Application.Contracts.Identity;
using GraduationProject.Application.Contracts.Repositories;
using GraduationProject.Application.Features.Patients.Dtos;
using GraduationProject.Application.Features.Prescriptions.Dtos;
using GraduationProject.Data.Enums;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Patients.Queries.GetMyDoctors
{
    //public class GetMyDoctorsQueryHandler
    //    : IRequestHandler<GetMyDoctorsQuery, Result<List<MyDoctorDto>>>
    //{
    //    private readonly IUnitOfWork unitOfWork;
    //    private readonly ICurrentUserService currentUserService;
    //    private readonly IHttpContextAccessor httpContextAccessor;

    //    public GetMyDoctorsQueryHandler(
    //        IUnitOfWork unitOfWork,
    //        ICurrentUserService currentUserService,
    //        IHttpContextAccessor httpContextAccessor)
    //    {
    //        this.unitOfWork = unitOfWork;
    //        this.currentUserService = currentUserService;
    //        this.httpContextAccessor = httpContextAccessor;
    //    }

    //    public async Task<Result<List<MyDoctorDto>>> Handle(
    //        GetMyDoctorsQuery request,
    //        CancellationToken cancellationToken)
    //    {
    //        if (!currentUserService.IsAuthenticated)
    //        {
    //            return Result<List<MyDoctorDto>>
    //                .Failure(ResultStatus.Unauthorized, "Unauthorized");
    //        }

    //        var userId = currentUserService.UserId;

    //        var patientId = await unitOfWork.Patients.Query()

    //            .Where(x => x.UserId == userId)

    //            .Select(x => x.PatientId)

    //            .FirstOrDefaultAsync(cancellationToken);

    //        if (patientId == 0)
    //        {
    //            return Result<List<MyDoctorDto>>
    //                .Failure(ResultStatus.NotFound, "Patient not found");
    //        }

    //        var doctors = await unitOfWork.Appointments.Query()

    // .Include(x => x.Doctor)
    //     .ThenInclude(x => x.Specialization)

    // .Include(x => x.Doctor)
    //     .ThenInclude(x => x.User)

    // .Where(x =>
    //     x.PatientId == patientId &&
    //     x.AppointmentStatus == AppointmentStatus.Completed)

    // .GroupBy(x => x.DoctorId)

    // .Select(g => new MyDoctorDto
    // {
    //     DoctorId = g.Key,

    //     Name = g.First().Doctor.FullName!,

    //     ImageUrl = g.First().Doctor.User.ImageUrl == null
    //         ? null
    //         : $"{httpContextAccessor.HttpContext!.Request.Scheme}://{httpContextAccessor.HttpContext!.Request.Host}/{g.First().Doctor.User.ImageUrl}",

    //     Specialization =
    //         g.First().Doctor.Specialization.Name,

    //     Rating =
    //         g.First().Doctor.Rating,

    //     ExperienceYears =
    //         g.First().Doctor.YearsOfExperience,

    //     ClinicName =
    //         g.First().Doctor.ClinicName!,
    //     ClinicEmail = g.First().Doctor.ClinicEmail!,
    //     ClinicWebsite = g.First().Doctor.ClinicWebsite!,
    //     ClinicHours = g.First().Doctor.ClinicHours!,
    //     ClinicPhoneNumber = g.First().Doctor.ClinicPhoneNumber!,
    //     Governments = g.First().Doctor.myGovernments!,

    //     LastAppointmentDate =
    //         g.Max(x => x.ScheduleSlot.Date)
    // })

    // .OrderByDescending(x => x.LastAppointmentDate)

    // .ToListAsync(cancellationToken);

    //        return Result<List<MyDoctorDto>>.Success(doctors);
    //    }
    //}
    public class GetMyDoctorsQueryHandler
    : IRequestHandler<GetMyDoctorsQuery, Result<PaginatedResult<MyDoctorDto>>>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly ICurrentUserService currentUserService;
        private readonly IHttpContextAccessor httpContextAccessor;

        public GetMyDoctorsQueryHandler(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService,
            IHttpContextAccessor httpContextAccessor)
        {
            this.unitOfWork = unitOfWork;
            this.currentUserService = currentUserService;
            this.httpContextAccessor = httpContextAccessor;
        }

        public async Task<Result<PaginatedResult<MyDoctorDto>>> Handle(
            GetMyDoctorsQuery request,
            CancellationToken cancellationToken)
        {
            if (!currentUserService.IsAuthenticated)
            {
                return Result<PaginatedResult<MyDoctorDto>>
                    .Failure(ResultStatus.Unauthorized, "Unauthorized");
            }

            var userId = currentUserService.UserId;

            var patientId = await unitOfWork.Patients.Query()
                .Where(x => x.UserId == userId)
                .Select(x => x.PatientId)
                .FirstOrDefaultAsync(cancellationToken);

            if (patientId == 0)
            {
                return Result<PaginatedResult<MyDoctorDto>>
                    .Failure(ResultStatus.NotFound, "Patient not found");
            }

            var query = unitOfWork.Appointments.Query()
                .Include(x => x.Doctor)
                    .ThenInclude(x => x.Specialization)
                .Include(x => x.Doctor)
                    .ThenInclude(x => x.User)
                .Include(x => x.ScheduleSlot)
                .Where(x =>
                    x.PatientId == patientId &&
                    x.AppointmentStatus == AppointmentStatus.Completed)
                .AsQueryable();

          
            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var search = request.Search.Trim();

                query = query.Where(x =>
                    x.Doctor.FullName.Contains(search) ||
                    x.Doctor.Specialization.Name.Contains(search) ||
                    x.Doctor.ClinicName.Contains(search));
            }

           
            if (request.SpecializationId.HasValue)
            {
                query = query.Where(x =>
                    x.Doctor.SpecializationId == request.SpecializationId);
            }

            var grouped = query.GroupBy(x => x.DoctorId);

            var totalCount = await grouped.CountAsync(cancellationToken);

            var doctors = await grouped
                .OrderByDescending(g => g.Max(x => x.ScheduleSlot.Date))
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(g => new MyDoctorDto
                {
                    DoctorId = g.Key,
                    AppointmentId = g.First().AppointmentId,
                    Name = g.First().Doctor.FullName!,

                    ImageUrl = g.First().Doctor.User.ImageUrl == null
                        ? null
                        : $"{httpContextAccessor.HttpContext!.Request.Scheme}://" +
                          $"{httpContextAccessor.HttpContext!.Request.Host}/" +
                          $"{g.First().Doctor.User.ImageUrl}",

                    Specialization = g.First().Doctor.Specialization.Name,

                    Rating = g.First().Doctor.Rating,
                    ExperienceYears = g.First().Doctor.YearsOfExperience,

                    ClinicName = g.First().Doctor.ClinicName!,
                    ClinicEmail = g.First().Doctor.ClinicEmail!,
                    ClinicWebsite = g.First().Doctor.ClinicWebsite!,
                    ClinicHours = g.First().Doctor.ClinicHours!,
                    ClinicPhoneNumber = g.First().Doctor.ClinicPhoneNumber!,

                    Governments = g.First().Doctor.myGovernments!,

                    LastAppointmentDate = g.Max(x => x.ScheduleSlot.Date),

                    
                    Prescriptions = unitOfWork.Prescriptions.Query()
                        .Where(p =>
                            p.PatientId == patientId &&
                            p.DoctorId == g.Key)
                        .Include(p => p.Items)
                        .Select(p => new PrescriptionDtoo
                        {
                            Id = p.Id,
                          
                            Diagnosis = p.Diagnosis,
                            Notes = p.Notes,
                            Date = p.Date,

                            Items = p.Items.Select(i => new PrescriptionItemDto
                            {
                                MedicationName = i.MedicationName,
                                Dosage = i.Dosage,
                                Frequency = i.Frequency,
                                DurationInDays = i.DurationInDays
                            }).ToList()
                        }).ToList(),

                
                    Feedbacks = unitOfWork.Feedbacks.Query()
                        .Where(f =>
                            f.PatientId == patientId &&
                            f.DoctorId == g.Key)
                        .Select(f => new FeedbackDto
                        {
                            FeedbackId = f.FeedbackId,
                          
                            Rating = f.Rating,
                            Comment = f.Comment,
                            CreatedAt = f.CreatedAt
                        }).ToList()
                })
                .ToListAsync(cancellationToken);

            var result = new PaginatedResult<MyDoctorDto>(
                doctors,
                request.PageNumber,
                request.PageSize,
                totalCount
            );

            return Result<PaginatedResult<MyDoctorDto>>.Success(result);
        }
    }
}
