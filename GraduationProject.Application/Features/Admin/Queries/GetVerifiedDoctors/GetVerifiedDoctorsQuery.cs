using GraduationProject.Application.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Admin.Queries.GetVerifiedDoctors
{
    public record GetVerifiedDoctorsQuery
          : IRequest<Result<List<VerifiedDoctorDto>>>;

    public class VerifiedDoctorDto
    {
        public int DoctorId { get; set; }

        public string FullName { get; set; } = null!;
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }

        public string? Gender { get; set; }
        public DateTime? BirthDate { get; set; }

        public string? MedicalLicenseNumber { get; set; }
        public string? RejectionReason { get; set; }

        public string? ClinicName { get; set; }
        public string? ClinicLocation { get; set; }
        public string? ClinicPhoneNumber { get; set; }

        public string? About { get; set; }

        public int YearsOfExperience { get; set; }

        public string? Country { get; set; }
        public string? City { get; set; }
        public string? Street { get; set; }
        public string? Details { get; set; }

      

        public string? Education { get; set; }
        public List<string>? Languages { get; set; }

        public decimal Price { get; set; }

        public string? FullProfileImageUrl { get; set; }
        public string? FullCertificateUrl { get; set; }

       
    }
}
