using GraduationProject.Application.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Scans.Queries.GetPatientScans
{

    public class GetPatientScansQuery
        : IRequest<Result<List<PatientScanDto>>>
    {
        public int PatientId { get; set; }

        public GetPatientScansQuery(int patientId)
        {
            PatientId = patientId;
        }
    }
    public class PatientScanDto
    {
        public int ScanId { get; set; }

        public string FileUrl { get; set; } = null!;

        public string? AnnotatedImageUrl { get; set; }

        public string ScanType { get; set; } = null!;

        public string Status { get; set; } = null!;

        public string AIStatus { get; set; } = null!;

        public string Priority { get; set; } = null!;

        public DateTime UploadedAt { get; set; }

        public int DetectionsCount { get; set; }
    }
}
