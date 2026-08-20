using GraduationProject.Application.Common.Results;
using MediatR;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Scans.Commands.GenerateTreatmentRecommendation
{
    public class GenerateTreatmentRecommendationCommand
     : IRequest<Result<TreatmentResultDto>>
    {
        public IFormFile File { get; set; } = null!;
    }
    public class TreatmentResultDto
    {
        public Dictionary<string, int> By_Class { get; set; } = new();

        public string? Error { get; set; }

        public string? ImageUrl { get; set; }

        public string? Report { get; set; }

        public int Total { get; set; }
    }
}
