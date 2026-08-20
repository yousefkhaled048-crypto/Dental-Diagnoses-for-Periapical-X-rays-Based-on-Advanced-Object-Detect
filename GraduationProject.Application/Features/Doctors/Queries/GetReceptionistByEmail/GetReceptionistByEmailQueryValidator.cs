using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Doctors.Queries.GetReceptionistByEmail
{

    public class GetReceptionistByEmailQueryValidator
        : AbstractValidator<GetReceptionistByEmailQuery>
    {
        public GetReceptionistByEmailQueryValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty()
                .EmailAddress()
                .WithMessage("Valid email is required");
        }
    }
}
