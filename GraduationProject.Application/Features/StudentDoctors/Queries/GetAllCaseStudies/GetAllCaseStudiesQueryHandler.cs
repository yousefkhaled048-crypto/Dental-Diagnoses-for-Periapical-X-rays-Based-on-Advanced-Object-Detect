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

namespace GraduationProject.Application.Features.StudentDoctors.Queries.GetAllCaseStudies
{
    public class GetAllCaseStudiesQueryHandler
      : IRequestHandler<GetAllCaseStudiesQuery, Result<List<CaseStudyDto>>>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly ICurrentUserService currentUserService;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public GetAllCaseStudiesQueryHandler(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService,
            IHttpContextAccessor httpContextAccessor)
        {
            this.unitOfWork = unitOfWork;
            this.currentUserService = currentUserService;
            this._httpContextAccessor = httpContextAccessor;
        }

        public async Task<Result<List<CaseStudyDto>>> Handle(
            GetAllCaseStudiesQuery request,
            CancellationToken cancellationToken)
        {

            if (!currentUserService.IsAuthenticated)
            {
                return Result<List<CaseStudyDto>>.Failure(
                    ResultStatus.Unauthorized,
                    "User is not authenticated");
            }

            var userId = currentUserService.UserId;


            var studentDoctor = await unitOfWork.StudentDoctors.Query()
                .FirstOrDefaultAsync(
                    x => x.UserId == userId,
                    cancellationToken);

            if (studentDoctor is null)
            {
                return Result<List<CaseStudyDto>>.Failure(
                    ResultStatus.NotFound,
                    "Student doctor not found");
            }


            var caseStudies = await unitOfWork.CaseStudies.Query()
                .Include(x => x.Doctor)
                .Include(x => x.Views)
                .Select(x => new CaseStudyDto
                {
                    Id = x.Id,
                    Title = x.Title,
                    Description = x.Description,
                    ScanUrl = $"{_httpContextAccessor.HttpContext!.Request.Scheme}" +
                    $"://{_httpContextAccessor.HttpContext!.Request.Host}/{x.ScanUrl}",

                    DoctorName =
                        x.Doctor.FullName!,

                    IsViewed = x.Views.Any(v =>
                        v.StudentDoctorId ==
                        studentDoctor.StudentDoctorId)
                })
                .ToListAsync(cancellationToken);

            return Result<List<CaseStudyDto>>
                .Success(caseStudies);
        }
    }
}
