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

namespace GraduationProject.Application.Features.StudentDoctors.Queries.GetStudentDoctorTrainingSessions
{
    public class GetStudentDoctorTrainingSessionsQueryHandler
        : IRequestHandler<
            GetStudentDoctorTrainingSessionsQuery,
            Result<List<StudentDoctorTrainingSessionDto>>>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly ICurrentUserService currentUserService;

        public GetStudentDoctorTrainingSessionsQueryHandler(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService)
        {
            this.unitOfWork = unitOfWork;
            this.currentUserService = currentUserService;
        }

        public async Task<Result<List<StudentDoctorTrainingSessionDto>>> Handle(
            GetStudentDoctorTrainingSessionsQuery request,
            CancellationToken cancellationToken)
        {
            if (!currentUserService.IsAuthenticated)
            {
                return Result<List<StudentDoctorTrainingSessionDto>>.Failure(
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
                return Result<List<StudentDoctorTrainingSessionDto>>.Failure(
                    ResultStatus.NotFound,
                    "Student doctor not found");
            }

            var sessions = await unitOfWork.TrainingSessionAssignments.Query()
                .Where(x =>
                    x.StudentDoctorId == studentDoctor.StudentDoctorId)
                .Include(x => x.TrainingSession)
                    .ThenInclude(x => x.Doctor)
                        .ThenInclude(x => x.User)
                .OrderByDescending(x => x.TrainingSession.Date)
                .ThenByDescending(x => x.TrainingSession.StartTime)
                .Select(x => new StudentDoctorTrainingSessionDto
                {
                    TrainingSessionId = x.TrainingSessionId,

                    Date = x.TrainingSession.Date,

                    StartTime = x.TrainingSession.StartTime,

                    EndTime = x.TrainingSession.EndTime,

                    Topic = x.TrainingSession.Topic,

                    Notes = x.TrainingSession.Notes,

                    DoctorName =
                        x.TrainingSession.Doctor.User.FirstName + " " +
                        x.TrainingSession.Doctor.User.LastName,

                    AttendanceStatus = x.AttendanceStatus,

                    EvaluationScore = x.EvaluationScore,

                    Status =
    x.TrainingSession.Status == TrainingSessionStatus.Scheduled
        ? "Not Started"
        : x.TrainingSession.Status == TrainingSessionStatus.InProgress
            ? "Started"
            : x.TrainingSession.Status == TrainingSessionStatus.Completed
                ? "Completed"
                : x.TrainingSession.Status == TrainingSessionStatus.Cancelled
                    ? "Cancelled"
                    : "Unknown",
                })
                .ToListAsync(cancellationToken);

            return Result<List<StudentDoctorTrainingSessionDto>>
                .Success(sessions);
        }
    }
}
