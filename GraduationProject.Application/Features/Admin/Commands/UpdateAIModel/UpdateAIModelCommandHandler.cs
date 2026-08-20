using GraduationProject.Application.Common.Results;
using GraduationProject.Application.Contracts.Repositories;
using GraduationProject.Data.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Admin.Commands.UpdateAIModel
{
    public class UpdateAIModelCommandHandler
     : IRequestHandler<UpdateAIModelCommand, Result<string>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateAIModelCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<string>> Handle(
            UpdateAIModelCommand request,
            CancellationToken cancellationToken)
        {
            var model = await _unitOfWork.AIModels
                .Query()
                .Include(x => x.TrainingDetails)
                .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

            if (model == null)
                return Result<string>.Failure(ResultStatus.NotFound,"AI Model not found");

          
            model.Name = request.Name;
            model.Description = request.Description;
            model.DeployedDate = request.DeployedDate;
            model.Type = request.Type;
            model.Accuracy = request.Accuracy;
            model.Precision = request.Precision;
            model.Recall = request.Recall;
            model.F1Score = request.F1Score;

         
            if (model.TrainingDetails == null)
            {
                model.TrainingDetails = new AIModelTrainingDetails
                {
                    AIModelId = model.Id
                };
            }

            model.TrainingDetails.DatasetName = request.DatasetName;
            model.TrainingDetails.TotalImages = request.TotalImages;
            model.TrainingDetails.Epochs = request.Epochs;
            model.TrainingDetails.BatchSize = request.BatchSize;
            model.TrainingDetails.LearningRate = request.LearningRate;
            model.TrainingDetails.Optimizer = request.Optimizer;
            model.TrainingDetails.TrainingTime = request.TrainingTime;
            model.TrainingDetails.GPUUsed = request.GPUUsed;

            

            await _unitOfWork.SaveAsync();

            return Result<string>.Success("AIModel Details Updated Suceessfully");
        }
    }
}
