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

namespace GraduationProject.Application.Features.StudentDoctors.Queries.GetScansForLearning
{
  

    public class GetScansForLearningQueryHandler
        : IRequestHandler<GetScansForLearningQuery,
            Result<List<ScanForLearningDto>>>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly ICurrentUserService currentUserService;

        public GetScansForLearningQueryHandler(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService)
        {
            this.unitOfWork = unitOfWork;
            this.currentUserService = currentUserService;
        }

        public async Task<Result<List<ScanForLearningDto>>> Handle(
            GetScansForLearningQuery request,
            CancellationToken cancellationToken)
        {
            if (!currentUserService.IsAuthenticated)
            {
                return Result<List<ScanForLearningDto>>.Failure(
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
                return Result<List<ScanForLearningDto>>.Failure(
                    ResultStatus.NotFound,
                    "Student doctor not found");
            }

            var scans = await unitOfWork.CaseStudies.Query()
                .Include(x => x.Views)
                .Select(x => new ScanForLearningDto
                {
                    Id = x.Id,

                    Type = "CaseStudy",

                    CaseStudyNum = $"CASE-{x.Id}",

                    Note = x.Description,

                    Status = x.Views.Any(v =>
                        v.StudentDoctorId ==
                        studentDoctor.StudentDoctorId)
                        ? "Viewed"
                        : "Not Viewed"
                })
                .ToListAsync(cancellationToken);

            return Result<List<ScanForLearningDto>>
                .Success(scans);
        }
    }
}
