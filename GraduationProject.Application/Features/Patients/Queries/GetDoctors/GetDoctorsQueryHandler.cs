using GraduationProject.Application.Common.PaginatedResults;
using GraduationProject.Application.Common.Results;
using GraduationProject.Application.Contracts.Repositories;
using GraduationProject.Application.Contracts.Services;
using GraduationProject.Data.Enums;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Patients.Queries.GetDoctors
{

    public class GetDoctorsQueryHandler
       : IRequestHandler<GetDoctorsQuery, Result<PaginatedResult<DoctorCardDtoo>>>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IDoctorStatusService doctorStatusService;
        private readonly IHttpContextAccessor httpContextAccessor;

        public GetDoctorsQueryHandler(
            IUnitOfWork unitOfWork,
            IDoctorStatusService doctorStatusService,IHttpContextAccessor _httpContextAccessor)
        {
            this.unitOfWork = unitOfWork;
            this.doctorStatusService = doctorStatusService;
            httpContextAccessor = _httpContextAccessor;
        }
        public async Task<Result<PaginatedResult<DoctorCardDtoo>>> Handle(
    GetDoctorsQuery request,
    CancellationToken cancellationToken)
        {
            var currentDate = DateOnly.FromDateTime(DateTime.Now);
            var currentTime = TimeOnly.FromDateTime(DateTime.Now);

            var query = unitOfWork.Doctors.Query()
                .Include(x => x.Specialization)
                .Include(x => x.Feedbacks)
                .Include(x => x.DoctorSchedules)
                    .ThenInclude(x => x.Slots)
                .Include(x => x.User)
                .AsQueryable();

          

            if (request.SpecializationId.HasValue)
                query = query.Where(x => x.SpecializationId == request.SpecializationId);

            if (request.Gender.HasValue)
                query = query.Where(x => x.Gender == request.Gender);

            //if (!string.IsNullOrWhiteSpace(request.Search))
            //{
            //    var search = request.Search.Trim();

            //    query = query.Where(x =>
            //        EF.Functions.Like(x.FullName, $"%{search}%") ||
            //        EF.Functions.Like(x.Specialization.Name, $"%{search}%") ||
            //        EF.Functions.Like(x.City, $"%{search}%"));
            //}
            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var search = request.Search.Trim();

                query = query.Where(x =>
                    EF.Functions.Like(x.FullName, $"%{search}%") ||
                    EF.Functions.Like(x.Specialization.Name, $"%{search}%"));
            }
            if (request.Government.HasValue)
            {
                var govName = request.Government.Value.ToString();

                query = query.Where(x =>
                    x.myGovernments != null &&
                    x.myGovernments.Contains(govName));
            }

            if (request.Experience.HasValue)
            {
                query = request.Experience switch
                {
                    ExperienceFilter.ZeroToFive =>
                        query.Where(x => x.YearsOfExperience <= 5),

                    ExperienceFilter.FiveToTen =>
                        query.Where(x => x.YearsOfExperience > 5 && x.YearsOfExperience <= 10),

                    ExperienceFilter.TenToFifteen =>
                        query.Where(x => x.YearsOfExperience > 10 && x.YearsOfExperience <= 15),

                    ExperienceFilter.FifteenPlus =>
                        query.Where(x => x.YearsOfExperience >= 15),

                    _ => query
                };
            }

            if (request.RatingFilter.HasValue)
            {
                var rating = (double)request.RatingFilter.Value / 10;
                query = query.Where(x => x.Rating >= rating);
            }

            if (request.Availability.HasValue)
            {
                query = request.Availability switch
                {
                    AvailabilityFilter.AvailableNow =>
                        query.Where(x => x.DoctorSchedules
                            .SelectMany(s => s.Slots)
                            .Any(slot =>
                                slot.Status == SlotStatus.Available &&
                                (slot.Date > currentDate ||
                                 (slot.Date == currentDate && slot.StartTime >= currentTime)))),

                    AvailabilityFilter.Busy =>
                        query.Where(x => x.DoctorSchedules.Any()),

                    AvailabilityFilter.Offline =>
                        query.Where(x => !x.DoctorSchedules
                            .SelectMany(s => s.Slots)
                            .Any()),

                    _ => query
                };
            }

           
            var totalCount = await query.CountAsync(cancellationToken);

            if (request.SortBy.HasValue)
            {
                query = request.SortBy switch
                {
                    DoctorSortBy.HighestRating =>
                        query.OrderByDescending(x => x.Rating),

                    DoctorSortBy.MostExperienced =>
                        query.OrderByDescending(x => x.YearsOfExperience),

                    DoctorSortBy.LowestFee =>
                        query.OrderBy(x => x.price),

                    _ => query
                };
            }

           

            var doctors = await query
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(x => new DoctorCardDtoo
                {
                    DoctorId = x.DoctorId,
                    Name = x.FullName!,
                    Gender = x.Gender.HasValue
    ? x.Gender.Value.ToString()
    : string.Empty,
                    ImageUrl = x.User.ImageUrl == null
                        ? null
                        : $"{httpContextAccessor.HttpContext!.Request.Scheme}://{httpContextAccessor.HttpContext!.Request.Host}/{x.User.ImageUrl}",

                    Specialization = x.Specialization.Name,
                    Rating = x.Rating,
                    ReviewsCount = x.Feedbacks.Count,
                    YearsOfExperience = x.YearsOfExperience,
                    ClinicName = x.ClinicName ?? string.Empty,
                    ClinicLocation = x.ClinicLocation ?? string.Empty,
                    ClinicHours = x.ClinicHours ?? string.Empty,
                    Governorates = x.myGovernments,
                    City = x.City,
                    Price = x.price ?? 0,

                    //Status =
                    //    x.DoctorSchedules
                    //        .SelectMany(s => s.Slots)
                    //        .Any(slot =>
                    //            slot.Status == SlotStatus.Available &&
                    //            (slot.Date > currentDate ||
                    //             (slot.Date == currentDate && slot.StartTime >= currentTime)))
                    //    ? DoctorStatus.Available.ToString()
                    //    : DoctorStatus.Offline.ToString(),
                    Status =
    !x.DoctorSchedules.SelectMany(s => s.Slots).Any()
        ? DoctorStatus.Offline.ToString()
        : x.DoctorSchedules
            .SelectMany(s => s.Slots)
            .Any(slot =>
                slot.Status == SlotStatus.Available &&
                (slot.Date > currentDate ||
                 (slot.Date == currentDate && slot.StartTime >= currentTime)))
            ? DoctorStatus.Available.ToString()
            : DoctorStatus.Busy.ToString(),

                    Tags = new List<string>
                    {
                "Dermatology",
                "Cosmetic Surgery"
                    }
                })
                .ToListAsync(cancellationToken);

        

            return Result<PaginatedResult<DoctorCardDtoo>>.Success(
                new PaginatedResult<DoctorCardDtoo>(
                    doctors,
                    request.Page,
                    request.PageSize,
                    totalCount
                )
            );
        }
        //        public async Task<Result<PaginatedResult<DoctorCardDtoo>>> Handle(GetDoctorsQuery request, CancellationToken cancellationToken)
        //        {
        //            var query = unitOfWork.Doctors.Query()
        //                .Include(x => x.Specialization)
        //                .Include(x => x.Feedbacks)
        //                .Include(x => x.DoctorSchedules)
        //                .ThenInclude(x => x.Slots).AsQueryable();
        //                ;

        //            if(request.SpecializationId.HasValue)
        //                query = query.Where(x => x.SpecializationId == request.SpecializationId);
        //            if (request.Gender.HasValue)
        //                query = query.Where(x => x.Gender == request.Gender);

        //            if (!string.IsNullOrWhiteSpace(request.Search))
        //            {
        //                var search = request.Search.Trim();

        //                query = query.Where(x =>
        //                    EF.Functions.Like(x.FullName, $"%{search}%") ||
        //                    (x.myGovernments != null && x.myGovernments.Any(g => g.Contains(search))) ||
        //                    EF.Functions.Like(x.Specialization.Name, $"%{search}%"));
        //            }
        //            if (request.Experience.HasValue)
        //            {
        //                query = request.Experience switch
        //                {
        //                    ExperienceFilter.ZeroToFive =>
        //                        query.Where(x => x.YearsOfExperience >= 0 &&
        //                                         x.YearsOfExperience <= 5),

        //                    ExperienceFilter.FiveToTen =>
        //                        query.Where(x => x.YearsOfExperience > 5 &&
        //                                         x.YearsOfExperience <= 10),

        //                    ExperienceFilter.TenToFifteen =>
        //                        query.Where(x => x.YearsOfExperience > 10 &&
        //                                         x.YearsOfExperience <= 15),

        //                    ExperienceFilter.FifteenPlus =>
        //                        query.Where(x => x.YearsOfExperience >= 15),

        //                    _ => query
        //                };
        //            }

        //            if (request.RatingFilter.HasValue)
        //            {
        //                var rating = (double)request.RatingFilter.Value / 10;

        //                query = query.Where(x => x.Rating >= rating);
        //            }

        //            var totalCount = await query.CountAsync(cancellationToken);


        //            var currentDate = DateOnly.FromDateTime(DateTime.Now);
        //            var currentTime = TimeOnly.FromDateTime(DateTime.Now);

        //            var q = query
        //                .Select(x => new DoctorCardDtoo
        //                {
        //                    DoctorId = x.DoctorId,
        //                    Name = x.FullName!,
        //                    ImageUrl = x.User.ImageUrl == null
        //        ? null
        //        : $"{httpContextAccessor.HttpContext!.Request.Scheme}://{httpContextAccessor.HttpContext!.Request.Host}/{x.User.ImageUrl}",
        //                    Specialization = x.Specialization.Name,
        //                    Rating = x.Rating,
        //                    ReviewsCount = x.Feedbacks.Count,
        //                    YearsOfExperience = x.YearsOfExperience,
        //                    ClinicName = x.ClinicName,
        //                    City = x.City,
        //                    Price = (decimal)x.price!,
        //                    Status =
        //x.DoctorSchedules
        //    .SelectMany(s => s.Slots)
        //    .Any(slot =>
        //        (
        //            slot.Date > currentDate ||
        //            (slot.Date == currentDate && slot.StartTime >= currentTime)
        //        )
        //        &&
        //        slot.Status == SlotStatus.Available)
        //?
        //DoctorStatus.Available.ToString()
        //:
        //(
        //    x.DoctorSchedules.Any(s =>
        //        s.IsActive &&
        //        (
        //            s.Date > currentDate ||
        //            (s.Date == currentDate && s.EndTime >= currentTime)
        //        ))
        //    ?
        //    DoctorStatus.Busy.ToString()
        //    :
        //    DoctorStatus.Offline.ToString()
        //),
        //                   Tags = new List<string>
        //{
        //    "Dermatology",
        //    "Cosmetic Surgery"
        //}

        //                }).AsQueryable();



        //            if (request.Availability.HasValue)
        //            {
        //                if (request.Availability == AvailabilityFilter.AvailableNow)
        //                {
        //                    q = q.Where(x => x.Status == DoctorStatus.Available.ToString());
        //                }
        //                else if (request.Availability == AvailabilityFilter.Busy)
        //                {
        //                    q = q.Where(x => x.Status == DoctorStatus.Busy.ToString());
        //                }
        //                else if (request.Availability == AvailabilityFilter.Offline)
        //                {
        //                    q = q.Where(x => x.Status == DoctorStatus.Offline.ToString());
        //                }
        //            }

        //            if(request.SortBy.HasValue)
        //            {
        //                if(request.SortBy == DoctorSortBy.HighestRating)
        //                {
        //                    q = q.OrderByDescending(x => x.Rating);
        //                }
        //                else if(request.SortBy == DoctorSortBy.MostExperienced)
        //                {
        //                    q = q.OrderByDescending(x => x.YearsOfExperience);
        //                }
        //                else if(request.SortBy == DoctorSortBy.LowestFee)
        //                {
        //                    q = q.OrderBy(x => x.Price);
        //                }
        //            }

        //            var doctors = q
        //       .Skip((request.Page - 1) * request.PageSize)
        //       .Take(request.PageSize)
        //       .ToList();




        //            return Result<PaginatedResult<DoctorCardDtoo>>.Success(
        //                new PaginatedResult<DoctorCardDtoo>(
        //                    doctors,
        //                    request.Page,
        //                    request.PageSize,
        //                    totalCount
        //                )
        //            );



        //        }



    }
}
