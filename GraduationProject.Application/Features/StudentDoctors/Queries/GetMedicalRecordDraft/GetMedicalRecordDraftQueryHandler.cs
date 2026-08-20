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

namespace GraduationProject.Application.Features.StudentDoctors.Queries.GetMedicalRecordDraft
{
    public class GetMedicalRecordDraftsQueryHandler
        : IRequestHandler<
            GetMedicalRecordDraftsQuery,
            Result<List<MedicalRecordDraftResponse>>>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly ICurrentUserService currentUserService;

        public GetMedicalRecordDraftsQueryHandler(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService)
        {
            this.unitOfWork = unitOfWork;
            this.currentUserService = currentUserService;
        }

        public async Task<Result<List<MedicalRecordDraftResponse>>> Handle(
            GetMedicalRecordDraftsQuery request,
            CancellationToken cancellationToken)
        {
            if (!currentUserService.IsAuthenticated)
            {
                return Result<List<MedicalRecordDraftResponse>>.Failure(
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
                return Result<List<MedicalRecordDraftResponse>>.Failure(
                    ResultStatus.NotFound,
                    "Student doctor not found");
            }

            var drafts = await unitOfWork.MedicalRecords.Query()
                .Include(x => x.Appointment)
                .Where(
                    x => x.StudentDoctorId == studentDoctor.StudentDoctorId)
                .Select(x => new MedicalRecordDraftResponse
                {
                    Id = x.RecordId,
                    PatientId = x.Appointment.PatientId,
                    AppointmentId = x.AppointmentId,
                    Title = x.Title,
                    Notes = x.Notes,
                    Diagnosis = x.Diagnosis
                })
                .ToListAsync(cancellationToken);

            return Result<List<MedicalRecordDraftResponse>>
                .Success(drafts);
        }
    }
}
