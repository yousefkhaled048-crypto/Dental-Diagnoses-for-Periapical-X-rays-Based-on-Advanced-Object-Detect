using GraduationProject.Application.Common.Results;
//using GraduationProject.Application.Features.StudentDoctors.Queries.GetPatientCases;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.StudentDoctors.Queries.GetMyPatientCases
{
    public class PatientCaseDto
    {
        public int PatientId { get; set; }
        public int AppointmentId { get; set; }
        public string PatientName { get; set; }

        public string? ImageUrl { get; set; }

        public DateOnly LastInteractionDate { get; set; }

        public string DoctorName { get; set; }
    }
    public class GetMyPatientCasesQuery
        : IRequest<Result<List<PatientCaseDto>>>
    {
    }
}
