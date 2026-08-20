using GraduationProject.Application.Common.Results;
using GraduationProject.Application.Contracts.Repositories;
using GraduationProject.Data.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Admin.Commands.CreateAIModel
{
    public class CreateAIModelCommandHandler
     : IRequestHandler<CreateAIModelCommand, Result<string>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateAIModelCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<string>> Handle(
            CreateAIModelCommand request,
            CancellationToken cancellationToken)
        {
            var model = new AIModel
            {
                Name = request.Name,
                Description = request.Description,
                DeployedDate = request.DeployedDate,
                Type = request.Type,
                Accuracy = request.Accuracy,
                Precision = request.Precision,
                Recall = request.Recall,
                F1Score = request.F1Score
            };

            await _unitOfWork.AIModels.AddAsync(model);
            await _unitOfWork.SaveAsync();

            var trainingDetails = new AIModelTrainingDetails
            {
                AIModelId = model.Id,
                DatasetName = request.DatasetName,
                TotalImages = request.TotalImages,
                Epochs = request.Epochs,
                BatchSize = request.BatchSize,
                LearningRate = request.LearningRate,
                Optimizer = request.Optimizer,
                TrainingTime = request.TrainingTime,
                GPUUsed = request.GPUUsed
            };

            await _unitOfWork.AIModelTrainings.AddAsync(trainingDetails);
            await _unitOfWork.SaveAsync();
return Result<string>.Success("AI model created successfully");
        }
    }
}
