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

namespace GraduationProject.Application.Features.Prescriptions.Commands.AddPrescription
{
    public class AddPrescriptionCommandHandler : IRequestHandler<AddPrescriptionCommand, Result<int>>
    {
        private readonly INotificationService notificationService;
        private readonly IUnitOfWork unitOfWork;
        private readonly ICurrentUserService currentUserService;

        public AddPrescriptionCommandHandler(INotificationService notificationService,
            IUnitOfWork unitOfWork,ICurrentUserService currentUserService)
        {
             this.notificationService= notificationService;
            this.notificationService = notificationService;
            this.unitOfWork = unitOfWork;
            this.currentUserService = currentUserService;
        }

   

        public  async Task<Result<int>> Handle(AddPrescriptionCommand request, CancellationToken cancellationToken)
        {
            
            if (!currentUserService.IsAuthenticated)
                return Result<int>.Failure(ResultStatus.Unauthorized, "Unauthorized access");
           

           
            var userId = currentUserService.UserId;

            var doctor = await unitOfWork.Doctors.Query()
                .Include(x => x.User)
                .FirstOrDefaultAsync(x => x.UserId == userId, cancellationToken);

            if (doctor is null)
                return Result<int>.Failure(ResultStatus.NotFound, "Doctor not found");
          

          
            var patient = await unitOfWork.Patients.Query()
                .Include(c => c.User)
                .FirstOrDefaultAsync(x => x.PatientId == request.PatientId, cancellationToken);

            if (patient is null)
                return Result<int>.Failure(ResultStatus.NotFound, "Patient not found");
            //var check = await unitOfWork.Appointments.Query()
            //    .AnyAsync(x =>
            //        x.PatientId == request.PatientId &&
            //        x.DoctorId == doctor.DoctorId &&
            //        x.AppointmentStatus == AppointmentStatus.Completed &&
            //        !x.IsDeleted,
            //        cancellationToken);
            //if(!check)
            //    return Result<int>.Failure(ResultStatus.Forbidden,
            //        "You can only prescribe to patients you have completed appointments with");



            var medicalRecord = await unitOfWork.MedicalRecords.Query()
                .FirstOrDefaultAsync(x => x.RecordId ==
                request.MedicalRecordId, cancellationToken);
            if(medicalRecord is null)
                return Result<int>.Failure(ResultStatus.NotFound, "Medical record not found");

            if (request.Items == null || !request.Items.Any())
                return Result<int>.Failure(ResultStatus.Failure,
                    "Prescription must contain at least one item");
           

           
            var patientAllergies = await unitOfWork.PatientAllergies.Query()
                .Include(x => x.Allergy)
                .Where(x => x.PatientId == request.PatientId)
                .ToListAsync(cancellationToken);

            foreach (var item in request.Items)
            {
                var isAllergic = patientAllergies.Any(a =>
                    a.Allergy.Name.Trim().ToLower() ==
                    item.MedicationName.Trim().ToLower());

                if (isAllergic)
                    return Result<int>.Failure(ResultStatus.Conflict,
                        $"Patient is allergic to {item.MedicationName}");
            }
          

        
            var prescription = new Prescription
            {
                PatientId = request.PatientId,
                DoctorId = doctor.DoctorId,
                    MedicalRecordId = request.MedicalRecordId,
                Date = DateTime.UtcNow,
                Diagnosis = request.Diagnosis,
                Notes = request.Notes,
                Status = PrescriptionStatus.Approved,
                Items = request.Items.Select(item => new PrescriptionItem
                {
                    MedicationName = item.MedicationName,
                    Dosage = item.Dosage,
                    Frequency = item.Frequency,
                    DurationInDays = item.DurationInDays
                }).ToList()
            };
            

          
            await unitOfWork.Prescriptions.AddAsync(prescription);
            await unitOfWork.SaveAsync();


            await notificationService.SendToUserAsync(
                patient.UserId,
                "New Prescription Added",
                $"Dr. {doctor.User.FullName} added a new prescription for you.",
                NotificationType.Prescription
            );
            return Result<int>.Success(prescription.Id);



        }
    }
}
