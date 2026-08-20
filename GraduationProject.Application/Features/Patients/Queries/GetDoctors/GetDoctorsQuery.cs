using GraduationProject.Application.Common.PaginatedResults;
using GraduationProject.Application.Common.Results;
using GraduationProject.Application.Features.Patients.Queries.DoctorFilteraion.Enums;
//using GraduationProject.Application.Features.Patients.Queries.PatientDashborad;
using GraduationProject.Data.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore.Diagnostics;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Patients.Queries.GetDoctors
{
    public class GetDoctorsQuery : IRequest<Result<PaginatedResult<DoctorCardDtoo>>>
    {
        public int? SpecializationId { get; set; }

        public ExperienceFilter? Experience { get; set; }

        public RatingFilter? RatingFilter { get; set; }
        public Government? Government { get; set; }

        public AvailabilityFilter? Availability { get; set; }

        public Gender? Gender { get; set; }
        public string ? Search { get; set; }

        public DoctorSortBy? SortBy { get; set; } = DoctorSortBy.HighestRating;

        public int Page { get; set; } = 1;

        public int PageSize { get; set; } = 10;
    }
    public enum AvailabilityFilter
    {
        All = 0,
        AvailableNow = 1,
        Busy = 2,
        Offline = 3
    }
    public enum RatingFilter
    {
        [Display(Name = "3.5+ Stars")]
        ThreeAndHalf = 35,

        [Display(Name = "4.0+ Stars")]
        Four = 40,

        [Display(Name = "4.5+ Stars")]
        FourAndHalf = 45
    }
    public enum ExperienceFilter
    {
        [Display(Name = "0-5 years")]
        ZeroToFive = 1,

        [Display(Name = "5-10 years")]
        FiveToTen = 2,

        [Display(Name = "10-15 years")]
        TenToFifteen = 3,

        [Display(Name = "15+ years")]
        FifteenPlus = 4
    }
    public enum DoctorSortBy
    {
        HighestRating = 0,
        MostExperienced = 1,
       LowestFee = 2,
    }
    public class DoctorCardDtoo
    {
        public int DoctorId { get; set; }

        public string Name { get; set; } = string.Empty;
        public string Gender { get; set; } = string.Empty;

        public string ImageUrl { get; set; } = string.Empty;

        public string Specialization { get; set; } = string.Empty;

        public List<string> Tags { get; set; } = new();

        public double Rating { get; set; }

        public int ReviewsCount { get; set; }

        public int YearsOfExperience { get; set; }

        public string ClinicName { get; set; }
        public string ClinicLocation { get; set; }
        public string ClinicHours { get; set; }
        public string City { get; set; }
        public List<string>? Governorates { get; set; }  

        //public bool IsAvailableNow { get; set; }

        public string Status { get; set; }
        public decimal Price { get; set; }
    }
    public enum Government
    {
        Cairo = 1,
        Giza = 2,
        Alexandria = 3,
        Dakahlia = 4,
        RedSea = 5,
        Beheira = 6,
        Fayoum = 7,
        Gharbia = 8,
        Ismailia = 9,
        Monufia = 10,
        Minya = 11,
        Qaliubiya = 12,
        NewValley = 13,
        Suez = 14,
        Aswan = 15,
        Assiut = 16,
        BeniSuef = 17,
        PortSaid = 18,
        Damietta = 19,
        Sohag = 20,
        Qena = 21,
        Luxor = 22,
        NorthSinai = 23,
        SouthSinai = 24
    }
}
