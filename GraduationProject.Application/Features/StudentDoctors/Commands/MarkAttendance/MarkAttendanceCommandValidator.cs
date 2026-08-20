using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.StudentDoctors.Commands.MarkAttendance
{
    public class MarkAttendanceCommandValidator
       : AbstractValidator<MarkAttendanceCommand>
    {
        public MarkAttendanceCommandValidator()
        {
            RuleFor(x => x.SessionId)
                .GreaterThan(0)
                .WithMessage("Session Id is required.");

            RuleFor(x => x.StudentDoctorId)
                .GreaterThan(0)
                .WithMessage("Student Doctor Id is required.");

            RuleFor(x => x.Status)
                .IsInEnum()
                .WithMessage("Invalid attendance status.");
        }
    }
}
