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
    public record AnalyzePatientSymptomsCommand(
    SymptomAnalysisRequest Request)
    : IRequest<Result<SymptomAnalysisResponse>>;
}
