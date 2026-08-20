using FluentValidation;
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

namespace GraduationProject.Application.Features.StudentDoctors.Commands.EvaluateStudent
{
    public class EvaluateStudentCommandHandler
        : IRequestHandler<EvaluateStudentCommand, Result<string>>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly ICurrentUserService currentUserService;
        private readonly INotificationService notificationService;

        public EvaluateStudentCommandHandler(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService,
            INotificationService notificationService)
        {
            this.unitOfWork = unitOfWork;
            this.currentUserService = currentUserService;
            this.notificationService = notificationService;
        }

        public async Task<Result<string>> Handle(
            EvaluateStudentCommand request,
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

           
            if (session.Status != TrainingSessionStatus.Completed)
                return Result<string>.Failure(ResultStatus.Failure,
                    "Students can only be evaluated after session completion");

          
            var assignment = await unitOfWork.TrainingSessionAssignments.Query()
                .FirstOrDefaultAsync(x =>
                    x.TrainingSessionId == request.SessionId &&
                    x.StudentDoctorId == request.StudentDoctorId);

            if (assignment is null)
                return Result<string>.Failure(ResultStatus.NotFound,
                    "Student not assigned to this session");

          
            if (assignment.AttendanceStatus != AttendanceStatus.Attended)
                return Result<string>.Failure(ResultStatus.Failure,
                    "Cannot evaluate absent student");

            
            assignment.EvaluationScore = request.Score;

      

            await unitOfWork.SaveAsync();
            var student = await unitOfWork.StudentDoctors.Query()
    .FirstOrDefaultAsync(x => x.StudentDoctorId == request.StudentDoctorId, cancellationToken);

            if (student != null)
            {
                await notificationService.SendToUserAsync(
                    student.UserId,
                    "Session Evaluation Completed",
                    $"Your performance has been evaluated. Your score is {request.Score}.",
                    NotificationType.Success
                );
            }


            return Result<string>.Success("Student evaluated successfully");
        }
    }
}
