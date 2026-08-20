using GraduationProject.Application.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.StudentDoctors.Commands.CreateMedicalRecordDraft
{
    public class CreateMedicalRecordDraftCommand
      : IRequest<Result<string>>
    {
        public int AppointmentId { get; set; }

        public string Title { get; set; }

        public string? Notes { get; set; }

        public string? Diagnosis { get; set; }
    }
}
