using GraduationProject.Application.Common.Results;
using GraduationProject.Application.Contracts.Services;
using MediatR;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Scans.Commands.GenerateTreatmentRecommendation
{
    public class GenerateTreatmentRecommendationCommandHandler
     : IRequestHandler<
         GenerateTreatmentRecommendationCommand,
         Result<TreatmentResultDto>>
    {
        private readonly ITreatmentAiService treatmentAiService;
        private readonly IHttpContextAccessor httpContextAccessor;

        public GenerateTreatmentRecommendationCommandHandler(
            ITreatmentAiService treatmentAiService,
            IHttpContextAccessor httpContextAccessor)
        {
            this.treatmentAiService = treatmentAiService;
            this.httpContextAccessor = httpContextAccessor;
        }

        public async Task<Result<TreatmentResultDto>> Handle(
            GenerateTreatmentRecommendationCommand request,
            CancellationToken cancellationToken)
        {
            if (request.File == null || request.File.Length == 0)
            {
                return Result<TreatmentResultDto>.Failure(
                    ResultStatus.Failure,
                    "Image is required");
            }

            var result =
                await treatmentAiService.AnalyzeAsync(request.File);

            string? imageUrl = null;

            if (!string.IsNullOrWhiteSpace(result.Image_B64))
            {
                var relativePath = await SaveBase64ImageAsync(
                    result.Image_B64,
                    "Treatment");

                imageUrl =
                    $"{httpContextAccessor.HttpContext!.Request.Scheme}://" +
                    $"{httpContextAccessor.HttpContext!.Request.Host}" +
                    $"{relativePath}";
            }

            return Result<TreatmentResultDto>.Success(
                new TreatmentResultDto
                {
                    By_Class = result.By_Class,
                    Error = result.Error,
                    Report = result.Report,
                    Total = result.Total,
                    ImageUrl = imageUrl
                });
        }

        private async Task<string?> SaveBase64ImageAsync(
            string? base64Image,
            string folderName = "Treatment")
        {
            if (string.IsNullOrWhiteSpace(base64Image))
                return null;

            if (base64Image.Contains(","))
                base64Image = base64Image.Split(',')[1];

            var bytes = Convert.FromBase64String(base64Image);

            var fileName = $"{Guid.NewGuid()}.jpg";

            var folderPath = Path.Combine(
                Directory.GetCurrentDirectory(),
                "wwwroot",
                "uploads",
                folderName);

            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            var fullPath = Path.Combine(folderPath, fileName);

            await File.WriteAllBytesAsync(fullPath, bytes);

            return $"/uploads/{folderName}/{fileName}";
        }
    }
}
