using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Doctors.Commands.UpdateConsultationPrice
{
    public class UpdateConsultationPriceCommandValidator
       : AbstractValidator<UpdateConsultationPriceCommand>
    {
        public UpdateConsultationPriceCommandValidator()
        {
            RuleFor(x => x.Price)
                .GreaterThan(0)
                .WithMessage("Price must be greater than 0.");
        }
    }

}
