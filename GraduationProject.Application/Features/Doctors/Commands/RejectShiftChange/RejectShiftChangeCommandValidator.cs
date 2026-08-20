using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Doctors.Commands.RejectShiftChange
{
    public class RejectShiftChangeCommandValidator
       : AbstractValidator<RejectShiftChangeCommand>
    {
        public RejectShiftChangeCommandValidator()
        {
            RuleFor(x => x.ReceptionistId)
                .GreaterThan(0)
                .WithMessage("ReceptionistId must be valid");

            RuleFor(x => x.Reason)
                .NotEmpty()
                .WithMessage("Rejection reason is required");
        }
    }
}
