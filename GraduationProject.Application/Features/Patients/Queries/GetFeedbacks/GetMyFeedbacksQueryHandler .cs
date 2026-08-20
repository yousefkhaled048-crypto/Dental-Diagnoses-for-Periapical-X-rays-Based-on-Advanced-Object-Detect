using GraduationProject.Application.Common.PaginatedResults;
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

namespace GraduationProject.Application.Features.Patients.Queries.GetFeedbacks
{

    public class GetMyFeedbacksQueryHandler
    : IRequestHandler<GetMyFeedbacksQuery, Result<PaginatedResult<MyFeedbackDto>>>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly ICurrentUserService currentUserService;
        private readonly IHttpContextAccessor httpContextAccessor;

        public GetMyFeedbacksQueryHandler(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService,
            IHttpContextAccessor httpContextAccessor)
        {
            this.unitOfWork = unitOfWork;
            this.currentUserService = currentUserService;
            this.httpContextAccessor = httpContextAccessor;
        }

        public async Task<Result<PaginatedResult<MyFeedbackDto>>> Handle(
            GetMyFeedbacksQuery request,
            CancellationToken cancellationToken)
        {
            if (!currentUserService.IsAuthenticated)
                return Result<PaginatedResult<MyFeedbackDto>>
                    .Failure(ResultStatus.Unauthorized, "Unauthorized");

            var userId = currentUserService.UserId;

            var patientId = await unitOfWork.Patients.Query()
                .Where(x => x.UserId == userId)
                .Select(x => x.PatientId)
                .FirstOrDefaultAsync(cancellationToken);

            if (patientId == 0)
                return Result<PaginatedResult<MyFeedbackDto>>
                    .Failure(ResultStatus.NotFound, "Patient not found");

            var query = unitOfWork.Feedbacks.Query()
                .AsNoTracking()
                .Where(x => x.PatientId == patientId)
                .Include(x => x.Doctor)
                    .ThenInclude(d => d.User)
                .Include(x => x.Doctor)
                    .ThenInclude(d => d.Specialization)
                .AsQueryable();

           
            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var search = request.Search.Trim();

                query = query.Where(x =>
                    x.Doctor.FullName.Contains(search) ||
                    x.Doctor.Specialization.Name.Contains(search) ||
                    x.Comment.Contains(search));
            }

           
            if (request.Rating.HasValue)
            {
                query = query.Where(x => x.Rating == request.Rating.Value);
            }

            var totalCount = await query.CountAsync(cancellationToken);

            var items = await query
                .OrderByDescending(x => x.CreatedAt)
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(x => new MyFeedbackDto
                {
                    FeedbackId = x.FeedbackId,

                    DoctorId = x.DoctorId,
                    DoctorName = x.Doctor.FullName!,
                    AppointmentId = x.AppointmentId,
                    Specialization = x.Doctor.Specialization.Name,
                    ExperienceYears = x.Doctor.YearsOfExperience,
                    ClinicName = x.Doctor.ClinicName!,
                    ClinicLocation = x.Doctor.ClinicLocation!,

                    DoctorImage =
                        $"{httpContextAccessor.HttpContext!.Request.Scheme}://" +
                        $"{httpContextAccessor.HttpContext!.Request.Host}/" +
                        $"{x.Doctor.User.ImageUrl}",

                    Rating = x.Rating,
                    Comment = x.Comment,
                    CreatedAt = x.CreatedAt
                })
                .ToListAsync(cancellationToken);

            var result = new PaginatedResult<MyFeedbackDto>(
                items,
                request.PageNumber,
                request.PageSize,
                totalCount
            );

            return Result<PaginatedResult<MyFeedbackDto>>.Success(result);
        }
    }
}