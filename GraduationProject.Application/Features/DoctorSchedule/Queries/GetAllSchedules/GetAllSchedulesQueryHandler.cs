using GraduationProject.Application.Common.Results;
using GraduationProject.Application.Contracts.Identity;
using GraduationProject.Application.Contracts.Repositories;
using GraduationProject.Application.Features.DoctorSchedule.Dtos;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.DoctorSchedule.Queries.GetAllSchedules
{
    public class GetAllSchedulesQueryHandler
        : IRequestHandler<GetAllSchedulesQuery, Result<List<DoctorScheduleDto>>>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly ICurrentUserService currentUserService;

        public GetAllSchedulesQueryHandler(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService)
        {
            this.unitOfWork = unitOfWork;
            this.currentUserService = currentUserService;
        }
        public async Task<Result<List<DoctorScheduleDto>>> Handle(
    GetAllSchedulesQuery request,
    CancellationToken cancellationToken)
        {
            if (!currentUserService.IsAuthenticated)
            {
                return Result<List<DoctorScheduleDto>>.Failure(
                    ResultStatus.Unauthorized,
                    "You are not authorized to perform this action.");
            }

            int doctorId;

          
            var doctor = await unitOfWork.Doctors.Query()
                .FirstOrDefaultAsync(
                    x => x.UserId == currentUserService.UserId,
                    cancellationToken);

            if (doctor is not null)
            {
                doctorId = doctor.DoctorId;
            }
            else
            {
             
                var studentDoctor = await unitOfWork.StudentDoctors.Query()
                    .FirstOrDefaultAsync(
                        x => x.UserId == currentUserService.UserId,
                        cancellationToken);

                if (studentDoctor is null)
                {
                    return Result<List<DoctorScheduleDto>>.Failure(
                        ResultStatus.NotFound,
                        "Student doctor profile not found.");
                }

                if (studentDoctor.DoctorId is null)
                {
                    return Result<List<DoctorScheduleDto>>.Failure(
                        ResultStatus.Unauthorized,
                        "Student doctor is not assigned to any doctor.");
                }

                doctorId = studentDoctor.DoctorId.Value;
            }

            var today = DateOnly.FromDateTime(DateTime.Now);

            var slots = await unitOfWork.ScheduleSlots.Query()
                .Include(x => x.DoctorSchedule)
                .Where(x => x.DoctorSchedule.DoctorId == doctorId)
                .Where(x => x.Date >= today)
                .OrderBy(x => x.Date)
                .ThenBy(x => x.StartTime)
                .ToListAsync(cancellationToken);

            var result = slots
                .GroupBy(x => x.Date)
                .Select(dateGroup => new DoctorScheduleDto
                {
                    Day = dateGroup.Key.ToString(),

                    Slots = dateGroup.Select(slot => new TimeSlotDto
                    {
                        Id = slot.Id,
                        Start = slot.StartTime,
                        End = slot.EndTime,
                        Status = slot.Status.ToString()
                    }).ToList()
                })
                .ToList();

            return Result<List<DoctorScheduleDto>>.Success(result);
        }

        //public async Task<Result<List<DoctorScheduleDto>>> Handle(
        //    GetAllSchedulesQuery request,
        //    CancellationToken cancellationToken)
        //{
        //    if (!currentUserService.IsAuthenticated)
        //    {
        //        return Result<List<DoctorScheduleDto>>.Failure(
        //            ResultStatus.Unauthorized,
        //            "You are not authorized to perform this action.");
        //    }

        //    var doctor = await unitOfWork.Doctors.Query()
        //        .FirstOrDefaultAsync(
        //            x => x.UserId == currentUserService.UserId,
        //            cancellationToken);

        //    if (doctor == null)
        //    {
        //        if (currentUserService.IsInRole("StudentDoctor"))
        //        {
        //            var studentDoctor = await unitOfWork.StudentDoctors.Query()
        //                .FirstOrDefaultAsync(x => x.UserId == currentUserService.UserId, cancellationToken);
        //            if (studentDoctor == null)
        //            {
        //                return Result<List<DoctorScheduleDto>>.Failure(
        //                    ResultStatus.Failure,
        //                    "Student doctor profile not found.");
        //            }

        //            if (studentDoctor.DoctorId != doctor.DoctorId)
        //                return Result<List<DoctorScheduleDto>>.Failure(
        //                    ResultStatus.Unauthorized,
        //                    "You are not authorized to view this schedule.");
        //        }



        //        return Result<List<DoctorScheduleDto>>.Failure(
        //            ResultStatus.Failure,
        //            "Doctor profile not found.");
        //    }



        //    var today = DateOnly.FromDateTime(DateTime.Now);

        //    var slots = await unitOfWork.ScheduleSlots.Query()
        //        .Include(x => x.DoctorSchedule)

        //        .Where(x => x.DoctorSchedule.DoctorId == doctor.DoctorId)


        //        .Where(x => x.Date >= today)

        //        .OrderBy(x => x.Date)
        //        .ThenBy(x => x.StartTime)

        //        .ToListAsync(cancellationToken);

        //    var result = slots
        //        .GroupBy(x => x.Date)
        //        .Select(dateGroup => new DoctorScheduleDto
        //        {
        //            Day = dateGroup.Key.ToString(),

        //            Slots = dateGroup.Select(slot => new TimeSlotDto
        //            {
        //                Id = slot.Id,
        //                Start = slot.StartTime,
        //                End = slot.EndTime,
        //                Status = slot.Status.ToString()
        //            }).ToList()
        //        })
        //        .ToList();

        //    return Result<List<DoctorScheduleDto>>.Success(result);
        //}
    }
    //public class GetAllSchedulesQueryHandler : IRequestHandler<GetAllSchedulesQuery, Result<List<DoctorScheduleDto>>>
    //{
    //    private readonly IUnitOfWork unitOfWork;
    //    private readonly ICurrentUserService currentUserService;

    //    public GetAllSchedulesQueryHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUserService)
    //    {
    //        this.unitOfWork = unitOfWork;
    //        this.currentUserService = currentUserService;
    //    }
    //    public async Task<Result<List<DoctorScheduleDto>>> Handle(GetAllSchedulesQuery request, CancellationToken cancellationToken)
    //    {

    //        if (!currentUserService.IsAuthenticated)
    //            return Result<List<DoctorScheduleDto>>.Failure(
    //                ResultStatus.Unauthorized,
    //                "You are not authorized to perform this action.");

    //        var doctor = await unitOfWork.Doctors.Query()
    //            .FirstOrDefaultAsync(x => x.UserId == currentUserService.UserId, cancellationToken);

    //        if (doctor == null)
    //            return Result<List<DoctorScheduleDto>>.Failure(
    //                ResultStatus.Failure,
    //                "Doctor profile not found.");

    //        var schedules = await unitOfWork.DoctorSchedules.Query()
    //            .Where(x => x.DoctorId == doctor.DoctorId)
    //            .ToListAsync(cancellationToken);

    //        var slots = await unitOfWork.ScheduleSlots.Query()
    //            .Include(x => x.DoctorSchedule)
    //            .Where(x => x.DoctorSchedule.DoctorId == doctor.DoctorId)
    //            .ToListAsync(cancellationToken);

    //        var appointments = await unitOfWork.Appointments.Query()
    //            .Where(x => x.DoctorId == doctor.DoctorId)
    //            .ToListAsync(cancellationToken);

    //        var result = slots
    //            .GroupBy(x => x.DoctorSchedule.DayOfWeek)
    //            .Select(dayGroup => new DoctorScheduleDto
    //            {
    //                Day = dayGroup.Key.ToString(),

    //                Slots = dayGroup.Select(slot =>
    //                {


    //                    return new TimeSlotDto
    //                    {
    //                        Id = slot.Id,
    //                        Start = slot.StartTime,
    //                        End = slot.EndTime,
    //                        Status = slot.Status.ToString()
    //                    };
    //                }).ToList()
    //            })
    //            .ToList();

    //        return Result<List<DoctorScheduleDto>>.Success(result);






    //    }
}


