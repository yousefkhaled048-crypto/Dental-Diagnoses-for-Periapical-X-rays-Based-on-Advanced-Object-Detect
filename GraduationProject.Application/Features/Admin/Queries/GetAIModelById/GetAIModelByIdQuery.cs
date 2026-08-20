using GraduationProject.Application.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Admin.Queries.GetAIModelById
{
    public record GetAIModelByIdQuery(int Id)
     : IRequest<Result<AIModelDetailsDto>>;
    public class AIModelDetailsDto
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public DateTime DeployedDate { get; set; }

        public string Type { get; set; }

        public decimal Accuracy { get; set; }

        public decimal Precision { get; set; }

        public decimal Recall { get; set; }

        public decimal F1Score { get; set; }

        public TrainingDetailsDto TrainingDetails { get; set; }
    }
    public class TrainingDetailsDto
    {
        public string DatasetName { get; set; }

        public int TotalImages { get; set; }

        public int Epochs { get; set; }

        public int BatchSize { get; set; }

        public decimal LearningRate { get; set; }

        public string Optimizer { get; set; }

        public string TrainingTime { get; set; }

        public string GPUUsed { get; set; }
    }
}
