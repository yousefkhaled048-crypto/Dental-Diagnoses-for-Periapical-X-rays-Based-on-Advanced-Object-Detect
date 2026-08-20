using GraduationProject.Application.Common.Results;
using GraduationProject.Application.Contracts.Repositories;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Admin.Queries.GetAIModelById
{
    public class GetAIModelByIdQueryHandler
     : IRequestHandler<GetAIModelByIdQuery, Result<AIModelDetailsDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetAIModelByIdQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<AIModelDetailsDto>> Handle(
            GetAIModelByIdQuery request,
            CancellationToken cancellationToken)
        {
            var model = await _unitOfWork.AIModels
                .Query()
                .Include(x => x.TrainingDetails)
                .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

            if (model == null)
                return Result<AIModelDetailsDto>.Failure(ResultStatus.NotFound,"Model not found");

            var result = new AIModelDetailsDto
            {
                Id = model.Id,
                Name = model.Name,
                Description = model.Description,
                DeployedDate = model.DeployedDate,
                Type = model.Type,
                Accuracy = model.Accuracy,
                Precision = model.Precision,
                Recall = model.Recall,
                F1Score = model.F1Score,

                TrainingDetails = new TrainingDetailsDto
                {
                    DatasetName = model.TrainingDetails.DatasetName,
                    TotalImages = model.TrainingDetails.TotalImages,
                    Epochs = model.TrainingDetails.Epochs,
                    BatchSize = model.TrainingDetails.BatchSize,
                    LearningRate = model.TrainingDetails.LearningRate,
                    Optimizer = model.TrainingDetails.Optimizer,
                    TrainingTime = model.TrainingDetails.TrainingTime,
                    GPUUsed = model.TrainingDetails.GPUUsed
                }
            };

            return Result<AIModelDetailsDto>.Success(result);
        }
    }
}
