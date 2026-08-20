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
    public interface IAiService
    {
        //Task<TreatmentResponseDto>
        // GetTreatmentRecommendationsAsync(
        //     List<ScanDetection> detections);
        Task<AIResponseDto> PredictAsync(IFormFile file);

        //Task<byte[]> GetAnnotatedImageAsync(string imagePath);
    }
    public class AIResponseDto
    {
        [JsonPropertyName("results")]
        public List<AIResultDto> Results { get; set; } = new();
    }

    public class AIResultDto
    {
        [JsonPropertyName("detections")]
        public List<DetectionDto> Detections { get; set; } = new();

      
        [JsonPropertyName("result_image_b64")]
        public string? Result_Image_B64 { get; set; }
       
    }

    public class DetectionDto
    {
        [JsonPropertyName("class_name")]
        public string ClassName { get; set; } = "";

        [JsonPropertyName("confidence")]
        public double Confidence { get; set; }

        [JsonPropertyName("x1")]
        public double X1 { get; set; }

        [JsonPropertyName("y1")]
        public double Y1 { get; set; }

        [JsonPropertyName("x2")]
        public double X2 { get; set; }

        [JsonPropertyName("y2")]
        public double Y2 { get; set; }
    }








    public class TreatmentRequestDto
    {
        public List<TreatmentDetectionDto> Detections { get; set; }
            = new();
    }

    public class TreatmentDetectionDto
    {
        public string Class_Name { get; set; } = null!;

        public double Confidence { get; set; }

        public double Width { get; set; }

        public double Height { get; set; }
    }


    //public class TreatmentResponseDto
    //{
    //    public string? Patient_File { get; set; }

    //    public int Total_Detections { get; set; }

    //    public List<TreatmentRecommendationDto>
    //        Recommendations
    //    { get; set; } = new();
    //}


    //public class TreatmentRecommendationDto
    //{
    //    public string Finding { get; set; } = null!;

    //    public string Severity { get; set; } = null!;

    //    public string Treatment { get; set; } = null!;

    //    public string Specialist { get; set; } = null!;

    //    public string Confidence { get; set; } = null!;
    //}

}
