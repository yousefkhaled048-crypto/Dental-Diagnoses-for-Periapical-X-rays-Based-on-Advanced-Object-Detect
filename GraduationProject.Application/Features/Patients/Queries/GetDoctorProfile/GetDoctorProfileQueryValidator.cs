using FluentValidation;
using GraduationProject.Application.Features.Doctors.Queries.GetDoctorProfile;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Patients.Queries.GetDoctorProfile
{
    public class GetDoctorProfileQueryValidator
      : AbstractValidator<GetDoctorProfileQuery>
    {
        public GetDoctorProfileQueryValidator()
        {
            RuleFor(x => x.DoctorId)
                .GreaterThan(0)
                .WithMessage("DoctorId must be greater than 0");
        }
    }
}
