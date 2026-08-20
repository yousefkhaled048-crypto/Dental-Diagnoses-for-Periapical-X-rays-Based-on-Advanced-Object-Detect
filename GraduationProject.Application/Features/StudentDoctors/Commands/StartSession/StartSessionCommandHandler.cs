using GraduationProject.Application.Common.Results;
using GraduationProject.Application.Contracts.Identity;
using GraduationProject.Application.Contracts.Repositories;
using GraduationProject.Application.Contracts.Services;
using GraduationProject.Data.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.StudentDoctors.Commands.StartSession
{
    public class StartTrainingSessionCommandHandler
      : IRequestHandler<StartSessionCommand, Result<string>>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly ICurrentUserService currentUserService;
        private readonly INotificationService notificationService;

        public StartTrainingSessionCommandHandler(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService,
            INotificationService notificationService)
        {
            this.unitOfWork = unitOfWork;
            this.currentUserService = currentUserService;
            this.notificationService = notificationService;
        }

        public async Task<Result<string>> Handle(
            StartSessionCommand request,
            CancellationToken cancellationToken)
        {
            // 1. Auth check
            if (!currentUserService.IsAuthenticated)
                return Result<string>.Failure(ResultStatus.Unauthorized, "Unauthorized");

            var userId = currentUserService.UserId;

           
            var doctor = await unitOfWork.Doctors.Query()
                .FirstOrDefaultAsync(x => x.UserId == userId);

            if (doctor is null)
                return Result<string>.Failure(ResultStatus.NotFound, "Doctor not found");

            
            var session = await unitOfWork.TrainingSessions.Query()
                .FirstOrDefaultAsync(x => x.Id == request.SessionId);

            if (session is null)
                return Result<string>.Failure(ResultStatus.NotFound, "Session not found");

            
            if (session.DoctorId != doctor.DoctorId)
                return Result<string>.Failure(ResultStatus.Unauthorized, "Not allowed to start this session");

          
            if (session.Status == TrainingSessionStatus.InProgress)
                return Result<string>.Failure(ResultStatus.Failure, "Session already in progress");

            if (session.Status == TrainingSessionStatus.Completed)
                return Result<string>.Failure(ResultStatus.Failure, "Session already completed");

            if (session.Status == TrainingSessionStatus.Cancelled)
                return Result<string>.Failure(ResultStatus.Failure, "Session is cancelled");

            if (session.Status != TrainingSessionStatus.Scheduled)
                return Result<string>.Failure(ResultStatus.Failure, "Only scheduled sessions can be started");

            var currentDate = DateOnly.FromDateTime(DateTime.Now);
            var currentTime = TimeOnly.FromDateTime(DateTime.Now);

            if (session.Date != currentDate)
            {
                return Result<string>.Failure(
                    ResultStatus.Failure,
                    "You can only start the session on its scheduled date");
            }

            //if (currentTime < session.StartTime)
            //{
            //    return Result<string>.Failure(
            //        ResultStatus.Failure,
            //        "Session start time has not arrived yet");
            //}

            if (currentTime > session.EndTime)
            {
                return Result<string>.Failure(
                    ResultStatus.Failure,
                    "Session time has already ended");
            }
            session.Status = TrainingSessionStatus.InProgress;
        
            await unitOfWork.SaveAsync();

            var studentIds = await unitOfWork.TrainingSessionAssignments.Query()
                .Where(x => x.TrainingSessionId == session.Id)
                .Select(x => x.StudentDoctorId)
                .ToListAsync(cancellationToken);

            var students = await unitOfWork.StudentDoctors.Query()
                .Where(x => studentIds.Contains(x.StudentDoctorId))
                .ToListAsync(cancellationToken);

            foreach (var student in students)
            {
                await notificationService.SendToUserAsync(
                    student.UserId,
                    "Session Started",
                    $"Training session #{session.Id} has started. Join now.",
                    NotificationType.Info
                );
            }

            return Result<string>.Success("Session started successfully");
        }
    }
}
