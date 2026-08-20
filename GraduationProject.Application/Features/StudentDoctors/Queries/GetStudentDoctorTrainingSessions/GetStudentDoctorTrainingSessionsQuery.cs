using GraduationProject.Application.Common.Results;
using GraduationProject.Data.Enums;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.StudentDoctors.Queries.GetStudentDoctorTrainingSessions
{
    public class GetStudentDoctorTrainingSessionsQuery
    : IRequest<Result<List<StudentDoctorTrainingSessionDto>>>
    {
    }

    public class StudentDoctorTrainingSessionDto
    {
        public int TrainingSessionId { get; set; }

        public DateOnly Date { get; set; }

        public TimeOnly StartTime { get; set; }

        public TimeOnly EndTime { get; set; }

        public string? Topic { get; set; }

        public string? Notes { get; set; }

        public string DoctorName { get; set; }

        public AttendanceStatus AttendanceStatus { get; set; }

        public int? EvaluationScore { get; set; }

        public string Status { get; set; }
    }
}
