using GraduationProject.Application.Common.PaginatedResults;
using GraduationProject.Application.Common.Results;
using GraduationProject.Application.Features.Receptionists.Queries.GetAppointmentDetails;
using GraduationProject.Data.Enums;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Patients.Queries.GetMyAppointments
{
    public class GetMyAppointmentsQuery
         : IRequest<Result<PaginatedResult<AppointmentDetailsDto>>>
    {
        public int PageNumber { get; set; } = 1;

        public int PageSize { get; set; } = 10;

        public AppointmentStatus? Status { get; set; }

        public string? DoctorName { get; set; }

        public string? PhoneNumber { get; set; }
    }
    public class AppointmentDetailsDto
    {
        public int Id { get; set; }

        public DateOnly Date { get; set; }

        public TimeOnly Time { get; set; }

        public string Duration { get; set; }

        public string Status { get; set; }

        public string Type { get; set; }

        public DoctorDtoo Doctor { get; set; }

        public ClinicDto Clinic { get; set; }

        public PatientDtoo Patient { get; set; }

        public string? Location { get; set; }

        public string? Notes { get; set; }

        public string? Reason { get; set; }
    }
    public class DoctorDtoo
    {
        public string? Name { get; set; }
        public string? Specialty { get; set; }
         
        public double Rating { get; set; }     
        public int Reviews { get; set; }         
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Image { get; set; }
        public List<string> Languages { get; set; } = new();
    }
    public class ClinicDto
    {
        public string? Name { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string  ? Phone { get; set; }
        public string? Email { get; set; }
        public string? Website { get; set; }
        public string? Hours { get; set; }             
        public List<string> Facilities { get; set; } = new();
    }
    public class PatientDtoo
    {
        public string? Name { get; set; }
        public int Age { get; set; }
        public string? Gender { get; set; }

        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Image { get; set; }

        public string? BloodType { get; set; }

        public List<string> Allergies { get; set; } = new();
        public List<string> CurrentMedications { get; set; } = new();

        public string? LastVisit { get; set; }   // "December 15, 2023"
    }
}
