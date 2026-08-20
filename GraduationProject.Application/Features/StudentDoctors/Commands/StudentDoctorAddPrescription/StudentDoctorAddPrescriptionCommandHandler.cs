using GraduationProject.Application.Common.Results;
using GraduationProject.Application.Contracts.Identity;
using GraduationProject.Application.Contracts.Repositories;
using GraduationProject.Application.Contracts.Services;
using GraduationProject.Data.Enums;
using GraduationProject.Data.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.StudentDoctors.Commands.StudentDoctorAddPrescription
{
    public class StudentDoctorAddPrescriptionCommandHandler
      : IRequestHandler<
          StudentDoctorAddPrescriptionCommand,
          Result<string>>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly ICurrentUserService currentUserService;
        private readonly INotificationService notificationService;

        public StudentDoctorAddPrescriptionCommandHandler(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService,
            INotificationService notificationService)
        {
            this.unitOfWork = unitOfWork;
            this.currentUserService = currentUserService;
            this.notificationService = notificationService;
        }

        public async Task<Result<string>> Handle(
            StudentDoctorAddPrescriptionCommand request,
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
                .Include(c => c.Doctor)
                .ThenInclude(c => c.User)
                .FirstOrDefaultAsync(
                    x => x.UserId == userId,
                    cancellationToken);

            if (studentDoctor is null)
            {
                return Result<string>.Failure(
                    ResultStatus.NotFound,
                    "Student doctor not found");
            }

         
            var patientExists = await unitOfWork.Patients.Query()
                .AnyAsync(
                    x => x.PatientId == request.PatientId,
                    cancellationToken);

            if (!patientExists)
            {
                return Result<string>.Failure(
                    ResultStatus.NotFound,
                    "Patient not found");
            }

         
            var isAssigned = await unitOfWork.PatientCaseAssignments.Query()
                .AnyAsync(
                    x =>
                        x.PatientId == request.PatientId &&
                        x.StudentDoctorId == studentDoctor.StudentDoctorId,
                    cancellationToken);

            if (!isAssigned)
            {
                return Result<string>.Failure(
                    ResultStatus.Forbidden,
                    "You are not assigned to this patient");
            }

            var prescription = new Prescription
            {
                PatientId = request.PatientId,
                MedicalRecordId = request.MedicalRecordId,
                DoctorId =(int) studentDoctor.DoctorId!,
                Status = PrescriptionStatus.PendingApproval,

                Diagnosis = request.Diagnosis,
                Notes = request.Notes,
                StudentDoctorId = studentDoctor.StudentDoctorId,
                Date = DateTime.Now,

                Items = request.Items
                    .Select(x => new PrescriptionItem
                    {
                        MedicationName = x.MedicationName,
                        Dosage = x.Dosage,
                        Frequency = x.Frequency,
                        DurationInDays = x.DurationInDays
                    })
                    .ToList()
            };

            await unitOfWork.Prescriptions.AddAsync(prescription);

            await unitOfWork.SaveAsync();

            await notificationService.SendToUserAsync(
    studentDoctor.Doctor!.UserId,
    "Prescription Pending Approval",
    $"A new prescription has been submitted by student doctor and requires your review.",
    NotificationType.Info);
            return Result<string>.Success("Prescription added successfully");
        }
    }
}
