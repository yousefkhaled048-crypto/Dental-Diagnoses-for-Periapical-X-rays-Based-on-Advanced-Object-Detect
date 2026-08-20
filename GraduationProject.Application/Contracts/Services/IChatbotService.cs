using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Contracts.Services
{
    public interface IChatbotService
    {
        Task<SymptomAnalysisResponse> AnalyzeSymptomsAsync(
            SymptomAnalysisRequest request,
            CancellationToken cancellationToken = default);
    }
    public class SymptomAnalysisRequest
    {
        public bool HasPain { get; set; }
        public string? PainLocation { get; set; }
        public string? PainType { get; set; }
        public int PainIntensity { get; set; }
        public string? PainDuration { get; set; }
        public List<string> PainTriggers { get; set; } = [];
        public bool HasSwelling { get; set; }
        public string? SwellingSeverity { get; set; }
        public bool HasFever { get; set; }
        public bool DifficultyOpening { get; set; }
        public bool HasTrauma { get; set; }
        public bool HasBrokenTooth { get; set; }
        public bool PreviousRootCanal { get; set; }
        public string? LastVisit { get; set; }
        public bool RecentExtraction { get; set; }
    }
    public class SymptomAnalysisResponse
    {
        public int Score { get; set; }
        public string RiskLevel { get; set; } = string.Empty;
        public string Recommendation { get; set; } = string.Empty;
        public bool XrayRecommended { get; set; }

        public List<List<object>> Factors { get; set; } = [];
        public List<string> HomeCare { get; set; } = [];
    }
}
