using GraduationProject.Application.Common.Results;
using GraduationProject.Data.Enums;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.StudentDoctors.Queries.GetAllMyPrescriptions
{
    public class GetAllMyPrescriptionsQuery
     : IRequest<Result<List<GetAllMyPrescriptionsDto>>>
    {
    }
    public class GetAllMyPrescriptionsDto
    {
        public int PrescriptionId { get; set; }

        public int PatientId { get; set; }

        public string PatientName { get; set; } = default!;

     

       

        public string? Notes { get; set; }

        public DateTime Date { get; set; }

        public List<PrescriptionItemDto> Items { get; set; } = new();
    }

    public class PrescriptionItemDto
    {
        public string MedicationName { get; set; } = default!;

        public string Dosage { get; set; } = default!;

        public string Frequency { get; set; } = default!;

        public int DurationInDays { get; set; }
    }
}

