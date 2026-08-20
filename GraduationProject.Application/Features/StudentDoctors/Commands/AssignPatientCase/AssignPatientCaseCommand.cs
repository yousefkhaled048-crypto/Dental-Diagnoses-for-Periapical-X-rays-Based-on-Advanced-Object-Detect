using GraduationProject.Application.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.StudentDoctors.Commands.AssignPatientCase
{
    public class AssignPatientCaseCommand : IRequest<Result<string>>
    {
        public int PatientId { get; set; }

        public int StudentDoctorId { get; set; }

        public string? Notes { get; set; }
    }
}
