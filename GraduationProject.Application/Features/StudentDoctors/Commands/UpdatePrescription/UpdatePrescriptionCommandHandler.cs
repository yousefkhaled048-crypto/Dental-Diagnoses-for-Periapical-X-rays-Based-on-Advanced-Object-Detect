using GraduationProject.Application.Common.Results;
using GraduationProject.Application.Contracts.Identity;
using GraduationProject.Application.Contracts.Repositories;
using GraduationProject.Data.Enums;
using GraduationProject.Data.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.StudentDoctors.Commands.UpdatePrescription
{
    public class UpdatePrescriptionCommandHandler
       : IRequestHandler<
           UpdatePrescriptionCommand,
           Result<string>>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly ICurrentUserService currentUserService;

        public UpdatePrescriptionCommandHandler(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService)
        {
            this.unitOfWork = unitOfWork;
            this.currentUserService = currentUserService;
        }

        public async Task<Result<string>> Handle(
            UpdatePrescriptionCommand request,
            CancellationToken cancellationToken)
        {
            if (!currentUserService.IsAuthenticated)
            {
                return Result<string>.Failure(
                    ResultStatus.Unauthorized,
                    "User is not authenticated");
            }

            var studentDoctor = await unitOfWork.StudentDoctors.Query()
                .FirstOrDefaultAsync(
                    x => x.UserId == currentUserService.UserId,
                    cancellationToken);

            if (studentDoctor is null)
            {
                return Result<string>.Failure(
                    ResultStatus.NotFound,
                    "Student doctor not found");
            }

            var prescription = await unitOfWork.Prescriptions.Query()
                .Include(x => x.Items)
                .FirstOrDefaultAsync(
                    x =>
                        x.Id == request.PrescriptionId &&
                        x.StudentDoctorId == studentDoctor.StudentDoctorId,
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
                    "Only pending prescriptions can be updated");
            }

         

            prescription.Notes = request.Notes!;

            prescription.Items.Clear();

            prescription.Items = request.Items
                .Select(x => new PrescriptionItem
                {
                    MedicationName = x.MedicationName,
                    Dosage = x.Dosage,
                    Frequency = x.Frequency,
                    DurationInDays = x.DurationInDays
                }).ToList();

            unitOfWork.Prescriptions.Update(prescription);

            await unitOfWork.SaveAsync();

            return Result<string>.Success(
                "Prescription updated successfully");
        }
    }
}
