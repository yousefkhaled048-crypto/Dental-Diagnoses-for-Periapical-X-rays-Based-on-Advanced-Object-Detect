using GraduationProject.Application.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.StudentDoctors.Queries.GetLearningSessionsForDoctor
{
    public class GetLearningSessionsForDoctorQuery:IRequest<Result<List<LearningSessionDto>>>
    {
    }


    public class LearningSessionDto
    {
        public string Id { get; set; }

        public DateOnly Date { get; set; }

        public TimeOnly StartTime { get; set; }

        public TimeOnly EndTime { get; set; }

        public string? Topic { get; set; }

        public string? Notes { get; set; }

        public string Status { get; set; }
    }
}
