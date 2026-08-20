using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.StudentDoctors.Commands.AssignStudentsToTrainingSession
{
    public class AssignStudentsCommandValidator
        : AbstractValidator<AssignStudentsCommand>
    {
        public AssignStudentsCommandValidator()
        {
            RuleFor(x => x.SessionId)
                .GreaterThan(0)
                .WithMessage("Session Id is required.");

            RuleFor(x => x.StudentDoctorIds)
                .NotNull()
                .WithMessage("Student list is required.")
                .NotEmpty()
                .WithMessage("At least one student must be selected.");

            RuleForEach(x => x.StudentDoctorIds)
                .GreaterThan(0)
                .WithMessage("Invalid StudentDoctor Id.");
        }
    }
}
