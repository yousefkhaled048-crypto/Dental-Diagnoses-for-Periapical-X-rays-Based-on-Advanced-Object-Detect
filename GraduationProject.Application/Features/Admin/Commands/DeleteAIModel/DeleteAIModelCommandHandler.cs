using GraduationProject.Application.Common.Results;
using GraduationProject.Application.Contracts.Repositories;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Admin.Commands.DeleteAIModel
{
    public class DeleteAIModelCommandHandler
      : IRequestHandler<DeleteAIModelCommand, Result<string>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteAIModelCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<string>> Handle(
            DeleteAIModelCommand request,
            CancellationToken cancellationToken)
        {
            var model = await _unitOfWork.AIModels
                .Query()
                .Include(x => x.TrainingDetails)
                .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

            if (model == null)
                return Result<string>.Failure(ResultStatus.NotFound,"AI Model not found");

         
            if (model.TrainingDetails != null)
            {
                _unitOfWork.AIModelTrainings.Delete(model.TrainingDetails);
            }

         
            _unitOfWork.AIModels.Delete(model);

            await _unitOfWork.SaveAsync();

          return Result<string>.Success("AI Model deleted successfully");
        }
    }
}
