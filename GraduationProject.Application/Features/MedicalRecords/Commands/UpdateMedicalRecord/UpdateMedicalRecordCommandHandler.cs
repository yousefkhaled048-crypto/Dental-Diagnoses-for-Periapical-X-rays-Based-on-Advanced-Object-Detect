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

namespace GraduationProject.Application.Features.MedicalRecords.Commands.UpdateMedicalRecord
{
    public class UpdateMedicalRecordCommandHandler
     : IRequestHandler<UpdateMedicalRecordCommand, Result<string>>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly ICurrentUserService currentUserService;

        public UpdateMedicalRecordCommandHandler(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService)
        {
            this.unitOfWork = unitOfWork;
            this.currentUserService = currentUserService;
        }

        public async Task<Result<string>> Handle(
            UpdateMedicalRecordCommand request,
            CancellationToken cancellationToken)
        {
            if (!currentUserService.IsAuthenticated)
                return Result<string>.Failure(ResultStatus.Unauthorized, "Unauthorized access");

            var userId = currentUserService.UserId;

            var doctor = await unitOfWork.Doctors.Query()
                .FirstOrDefaultAsync(x => x.UserId == userId, cancellationToken);


            if (doctor is null )
                return Result<string>.Failure(ResultStatus.Unauthorized, "Unauthorized access");

          

            var medicalRecord = await unitOfWork.MedicalRecords.Query()
                .FirstOrDefaultAsync(x => x.RecordId == request.RecordId, cancellationToken);

            if (medicalRecord is null)
                return Result<string>.Failure(ResultStatus.NotFound, "Medical record not found");

            if (medicalRecord.DoctorId != doctor.DoctorId)
                return Result<string>.Failure(ResultStatus.Unauthorized, "You are not allowed to edit this record");

           
           
           
            medicalRecord.Title = request.Title;
            medicalRecord.Diagnosis = request.Diagnosis;
            medicalRecord.Notes = request.Notes;

            unitOfWork.MedicalRecords.Update(medicalRecord);
            await unitOfWork.SaveAsync();

            return Result<string>.Success("Medical record updated successfully");
        }
    }
}
