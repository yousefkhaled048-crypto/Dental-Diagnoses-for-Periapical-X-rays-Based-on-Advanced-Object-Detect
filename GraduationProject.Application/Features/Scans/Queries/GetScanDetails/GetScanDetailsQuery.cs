using GraduationProject.Application.Common.Results;
//using GraduationProject.Application.Features.Scans.Dtos;
using GraduationProject.Data.Enums;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Scans.Queries.GetScanDetails
{
    public class GetScanDetailsQuery
       : IRequest<Result<ScanDetailsDto>>
    {
        public int ScanId { get; set; }

        public GetScanDetailsQuery(int scanId)
        {
            ScanId = scanId;
        }
    }
    public class ScanDetectionDto
    {
        public string ClassName { get; set; } = null!;

        public double Confidence { get; set; }

        public double X1 { get; set; }

        public double Y1 { get; set; }

        public double X2 { get; set; }

        public double Y2 { get; set; }
    }
    public class ScanDetailsDto
    {
        public int ScanId { get; set; }

        public int PatientId { get; set; }

        public string PatientName { get; set; } = null!;

        public string? PatientImage { get; set; }

        public string ScanType { get; set; }

        public string Priority { get; set; }

        public string Status { get; set; }

        public string AIStatus { get; set; }

        public string? FileUrl { get; set; }

        public string? AnnotatedImageUrl { get; set; }

        public DateTime UploadedAt { get; set; }

        public List<ScanDetectionDto> Detections { get; set; }
            = new();
    }
}
