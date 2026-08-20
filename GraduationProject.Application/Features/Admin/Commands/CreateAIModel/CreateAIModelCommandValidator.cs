using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Admin.Commands.CreateAIModel
{

    public class CreateAIModelCommandValidator
    : AbstractValidator<CreateAIModelCommand>
    {
        public CreateAIModelCommandValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .MaximumLength(200);

            RuleFor(x => x.Description)
                .NotEmpty();

            RuleFor(x => x.Type)
                .NotEmpty();

            RuleFor(x => x.Accuracy)
                .InclusiveBetween(0, 100);

            RuleFor(x => x.Precision)
                .InclusiveBetween(0, 100);

            RuleFor(x => x.Recall)
                .InclusiveBetween(0, 100);

            RuleFor(x => x.F1Score)
                .InclusiveBetween(0, 100);

            RuleFor(x => x.DatasetName)
                .NotEmpty();

            RuleFor(x => x.TotalImages)
                .GreaterThan(0);

            RuleFor(x => x.Epochs)
                .GreaterThan(0);

            RuleFor(x => x.BatchSize)
                .GreaterThan(0);

            RuleFor(x => x.Optimizer)
                .NotEmpty();

            RuleFor(x => x.GPUUsed)
                .NotEmpty();
        }
    }
}
