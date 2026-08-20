using GraduationProject.Application.Common.Results;
using GraduationProject.Application.Contracts.Identity;
using GraduationProject.Application.Contracts.Repositories;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.StudentDoctors.Commands.UpdateMedicalRecordDraft
{
    public class UpdateMedicalRecordDraftCommandHandler
        : IRequestHandler<
            UpdateMedicalRecordDraftCommand,
            Result<string>>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly ICurrentUserService currentUserService;

        public UpdateMedicalRecordDraftCommandHandler(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService)
        {
            this.unitOfWork = unitOfWork;
            this.currentUserService = currentUserService;
        }

        public async Task<Result<string>> Handle(
            UpdateMedicalRecordDraftCommand request,
            CancellationToken cancellationToken)
        {
            if (!currentUserService.IsAuthenticated)
            {
                return Result<string>.Failure(
                    ResultStatus.Unauthorized,
                    "User is not authenticated");
            }

            var userId = currentUserService.UserId;

            var studentDoctor = await unitOfWork.StudentDoctors.Query()
                .FirstOrDefaultAsync(
                    x => x.UserId == userId,
                    cancellationToken);

            if (studentDoctor is null)
            {
                return Result<string>.Failure(
                    ResultStatus.NotFound,
                    "Student doctor not found");
            }

            var draft = await unitOfWork.MedicalRecords.Query()
                .FirstOrDefaultAsync(
                    x =>
                        x.RecordId == request.DraftId &&
                        x.StudentDoctorId == studentDoctor.StudentDoctorId,
                    cancellationToken);

            if (draft is null)
            {
                return Result<string>.Failure(
                    ResultStatus.NotFound,
                    "Medical record draft not found");
            }

            draft.Title = request.Title;
            draft.Notes = request.Notes;
            draft.Diagnosis = request.Diagnosis;

         

            await unitOfWork.SaveAsync();

            return Result<string>.Success(
                "Medical record draft updated successfully");
        }
    }
}
