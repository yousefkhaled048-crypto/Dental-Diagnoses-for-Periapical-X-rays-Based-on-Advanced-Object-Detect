using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.StudentDoctors.Commands.CompleteTrainingSession
{
    public class CompleteTrainingSessionCommandValidator
         : AbstractValidator<CompleteTrainingSessionCommand>
    {
        public CompleteTrainingSessionCommandValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0)
                .WithMessage("Session Id must be greater than 0.");
        }
    }
}
