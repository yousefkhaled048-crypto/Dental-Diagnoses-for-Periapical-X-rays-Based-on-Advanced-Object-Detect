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

namespace GraduationProject.Application.Features.StudentDoctors.Queries.GetTodayObservations
{
    public class GetTodayObservationsQueryHandler
     : IRequestHandler<GetTodayObservationsQuery,
         Result<List<TodayObservationDto>>>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly ICurrentUserService currentUserService;

        public GetTodayObservationsQueryHandler(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService)
        {
            this.unitOfWork = unitOfWork;
            this.currentUserService = currentUserService;
        }

        public async Task<Result<List<TodayObservationDto>>> Handle(
            GetTodayObservationsQuery request,
            CancellationToken cancellationToken)
        {
            

            if (!currentUserService.IsAuthenticated)
            {
                return Result<List<TodayObservationDto>>.Failure(
                    ResultStatus.Unauthorized,
                    "User is not authenticated");
            }

            var userId = currentUserService.UserId;

          

            var studentDoctor =
                await unitOfWork.StudentDoctors.Query()
                .Include(x => x.Doctor)
                .FirstOrDefaultAsync(
                    x => x.UserId == userId,
                    cancellationToken);

            if (studentDoctor is null)
            {
                return Result<List<TodayObservationDto>>.Failure(
                    ResultStatus.NotFound,
                    "Student doctor not found");
            }

         
            var today =
                DateOnly.FromDateTime(DateTime.Today);

         
            var observations =
                await unitOfWork.TrainingSessionAssignments.Query()
                .Include(x => x.TrainingSession)
                    .ThenInclude(x => x.Doctor)
                .Where(x =>
                    x.StudentDoctorId ==
                    studentDoctor.StudentDoctorId
                    &&
                    x.TrainingSession.Date == today)
                .Select(x => new TodayObservationDto
                {
                    Id = x.TrainingSession.Id,

                    DoctorName =
                        x.TrainingSession.Doctor.FullName!,

                    Specialty =
                        x.TrainingSession.Topic,

                    Time =
                        x.TrainingSession.StartTime.ToString("hh\\:mm")
                        + " - " +
                        x.TrainingSession.EndTime.ToString("hh\\:mm"),

                    Supervisor =
                        studentDoctor.Doctor != null
                        ?
                        studentDoctor.Doctor.FullName!
                        :
                        "No Supervisor",

                    Status =
                        x.AttendanceStatus.ToString()
                })
                .ToListAsync(cancellationToken);

            return Result<List<TodayObservationDto>>
                .Success(observations);
        }
    }
}
