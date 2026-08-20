using GraduationProject.Application.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Admin.Commands.CreateAIModel
{
    public record CreateAIModelCommand(
     string Name,
     string Description,
     DateTime DeployedDate,
     string Type,
     decimal Accuracy,
     decimal Precision,
     decimal Recall,
     decimal F1Score,
     string DatasetName,
     int TotalImages,
     int Epochs,
     int BatchSize,
     decimal LearningRate,
     string Optimizer,
     string TrainingTime,
     string GPUUsed
 ) : IRequest<Result<string>>;
}
