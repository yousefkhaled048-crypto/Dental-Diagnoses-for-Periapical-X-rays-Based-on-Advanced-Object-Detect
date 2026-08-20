using GraduationProject.Application.Common.PaginatedResults;
using GraduationProject.Application.Common.Results;
using GraduationProject.Data.Enums;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Doctors.Queries.GetDoctorAppointmentsDashboard
{
    public class GetDoctorAppointmentsDashboardQuery
        : IRequest<Result<DoctorAppointmentsDashboardDto>>
    {
        public string? Search { get; set; }

        public BookingType? BookingType { get; set; }

        public DoctorAppointmentStatus? AppointmentStatus { get; set; }

        public int PageNumber { get; set; } = 1;

        public int PageSize { get; set; } = 10;
    }
    public enum DoctorAppointmentStatus
    {
        Upcoming = 1,
        Completed = 2,
        Cancelled = 3,
        Missed = 4,
        Rescheduled = 5
    }
    public class DoctorAppointmentsDashboardDto
    {
        public int Total { get; set; }

        public int Upcoming { get; set; }

        public int Completed { get; set; }

        public int Cancelled { get; set; }

        public int MissedAppointments { get; set; }
        public int RescheduledAppointments { get; set; }

        public PaginatedResult<DoctorAppointmentItemDto> Appointments { get; set; }
    }

    public class DoctorAppointmentItemDto
    {
        public int AppointmentId { get; set; }

        public int PatientId { get; set; }

        public string PatientName { get; set; }

        public string? PatientImage { get; set; }

        public string Gender { get; set; }

        public int Age { get; set; }

        public string Type { get; set; }

        public DateOnly Date { get; set; }

        public TimeOnly Time { get; set; }

        public string Status { get; set; }

        public string Mode { get; set; }

        public string? Reason { get; set; }

        public bool IsCheckedIn { get; set; }
    }
}
