using GraduationProject.Application.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.StudentDoctors.Commands.EvaluateStudent
{
    public class EvaluateStudentCommand : IRequest<Result<string>>
    {
        public int SessionId { get; set; }
        public int StudentDoctorId { get; set; }
        public int Score { get; set; }
    }
}
