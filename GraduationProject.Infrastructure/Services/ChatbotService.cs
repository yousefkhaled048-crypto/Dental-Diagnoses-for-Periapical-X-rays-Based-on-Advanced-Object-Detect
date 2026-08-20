using GraduationProject.Application.Contracts.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Infrastructure.Services
{
    public class ChatbotService : IChatbotService
    {
        private readonly HttpClient _httpClient;

        public ChatbotService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<SymptomAnalysisResponse> AnalyzeSymptomsAsync(
            SymptomAnalysisRequest request,
            CancellationToken cancellationToken = default)
        {
            var response = await _httpClient.PostAsJsonAsync(
                "/api/analyze-symptoms",
                request,
                cancellationToken);

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<SymptomAnalysisResponse>(
                       cancellationToken: cancellationToken)
                   ?? throw new Exception("Invalid chatbot response");
        }
    }
}
