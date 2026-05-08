using GraduationProject.Application.Common.PaginatedResults;
using GraduationProject.Application.Common.Results;
using GraduationProject.Application.Features.Patients.Queries.DoctorFilteraion.Enums;
//using GraduationProject.Application.Features.Patients.Queries.PatientDashborad;
using GraduationProject.Data.Enums;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Patients.Queries.GetDoctors
{
    public class GetDoctorsQuery : IRequest<Result<PaginatedResult<DoctorCardDto>>>
    {
        public int? SpecializationId { get; set; }

        public int? ExperienceFrom { get; set; }

        public double? MinRating { get; set; }

        public AvailabilityFilter? Availability { get; set; }

        public Gender? Gender { get; set; }

        public DoctorSortBy SortBy { get; set; } = DoctorSortBy.HighestRating;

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
    public enum DoctorSortBy
    {
        HighestRating = 0,
        MostExperienced = 1,
        AvailableNow = 2
    }
    public class DoctorCardDto
    {
        public int DoctorId { get; set; }

        public string Name { get; set; }

        public string ImageUrl { get; set; }

        public string Specialization { get; set; }

        public List<string> Tags { get; set; } = new();

        public double Rating { get; set; }

        public int ReviewsCount { get; set; }

        public int YearsOfExperience { get; set; }

        public string ClinicName { get; set; }

        public string City { get; set; }

        public bool IsAvailableNow { get; set; }

        public string Status { get; set; }
    }
}
