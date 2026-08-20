using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Data.Models
{
    public class PatientCaseAssignment
    {
        public int Id { get; set; }

        public int PatientId { get; set; }
        public Patient Patient { get; set; }
        public int AppointmentId { get; set; }
        public DateOnly Date { get; set; }
        public int StudentDoctorId { get; set; }
        public StudentDoctor StudentDoctor { get; set; }

        public int DoctorId { get; set; }
        public doctor Doctor { get; set; }

        public DateTime AssignedAt { get; set; } = DateTime.Now;

        public string? Notes { get; set; }
    }
}
