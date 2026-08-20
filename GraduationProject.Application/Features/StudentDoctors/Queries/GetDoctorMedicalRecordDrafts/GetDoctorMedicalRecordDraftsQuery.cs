using GraduationProject.Application.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.StudentDoctors.Queries.GetDoctorMedicalRecordDrafts
{
    public class GetDoctorMedicalRecordDraftsQuery
        : IRequest<Result<List<DoctorMedicalRecordDraftResponse>>>
    {
    }
    public class DoctorMedicalRecordDraftResponse
    {
        public int DraftId { get; set; }

        public int AppointmentId { get; set; }

        public string Title { get; set; }

        public string? Notes { get; set; }

        public string? Diagnosis { get; set; }

        public int? StudentDoctorId { get; set; }

        public string StudentName { get; set; }

        public string Email { get; set; }
    }
}
