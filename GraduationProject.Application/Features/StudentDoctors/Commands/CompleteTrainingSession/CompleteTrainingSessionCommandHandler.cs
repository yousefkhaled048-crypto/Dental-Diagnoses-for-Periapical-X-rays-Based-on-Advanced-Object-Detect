using GraduationProject.Application.Common.Results;
using GraduationProject.Application.Contracts.Identity;
using GraduationProject.Application.Contracts.Repositories;
using GraduationProject.Data.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.StudentDoctors.Commands.CompleteTrainingSession
{

    public class CompleteSessionCommandHandler
        : IRequestHandler<CompleteTrainingSessionCommand, Result<string>>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly ICurrentUserService currentUserService;

        public CompleteSessionCommandHandler(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService)
        {
            this.unitOfWork = unitOfWork;
            this.currentUserService = currentUserService;
        }

        public async Task<Result<string>> Handle(
            CompleteTrainingSessionCommand request,
            CancellationToken cancellationToken)
        {
          
            if (!currentUserService.IsAuthenticated)
                return Result<string>.Failure(ResultStatus.Unauthorized, "Unauthorized");

            var userId = currentUserService.UserId;

           
            var doctor = await unitOfWork.Doctors.Query()
                .FirstOrDefaultAsync(x => x.UserId == userId);

            if (doctor is null)
                return Result<string>.Failure(ResultStatus.NotFound, "Doctor not found");

         
            var session = await unitOfWork.TrainingSessions.Query()
                .FirstOrDefaultAsync(x => x.Id == request.Id);

            if (session is null)
                return Result<string>.Failure(ResultStatus.NotFound, "Session not found");

            
            if (session.DoctorId != doctor.DoctorId)
                return Result<string>.Failure(ResultStatus.Unauthorized, "Not allowed");

           
            if (session.Status == TrainingSessionStatus.Completed)
                return Result<string>.Failure(ResultStatus.Failure, "Session already completed");

            if (session.Status == TrainingSessionStatus.Cancelled)
                return Result<string>.Failure(ResultStatus.Failure, "Session is cancelled");

            if (session.Status != TrainingSessionStatus.InProgress)
                return Result<string>.Failure(ResultStatus.Failure, "Only in-progress sessions can be completed");

          
            session.Status = TrainingSessionStatus.Completed;
          

           
           
           
            await unitOfWork.SaveAsync();

            return Result<string>.Success("Session completed successfully");
        }
    }
}
