using GraduationProject.Application.Common.Results;
using GraduationProject.Application.Contracts.Identity;
using GraduationProject.Application.Contracts.Repositories;
using GraduationProject.Data.Enums;
using GraduationProject.Data.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.StudentDoctors.Commands.CreateTrainingSession
{
    public class CreateTrainingSessionCommandHandler : IRequestHandler<CreateTrainingSessionCommand, Result<string>>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly ICurrentUserService currentUserService;

        public CreateTrainingSessionCommandHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUserService)
        {
            this.unitOfWork = unitOfWork;
            this.currentUserService = currentUserService;
        }
        public async Task<Result<string>> Handle(CreateTrainingSessionCommand request, CancellationToken cancellationToken)
        {
            if (!currentUserService.IsAuthenticated)
                return Result<string>.Failure(ResultStatus.Unauthorized, "Unauthorized");

            var userId = currentUserService.UserId;

            var doctor = await unitOfWork.Doctors.Query()
                .FirstOrDefaultAsync(x => x.UserId == userId);

            if (doctor is null)
                return Result<string>.Failure(ResultStatus.NotFound, "Doctor not found");

            var hasSlotConflict = await unitOfWork.ScheduleSlots.Query()
    .Include(x => x.DoctorSchedule)
    .AnyAsync(x =>
        x.DoctorSchedule.DoctorId == doctor.DoctorId &&
        x.Date == request.Date &&
        x.Status != SlotStatus.Blocked &&
        (
            request.StartTime < x.EndTime &&
            request.EndTime > x.StartTime
        ),
        cancellationToken);

            if (hasSlotConflict)
            {
                return Result<string>.Failure(
                    ResultStatus.Conflict,
                    "This training session conflicts with existing clinic schedule slots");
            }









            var hasConflict = await unitOfWork.TrainingSessions.Query()
       .AnyAsync(x =>
           x.DoctorId == doctor.DoctorId &&
           x.Date == request.Date &&
           x.Status != TrainingSessionStatus.Cancelled &&
           (
               request.StartTime < x.EndTime &&
               request.EndTime > x.StartTime
           ),
           cancellationToken);

            if (hasConflict)
            {
                return Result<string>.Failure(
                    ResultStatus.Failure,
                    "You already have another training session at this time");
            }
            var session = new TrainingSession
            {
                DoctorId = doctor.DoctorId,
                Date = request.Date,
                StartTime = request.StartTime,
                EndTime = request.EndTime,
                Topic = request.Topic,
                Notes = request.Notes,
                Status = TrainingSessionStatus.Scheduled,
                
            };

            await unitOfWork.TrainingSessions.AddAsync(session);
            await unitOfWork.SaveAsync();


            return Result<string>.Success("Training session created successfully");

        }
    }
}
