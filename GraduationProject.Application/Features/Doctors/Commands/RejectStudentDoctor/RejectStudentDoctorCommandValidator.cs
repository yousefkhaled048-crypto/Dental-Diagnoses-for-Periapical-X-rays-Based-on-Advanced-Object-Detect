using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Doctors.Commands.RejectStudentDoctor
{
    public class RejectStudentDoctorCommandValidator:AbstractValidator<RejectStudentDoctorCommand>
    {
        public RejectStudentDoctorCommandValidator()
        {
            RuleFor(x => x.StudentDoctorId)
                .GreaterThan(0)
                .WithMessage("StudentDoctorId must be greater than 0.");
        }
    }
}
