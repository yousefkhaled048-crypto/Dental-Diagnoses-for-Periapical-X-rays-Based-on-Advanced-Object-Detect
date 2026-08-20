using GraduationProject.Application.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Scans.Queries.GetScanReview
{
    public class GetScanReviewQuery
     : IRequest<Result<ScanReviewDetailsDto>>
    {
        public int ScanId { get; set; }

        public GetScanReviewQuery(int scanId)
        {
            ScanId = scanId;
        }
    }
    public class ScanReviewDetailsDto
    {
        public int ScanId { get; set; }
        public int PatientId { get; set; }
        public string PatientImage { get; set; } = null!;
        public string PatientName { get; set; } = null!;

        public string DoctorName { get; set; } = null!;

        public string Finding { get; set; } = null!;

        public string Diagnosis { get; set; } = null!;

        public string? Notes { get; set; }

        public string? Recommendations { get; set; }

        public DateTime ReviewDate { get; set; }
    }
}
