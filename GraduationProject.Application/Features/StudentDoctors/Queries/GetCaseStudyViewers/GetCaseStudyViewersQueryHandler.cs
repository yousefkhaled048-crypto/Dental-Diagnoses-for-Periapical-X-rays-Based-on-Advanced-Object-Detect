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

namespace GraduationProject.Application.Features.StudentDoctors.Queries.GetCaseStudyViewers
{
    public class GetCaseStudyViewersQueryHandler
    : IRequestHandler<GetCaseStudyViewersQuery,
        Result<List<CaseStudyViewerDto>>>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly ICurrentUserService currentUserService;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public GetCaseStudyViewersQueryHandler(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService,
            IHttpContextAccessor httpContextAccessor)
        {
            this.unitOfWork = unitOfWork;
            this.currentUserService = currentUserService;
            this._httpContextAccessor = httpContextAccessor;
        }

        public async Task<Result<List<CaseStudyViewerDto>>> Handle(
            GetCaseStudyViewersQuery request,
            CancellationToken cancellationToken)
        {
            if (!currentUserService.IsAuthenticated)
            {
                return Result<List<CaseStudyViewerDto>>.Failure(
                    ResultStatus.Unauthorized,
                    "User is not authenticated");
            }

            var userId = currentUserService.UserId;

          
            var doctor = await unitOfWork.Doctors.Query()
                .FirstOrDefaultAsync(
                    d => d.UserId == userId,
                    cancellationToken);

            if (doctor is null)
            {
                return Result<List<CaseStudyViewerDto>>.Failure(
                    ResultStatus.NotFound,
                    "Doctor not found");
            }

          
            var caseStudy = await unitOfWork.CaseStudies.Query()
                .FirstOrDefaultAsync(
                    c =>
                        c.Id == request.CaseStudyId &&
                        c.DoctorId == doctor.DoctorId,
                    cancellationToken);

            if (caseStudy is null)
            {
                return Result<List<CaseStudyViewerDto>>.Failure(
                    ResultStatus.NotFound,
                    "Case study not found or does not belong to this doctor");
            }
            var request1 = _httpContextAccessor.HttpContext!.Request;


            var viewers = await unitOfWork.CaseStudyViews.Query()
                .Where(v => v.CaseStudyId == request.CaseStudyId)
                .GroupBy(v => v.StudentDoctorId)
                .Select(g => new CaseStudyViewerDto
                {
                    StudentDoctorId = g.Key,

                    FullName = g
                        .Select(x => x.StudentDoctor.User.FullName)
                        .FirstOrDefault()!,

                  
                    ImageUrl =
            $"{request1.Scheme}://{request1.Host}/" +
            g.Select(x => x.StudentDoctor.ImageUrl)
             .FirstOrDefault(),
                    ViewedAt = g.Max(x => x.ViewedAt)
                })
                .OrderByDescending(x => x.ViewedAt)
                .ToListAsync(cancellationToken);
            return Result<List<CaseStudyViewerDto>>
                .Success(viewers);
        }
    }
}
