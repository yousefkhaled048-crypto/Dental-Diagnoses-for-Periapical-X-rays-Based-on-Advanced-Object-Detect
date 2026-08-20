using GraduationProject.Application.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Doctors.Commands.RejectStudentDoctor
{
    public class RejectStudentDoctorCommand:IRequest<Result<string>>
    {
        public int StudentDoctorId { get; set; }
    }
}
