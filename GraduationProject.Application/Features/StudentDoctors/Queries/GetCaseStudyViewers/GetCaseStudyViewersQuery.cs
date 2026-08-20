using GraduationProject.Application.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.StudentDoctors.Queries.GetCaseStudyViewers
{
    public class GetCaseStudyViewersQuery
       : IRequest<Result<List<CaseStudyViewerDto>>>
    {
        public int CaseStudyId { get; set; }

        public GetCaseStudyViewersQuery(int caseStudyId)
        {
            CaseStudyId = caseStudyId;
        }
    }
    public class CaseStudyViewerDto
    {
        public int StudentDoctorId { get; set; }

        public string FullName { get; set; }

        public string? ImageUrl { get; set; }

        public DateTime ViewedAt { get; set; }
    }
}
