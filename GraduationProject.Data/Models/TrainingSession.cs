using GraduationProject.Data.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Data.Models
{
    public class TrainingSession
    {
        public int Id { get; set; }

        public int DoctorId { get; set; }
        public doctor Doctor { get; set; }

        public DateOnly Date { get; set; }

        public TimeOnly StartTime { get; set; }

        public TimeOnly EndTime { get; set; }

        public string? Topic { get; set; }

        public string? Notes { get; set; }

        public TrainingSessionStatus Status { get; set; }

        public ICollection<TrainingSessionAssignment> Assignments { get; set; }
            = new List<TrainingSessionAssignment>();

        //public int Id { get; set; }

        //public int StudentDoctorId { get; set; }
        //public StudentDoctor StudentDoctor { get; set; }

        //public int DoctorId { get; set; }
        //public doctor Doctor { get; set; }

        //public DateOnly Date { get; set; }

        //public TimeOnly StartTime { get; set; }

        //public TimeOnly EndTime { get; set; }

        //public string? Topic { get; set; }

        //public string? Notes { get; set; }

        //public bool IsCompleted { get; set; } = false;

        //public int? EvaluationScore { get; set; }

        //public AttendanceStatus AttendanceStatus { get; set; }

        //public TrainingSessionStatus Status { get; set; }


        //public ICollection<TrainingSessionView> Views { get; set; }
        //    = new List<TrainingSessionView>();
    }
}
