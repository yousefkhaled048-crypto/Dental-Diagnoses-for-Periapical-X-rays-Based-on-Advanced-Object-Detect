using GraduationProject.Application.Common.Results;
using GraduationProject.Data.Enums;
using MediatR;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Doctors.Commands.CreateDoctor
{
    public class SubmitDoctorVerificationCommand: IRequest<Result<string>>
    {
        public int DoctorId { get; set; }
        public string MedicalLicenseNumber { get; set; } = null!;
        public string About { get; set; } = null!;
        public string Country { get; set; } = null!;    
        public string City { get; set; } = null!;
        public string Education { get; set; } = null!;
        public string NationalId { get; set; } = null!;
        public int SpecializationId { get; set; }
        public int YearsOfExperience { get; set; }
        public string ClinicName { get; set; } = null!;
        public string ClinicAddress { get; set; } = null!;
        public string ClinicPhone { get; set; } = null!;
        public string ClinicEmail { get; set; } = null!;
        public string ClinicWebsite { get; set; } = null!;
        public string ClinicHours { get; set; } = null!;
        public List<string>? Governorates { get; set;} = null!;
        public decimal ConsultationPrice { get; set; }
        public List<string>? Languages { get; set; } = null!;
        public Gender Gender { get; set; }
        public IFormFile Certificate { get; set; } = null!;
    }
    public class resDto
    {
        public string Message { get; set; }
        public string Token { get; set; }
    }
}
