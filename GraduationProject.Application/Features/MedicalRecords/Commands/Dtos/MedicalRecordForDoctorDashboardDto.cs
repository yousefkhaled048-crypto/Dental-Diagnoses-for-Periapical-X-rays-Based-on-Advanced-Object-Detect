using GraduationProject.Application.Features.Prescriptions.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.MedicalRecords.Commands.Dtos
{
    public class MedicalRecordForDoctorDashboardDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public string DoctorName { get; set; } = null!;
        public DateOnly Date { get; set; }
        public string Type { get; set; } = null!;
        public string Description { get; set; } = null!;

        public List<AttachmentDto> Attachments { get; set; } = new();

        public List<PrescriptionDto> Prescriptions { get; set; } = new();
    }
    public class PrescriptionDto
    {
        public int Id { get; set; }
        public string? Notes { get; set; }
        public string? Diagnosis { get; set; }

        public List<PrescriptionItemDto> Items { get; set; } = new();
    }
    public class PrescriptionItemDto
    {
        public string MedicationName { get; set; } = null!;
        public string Dosage { get; set; } = null!;
        public string Frequency { get; set; } = null!;
        public int DurationInDays { get; set; }
    }
    public class AttachmentDto
    {
        public string FileName { get; set; } = null!;
        public string Url { get; set; } = null!;
    }
}
