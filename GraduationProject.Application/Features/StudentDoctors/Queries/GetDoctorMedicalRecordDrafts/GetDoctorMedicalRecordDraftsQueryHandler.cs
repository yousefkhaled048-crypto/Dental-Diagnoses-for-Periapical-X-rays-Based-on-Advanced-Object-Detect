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

namespace GraduationProject.Application.Features.StudentDoctors.Queries.GetDoctorMedicalRecordDrafts
{
    public class GetDoctorMedicalRecordDraftsQueryHandler
         : IRequestHandler<
             GetDoctorMedicalRecordDraftsQuery,
             Result<List<DoctorMedicalRecordDraftResponse>>>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly ICurrentUserService currentUserService;

        public GetDoctorMedicalRecordDraftsQueryHandler(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService)
        {
            this.unitOfWork = unitOfWork;
            this.currentUserService = currentUserService;
        }

        public async Task<Result<List<DoctorMedicalRecordDraftResponse>>> Handle(
            GetDoctorMedicalRecordDraftsQuery request,
            CancellationToken cancellationToken)
        {
            if (!currentUserService.IsAuthenticated)
            {
                return Result<List<DoctorMedicalRecordDraftResponse>>
                    .Failure(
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
                return Result<List<DoctorMedicalRecordDraftResponse>>
                    .Failure(
                        ResultStatus.NotFound,
                        "Doctor not found");
            }

            var drafts = await unitOfWork.MedicalRecords.Query()
                .Include(x => x.StudentDoctor)
                .ThenInclude(c => c.User)
                .Where(x => x.DoctorId == doctor.DoctorId)
                .Select(x => new DoctorMedicalRecordDraftResponse
                {
                    DraftId = x.RecordId,
                    AppointmentId = x.AppointmentId,

                    Title = x.Title,
                    Notes = x.Notes,
                    Diagnosis = x.Diagnosis,

                    StudentDoctorId = x.StudentDoctorId,
                    StudentName = x.StudentDoctor!.User.FullName,
                    Email = x.StudentDoctor.User.Email!
                })
                .ToListAsync(cancellationToken);

            return Result<List<DoctorMedicalRecordDraftResponse>>
                .Success(drafts);
        }
    }
}
