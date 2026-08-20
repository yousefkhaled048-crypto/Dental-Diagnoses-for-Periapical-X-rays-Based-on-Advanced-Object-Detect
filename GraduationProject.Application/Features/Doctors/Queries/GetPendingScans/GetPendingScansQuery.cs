using GraduationProject.Application.Common.Results;
//using GraduationProject.Application.Features.Scans.Dtos;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Doctors.Queries.GetPendingScans
{
    public class GetPendingScansQuery
       : IRequest<Result<List<PendingScanDto>>>
    {
    }
    public class PendingScanDto
    {
        public int ScanId { get; set; }
        public int PatientId { get; set; }
        public string PatientName { get; set; } = null!;

        public string ScanType { get; set; } = null!;

        public string Priority { get; set; } = null!;

        public string Status { get; set; } = null!;

        public DateTime UploadedAt { get; set; }

        public string FileUrl { get; set; } = null!;

       
    }
}
