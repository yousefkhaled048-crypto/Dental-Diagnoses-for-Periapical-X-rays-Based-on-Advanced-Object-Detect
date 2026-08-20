//using GraduationProject.Application.Common.Results;
//using GraduationProject.Application.Contracts.Identity;
//using GraduationProject.Application.Contracts.Repositories;
//using GraduationProject.Data.Models;
//using MediatR;
//using Microsoft.EntityFrameworkCore;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace GraduationProject.Application.Features.StudentDoctors.Commands.MarkTrainingSessionAsViewed
//{
//    public class MarkTrainingSessionAsViewedCommandHandler
//     : IRequestHandler<MarkTrainingSessionAsViewedCommand, Result<string>>
//    {
//        private readonly IUnitOfWork unitOfWork;
//        private readonly ICurrentUserService currentUserService;

//        public MarkTrainingSessionAsViewedCommandHandler(
//            IUnitOfWork unitOfWork,
//            ICurrentUserService currentUserService)
//        {
//            this.unitOfWork = unitOfWork;
//            this.currentUserService = currentUserService;
//        }

//        public async Task<Result<string>> Handle(
//            MarkTrainingSessionAsViewedCommand request,
//            CancellationToken cancellationToken)
//        {
          
//            if (!currentUserService.IsAuthenticated)
//            {
//                return Result<string>.Failure(
//                    ResultStatus.Unauthorized,
//                    "User is not authenticated");
//            }

//            var userId = currentUserService.UserId;

          
//            var studentDoctor = await unitOfWork.StudentDoctors.Query()
//                .FirstOrDefaultAsync(x => x.UserId == userId, cancellationToken);

//            if (studentDoctor is null)
//            {
//                return Result<string>.Failure(
//                    ResultStatus.NotFound,
//                    "Student doctor not found");
//            }

        
//            var sessionExists = await unitOfWork.TrainingSessions.Query()
//                .AnyAsync(x => x.Id == request.TrainingSessionId &&
//                               x.StudentDoctorId == studentDoctor.StudentDoctorId,
//                          cancellationToken);

//            if (!sessionExists)
//            {
//                return Result<string>.Failure(
//                    ResultStatus.NotFound,
//                    "Training session not found");
//            }

           
//            var alreadyViewed = await unitOfWork.TrainSessionViews.Query()
//                .AnyAsync(x =>
//                    x.TrainingSessionId == request.TrainingSessionId &&
//                    x.StudentDoctorId == studentDoctor.StudentDoctorId,
//                    cancellationToken);

//            if (alreadyViewed)
//            {
//                return Result<string>.Success("Session already marked as viewed");
//            }

          
//            var view = new TrainingSessionView
//            {
//                TrainingSessionId = request.TrainingSessionId,
//                StudentDoctorId = studentDoctor.StudentDoctorId,
//                ViewedAt = DateTime.UtcNow
//            };

//            await unitOfWork.TrainSessionViews.AddAsync(view);
//            await unitOfWork.SaveAsync();

//            return Result<string>.Success("Session marked as viewed successfully");
//        }
//    }
//}
