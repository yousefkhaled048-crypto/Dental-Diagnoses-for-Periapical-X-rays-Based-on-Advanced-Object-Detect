using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.StudentDoctors.Commands.UpdateMedicalRecordDraft
{
    class UpdateMedicalRecordDraftCommandValidator
       : AbstractValidator<UpdateMedicalRecordDraftCommand>
    {
        public UpdateMedicalRecordDraftCommandValidator()
        {
            RuleFor(x => x.DraftId)
                .GreaterThan(0)
                .WithMessage("Draft id must be greater than 0.");

            RuleFor(x => x.Title)
                .NotEmpty()
                .WithMessage("Title is required.")
                .MaximumLength(200)
                .WithMessage("Title must not exceed 200 characters.");

            RuleFor(x => x.Notes)
                .MaximumLength(2000)
                .WithMessage("Notes must not exceed 2000 characters.")
                .When(x => !string.IsNullOrWhiteSpace(x.Notes));

            RuleFor(x => x.Diagnosis)
                .MaximumLength(1000)
                .WithMessage("Diagnosis must not exceed 1000 characters.")
                .When(x => !string.IsNullOrWhiteSpace(x.Diagnosis));
        }
    }
}
