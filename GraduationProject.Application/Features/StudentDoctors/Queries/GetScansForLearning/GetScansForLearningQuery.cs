using GraduationProject.Application.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.StudentDoctors.Queries.GetScansForLearning
{
    public class ScanForLearningDto
    {
        public int Id { get; set; }

        public string Type { get; set; }

        public string CaseStudyNum { get; set; }

        public string? Note { get; set; }

        public string Status { get; set; }
    }
    public class GetScansForLearningQuery : IRequest<Result<List<ScanForLearningDto>>>
    {
    }
}
