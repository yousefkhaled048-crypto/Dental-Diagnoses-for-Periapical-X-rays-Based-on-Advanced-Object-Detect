using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Patients.Queries.GetMyAppointments
{
    public class GetMyAppointmentsQueryValidator : AbstractValidator<GetMyAppointmentsQuery>
    {
        public GetMyAppointmentsQueryValidator()
        {
            RuleFor(x => x.PageNumber)
                .GreaterThan(0)
                .WithMessage("Page number must be greater than 0.");

            RuleFor(x => x.PageSize)
                .InclusiveBetween(1, 100)
                .WithMessage("Page size must be between 1 and 100.");

            RuleFor(x => x.DoctorName)
                .MaximumLength(100)
                .WithMessage("Doctor name cannot exceed 100 characters.")
                .When(x => !string.IsNullOrEmpty(x.DoctorName));

            RuleFor(x => x.PhoneNumber)
                .Matches(@"^\+?\d{7,15}$")
                .WithMessage("Phone number is not valid.")
                .When(x => !string.IsNullOrEmpty(x.PhoneNumber));
        }
    }
}
