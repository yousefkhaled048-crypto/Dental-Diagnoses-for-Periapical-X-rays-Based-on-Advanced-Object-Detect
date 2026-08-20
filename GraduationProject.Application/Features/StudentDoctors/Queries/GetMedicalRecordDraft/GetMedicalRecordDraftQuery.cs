using GraduationProject.Application.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.StudentDoctors.Queries.GetMedicalRecordDraft
{
    public class GetMedicalRecordDraftsQuery
         : IRequest<Result<List<MedicalRecordDraftResponse>>>
    {
    }
    public class MedicalRecordDraftResponse
    {
        public int Id{ get; set; }
        public int PatientId { get; set; }
        public int AppointmentId { get; set; }

        public string Title { get; set; }

        public string? Notes { get; set; }

        public string? Diagnosis { get; set; }
    }
}
