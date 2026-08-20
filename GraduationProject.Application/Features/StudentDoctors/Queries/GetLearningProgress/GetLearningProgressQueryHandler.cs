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

namespace GraduationProject.Application.Features.StudentDoctors.Queries.GetLearningProgress
{
    public class GetLearningProgressQueryHandler
      : IRequestHandler<GetLearningProgressQuery,
          Result<LearningProgressDto>>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly ICurrentUserService currentUserService;

        public GetLearningProgressQueryHandler(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService)
        {
            this.unitOfWork = unitOfWork;
            this.currentUserService = currentUserService;
        }

        public async Task<Result<LearningProgressDto>> Handle(
            GetLearningProgressQuery request,
            CancellationToken cancellationToken)
        {
            if (!currentUserService.IsAuthenticated)
            {
                return Result<LearningProgressDto>.Failure(
                    ResultStatus.Unauthorized,
                    "User is not authenticated");
            }

            var userId = currentUserService.UserId;

            var studentDoctor = await unitOfWork.StudentDoctors.Query()
                .FirstOrDefaultAsync(x => x.UserId == userId, cancellationToken);

            if (studentDoctor is null)
            {
                return Result<LearningProgressDto>.Failure(
                    ResultStatus.NotFound,
                    "Student doctor not found");
            }

            var sdId = studentDoctor.StudentDoctorId;

          
            var observationsTotal = await unitOfWork.CaseStudies.Query()
                .CountAsync(cancellationToken);

            var observationsCompleted = await unitOfWork.CaseStudyViews.Query()
                .Where(x => x.StudentDoctorId == sdId)
                .Select(x => x.CaseStudyId)
                .Distinct()
                .CountAsync(cancellationToken);

           
            var caseStudiesTotal = await unitOfWork.TrainingSessions.Query()
                .CountAsync(cancellationToken);

            var caseStudiesCompleted = await unitOfWork.TrainSessionViews.Query()
                .Where(x => x.StudentDoctorId == sdId)
                .Select(x => x.TrainingSessionId)
                .Distinct()
                .CountAsync(cancellationToken);

            var result = new LearningProgressDto
            {
                ObservationsCompleted = observationsCompleted,
                ObservationsTotal = observationsTotal,

                CaseStudiesCompleted = caseStudiesCompleted,
                CaseStudiesTotal = caseStudiesTotal
            };

            return Result<LearningProgressDto>.Success(result);
        }
    }
}
