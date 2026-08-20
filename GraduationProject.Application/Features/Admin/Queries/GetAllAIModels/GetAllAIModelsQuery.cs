using GraduationProject.Application.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Admin.Queries.GetAllAIModels
{
    public record GetAllAIModelsQuery()
    : IRequest<Result<List<AIModelDto>>>;
    public class AIModelDto
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string Type { get; set; }

        public decimal Accuracy { get; set; }

        public decimal F1Score { get; set; }

        public DateTime DeployedDate { get; set; }
    }
}
