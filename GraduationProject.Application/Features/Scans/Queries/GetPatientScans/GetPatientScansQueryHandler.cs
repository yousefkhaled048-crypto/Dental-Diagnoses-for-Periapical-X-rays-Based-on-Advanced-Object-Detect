using GraduationProject.Application.Common.Results;
using GraduationProject.Application.Contracts.Identity;
using GraduationProject.Application.Contracts.Repositories;
using GraduationProject.Application.Features.MedicalRecords.Commands.Dtos;
using GraduationProject.Data.Models;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Scans.Queries.GetPatientScans
{
    public class GetPatientScansQueryHandler
        : IRequestHandler<GetPatientScansQuery, Result<List<PatientScanDto>>>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly ICurrentUserService currentUserService;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public GetPatientScansQueryHandler(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService,IHttpContextAccessor httpContextAccessor)
        {
            this.unitOfWork = unitOfWork;
            this.currentUserService = currentUserService;
            this._httpContextAccessor = httpContextAccessor;
        }

        public async Task<Result<List<PatientScanDto>>> Handle(
            GetPatientScansQuery request,
            CancellationToken cancellationToken)
        {
            if (!currentUserService.IsAuthenticated)
            {
                return Result<List<PatientScanDto>>.Failure(
                    ResultStatus.Unauthorized,
                    "Unauthorized");
            }
            var studentDoctor = await unitOfWork.StudentDoctors.Query()
                .Include(x => x.Doctor)
                .FirstOrDefaultAsync(
                    x => x.UserId == currentUserService.UserId,
                    cancellationToken);
            var Receptionist = await unitOfWork.Receptionists.Query()
               .Include(x => x.Doctor)
               .FirstOrDefaultAsync(
                   x => x.UserId == currentUserService.UserId,
                   cancellationToken);
            var doctor = await unitOfWork.Doctors.Query()
                .FirstOrDefaultAsync(
                    x => x.UserId == currentUserService.UserId,
                    cancellationToken);

            if (doctor is null && studentDoctor is null && Receptionist is null)
                return Result<List<PatientScanDto>>
                    .Failure(ResultStatus.Unauthorized, "Unauthorized access");
            if (doctor is null)
            {
                if(studentDoctor is not null)
                doctor = studentDoctor!.Doctor;
                else 
                    doctor = Receptionist!.Doctor;
            }
              

            var patientExists = await unitOfWork.Patients.Query()
                .AnyAsync(
                    x => x.PatientId == request.PatientId,
                    cancellationToken);

            if (!patientExists)
            {
                return Result<List<PatientScanDto>>.Failure(
                    ResultStatus.NotFound,
                    "Patient not found");
            }

            var scans = await unitOfWork.Scans.Query().Include(x => x.Detections)
                .Where(x =>
                    x.PatientId == request.PatientId &&
                    x.DoctorId == doctor.DoctorId)
                .OrderByDescending(x => x.CreatedAt)
                .Select(x => new PatientScanDto
                {
                    ScanId = x.Id,

                    FileUrl = $"{_httpContextAccessor.HttpContext!.Request.Scheme}" +
                $"://{_httpContextAccessor.HttpContext!.Request.Host}" +
                $"/{x.FileUrl}",

                    AnnotatedImageUrl = $"{_httpContextAccessor.HttpContext!.Request.Scheme}" +
                $"://{_httpContextAccessor.HttpContext!.Request.Host}" +
                $"/{x.AnnotatedImageUrl}",

                    ScanType = x.ScanType.ToString(),

                    Status = x.Status.ToString(),

                    AIStatus = x.AIStatus.ToString(),

                    Priority = x.Priority.ToString(),

                    UploadedAt = x.UploadedAt,

                    DetectionsCount = x.Detections.Count
                })
                .ToListAsync(cancellationToken);

            return Result<List<PatientScanDto>>.Success(scans);
        }
    }
}
