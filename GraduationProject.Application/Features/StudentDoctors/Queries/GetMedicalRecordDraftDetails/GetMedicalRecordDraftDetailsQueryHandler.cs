using GraduationProject.Application.Common.Results;
using GraduationProject.Application.Contracts.Identity;
using GraduationProject.Application.Contracts.Repositories;
using GraduationProject.Application.Features.StudentDoctors.Queries.GetMedicalRecordDraft;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.StudentDoctors.Queries.GetMedicalRecordDraftDetails
{
    public class GetMedicalRecordDraftDetailsQueryHandler
         : IRequestHandler<
             GetMedicalRecordDraftDetailsQuery,
             Result<MedicalRecordDraftResponse>>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly ICurrentUserService currentUserService;

        public GetMedicalRecordDraftDetailsQueryHandler(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService)
        {
            this.unitOfWork = unitOfWork;
            this.currentUserService = currentUserService;
        }

        public async Task<Result<MedicalRecordDraftResponse>> Handle(
            GetMedicalRecordDraftDetailsQuery request,
            CancellationToken cancellationToken)
        {
            if (!currentUserService.IsAuthenticated)
            {
                return Result<MedicalRecordDraftResponse>.Failure(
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
                return Result<MedicalRecordDraftResponse>.Failure(
                    ResultStatus.NotFound,
                    "Student doctor not found");
            }

            var draft = await unitOfWork.MedicalRecords.Query()
                .Include(x => x.Appointment)
                .Where(x =>
                    x.RecordId == request.DraftId &&
                    x.StudentDoctorId == studentDoctor.StudentDoctorId)
                .Select(x => new MedicalRecordDraftResponse
                {
                    Id = x.RecordId,
                    PatientId = x.Appointment.PatientId,    
                    AppointmentId = x.AppointmentId,
                    Title = x.Title,
                    Notes = x.Notes,
                    Diagnosis = x.Diagnosis
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (draft is null)
            {
                return Result<MedicalRecordDraftResponse>.Failure(
                    ResultStatus.NotFound,
                    "Medical record draft not found");
            }

            return Result<MedicalRecordDraftResponse>.Success(draft);
        }
    }

}
