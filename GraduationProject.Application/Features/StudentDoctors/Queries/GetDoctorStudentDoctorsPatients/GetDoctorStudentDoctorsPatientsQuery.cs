using GraduationProject.Application.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.StudentDoctors.Queries.GetDoctorStudentDoctorsPatients
{
    public class GetStudentDoctorsPrescriptionsQuery:IRequest<Result<List<DoctorStudentDoctorsPatientsDto>>>
    {
    }
    public class DoctorStudentDoctorsPatientsDto
    {
        public int StudentDoctorId { get; set; }
        public string StudentDoctorName { get; set; } = string.Empty;

        public List<StudentDoctorPatientDto> Patients { get; set; } = new();
    }

    public class StudentDoctorPatientDto
    {
        public int PatientId { get; set; }
        public string PatientName { get; set; } = string.Empty;

        public List<PrescriptionDto> Prescriptions { get; set; } = new();
    }

    public class PrescriptionDto
    {
        public int PrescriptionId { get; set; }
        public int MedicalRecordId { get; set; }
        public string Diagnosis { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public string Status { get; set; } = string.Empty;
        public List<PrescriptionItemDtoo> Items { get; set; } = new();
    }

    public class PrescriptionItemDtoo
    {
        public string MedicationName { get; set; } = string.Empty;
        public string Dosage { get; set; } = string.Empty;
        public string Frequency { get; set; } = string.Empty;
        public int DurationInDays { get; set; }
    }
}
