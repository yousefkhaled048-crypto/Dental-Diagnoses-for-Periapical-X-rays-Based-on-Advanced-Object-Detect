using GraduationProject.Application.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.FavoriteDoctors.Queries.GetFavoriteDoctors
{
    public record GetFavoriteDoctorsQuery
       : IRequest<Result<List<FavoriteDoctorDto>>>;
    public class FavoriteDoctorDto
    {
        public int DoctorId { get; set; }

        public string DoctorName { get; set; } = string.Empty;

        public string? ImageUrl { get; set; }

        public string Specialization { get; set; } = string.Empty;

        public decimal Rating { get; set; }

        public int Experience { get; set; }

        public decimal ConsultationFee { get; set; }
        public List<string> Languages { get; set; }

        public string ClinicName { get; set; }
        public string ClinicLocation { get; set; }
        public string? ClinicEmail { get; set; }
        public string? ClinicWebsite { get; set; }
        public string? ClinicHours { get; set; }
        public string? ClinicPhoneNumber { get; set; }
        public List<string>? Governments { get; set; }
     


      
    }
}
