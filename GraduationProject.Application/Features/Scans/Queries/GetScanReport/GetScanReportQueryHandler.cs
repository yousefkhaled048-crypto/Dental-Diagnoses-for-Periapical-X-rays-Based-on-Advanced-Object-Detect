using GraduationProject.Application.Common.Results;
using GraduationProject.Application.Contracts.Repositories;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Scans.Queries.GetScanReport
{
    public class GetScanReportQueryHandler
     : IRequestHandler<GetScanReportQuery, Result<AIReportDto>>
    {
        private readonly IUnitOfWork unitOfWork;

        public GetScanReportQueryHandler(IUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }

        public async Task<Result<AIReportDto>> Handle(
            GetScanReportQuery request,
            CancellationToken cancellationToken)
        {
            var detections = await unitOfWork.ScanDetections.Query()
                .Where(x => x.ScanId == request.Id)
                .ToListAsync(cancellationToken);

            var grouped = detections
                .GroupBy(x => x.ClassName)
                .Select(g => new AIClassReportDto
                {
                    ClassName = g.Key,
                    Count = g.Count()
                })
                .ToList();
            var dto = new AIReportDto
            {
                TotalDetections = detections.Count,
                Findings = grouped
            };

           return Result<AIReportDto>.Success(dto);
        }
    }
}
