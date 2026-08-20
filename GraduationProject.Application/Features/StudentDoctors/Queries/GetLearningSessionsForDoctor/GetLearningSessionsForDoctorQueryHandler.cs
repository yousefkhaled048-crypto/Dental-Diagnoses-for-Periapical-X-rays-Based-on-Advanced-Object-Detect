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

namespace GraduationProject.Application.Features.StudentDoctors.Queries.GetLearningSessionsForDoctor
{
    //internal class GetLearningSessionsForDoctorQueryHandler
    //{
    //}

    public class GetLearningSessionsForDoctorQueryHandler
       : IRequestHandler<
           GetLearningSessionsForDoctorQuery,
           Result<List<LearningSessionDto>>>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly ICurrentUserService currentUserService;

        public GetLearningSessionsForDoctorQueryHandler(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService)
        {
            this.unitOfWork = unitOfWork;
            this.currentUserService = currentUserService;
        }

        public async Task<Result<List<LearningSessionDto>>> Handle(
            GetLearningSessionsForDoctorQuery request,
            CancellationToken cancellationToken)
        {
            if (!currentUserService.IsAuthenticated)
            {
                return Result<List<LearningSessionDto>>
                    .Failure(
                        ResultStatus.Unauthorized,
                        "Unauthorized");
            }

            var userId = currentUserService.UserId;

            var doctorId = await unitOfWork.Doctors.Query()

                .Where(x => x.UserId == userId)

                .Select(x => x.DoctorId)

                .FirstOrDefaultAsync(cancellationToken);

            if (doctorId == 0)
            {
                return Result<List<LearningSessionDto>>
                    .Failure(
                        ResultStatus.NotFound,
                        "Doctor not found");
            }

            var sessions = await unitOfWork.TrainingSessions.Query()

                .Where(x => x.DoctorId == doctorId)

                .OrderByDescending(x => x.Date)

                .ThenBy(x => x.StartTime)

                .Select(x => new LearningSessionDto
                {
                    Id = x.Id.ToString(),

                    Date = x.Date,

                    StartTime = x.StartTime,

                    EndTime = x.EndTime,

                    Topic = x.Topic,

                    Notes = x.Notes,

                    Status = x.Status == TrainingSessionStatus.Scheduled
                        ? "not started"
                        : x.Status == TrainingSessionStatus.InProgress
                            ? "started"
                            : x.Status == TrainingSessionStatus.Completed
                                ? "completed"
                                : "canceled"
                })

                .ToListAsync(cancellationToken);

            return Result<List<LearningSessionDto>>
                .Success(sessions);
        }
    }
}
