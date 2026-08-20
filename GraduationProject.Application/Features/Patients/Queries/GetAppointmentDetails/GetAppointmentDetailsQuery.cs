using GraduationProject.Application.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Patients.Queries.GetAppointmentDetails
{
    public class GetAppointmentDetailsQuery : IRequest<Result<AppointmentDetailsDto>>
    {
        public int AppointmentId { get; set; }
    }
    public class AppointmentDetailsDto
    {
        public int Id { get; set; }
        public string Status { get; set; } = string.Empty;

        public DateOnly Date { get; set; }
        public TimeOnly Time { get; set; }

        public string Location { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;

        public DoctorInfoDto Doctor { get; set; } = default!;
        public ClinicInfoDto Clinic { get; set; } = default!;

        public string? Notes { get; set; }
        public string? Instructions { get; set; }
    }
    public class DoctorInfoDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Specialization { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public double Rating { get; set; }
        public int ExperienceYears { get; set; }
        public List<string>? Governments { get; set; }
    }
    public class ClinicInfoDto
    {
       
        public string ? ClinicName { get; set;} = string.Empty;
        public string? ClinicLocation { get; set; } = string.Empty;
        public string? ClinicEmail { get; set; }
        public string? ClinicWebsite { get; set; }
        public string? ClinicHours { get; set; }
        public string? ClinicPhoneNumber { get; set; }
       

       

    }
}
