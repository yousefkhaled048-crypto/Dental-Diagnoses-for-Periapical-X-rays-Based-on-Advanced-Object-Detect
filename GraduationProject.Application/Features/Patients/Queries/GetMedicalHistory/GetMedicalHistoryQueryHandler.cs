using GraduationProject.Application.Common.Results;
using GraduationProject.Application.Contracts.Identity;
using GraduationProject.Application.Contracts.Repositories;
using GraduationProject.Data.Enums;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Patients.Queries.GetMedicalHistory
{
    // && x.Status == MedicalRecordStatus.Approved

    public class GetMedicalHistoryQueryHandler
       : IRequestHandler<
           GetMedicalHistoryQuery,
           Result<List<MedicalHistoryItemDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUserService;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public GetMedicalHistoryQueryHandler(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService,
            IHttpContextAccessor httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _currentUserService = currentUserService;
            this._httpContextAccessor = httpContextAccessor;
        }

        public async Task<Result<List<MedicalHistoryItemDto>>> Handle(
            GetMedicalHistoryQuery request,
            CancellationToken cancellationToken)
        {
            if (!_currentUserService.IsAuthenticated)
            {
                return Result<List<MedicalHistoryItemDto>>.Failure(
                    ResultStatus.Unauthorized,
                    "Unauthorized");
            }

            var userId = _currentUserService.UserId;

            var patient = await _unitOfWork.Patients.Query()
                .FirstOrDefaultAsync(
                    x => x.UserId == userId,
                    cancellationToken);

            if (patient is null)
            {
                return Result<List<MedicalHistoryItemDto>>.Failure(
                    ResultStatus.NotFound,
                    "Patient not found");
            }

            var history = await _unitOfWork.MedicalRecords.Query()
                .Include(x => x.Doctor)
                    .ThenInclude(d => d.User)

                .Include(x => x.Attachments)

                .Include(x => x.Appointment)

                .Where(x =>
                    x.Appointment.PatientId == patient.PatientId )

                .OrderByDescending(x => x.VisitDate)

                .Select(x => new MedicalHistoryItemDto
                {
                    AppointmentId = x.AppointmentId,

                    Title = x.Title,

                    DoctorName =
                        "Dr. " +
                        x.Doctor.User.FirstName + " " +
                        x.Doctor.User.LastName,

                    Date = x.VisitDate,

                    Type = x.Appointment.AppointmentType.ToString(),

                    Description =
                        !string.IsNullOrWhiteSpace(x.Diagnosis)
                            ? x.Diagnosis
                            : x.Notes,

                    Attachments = x.Attachments
                        .Select(a => new MedicalAttachmentDto
                        {
                            Id = a.Id,

                            FileName = a.FileName,

                            FileUrl =
                            $"{_httpContextAccessor.HttpContext!.Request.Scheme}://{_httpContextAccessor.HttpContext!.Request.Host}/{a.FilePath}"
                        })
                        .ToList()
                })
                .ToListAsync(cancellationToken);

            return Result<List<MedicalHistoryItemDto>>
                .Success(history);
        }
    }
}
