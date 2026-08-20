using GraduationProject.Application.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Patients.Queries.GetDoctorAvailableDatesForBookAppointment
{
    public class GetDoctorAvailableDatesForBookAppointmentQuery:IRequest<Result<List<DoctorAvailableDateDto>>>
    {
        public int DoctorId { get; set; }
    }
    public class DoctorAvailableDateDto
    {
        public DateOnly Date { get; set; }
    }
}
