using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Doctors.Commands.UpdateReceptionistShift
{
    public class UpdateReceptionistShiftCommandValidator
      : AbstractValidator<UpdateReceptionistShiftCommand>
    {
        public UpdateReceptionistShiftCommandValidator()
        {
            RuleFor(x => x.ReceptionistId)
                .GreaterThan(0)
                .WithMessage("ReceptionistId must be greater than 0");

          
        }
    }
}
