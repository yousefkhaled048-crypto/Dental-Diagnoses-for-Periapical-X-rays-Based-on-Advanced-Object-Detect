using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.StudentDoctors.Dtos
{
    public class TrainingSessionDto
    {
        public int Id { get; set; }

        public string? Topic { get; set; }

        public string DoctorName { get; set; }

        public DateOnly Date { get; set; }

        public TimeOnly StartTime { get; set; }

        public TimeOnly EndTime { get; set; }

        public string Status { get; set; }

        public bool IsCompleted { get; set; }
        public bool IsViewed { get; set; }

        public int? EvaluationScore { get; set; }
    }
}
