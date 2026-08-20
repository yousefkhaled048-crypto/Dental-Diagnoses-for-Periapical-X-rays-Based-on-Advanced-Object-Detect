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

namespace GraduationProject.Application.Features.StudentDoctors.Commands.ApprovePrescription
{
    public class ApprovePrescriptionCommandHandler
     : IRequestHandler<ApprovePrescriptionCommand, Result<string>>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly ICurrentUserService currentUserService;
        private readonly INotificationService notificationService;

        public ApprovePrescriptionCommandHandler(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService,
            INotificationService notificationService)
        {
            this.unitOfWork = unitOfWork;
            this.currentUserService = currentUserService;
            this.notificationService = notificationService;
        }

        public async Task<Result<string>> Handle(
            ApprovePrescriptionCommand request,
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
                .FirstOrDefaultAsync(
                    x => x.UserId == userId,
                    cancellationToken);

            if (doctor is null)
            {
                return Result<string>.Failure(
                    ResultStatus.NotFound,
                    "Doctor not found");
            }

            var prescription = await unitOfWork.Prescriptions.Query()
                .Include(x => x.StudentDoctor)
                .ThenInclude(c => c.User)
                .FirstOrDefaultAsync(
                    x =>
                        x.Id == request.PrescriptionId &&
                        x.DoctorId == doctor.DoctorId,
                    cancellationToken);

            if (prescription is null)
            {
                return Result<string>.Failure(
                    ResultStatus.NotFound,
                    "Prescription not found");
            }

            if (prescription.Status != PrescriptionStatus.PendingApproval)
            {
                return Result<string>.Failure(
                    ResultStatus.Failure,
                    "Prescription already reviewed");
            }

            prescription.Status = PrescriptionStatus.Approved;

            prescription.ReviewedAt = DateOnly.FromDateTime(DateTime.UtcNow);

         

            unitOfWork.Prescriptions.Update(prescription);

            await unitOfWork.SaveAsync();


            if (prescription.StudentDoctor is not null)
            {
                await notificationService.SendToUserAsync(
                    prescription.StudentDoctor.UserId,
                    "Prescription Approved",
                    $"Your prescription #{prescription.Id} has been approved by Dr. {doctor.FullName}.",
                    NotificationType.Success);
            }

            return Result<string>.Success(
                "Prescription approved successfully");
        }
    }

}
