using GraduationProject.Application.Common.Results;
using GraduationProject.Application.Features.Prescriptions.Dtos;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.StudentDoctors.Commands.StudentDoctorAddPrescription
{
    public class StudentDoctorAddPrescriptionCommand
       : IRequest<Result<string>>
    {
        public int PatientId { get; set; }
        public int MedicalRecordId { get; set; }
        public string Diagnosis { get; set; } = string.Empty;

        public string Notes { get; set; } = string.Empty;

        public List<CreatePrescriptionItemDto> Items { get; set; } = new();
    }
}
