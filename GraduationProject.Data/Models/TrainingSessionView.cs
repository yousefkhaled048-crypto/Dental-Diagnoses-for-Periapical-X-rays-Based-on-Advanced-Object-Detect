using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Data.Models
{
    public class TrainingSessionView
    {
        public int Id { get; set; }

        public int TrainingSessionId { get; set; }
        public TrainingSession TrainingSession { get; set; }

        public int StudentDoctorId { get; set; }
        public StudentDoctor StudentDoctor { get; set; }

        public DateTime ViewedAt { get; set; } = DateTime.Now;
    }
}
