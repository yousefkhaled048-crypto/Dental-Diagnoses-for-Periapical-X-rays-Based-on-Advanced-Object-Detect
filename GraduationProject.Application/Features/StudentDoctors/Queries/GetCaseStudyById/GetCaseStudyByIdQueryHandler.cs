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

namespace GraduationProject.Application.Features.StudentDoctors.Queries.GetCaseStudyById
{
    public class GetCaseStudyByIdQueryHandler
         : IRequestHandler<GetCaseStudyByIdQuery, Result<CaseStudyDetailsDto>>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly ICurrentUserService currentUserService;

        public GetCaseStudyByIdQueryHandler(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService)
        {
            this.unitOfWork = unitOfWork;
            this.currentUserService = currentUserService;
        }

        public async Task<Result<CaseStudyDetailsDto>> Handle(
            GetCaseStudyByIdQuery request,
            CancellationToken cancellationToken)
        {

            if (!currentUserService.IsAuthenticated)
            {
                return Result<CaseStudyDetailsDto>.Failure(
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
                return Result<CaseStudyDetailsDto>.Failure(
                    ResultStatus.NotFound,
                    "Student doctor not found");
            }


            var caseStudy = await unitOfWork.CaseStudies.Query()
                .Include(x => x.Doctor)
                .Include(x => x.Views)
                .FirstOrDefaultAsync(
                    x => x.Id == request.Id,
                    cancellationToken);

            if (caseStudy is null)
            {
                return Result<CaseStudyDetailsDto>.Failure(
                    ResultStatus.NotFound,
                    "Case study not found");
            }


            var dto = new CaseStudyDetailsDto
            {
                Id = caseStudy.Id,
                Title = caseStudy.Title,
                Description = caseStudy.Description,
                ScanUrl = caseStudy.ScanUrl,

                DoctorName =
                   
                caseStudy.Doctor.FullName!,
                IsViewed = caseStudy.Views.Any(v =>
                    v.StudentDoctorId ==
                    studentDoctor.StudentDoctorId)
            };

            return Result<CaseStudyDetailsDto>
                .Success(dto);
        }
    }
}
