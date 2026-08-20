using GraduationProject.Application.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Patients.Queries.GetPatientDashboard
{
    public class GetPatientDashboardQuery : IRequest<Result<PatientDashboardDto>>
    {
    }
    public class PatientDashboardDto
    {
        public DashboardStatsDto Stats { get; set; } = default!;

        public List<UpcomingAppointmentDto> UpcomingAppointments { get; set; }

        public List<DoctorCardDto> AvailableDoctors { get; set; } 

        public List<RecentActivityDto> RecentActivities { get; set; }

        public HealthReminderDto? HealthReminder { get; set; }

        public string? HealthTip { get; set; }
    }
    public class DashboardStatsDto
    {
        public int UpcomingAppointments { get; set; }

        public int Prescriptions { get; set; }

        public int MedicalRecords { get; set; }

        public int LabResults { get; set; }
    }
    public class UpcomingAppointmentDto
    {
        public int Id { get; set; }
        public int DoctorId { get; set; }
        public string DoctorName { get; set; } = string.Empty;
        public string DoctorImage { get; set; } = string.Empty;
        public TimeOnly StartTime { get; set; }
        public string Specialization { get; set; } = string.Empty;

        public DateOnly Date { get; set; }

        public string Status { get; set; } = string.Empty;
    }
    public class DoctorCardDto
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Specialization { get; set; } = string.Empty;

        public double Rating { get; set; }

        public int ExperienceYears { get; set; }

        public string? ImageUrl { get; set; }

        //public string Status { get; set; }
    }
    public class RecentActivityDto
    {
        public string Title { get; set; } = string.Empty;

        public string CreatedAt { get; set; }
    }
    public class HealthReminderDto
    {
        public string Message { get; set; } = string.Empty;

        public DateTime ReminderTime { get; set; }
    }
}
