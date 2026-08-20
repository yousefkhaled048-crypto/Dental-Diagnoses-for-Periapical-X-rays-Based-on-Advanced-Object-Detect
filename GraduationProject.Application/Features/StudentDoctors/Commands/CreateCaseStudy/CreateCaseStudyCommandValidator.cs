using FluentValidation;
using GraduationProject.Application.Features.StudentDoctors.Commands.CreateCaseStudy.GraduationProject.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.StudentDoctors.Commands.CreateCaseStudy
{
    public class CreateCaseStudyCommandValidator
        : AbstractValidator<CreateCaseStudyCommand>
    {
        public CreateCaseStudyCommandValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty()
                .MaximumLength(200);

            RuleFor(x => x.Description)
                .MaximumLength(1000);

          
        }
    }
}
