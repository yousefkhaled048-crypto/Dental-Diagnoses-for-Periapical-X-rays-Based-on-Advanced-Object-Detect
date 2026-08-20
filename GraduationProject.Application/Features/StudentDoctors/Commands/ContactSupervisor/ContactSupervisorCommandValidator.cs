using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.StudentDoctors.Commands.ContactSupervisor
{
    public class ContactSupervisorCommandValidator
     : AbstractValidator<ContactSupervisorCommand>
    {
        public ContactSupervisorCommandValidator()
        {
            RuleFor(x => x.Subject)
                .NotEmpty()
                .WithMessage("Subject is required.")
                .MaximumLength(200)
                .WithMessage("Subject cannot exceed 200 characters.");

            RuleFor(x => x.Message)
                .NotEmpty()
                .WithMessage("Message is required.")
                .MaximumLength(2000)
                .WithMessage("Message cannot exceed 2000 characters.");
        }
    }
}
