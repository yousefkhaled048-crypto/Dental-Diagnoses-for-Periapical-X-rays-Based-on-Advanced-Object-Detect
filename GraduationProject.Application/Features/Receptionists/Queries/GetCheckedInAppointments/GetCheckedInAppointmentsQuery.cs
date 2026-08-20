using GraduationProject.Application.Common.Results;
using GraduationProject.Data.Enums;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Receptionists.Queries.GetCheckedInAppointments
{
    public record GetCheckedInAppointmentsQuery
    : IRequest<Result<List<CheckedInAppointmentDto>>>;
    public class CheckedInAppointmentDto
    {
        public int AppointmentId { get; set; }
        public int PatientId { get; set; }
        public string PatientName { get; set; } = null!;

        public DateOnly Date { get; set; }

        public TimeOnly StartTime { get; set; }

        public TimeOnly? ArrivedAt { get; set; }

        public string QueueStatus { get; set; }
    }
}
