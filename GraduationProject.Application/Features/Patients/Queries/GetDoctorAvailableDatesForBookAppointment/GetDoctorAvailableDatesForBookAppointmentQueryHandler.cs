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

namespace GraduationProject.Application.Features.Patients.Queries.GetDoctorAvailableDatesForBookAppointment
{
    public class GetDoctorAvailableDatesForBookAppointmentQueryHandler
       : IRequestHandler<
           GetDoctorAvailableDatesForBookAppointmentQuery,
           Result<List<DoctorAvailableDateDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetDoctorAvailableDatesForBookAppointmentQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<List<DoctorAvailableDateDto>>> Handle(
            GetDoctorAvailableDatesForBookAppointmentQuery request,
            CancellationToken cancellationToken)
        {
            var now = DateTime.Now;

            var currentDate = DateOnly.FromDateTime(now);
            var currentTime = TimeOnly.FromDateTime(now);

            var dates = await _unitOfWork.ScheduleSlots.Query()

                .Where(s =>

                    s.DoctorSchedule.DoctorId == request.DoctorId &&

                    s.Status == SlotStatus.Available &&

                    (
                       
                        s.Date > currentDate ||

                       
                        (
                            s.Date == currentDate &&
                            s.StartTime > currentTime
                        )
                    )
                )

                .Select(s => s.Date)

                .Distinct()

                .OrderBy(d => d)

                .Select(d => new DoctorAvailableDateDto
                {
                    Date = d
                })

                .ToListAsync(cancellationToken);

            return Result<List<DoctorAvailableDateDto>>
                .Success(dates);
        }
    }
}
