using GraduationProject.Application.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.MedicalRecords.Commands.UpdateMedicalRecord
{
    public class UpdateMedicalRecordCommand : IRequest<Result<string>>
    {
        public int RecordId { get; set; }
        public string Title { get; set; } = null!;
        public string? Diagnosis { get; set; }
        public string? Notes { get; set; }
    }
}
