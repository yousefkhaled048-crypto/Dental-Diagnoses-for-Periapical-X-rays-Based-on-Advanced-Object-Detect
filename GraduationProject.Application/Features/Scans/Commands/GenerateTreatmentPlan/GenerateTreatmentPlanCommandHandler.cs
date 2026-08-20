using GraduationProject.Application.Common.Results;
using GraduationProject.Application.Contracts.Repositories;
using GraduationProject.Application.Contracts.Services;
using GraduationProject.Data.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Scans.Commands.GenerateTreatmentPlan
{
    //public class GenerateTreatmentPlanCommandHandler
    //   : IRequestHandler<
    //       GenerateTreatmentPlanCommand,
    //       Result<TreatmentPlanResponseDto>>
    //{
    //    private readonly IUnitOfWork unitOfWork;
    //    private readonly IAiService aiService;

    //    public GenerateTreatmentPlanCommandHandler(
    //        IUnitOfWork unitOfWork,
    //        IAiService aiService)
    //    {
    //        this.unitOfWork = unitOfWork;
    //        this.aiService = aiService;
    //    }

    //    public async Task<Result<TreatmentPlanResponseDto>> Handle(
    //        GenerateTreatmentPlanCommand request,
    //        CancellationToken cancellationToken)
    //    {
    //        var scan = await unitOfWork.Scans.Query()
    //            .Include(x => x.Detections)
    //            .Include(x => x.TreatmentRecommendations)
    //            .FirstOrDefaultAsync(
    //                x => x.Id == request.ScanId,
    //                cancellationToken);

    //        if (scan == null)
    //        {
    //            return Result<TreatmentPlanResponseDto>.Failure(
    //                ResultStatus.NotFound,
    //                "Scan not found");
    //        }

    //        if (!scan.Detections.Any())
    //        {
    //            return Result<TreatmentPlanResponseDto>.Failure(
    //                ResultStatus.Failure,
    //                "No detections found for this scan");
    //        }

    //        var treatmentPlan =
    //            await aiService.GenerateTreatmentPlanAsync(
    //                scan.Detections.ToList());

    //        foreach (var item in treatmentPlan.Recommendations)
    //        {
    //            var recommendationText =
    //                $"Finding: {item.Finding}\n" +
    //                $"Severity: {item.Severity}\n" +
    //                $"Treatment: {item.Treatment}\n" +
    //                $"Specialist: {item.Specialist}";

    //            await unitOfWork.TreatmentRecommendations.AddAsync(
    //                new TreatmentRecommendation
    //                {
    //                    ScanId = scan.Id,
    //                    Recommendation = recommendationText
    //                });
    //        }

    //        await unitOfWork.SaveAsync();

    //        return Result<TreatmentPlanResponseDto>
    //            .Success(treatmentPlan);
    //    }
    //}
}

