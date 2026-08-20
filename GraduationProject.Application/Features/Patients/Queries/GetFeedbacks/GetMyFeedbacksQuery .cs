using GraduationProject.Application.Common.PaginatedResults;
using GraduationProject.Application.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Patients.Queries.GetFeedbacks
{

    //public class GetMyFeedbacksQuery : IRequest<Result<PaginatedResult<MyFeedbackDto>>>
    //{
    //    public string? Search { get; set; } = string.Empty;
    //    public int PageNumber { get; set; } = 1;
    //    public int PageSize { get; set; } = 10;
    //}
    public class GetMyFeedbacksQuery
    : IRequest<Result<PaginatedResult<MyFeedbackDto>>>
    {
        public string? Search { get; set; } = string.Empty;

        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        
        public int? Rating { get; set; }
    }
    public class MyFeedbackDto
    {
        public int FeedbackId { get; set; }
        public int DoctorId { get; set; }
        public int AppointmentId { get; set; }
     
        public string DoctorName { get; set; }
        public string Specialization { get; set; }
        public int ExperienceYears { get; set; }
        public string ClinicName { get; set; }
        public string ClinicLocation { get; set; }
        public string DoctorImage { get; set; }
       
        public int Rating { get; set; }

        public string Comment { get; set; }

        public DateTime CreatedAt { get; set; }

      
    }
}
