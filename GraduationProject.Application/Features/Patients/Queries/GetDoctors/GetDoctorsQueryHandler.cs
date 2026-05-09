//using GraduationProject.Application.Common.PaginatedResults;
//using GraduationProject.Application.Common.Results;
//using GraduationProject.Application.Contracts.Repositories;
//using MediatR;
//using Microsoft.EntityFrameworkCore;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace GraduationProject.Application.Features.Patients.Queries.GetDoctors
//{
//    public class GetDoctorsQueryHandler
//        : IRequestHandler<GetDoctorsQuery, Result<PaginatedResult<DoctorCardDto>>>
//    {
//        private readonly IUnitOfWork unitOfWork;

//        public GetDoctorsQueryHandler(IUnitOfWork unitOfWork)
//        {
//            this.unitOfWork = unitOfWork;
//        }

//        public async Task<Result<PaginatedResult<DoctorCardDto>>> Handle(
//            GetDoctorsQuery request,
//            CancellationToken cancellationToken)
//        {
//            var query = unitOfWork.Doctors.Query()
//                .Include(d => d.Specialization)
//                //.Include(d => d.DoctorClinics)
//                .AsQueryable();

//            // specialization
//            if (request.SpecializationId.HasValue)
//            {
//                query = query.Where(x =>
//                    x.SpecializationId == request.SpecializationId.Value);
//            }

//            // experience
//            if (request.ExperienceFrom.HasValue)
//            {
//                query = query.Where(x =>
//                    x.YearsOfExperience >= request.ExperienceFrom.Value);
//            }

//            // rating
//            if (request.MinRating.HasValue)
//            {
//                query = query.Where(x =>
//                    x.Rating >= request.MinRating.Value);
//            }

//            // gender
//            if (request.Gender.HasValue)
//            {
//                query = query.Where(x =>
//                    x.User.Gender == request.Gender.Value.ToString());
//            }

//            // availability
//            if (request.Availability.HasValue &&
//                request.Availability != AvailabilityFilter.All)
//            {
//                switch (request.Availability)
//                {
//                    case AvailabilityFilter.AvailableNow:
//                        query = query.Where(x => x.);
//                        break;

//                    case AvailabilityFilter.Busy:
//                        query = query.Where(x => x.Status == "Busy");
//                        break;

//                    case AvailabilityFilter.Offline:
//                        query = query.Where(x => x.Status == "Offline");
//                        break;
//                }
//            }

//            // sorting
//            query = request.SortBy switch
//            {
//                DoctorSortBy.HighestRating =>
//                    query.OrderByDescending(x => x.Rating),

//                DoctorSortBy.MostExperienced =>
//                    query.OrderByDescending(x => x.YearsOfExperience),

//                DoctorSortBy.AvailableNow =>
//                    query.OrderByDescending(x => x.IsAvailableNow),

//                _ => query.OrderByDescending(x => x.Rating)
//            };

//            var totalCount = await query.CountAsync(cancellationToken);

//            var doctors = await query
//                .Skip((request.Page - 1) * request.PageSize)
//                .Take(request.PageSize)
//                .Select(x => new DoctorCardDto
//                {
//                    DoctorId = x.Id,

//                    Name = x.ApplicationUser.FullName,

//                    ImageUrl = x.ApplicationUser.ProfilePicture,

//                    Specialization = x.Specialization.Name,

//                    Rating = x.Rating,

//                    ReviewsCount = x.ReviewsCount,

//                    YearsOfExperience = x.YearsOfExperience,

//                    ClinicName = x.DoctorClinics
//                        .Select(c => c.Clinic.Name)
//                        .FirstOrDefault(),

//                    City = x.DoctorClinics
//                        .Select(c => c.Clinic.City)
//                        .FirstOrDefault(),

//                    IsAvailableNow = x.IsAvailableNow,

//                    Status = x.Status,

//                    Tags = x.DoctorTags
//                        .Select(t => t.Tag.Name)
//                        .ToList()
//                })
//                .ToListAsync(cancellationToken);

           
//            return Result<PaginatedResult<DoctorCardDto>>.Success(
//                new PaginatedResult<DoctorCardDto>(doctors,
//                request.Page,request.PageSize, totalCount));    
//        }
//    }
//}
