using GraduationProject.Application.Common.Results;
using GraduationProject.Application.Contracts.Identity;
using GraduationProject.Application.Contracts.Repositories;
using GraduationProject.Application.Features.Receptionists.Queries.GetAvailableSlotsByDate;
using GraduationProject.Data.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Patients.Queries.GetAvailableSlots
{
    public class GetAvailableSlotsQueryHandler
    : IRequestHandler<GetAvailableSlotsQuery, Result<List<SlottDto>>>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly ICurrentUserService currentUserService;

        public GetAvailableSlotsQueryHandler(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService)
        {
            this.unitOfWork = unitOfWork;
            this.currentUserService = currentUserService;
        }
        public async Task<Result<List<SlottDto>>> Handle(
    GetAvailableSlotsQuery request,
    CancellationToken cancellationToken)
        {

            var now = TimeOnly.FromDateTime(DateTime.Now);
            var today = DateOnly.FromDateTime(DateTime.Today);
            var doctor = await unitOfWork.Doctors.Query()
           .FirstOrDefaultAsync(x => x.DoctorId
           == request.DoctorId, cancellationToken);
            if(doctor is null)
                return Result<List<SlottDto>>.Failure(
                    ResultStatus.NotFound,
                    "Doctor not found");


          

          

            if (request.Date < today)
                return Result<List<SlottDto>>.Failure(
                    ResultStatus.Conflict,
                    "Cannot get slots for past date");


            var dayStart = request.Date.ToDateTime(TimeOnly.MinValue);
            var dayEnd = request.Date.ToDateTime(TimeOnly.MaxValue);

            var breaks = await unitOfWork.DoctorBreaks.Query()
                .Where(x =>
                    x.DoctorId == doctor.DoctorId &&
                    x.StartTime >= dayStart &&
                    x.StartTime <= dayEnd)
                .ToListAsync(cancellationToken);


            var slots = await unitOfWork.ScheduleSlots.Query()
                .Where(x =>
                    x.Date == request.Date &&
                    x.DoctorSchedule.DoctorId == doctor.DoctorId &&
                    x.Status == SlotStatus.Available &&
                    (request.Date > today || x.StartTime > now))
                .OrderBy(x => x.StartTime)
                .ToListAsync(cancellationToken);


            var availableSlots = slots
                .Where(slot =>
                    !breaks.Any(b =>
                        slot.StartTime < TimeOnly.FromDateTime(b.EndTime) &&
                        slot.EndTime > TimeOnly.FromDateTime(b.StartTime)
                    ))
                .Select(x => new SlottDto
                {
                    Id = x.Id,
                    StartTime = x.StartTime,
                    EndTime = x.EndTime
                })
                .ToList();

            return Result<List<SlottDto>>.Success(availableSlots);
        }


    }
}
