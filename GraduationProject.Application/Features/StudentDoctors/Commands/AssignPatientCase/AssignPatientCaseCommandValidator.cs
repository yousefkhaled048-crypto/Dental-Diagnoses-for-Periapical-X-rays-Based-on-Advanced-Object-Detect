using FluentValidation;
using GraduationProject.Application.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.StudentDoctors.Commands.AssignPatientCase
{
    public class AssignPatientCaseCommandValidator
        : AbstractValidator<AssignPatientCaseCommand>
    {
        public AssignPatientCaseCommandValidator()
        {
            RuleFor(x => x.PatientId)
                .GreaterThan(0)
                .WithMessage("Patient Id is required.");

            RuleFor(x => x.StudentDoctorId)
                .GreaterThan(0)
                .WithMessage("Student Doctor Id is required.");

            RuleFor(x => x.Notes)
                .MaximumLength(500)
                .WithMessage("Notes cannot exceed 500 characters.");
        }
    }
}
