using GraduationProject.Data.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Data.Models
{
    public class Prescription
    {
        public int Id { get; set; }

        public int PatientId { get; set; }
        public Patient Patient { get; set; }
        public PrescriptionStatus Status { get; set; }
        public int DoctorId { get; set; }
        public doctor Doctor { get; set; }
        public int ? StudentDoctorId { get; set; }
        public DateOnly? ReviewedAt { get; set; }    
        public string? RejectionReason { get; set; }
        public StudentDoctor StudentDoctor { get; set; }
        public int MedicalRecordId { get; set; }
        public medicalRecord MedicalRecord { get; set; }
        public string Diagnosis { get; set; }
        public string Notes { get; set; }
        public DateTime Date { get; set; }

        public ICollection<PrescriptionItem> Items { get; set; }
    }
}
