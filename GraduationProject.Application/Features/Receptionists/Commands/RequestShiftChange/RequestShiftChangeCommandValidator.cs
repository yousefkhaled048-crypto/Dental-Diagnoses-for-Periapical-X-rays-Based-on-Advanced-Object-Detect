using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Receptionists.Commands.RequestShiftChange
{
    public class RequestShiftChangeCommandValidator
      : AbstractValidator<RequestShiftChangeCommand>
    {
        public RequestShiftChangeCommandValidator()
        {
            RuleFor(x => x.RequestedShift)
                .IsInEnum()
                .WithMessage("Invalid shift type.");

            RuleFor(x => x.RequestedStart)
                .NotEmpty()
                .WithMessage("Requested start time is required.");

            RuleFor(x => x.RequestedEnd)
                .NotEmpty()
                .WithMessage("Requested end time is required.");

            RuleFor(x => x)
                .Must(x => x.RequestedEnd > x.RequestedStart)
                .WithMessage("Requested end time must be greater than requested start time.");
        }
    }
}
