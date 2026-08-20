using GraduationProject.Application.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.StudentDoctors.Queries.GetPendingMedicalRecordsForDoctor
{
    public class MedicalRecordReviewDto
    {
        public int RecordId { get; set; }

        public string Title { get; set; }

        public string? Diagnosis { get; set; }

        public string? Notes { get; set; }

        public string Status { get; set; }

        public string PatientName { get; set; }

        public string StudentDoctorName { get; set; }

        public DateTime VisitDate { get; set; }

        public DateTime? SubmittedAt { get; set; }
    }
    public class GetPendingMedicalRecordsForDoctorQuery
     : IRequest<Result<List<MedicalRecordReviewDto>>>
    {
    }

}
