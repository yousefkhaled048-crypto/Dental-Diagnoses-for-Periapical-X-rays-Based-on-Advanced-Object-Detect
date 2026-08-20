using GraduationProject.Application.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Patients.commands.RescheduleAppointment
{
    public class RescheduleMyAppointmentCommand
        : IRequest<Result<string>>
    {
        public int AppointmentId { get; set; }

        public int NewSlotId { get; set; }

        public string? Reason { get; set; }
    }
}
