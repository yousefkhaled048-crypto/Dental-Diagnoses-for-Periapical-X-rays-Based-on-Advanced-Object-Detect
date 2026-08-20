using GraduationProject.Application.Common.Results;
using GraduationProject.Application.Contracts.Repositories;
using GraduationProject.Data.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Patients.Queries.GetDoctorSlotsPerDay
{
    public class GetDoctorSlotsPerDayHandler
     : IRequestHandler<GetDoctorSlotsPerDayQuery, Result<List<DoctorSlotsPerDayDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetDoctorSlotsPerDayHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<List<DoctorSlotsPerDayDto>>> Handle(
           GetDoctorSlotsPerDayQuery request,
           CancellationToken cancellationToken)
        {
            var now = DateTime.Now;

            var currentDate = DateOnly.FromDateTime(now);
            var currentTime = TimeOnly.FromDateTime(now);

            var result = await _unitOfWork.ScheduleSlots.Query()

                .Where(s =>
                    s.DoctorSchedule.DoctorId == request.DoctorId
                )

                .GroupBy(s => s.Date)

                .Select(g => new DoctorSlotsPerDayDto
                {
                    Date = g.Key,

                    SlotsCount = g.Count(s =>

                        s.Status == SlotStatus.Available &&

                        (
                          
                            s.Date > currentDate ||

                            (
                                s.Date == currentDate &&
                                s.StartTime > currentTime
                            )
                        )
                    )
                })

               
                .Where(x => x.SlotsCount > 0)

                .OrderBy(x => x.Date)

                .ToListAsync(cancellationToken);

            return Result<List<DoctorSlotsPerDayDto>>
                .Success(result);
        }
    }
}
