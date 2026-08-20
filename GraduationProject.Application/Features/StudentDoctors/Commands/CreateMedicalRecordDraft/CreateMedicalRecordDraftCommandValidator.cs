using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.StudentDoctors.Commands.CreateMedicalRecordDraft
{
    public class CreateMedicalRecordDraftCommandValidator
       : AbstractValidator<CreateMedicalRecordDraftCommand>
    {
        public CreateMedicalRecordDraftCommandValidator()
        {
            RuleFor(x => x.AppointmentId)
                .GreaterThan(0)
                .WithMessage("Appointment Id is required.");

            RuleFor(x => x.Title)
                .NotEmpty()
                .WithMessage("Title is required.")
                .MaximumLength(200)
                .WithMessage("Title cannot exceed 200 characters.");

            RuleFor(x => x.Notes)
                .MaximumLength(2000)
                .WithMessage("Notes cannot exceed 2000 characters.");

            RuleFor(x => x.Diagnosis)
                .MaximumLength(1000)
                .WithMessage("Diagnosis cannot exceed 1000 characters.");
        }
    }
}
