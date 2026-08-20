using GraduationProject.Application.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Patients.Queries.GetAvailableSlots
{
    public class GetAvailableSlotsQuery:IRequest<Result<List<SlottDto>>>
    {
        public DateOnly Date { get; set; }
        public int DoctorId { get; set; }
    }
    public class SlottDto
    {
        public int Id { get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime { get; set; }
    }
}
