using GraduationProject.Application.Contracts.Services;
using GraduationProject.Data.Models;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace GraduationProject.Infrastructure.Services
{
    public class TreatmentAiService : ITreatmentAiService
    {
        private readonly HttpClient _httpClient;

        public TreatmentAiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<TreatmentResponseDto> AnalyzeAsync(IFormFile file)
        {
            using var content = new MultipartFormDataContent();

            await using var stream = file.OpenReadStream();

            using var fileContent = new StreamContent(stream);

            fileContent.Headers.ContentType =
                new MediaTypeHeaderValue(file.ContentType);

            content.Add(
                fileContent,
                "image",
                file.FileName);

            var response = await _httpClient.PostAsync(
                "api/analyze",
                content);

            var json = await response.Content.ReadAsStringAsync();

            Console.WriteLine(json); 

            if (!response.IsSuccessStatusCode)
                throw new Exception(json);

            var apiResponse =
                JsonSerializer.Deserialize<TreatmentApiResponseDto>(
                    json,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

            if (apiResponse == null ||
                apiResponse.Results == null ||
                !apiResponse.Results.Any())
            {
                throw new Exception("No results returned from AI service.");
            }

            return apiResponse.Results.First().Value;
        }
    }

}
