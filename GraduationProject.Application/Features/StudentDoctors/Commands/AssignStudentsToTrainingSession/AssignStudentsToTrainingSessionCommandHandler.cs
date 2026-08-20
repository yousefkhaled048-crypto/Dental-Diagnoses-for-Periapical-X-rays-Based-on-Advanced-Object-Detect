using GraduationProject.Application.Common.Results;
using GraduationProject.Application.Contracts.Identity;
using GraduationProject.Application.Contracts.Repositories;
using GraduationProject.Application.Contracts.Services;
using GraduationProject.Data.Enums;
using GraduationProject.Data.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.StudentDoctors.Commands.AssignStudentsToTrainingSession
{
    public class AssignStudentsCommandHandler
         : IRequestHandler<AssignStudentsCommand, Result<string>>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly ICurrentUserService currentUserService;
        private readonly INotificationService notificationService;

        public AssignStudentsCommandHandler(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService,
            INotificationService notificationService)
        {
            this.unitOfWork = unitOfWork;
            this.currentUserService = currentUserService;
            this.notificationService = notificationService;
        }

        public async Task<Result<string>> Handle(
            AssignStudentsCommand request,
            CancellationToken cancellationToken)
        {
            if (!currentUserService.IsAuthenticated)
            {
                return Result<string>.Failure(
                    ResultStatus.Unauthorized,
                    "User is not authenticated");
            }

            var userId = currentUserService.UserId;

           
            var doctor = await unitOfWork.Doctors.Query()
                .FirstOrDefaultAsync(x => x.UserId == userId, cancellationToken);

            if (doctor is null)
            {
                return Result<string>.Failure(
                    ResultStatus.NotFound,
                    "Doctor not found");
            }

          
            var session = await unitOfWork.TrainingSessions.Query()
                .Include(x => x.Assignments)
                .FirstOrDefaultAsync(
                    x => x.Id == request.SessionId
                      && x.DoctorId == doctor.DoctorId,
                    cancellationToken);

            if (session is null)
            {
                return Result<string>.Failure(
                    ResultStatus.NotFound,
                    "Training session not found");
            }
           
            if(session.Status == TrainingSessionStatus.Cancelled)
                return Result<string>.Failure(
                    ResultStatus.Failure,
                    "Cannot assign students to a cancelled session");

            var validStudents = await unitOfWork.StudentDoctors.Query()
                .Where(x =>
                    request.StudentDoctorIds.Contains(x.StudentDoctorId)
                    && x.DoctorId == doctor.DoctorId)
                .ToListAsync(cancellationToken);

          
            if (validStudents.Count != request.StudentDoctorIds.Count)
            {
                return Result<string>.Failure(
                    ResultStatus.Failure,
                    "Some students are not assigned under your supervision");
            }

          
            foreach (var studentId in request.StudentDoctorIds)
            {
                var exists = session.Assignments
                    .Any(x => x.StudentDoctorId == studentId);

                if (exists)
                    continue;

                session.Assignments.Add(new TrainingSessionAssignment
                {
                    TrainingSessionId = session.Id,
                    StudentDoctorId = studentId,
                    AttendanceStatus = AttendanceStatus.Absent,
                    MarkedAt = null,
                    EvaluationScore = null
                });

                var student = await unitOfWork.StudentDoctors.Query()
       .FirstOrDefaultAsync(x => x.StudentDoctorId == studentId, cancellationToken);

                if (student != null)
                {
                    await notificationService.SendToUserAsync(
                        student.UserId,
                        "New Training Session Assigned",
                        $"You have been assigned to training session #{session.Id}.",
                        NotificationType.Info
                    );
                }
            }

            await unitOfWork.SaveAsync();

            return Result<string>.Success(
                "Students assigned successfully");
        }
    }
}
