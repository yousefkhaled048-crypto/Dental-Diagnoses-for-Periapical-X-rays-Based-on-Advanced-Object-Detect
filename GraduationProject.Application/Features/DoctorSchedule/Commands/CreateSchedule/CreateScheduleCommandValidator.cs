using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.DoctorSchedule.Commands.CreateSchedule
{
    public class CreateScheduleCommandValidator
       : AbstractValidator<CreateScheduleCommand>
    {
        public CreateScheduleCommandValidator()
        {
            RuleFor(x => x.Date)
                .Must(BeTodayOrFuture)
                .WithMessage("Date must be today or in the future.");

            RuleFor(x => x)
                .Must(HaveValidStartTime)
                .WithMessage("Start time must be in the future.");
            RuleFor(x => x)
                .Must(x =>
                {
                   
                    return x.EndTime > x.StartTime ||
                           x.EndTime == TimeOnly.MinValue;
                })
                .WithMessage("End time must be after start time or midnight.");
        }

        private bool BeTodayOrFuture(DateOnly date)
        {
            var today = DateOnly.FromDateTime(DateTime.Now);

            return date >= today;
        }

        private bool HaveValidStartTime(CreateScheduleCommand command)
        {
            var now = DateTime.Now;

            var today = DateOnly.FromDateTime(now);
            var currentTime = TimeOnly.FromDateTime(now);

         
            if (command.Date > today)
                return true;

            
            if (command.Date == today)
                return command.StartTime > currentTime;

            return false;
        }
    }
}
