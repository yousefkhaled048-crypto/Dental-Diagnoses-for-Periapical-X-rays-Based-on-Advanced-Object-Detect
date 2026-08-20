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

namespace GraduationProject.Application.Features.StudentDoctors.Commands.CancelSession
{
    public class CancelSessionCommandHandler
     : IRequestHandler<CancelSessionCommand, Result<string>>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly ICurrentUserService currentUserService;
        private readonly INotificationService notificationService;

        public CancelSessionCommandHandler(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService,
            INotificationService notificationService)
        {
            this.unitOfWork = unitOfWork;
            this.currentUserService = currentUserService;
            this.notificationService = notificationService;
        }

        public async Task<Result<string>> Handle(
            CancelSessionCommand request,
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
                .FirstOrDefaultAsync(x => x.Id == request.SessionId);

            if (session is null)
                return Result<string>.Failure(ResultStatus.NotFound, "Session not found");

            
            if (session.DoctorId != doctor.DoctorId)
                return Result<string>.Failure(ResultStatus.Unauthorized, "Not allowed");

          
            if (session.Status == TrainingSessionStatus.Cancelled)
                return Result<string>.Failure(ResultStatus.Failure, "Session already cancelled");

            if (session.Status == TrainingSessionStatus.Completed)
                return Result<string>.Failure(ResultStatus.Failure, "Cannot cancel completed session");

            
            session.Status = TrainingSessionStatus.Cancelled;
           
       

          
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
                    "Session Cancelled",
                    $"Training session #{session.Id} has been cancelled by the doctor.",
                    NotificationType.Warning
                );
            }

            return Result<string>.Success("Session cancelled successfully");
        }
    }
}
