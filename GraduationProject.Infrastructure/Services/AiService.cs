using GraduationProject.Application.Contracts.Services;
using GraduationProject.Data.Models;
using Microsoft.AspNetCore.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;


public class AiService : IAiService
{
	private readonly HttpClient _httpClient;

	public AiService(HttpClient httpClient)
	{
		_httpClient = httpClient;
		_httpClient.BaseAddress = new Uri("https://0xker-dental-x-ray-detection.hf.space/");
		_httpClient.Timeout = TimeSpan.FromMinutes(3);
	}

	public async Task<AIResponseDto> PredictAsync(IFormFile file)
	{
		using var content = new MultipartFormDataContent();

		await using var stream = file.OpenReadStream();
		using var fileContent = new StreamContent(stream);

		fileContent.Headers.ContentType =
			new MediaTypeHeaderValue(file.ContentType);

		content.Add(fileContent, "image", file.FileName);

		var response = await _httpClient.PostAsync("predict", content);

		var json = await response.Content.ReadAsStringAsync();

		Console.WriteLine(" AI RAW RESPONSE:");
		Console.WriteLine(json);

		if (!response.IsSuccessStatusCode)
			throw new Exception($"AI failed: {json}");

		var result = JsonSerializer.Deserialize<AIResponseDto>(
			json,
			new JsonSerializerOptions
			{
				PropertyNameCaseInsensitive = true
			});

		return result ?? new AIResponseDto();
	}
	public async Task<TreatmentResponseDto>
	GetTreatmentRecommendationsAsync(
		List<ScanDetection> detections)
	{
		var request = new TreatmentRequestDto
		{
			Detections = detections.Select(d =>
				new TreatmentDetectionDto
				{
					Class_Name = d.ClassName,
					Confidence = d.Confidence,
					Width = d.X2 - d.X1,
					Height = d.Y2 - d.Y1
				})
				.ToList()
		};

		var response = await _httpClient.PostAsJsonAsync(
			"api/treatment-plan",
			request);

		var json = await response.Content.ReadAsStringAsync();

		if (!response.IsSuccessStatusCode)
			throw new Exception(json);

		return JsonSerializer.Deserialize<TreatmentResponseDto>(
			json,
			new JsonSerializerOptions
			{
				PropertyNameCaseInsensitive = true
			})!;
	}

}