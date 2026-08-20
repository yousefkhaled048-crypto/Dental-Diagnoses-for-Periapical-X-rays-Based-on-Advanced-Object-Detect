using GraduationProject.Application.Common.PaginatedResults;
using GraduationProject.Application.Common.Results;
using GraduationProject.Data.Enums;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Patients.Queries.GetPatientAppointmentsDashboard
{
    public class GetPatientAppointmentsDashboardQuery
      : IRequest<Result<PatientAppointmentsDashboardDto>>
    {
        public string? Search { get; set; }

        public BookingType? BookingType { get; set; }

        public PatientAppointmentStatus? AppointmentStatus { get; set; }

        public int PageNumber { get; set; } = 1;

        public int PageSize { get; set; } = 10;
    }

    public class PatientAppointmentsDashboardDto
    {
        public int Total { get; set; }

        public int Upcoming { get; set; }

        public int Completed { get; set; }

        public int Cancelled { get; set; }

        public int MissedAppointments { get; set; }

        public PaginatedResult<PatientAppointmentItemDto> Appointments { get; set; } = null!;
    }

    public class PatientAppointmentItemDto
    {
        public int Id { get; set; }

        public int DoctorId { get; set; }

        public string DoctorName { get; set; }

        public string DoctorImage { get; set; }

        public string Specialty { get; set; }

        public string Type { get; set; }

        public DateOnly Date { get; set; }

        public TimeOnly Time { get; set; }

        public string Status { get; set; }

        public string Mode { get; set; }

        public bool IsFeedbackGiven { get; set; }
    }
    //public class GetPatientAppointmentsDashboardQuery
    //      : IRequest<Result<PatientAppointmentsDashboardDto>>
    //{

    //    public string? Search { get; set; }

    //    public BookingType? BookingType { get; set; }


    //    public PatientAppointmentStatus? AppointmentStatus { get; set; }
    //    public int PageNumber { get; set; } = 1;

    //    public int PageSize { get; set; } = 10;
    //}
    //public class PatientAppointmentsDashboardDto
    //{
    //    public int Total { get; set; }

    //    public int Upcoming { get; set; }

    //    public int Completed { get; set; }

    //    public int Cancelled { get; set; }
    //    public int MissedAppointments { get; set; }

    //    public List<PatientAppointmentItemDto> Appointments { get; set; }
    //        = new();
    //}
    //public class PatientAppointmentItemDto
    //{
    //    public int Id { get; set; }
    //    public int DoctorId { get; set; }
    //    public string DoctorName { get; set; }
    //    public string DoctorImage { get; set; }
    //    public string Specialty { get; set; }

    //    public string Type { get; set; }

    //    public DateOnly Date { get; set; }

    //    public TimeOnly Time { get; set; }

    //    public string Status { get; set; }

    //    public string Mode { get; set; }
    //    public bool IsFeedbackGiven { get; set; }
    //}
}
