using GraduationProject.Application.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Scans.Queries.GetScanReport
{

    public class GetScanReportQuery : IRequest<Result<AIReportDto>>
    {
        public int Id { get; set; }

        public GetScanReportQuery(int id)
        {
            Id = id;
        }
    }
    public class AIReportDto
    {
        public int TotalDetections { get; set; }

        public List<AIClassReportDto> Findings { get; set; } = new();
    }

    public class AIClassReportDto
    {
        public string ClassName { get; set; } = null!;
        public int Count { get; set; }
    }

}
