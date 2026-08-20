using GraduationProject.Application.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.StudentDoctors.Commands.UpdatePrescription
{
    public class UpdatePrescriptionCommand
      : IRequest<Result<string>>
    {
        public int PrescriptionId { get; set; }

     

        public string? Notes { get; set; }

        public List<UpdatePrescriptionItemDto> Items { get; set; } = new();
    }

    public class UpdatePrescriptionItemDto
    {
        public string MedicationName { get; set; } = default!;

        public string Dosage { get; set; } = default!;

        public string Frequency { get; set; } = default!;

        public int DurationInDays { get; set; }
    }
}
