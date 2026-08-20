using GraduationProject.Application.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.StudentDoctors.Queries.GetTodayObservations
{
    public class TodayObservationDto
    {
        public int Id { get; set; }

        public string DoctorName { get; set; }

        public string? Specialty { get; set; }

        public string Time { get; set; }

        public string Supervisor { get; set; }

        public string Status { get; set; }
    }
    public class GetTodayObservationsQuery
       : IRequest<Result<List<TodayObservationDto>>>
    {
    }
}
