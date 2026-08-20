using GraduationProject.Application.Common.Results;
using GraduationProject.Data.Enums;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.StudentDoctors.Queries.GetStudentDoctorAppointmentsDashboard
{
    public class GetStudentDoctorAppointmentsDashboardQuery
       : IRequest<Result<StudentDoctorAppointmentsDashboardDto>>
    {
        public string? Search { get; set; }

        public BookingType? BookingType { get; set; }

        public StudentAppointmentStatus? AppointmentStatus { get; set; }
    }

    public enum StudentAppointmentStatus
    {
        Upcoming = 1,
        Completed = 2,
        Cancelled = 3,
        Missed = 4
    }
    public class StudentDoctorAppointmentsDashboardDto
    {
        public int Total { get; set; }

        public int Upcoming { get; set; }

        public int Completed { get; set; }

        public int Cancelled { get; set; }
        public int Missed { get; set; }

        public List<StudentDoctorAppointmentItemDto> Appointments { get; set; }
    }

    public class StudentDoctorAppointmentItemDto
    {
        public int Id { get; set; }

        public string PatientName { get; set; }

        public string Type { get; set; }

        public DateOnly Date { get; set; }

        public TimeOnly Time { get; set; }

        public string Status { get; set; }

        public string Mode { get; set; }
    }
}
