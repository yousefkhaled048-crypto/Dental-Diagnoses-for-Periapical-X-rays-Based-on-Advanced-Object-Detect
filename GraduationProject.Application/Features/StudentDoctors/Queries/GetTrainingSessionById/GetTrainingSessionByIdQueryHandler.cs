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

namespace GraduationProject.Application.Features.StudentDoctors.Queries.GetTrainingSessionById
{
    public class GetTrainingSessionByIdQueryHandler
       : IRequestHandler<
           GetTrainingSessionByIdQuery,
           Result<TrainingSessionDetailsDto>>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly ICurrentUserService currentUserService;

        public GetTrainingSessionByIdQueryHandler(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService)
        {
            this.unitOfWork = unitOfWork;
            this.currentUserService = currentUserService;
        }

        public async Task<Result<TrainingSessionDetailsDto>> Handle(
            GetTrainingSessionByIdQuery request,
            CancellationToken cancellationToken)
        {
            if (!currentUserService.IsAuthenticated)
            {
                return Result<TrainingSessionDetailsDto>.Failure(
                    ResultStatus.Unauthorized,
                    "Unauthorized");
            }

            var userId = currentUserService.UserId;

            var doctor = await unitOfWork.Doctors.Query()
                .FirstOrDefaultAsync(
                    x => x.UserId == userId,
                    cancellationToken);

            if (doctor is null)
            {
                return Result<TrainingSessionDetailsDto>.Failure(
                    ResultStatus.NotFound,
                    "Doctor not found");
            }

            var session = await unitOfWork.TrainingSessions.Query()
                .Include(x => x.Assignments)
                    .ThenInclude(x => x.StudentDoctor)
                        .ThenInclude(x => x.User)
                .FirstOrDefaultAsync(
                    x => x.Id == request.Id
                      && x.DoctorId == doctor.DoctorId,
                    cancellationToken);

            if (session is null)
            {
                return Result<TrainingSessionDetailsDto>.Failure(
                    ResultStatus.NotFound,
                    "Training session not found");
            }

            var result = new TrainingSessionDetailsDto
            {
                Id = session.Id,

                Date = session.Date,

                StartTime = session.StartTime,

                EndTime = session.EndTime,

                Topic = session.Topic,

                Notes = session.Notes,

                Status = session.Status switch
                {
                    TrainingSessionStatus.Scheduled => "Not Started",
                    TrainingSessionStatus.InProgress => "Started",
                    TrainingSessionStatus.Completed => "Completed",
                    TrainingSessionStatus.Cancelled => "Cancelled",
                    _ => "Unknown"
                },

                AssignedStudents = session.Assignments
                    .Select(x => new AssignedStudentDto
                    {
                        StudentDoctorId = x.StudentDoctorId,

                        StudentName =
                            x.StudentDoctor.User.FirstName + " " +
                            x.StudentDoctor.User.LastName,

                        University = x.StudentDoctor.University,

                        YearsOfStudy = x.StudentDoctor.YearsOfStudy,

                        Attendance = x.AttendanceStatus.ToString(),

                        Score = x.EvaluationScore
                    })
                    .ToList()
            };

            return Result<TrainingSessionDetailsDto>.Success(result);
        }
    }
}
