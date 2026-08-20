using GraduationProject.Application.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.StudentDoctors.Queries.GetStudentDoctorAppointmentDetails
{
    public record GetStudentDoctorAppointmentDetailsQuery(int AppointmentId)
     : IRequest<Result<StudentDoctorAppointmentDetailsDto>>;
    public class StudentDoctorAppointmentDetailsDto
    {
        public int AppointmentId { get; set; }

        public int PatientId { get; set; }

        public string PatientName { get; set; } = null!;

        public string AppointmentType { get; set; } = null!;

        public string BookingType { get; set; } = null!;

        public string AppointmentStatus { get; set; } = null!;

        public DateOnly Date { get; set; }

        public TimeOnly StartTime { get; set; }

        public TimeOnly EndTime { get; set; }

        public string? Notes { get; set; }

        public bool IsCheckedIn { get; set; }
    }
}
