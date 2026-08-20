using GraduationProject.Application.Common.Results;
using GraduationProject.Application.Contracts.Identity;
using GraduationProject.Application.Contracts.Repositories;
using GraduationProject.Data.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.StudentDoctors.Commands.SubmitMedicalRecord
{
    public class SubmitMedicalRecordCommandHandler
           : IRequestHandler<SubmitMedicalRecordCommand, Result<string>>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly ICurrentUserService currentUserService;

        public SubmitMedicalRecordCommandHandler(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService)
        {
            this.unitOfWork = unitOfWork;
            this.currentUserService = currentUserService;
        }

        public async Task<Result<string>> Handle(
            SubmitMedicalRecordCommand request,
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
                .FirstOrDefaultAsync(x => x.UserId == userId, cancellationToken);

            if (studentDoctor is null)
            {
                return Result<string>.Failure(
                    ResultStatus.NotFound,
                    "Student doctor not found");
            }

            var record = await unitOfWork.MedicalRecords.Query()
                .FirstOrDefaultAsync(x => x.RecordId == request.Id, cancellationToken);

            if (record is null)
            {
                return Result<string>.Failure(
                    ResultStatus.NotFound,
                    "Medical record not found");
            }

          
            if (record.StudentDoctorId != studentDoctor.StudentDoctorId)
            {
                return Result<string>.Failure(
                    ResultStatus.Failure,
                    "You are not allowed to submit this record");
            }

          
            if (record.Status != MedicalRecordStatus.Draft)
            {
                return Result<string>.Failure(
                    ResultStatus.Failure,
                    "Only draft records can be submitted");
            }

          
            record.Status = MedicalRecordStatus.PendingReview;

            await unitOfWork.SaveAsync();

            return Result<string>.Success("Record submitted for review");
        }
    }
}
