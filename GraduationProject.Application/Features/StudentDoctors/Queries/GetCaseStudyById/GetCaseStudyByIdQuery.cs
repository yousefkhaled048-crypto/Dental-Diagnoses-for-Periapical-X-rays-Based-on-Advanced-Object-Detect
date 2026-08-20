using GraduationProject.Application.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.StudentDoctors.Queries.GetCaseStudyById
{
    public class CaseStudyDetailsDto
    {
        public int Id { get; set; }

        public string Title { get; set; }

        public string? Description { get; set; }

        public string? ScanUrl { get; set; }

        public string DoctorName { get; set; }

        public bool IsViewed { get; set; }
    }
    public class GetCaseStudyByIdQuery
      : IRequest<Result<CaseStudyDetailsDto>>
    {
        public int Id { get; set; }
    }
}
