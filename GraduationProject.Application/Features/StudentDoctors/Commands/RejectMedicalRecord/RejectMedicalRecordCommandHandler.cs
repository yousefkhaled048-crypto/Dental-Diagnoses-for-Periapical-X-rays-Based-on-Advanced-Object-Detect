using GraduationProject.Application.Common.Results;
using GraduationProject.Application.Contracts.Identity;
using GraduationProject.Application.Contracts.Repositories;
using GraduationProject.Application.Contracts.Services;
using GraduationProject.Data.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.StudentDoctors.Commands.RejectMedicalRecord
{
    public class RejectMedicalRecordCommandHandler
        : IRequestHandler<RejectMedicalRecordCommand, Result<string>>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly ICurrentUserService currentUserService;
        private readonly INotificationService notificationService;

        public RejectMedicalRecordCommandHandler(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService,
            INotificationService notificationService)
        {
            this.unitOfWork = unitOfWork;
            this.currentUserService = currentUserService;
            this.notificationService = notificationService;
        }

        public async Task<Result<string>> Handle(
            RejectMedicalRecordCommand request,
            CancellationToken cancellationToken)
        {
            if (!currentUserService.IsAuthenticated)
            {
                return Result<string>.Failure(
                    ResultStatus.Unauthorized,
                    "User is not authenticated");
            }

            var userId = currentUserService.UserId;

            var doctor = await unitOfWork.Doctors.Query()
                .FirstOrDefaultAsync(x => x.UserId == userId, cancellationToken);

            if (doctor is null)
            {
                return Result<string>.Failure(
                    ResultStatus.NotFound,
                    "Doctor not found");
            }

            var record = await unitOfWork.MedicalRecords.Query()
                .FirstOrDefaultAsync(x => x.RecordId == request.Id, cancellationToken);

            if (record is null)
            {
                return Result<string>.Failure(
                    ResultStatus.NotFound,
                    "Medical record not found");
            }
            if(record.DoctorId != doctor.DoctorId)
            {
                return Result<string>.Failure(
                    ResultStatus.Forbidden,
                    "You are not authorized to reject this medical record");
            }
            if (record.Status != MedicalRecordStatus.PendingReview)
            {
                return Result<string>.Failure(
                    ResultStatus.Failure,
                    "Only pending records can be rejected");
            }

            record.Status = MedicalRecordStatus.Rejected;
         
            record.ReviewedAt = DateTime.Now;
            record.Notes = request.Reason;

            await unitOfWork.SaveAsync();
            var student = await unitOfWork.StudentDoctors.Query()
    .FirstOrDefaultAsync(x => x.StudentDoctorId == record.StudentDoctorId, cancellationToken);

            if (student != null)
            {
                await notificationService.SendToUserAsync(
                    student.UserId,
                    "Medical Record Rejected",
                    $"Your medical record was rejected. Reason: {request.Reason}",
                    NotificationType.Warning
                );
            }


            return Result<string>.Success("Medical record rejected");
        }
    }
}
