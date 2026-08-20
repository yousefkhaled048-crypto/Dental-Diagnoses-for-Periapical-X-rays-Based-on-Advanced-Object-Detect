using GraduationProject.Application.Common.Results;
using GraduationProject.Data.Enums;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Scans.Queries.GetMyScans
{
    public class GetMyScansQuery
          : IRequest<Result<List<ScanListDto>>>
    {
    }

    public class ScanListDto
    {
        public int ScanId { get; set; }

        public int PatientId { get; set; }

        public string PatientName { get; set; } = null!;

        public string ScanType { get; set; }

        public string Priority { get; set; }

        public string Status { get; set; }

        public string AIStatus { get; set; }

        public DateTime UploadedAt { get; set; }

        public string? AnnotatedImageUrl { get; set; }
    }
}

