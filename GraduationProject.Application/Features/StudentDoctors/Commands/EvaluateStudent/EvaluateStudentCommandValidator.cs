using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.StudentDoctors.Commands.EvaluateStudent
{
    public class EvaluateStudentCommandValidator
     : AbstractValidator<EvaluateStudentCommand>
    {
        public EvaluateStudentCommandValidator()
        {
            RuleFor(x => x.SessionId)
                .GreaterThan(0);

            RuleFor(x => x.StudentDoctorId)
                .GreaterThan(0);

            RuleFor(x => x.Score)
                .InclusiveBetween(0, 100)
                .WithMessage("Score must be between 0 and 100");
        }
    }
}
