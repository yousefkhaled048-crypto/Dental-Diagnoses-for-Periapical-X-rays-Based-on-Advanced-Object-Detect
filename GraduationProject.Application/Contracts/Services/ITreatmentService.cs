using GraduationProject.Data.Models;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace GraduationProject.Application.Contracts.Services
{
    public class TreatmentApiResponseDto
    {
        [JsonPropertyName("results")]
        public Dictionary<string, TreatmentResponseDto> Results { get; set; }
            = new();
    }
    public class TreatmentResponseDto
    {
        [JsonPropertyName("by_class")]
        public Dictionary<string, int> By_Class { get; set; } = new();

        [JsonPropertyName("error")]
        public string? Error { get; set; }

        [JsonPropertyName("image_b64")]
        public string? Image_B64 { get; set; }

        [JsonPropertyName("report")]
        public string? Report { get; set; }

        [JsonPropertyName("total")]
        public int Total { get; set; }
    }
    public interface ITreatmentAiService
    {
        Task<TreatmentResponseDto> AnalyzeAsync(IFormFile file);
    }
}
