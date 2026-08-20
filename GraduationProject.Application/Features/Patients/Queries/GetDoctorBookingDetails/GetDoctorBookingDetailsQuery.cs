using GraduationProject.Application.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Patients.Queries.GetDoctorBookingDetails
{
    public class GetDoctorBookingDetailsQuery
        : IRequest<Result<DoctorBookingDetailsDto>>
    {
        public int DoctorId { get; set; }
    }
    public class DoctorBookingDetailsDto
    {
        public int DoctorId { get; set; }

        public string Name { get; set; } = default!;

        public string? ImageUrl { get; set; }

        public string Specialization { get; set; } = default!;

        public double Rating { get; set; }

        public int ExperienceYears { get; set; }

        public decimal ConsultationFee { get; set; }

        public string ClinicName { get; set; } = default!;
        public string? ClinicEmail { get; set; }
        public string? ClinicWebsite { get; set; }
        public string? ClinicHours { get; set; }

     

        public string? ClinicPhoneNumber { get; set; }
        public string Address { get; set; } = default!;

        public string WorkingHours { get; set; } = default!;

        public List<string> Languages { get; set; }
        public List<string> Governorates { get; set; } 
    }

}
