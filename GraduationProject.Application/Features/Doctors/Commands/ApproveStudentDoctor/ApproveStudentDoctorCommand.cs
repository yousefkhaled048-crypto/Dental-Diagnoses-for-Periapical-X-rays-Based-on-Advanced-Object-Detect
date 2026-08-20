using GraduationProject.Application.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Doctors.Commands.ApproveStudentDoctor
{
    public class ApproveStudentDoctorCommand : IRequest<Result<string>>
    {
        public int StudentDoctorId { get; set; }
    }
}
