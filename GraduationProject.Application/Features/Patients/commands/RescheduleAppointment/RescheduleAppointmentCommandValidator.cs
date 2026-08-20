using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Patients.commands.RescheduleAppointment
{
    public class RescheduleAppointmentCommandValidator
       : AbstractValidator<RescheduleMyAppointmentCommand>
    {
        public RescheduleAppointmentCommandValidator()
        {
            RuleFor(x => x.AppointmentId)
                .GreaterThan(0);

            RuleFor(x => x.NewSlotId)
                .GreaterThan(0);

            RuleFor(x => x.Reason)
                .MaximumLength(500);
        }
    }
}
