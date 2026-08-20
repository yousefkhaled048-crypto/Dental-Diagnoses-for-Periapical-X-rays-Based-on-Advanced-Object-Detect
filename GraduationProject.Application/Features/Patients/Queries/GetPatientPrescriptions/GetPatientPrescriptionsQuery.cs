using GraduationProject.Application.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Patients.Queries.GetPatientPrescriptions
{
    public class GetPatientPrescriptionsQuery
         : IRequest<Result<List<PatientPrescriptionDto>>>
    {
       
    }
    public class PatientPrescriptionDto
    {
        public int Id { get; set; }
        public int DoctorId { get; set; }
        public string DoctorImage { get; set; } = string.Empty;
        public string DoctorName { get; set; } = string.Empty;
        public int MedicalRecordId { get; set; }
        public string Diagnosis { get; set; } = string.Empty;
      

        public DateOnly Date { get; set; }

        public string? Notes { get; set; }

        public List<MedicationDto> Medications { get; set; } = new();
    }

    public class MedicationDto
    {
        public string Name { get; set; } = string.Empty;

        public string Dosage { get; set; } = string.Empty;

        public string Frequency { get; set; } = string.Empty;

        public int DurationInDays { get; set; }
    }
}
