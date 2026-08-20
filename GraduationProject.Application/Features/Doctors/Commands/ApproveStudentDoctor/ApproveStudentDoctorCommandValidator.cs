using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Doctors.Commands.ApproveStudentDoctor
{
    public class ApproveStudentDoctorCommandValidator : AbstractValidator<ApproveStudentDoctorCommand>
    {
        public ApproveStudentDoctorCommandValidator()
        {
            RuleFor(x => x.StudentDoctorId)
                .GreaterThan(0)
                .WithMessage("StudentDoctorId must be greater than 0.");
        }
    }
}
