using GraduationProject.Application.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.StudentDoctors.Queries.GetLearningProgress
{
    public class LearningProgressDto
    {
        public int ObservationsCompleted { get; set; }
        public int ObservationsTotal { get; set; }

        public int CaseStudiesCompleted { get; set; }
        public int CaseStudiesTotal { get; set; }
    }
    public class GetLearningProgressQuery
         : IRequest<Result<LearningProgressDto>>
    {
    }
}
