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

namespace GraduationProject.Application.Features.StudentDoctors.Queries.GetMyAssignedCaseStudies
{
    public class GetMyAssignedCaseStudiesQueryHandler
        : IRequestHandler<GetMyAssignedCaseStudiesQuery, Result<List<CaseStudyDto>>>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly ICurrentUserService currentUserService;
        private readonly IHttpContextAccessor httpContextAccessor;

        public GetMyAssignedCaseStudiesQueryHandler(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService,
            IHttpContextAccessor httpContextAccessor)
        {
            this.unitOfWork = unitOfWork;
            this.currentUserService = currentUserService;
            this.httpContextAccessor = httpContextAccessor;
        }

        public async Task<Result<List<CaseStudyDto>>> Handle(
            GetMyAssignedCaseStudiesQuery request,
            CancellationToken cancellationToken)
        {
            
            if (!currentUserService.IsAuthenticated)
                return Result<List<CaseStudyDto>>
                    .Failure(ResultStatus.Unauthorized, "Unauthorized");

            var userId = currentUserService.UserId;

          
            var student = await unitOfWork.StudentDoctors.Query()
                .FirstOrDefaultAsync(x => x.UserId == userId, cancellationToken);

            if (student is null)
                return Result<List<CaseStudyDto>>
                    .Failure(ResultStatus.NotFound, "Student doctor not found");

          
            var requestInfo = httpContextAccessor.HttpContext!.Request;

            var baseUrl =
                $"{requestInfo.Scheme}://{requestInfo.Host}/";

          
            var cases = await unitOfWork.CaseStudyViews.Query()
                .Include(x => x.CaseStudy)
                .Where(x => x.StudentDoctorId == student.StudentDoctorId)
                .Select(x => new CaseStudyDto
                {
                    Id = x.CaseStudy.Id,

                    Title = x.CaseStudy.Title,

                    Description = x.CaseStudy.Description!,
                   
                    ScanUrl = string.IsNullOrEmpty(x.CaseStudy.ScanUrl)
                        ? null
                        : $"{baseUrl}{x.CaseStudy.ScanUrl}"
                }).Distinct()
                .ToListAsync(cancellationToken);

            return Result<List<CaseStudyDto>>
                .Success(cases);
        }
    }
    //public class GetMyAssignedCaseStudiesQueryHandler : IRequestHandler<GetMyAssignedCaseStudiesQuery, Result<List<CaseStudyDto>>>
    //{
    //    private readonly IUnitOfWork unitOfWork;
    //    private readonly ICurrentUserService currentUserService;

    //    public GetMyAssignedCaseStudiesQueryHandler(IUnitOfWork unitOfWork,ICurrentUserService currentUserService)
    //    {
    //        this.unitOfWork = unitOfWork;
    //        this.currentUserService = currentUserService;
    //    }
    //    public async Task<Result<List<CaseStudyDto>>> Handle(GetMyAssignedCaseStudiesQuery request, CancellationToken cancellationToken)
    //    {
    //        if (!currentUserService.IsAuthenticated)
    //            return Result<List<CaseStudyDto>>.Failure(ResultStatus.Unauthorized, "Unauthorized");

    //        var userId = currentUserService.UserId;

    //        var student = await unitOfWork.StudentDoctors.Query()
    //            .FirstOrDefaultAsync(x => x.UserId == userId);

    //        if (student is null)
    //            return Result<List<CaseStudyDto>>.Failure(ResultStatus.NotFound, "Student not found");

    //        var cases = await unitOfWork.CaseStudyViews.Query()
    //            .Include(x => x.CaseStudy)
    //            .Where(x => x.StudentDoctorId == student.StudentDoctorId)
    //            .Select(x => new CaseStudyDto
    //            {
    //                Id = x.CaseStudy.Id,
    //                Title = x.CaseStudy.Title,
    //                Description = x.CaseStudy.Description!,
    //                ScanUrl = x.CaseStudy.ScanUrl!
    //            })
    //            .ToListAsync(cancellationToken);

    //        return Result<List<CaseStudyDto>>.Success(cases);
    //    }
    //}
}
