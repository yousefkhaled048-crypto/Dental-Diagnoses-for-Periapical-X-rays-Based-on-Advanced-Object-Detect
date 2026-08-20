using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.StudentDoctors.Commands.CreateTrainingSession
{
    public class CreateTrainingSessionCommandValidator
         : AbstractValidator<CreateTrainingSessionCommand>
    {
        public CreateTrainingSessionCommandValidator()
        {
          
            RuleFor(x => x.Date)
                .Must(date => date >= DateOnly.FromDateTime(DateTime.Today))
                .WithMessage("Date cannot be in the past.");

          
            RuleFor(x => x.StartTime)
                .NotEmpty()
                .WithMessage("Start time is required.");

         
            RuleFor(x => x.EndTime)
                .NotEmpty()
                .WithMessage("End time is required.");

           
            RuleFor(x => x)
                .Must(x => x.StartTime < x.EndTime)
                .WithMessage("Start time must be earlier than end time.");

            RuleFor(x => x)
        .Must(x =>
        {
            var sessionDateTime = x.Date.ToDateTime(x.StartTime);

            return sessionDateTime > DateTime.Now;
        })
        .WithMessage("Training session start time must be in the future.");
            RuleFor(x => x.Topic)
                .MaximumLength(200)
                .WithMessage("Topic must not exceed 200 characters.");

          
            RuleFor(x => x.Notes)
                .MaximumLength(500)
                .WithMessage("Notes must not exceed 500 characters.");
        }
    }
}
