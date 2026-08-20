using GraduationProject.Application.Contracts.Repositories;
using GraduationProject.Application.Contracts.Services;
using GraduationProject.Data.Enums;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Infrastructure.Services
{
    public class DoctorStatusService : IDoctorStatusService
    {
        private readonly IUnitOfWork unitOfWork;

        public DoctorStatusService(IUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }

        //public async Task<DoctorStatus> GetDoctorStatusAsync(int doctorId)
        //{
        //    var currentDate = DateOnly.FromDateTime(DateTime.Now);
        //    var currentTime = TimeOnly.FromDateTime(DateTime.Now);

        //    var hasCurrentSlot = await unitOfWork.ScheduleSlots.Query()
        //        .Include(x => x.DoctorSchedule)
        //        .AnyAsync(x =>
        //            x.DoctorSchedule.DoctorId == doctorId &&
        //            x.Date == currentDate &&
        //            x.StartTime <= currentTime &&
        //            x.EndTime >= currentTime);

        //    if (!hasCurrentSlot)
        //        return DoctorStatus.Offline;


        //    var availableSlots = await unitOfWork.ScheduleSlots.Query()
        //        .Include(x => x.DoctorSchedule)
        //        .CountAsync(x =>
        //            x.DoctorSchedule.DoctorId == doctorId &&
        //            x.Date >= currentDate &&
        //            x.Status == SlotStatus.Available);

        //    if (availableSlots == 0)
        //        return DoctorStatus.Busy;

        //    return DoctorStatus.Available;
        //}
        public async Task<DoctorStatus> GetDoctorStatusAsync(int doctorId)
        {
            var now = DateTime.Now;

            var currentDate = DateOnly.FromDateTime(now);
            var currentTime = TimeOnly.FromDateTime(now);

            // Available Now
            var hasCurrentSlot = await unitOfWork.ScheduleSlots.Query()
                .Include(x => x.DoctorSchedule)
                .AnyAsync(x =>
                    x.DoctorSchedule.DoctorId == doctorId &&
                    x.Status == SlotStatus.Available &&
                    x.Date == currentDate &&
                    x.StartTime <= currentTime &&
                    x.EndTime >= currentTime);

            if (hasCurrentSlot)
                return DoctorStatus.Available;

            // Future Slots
            var hasFutureSlots = await unitOfWork.ScheduleSlots.Query()
                .Include(x => x.DoctorSchedule)
                .AnyAsync(x =>
                    x.DoctorSchedule.DoctorId == doctorId &&
                    x.Status == SlotStatus.Available &&
                    (
                        x.Date > currentDate ||

                        (x.Date == currentDate &&
                         x.StartTime > currentTime)
                    ));

            if (hasFutureSlots)
                return DoctorStatus.Busy;

            return DoctorStatus.Offline;
        }
    }
}
