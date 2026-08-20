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

namespace GraduationProject.Application.Features.StudentDoctors.Queries.GetPendingMedicalRecordsForDoctor
{
    public class GetPendingMedicalRecordsForDoctorQueryHandler
       : IRequestHandler<GetPendingMedicalRecordsForDoctorQuery,
           Result<List<MedicalRecordReviewDto>>>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly ICurrentUserService currentUserService;

        public GetPendingMedicalRecordsForDoctorQueryHandler(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService)
        {
            this.unitOfWork = unitOfWork;
            this.currentUserService = currentUserService;
        }

        public async Task<Result<List<MedicalRecordReviewDto>>> Handle(
            GetPendingMedicalRecordsForDoctorQuery request,
            CancellationToken cancellationToken)
        {
            if (!currentUserService.IsAuthenticated)
            {
                return Result<List<MedicalRecordReviewDto>>.Failure(
                    ResultStatus.Unauthorized,
                    "User is not authenticated");
            }

            var userId = currentUserService.UserId;

           
            var doctor = await unitOfWork.Doctors.Query()
                .FirstOrDefaultAsync(x => x.UserId == userId, cancellationToken);

            if (doctor is null)
            {
                return Result<List<MedicalRecordReviewDto>>.Failure(
                    ResultStatus.NotFound,
                    "Doctor not found");
            }

            
            var records = await unitOfWork.MedicalRecords.Query()
                .Include(x => x.Appointment)
                    .ThenInclude(x => x.Patient)
                        .ThenInclude(x => x.User)
                .Include(x => x.StudentDoctor)
                    .ThenInclude(x => x.User)
                .Where(x =>
                    x.DoctorId == doctor.DoctorId &&
                    x.Status == MedicalRecordStatus.PendingReview)
                .OrderByDescending(x => x.RecordId)
                .Select(x => new MedicalRecordReviewDto
                {
                    RecordId = x.RecordId,
                    Title = x.Title,
                    Diagnosis = x.Diagnosis,
                    Notes = x.Notes,
                    Status = x.Status.ToString(),
                    PatientName = x.Appointment.Patient.User.FullName,
                    StudentDoctorName = x.StudentDoctor.User.FullName,
                    VisitDate = x.VisitDate.ToDateTime(TimeOnly.MinValue),
                    SubmittedAt = x.ReviewedAt
                })
                .ToListAsync(cancellationToken);

            return Result<List<MedicalRecordReviewDto>>.Success(records);
        }
    }
}
