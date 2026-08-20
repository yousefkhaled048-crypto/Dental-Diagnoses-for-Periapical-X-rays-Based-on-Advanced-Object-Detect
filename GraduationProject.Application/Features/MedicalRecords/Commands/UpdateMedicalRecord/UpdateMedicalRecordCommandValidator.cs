using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.MedicalRecords.Commands.UpdateMedicalRecord
{

    public class UpdateMedicalRecordCommandValidator : AbstractValidator<UpdateMedicalRecordCommand>
    {
        public UpdateMedicalRecordCommandValidator()
        {
            RuleFor(x => x.RecordId)
                .GreaterThan(0)
                .WithMessage("RecordId must be greater than 0.");

            RuleFor(x => x.Title)
                .NotEmpty()
                .WithMessage("Title is required.")
                .MaximumLength(200)
                .WithMessage("Title must not exceed 200 characters.");

            RuleFor(x => x.Diagnosis)
                .MaximumLength(1000)
                .When(x => x.Diagnosis != null)
                .WithMessage("Diagnosis must not exceed 1000 characters.");

            RuleFor(x => x.Notes)
                .MaximumLength(2000)
                .When(x => x.Notes != null)
                .WithMessage("Notes must not exceed 2000 characters.");
        }
    }
}
