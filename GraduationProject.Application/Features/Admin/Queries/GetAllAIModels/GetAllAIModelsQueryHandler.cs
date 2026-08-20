using GraduationProject.Application.Common.Results;
using GraduationProject.Application.Contracts.Repositories;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Admin.Queries.GetAllAIModels
{
    public class GetAllAIModelsQueryHandler
    : IRequestHandler<GetAllAIModelsQuery, Result<List<AIModelDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetAllAIModelsQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<List<AIModelDto>>> Handle(
            GetAllAIModelsQuery request,
            CancellationToken cancellationToken)
        {
            var models = await _unitOfWork.AIModels
                .Query()
                .Select(x => new AIModelDto
                {
                    Id = x.Id,
                    Name = x.Name,
                    Type = x.Type,
                    Accuracy = x.Accuracy,
                    F1Score = x.F1Score,
                    DeployedDate = x.DeployedDate
                })
                .ToListAsync(cancellationToken);

            return Result<List<AIModelDto>>.Success(models);
        }
    }
}
