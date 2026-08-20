using GraduationProject.Application.Common.Results;
using GraduationProject.Application.Contracts.Services;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Scans.Commands.AnalyzePatientSymptoms
{
    public class AnalyzePatientSymptomsCommandHandler
    : IRequestHandler<AnalyzePatientSymptomsCommand,
        Result<SymptomAnalysisResponse>>
    {
        private readonly IChatbotService _chatbotService;

        public AnalyzePatientSymptomsCommandHandler(
            IChatbotService chatbotService)
        {
            _chatbotService = chatbotService;
        }

        public async Task<Result<SymptomAnalysisResponse>> Handle(
            AnalyzePatientSymptomsCommand request,
            CancellationToken cancellationToken)
        {
            var result = await _chatbotService
                .AnalyzeSymptomsAsync(
                    request.Request,
                    cancellationToken);

            return Result<SymptomAnalysisResponse>.Success(result);
        }
    }
}
