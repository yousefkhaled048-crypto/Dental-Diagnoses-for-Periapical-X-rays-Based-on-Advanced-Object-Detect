using GraduationProject.Data.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Data.Models
{
    public class TrainingSessionAssignment
    {
        public int Id { get; set; }

        public int TrainingSessionId { get; set; }
        public TrainingSession TrainingSession { get; set; }

        public int StudentDoctorId { get; set; }
        public StudentDoctor StudentDoctor { get; set; }

     
        public AttendanceStatus AttendanceStatus { get; set; } = AttendanceStatus.Absent;

        public DateTime? MarkedAt { get; set; }

       
        public int? EvaluationScore { get; set; }
    }
}
