using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.StudentDoctors.Commands.RejectMedicalRecord
{
    public class RejectMedicalRecordCommandValidator
       : AbstractValidator<RejectMedicalRecordCommand>
    {
        public RejectMedicalRecordCommandValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0)
                .WithMessage("Medical Record Id is required.");

            RuleFor(x => x.Reason)
                .NotEmpty()
                .WithMessage("Rejection reason is required.")
                .MaximumLength(1000)
                .WithMessage("Reason cannot exceed 1000 characters.");
        }
    }
}
