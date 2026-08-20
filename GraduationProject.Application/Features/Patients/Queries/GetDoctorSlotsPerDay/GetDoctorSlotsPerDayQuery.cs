using GraduationProject.Application.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Patients.Queries.GetDoctorSlotsPerDay
{
    public class GetDoctorSlotsPerDayQuery : IRequest<Result<List<DoctorSlotsPerDayDto>>>
    {
        public int DoctorId { get; set; }
    }
    public class DoctorSlotsPerDayDto
    {
        public DateOnly Date { get; set; }
        public int SlotsCount { get; set; }
    }
}
