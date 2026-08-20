using GraduationProject.Application.Common.Results;
using GraduationProject.Application.Contracts.Identity;
using GraduationProject.Application.Contracts.Repositories;
using GraduationProject.Application.Contracts.Services;
//using GraduationProject.Application.Features.Scans.Dtos;
using GraduationProject.Data.Enums;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Doctors.Queries.GetPendingScans
{
    public class GetPendingScansQueryHandler
       : IRequestHandler<GetPendingScansQuery, Result<List<PendingScanDto>>>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly ICurrentUserService currentUserService;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public GetPendingScansQueryHandler(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService,
            IHttpContextAccessor httpContextAccessor)
        {
            this.unitOfWork = unitOfWork;
            this.currentUserService = currentUserService;
            this._httpContextAccessor = httpContextAccessor;
        }

        public async Task<Result<List<PendingScanDto>>> Handle(
            GetPendingScansQuery request,
            CancellationToken cancellationToken)
        {
            if (!currentUserService.IsAuthenticated)
            {
                return Result<List<PendingScanDto>>.Failure(
                    ResultStatus.Unauthorized,
                    "Unauthorized");
            }

            var doctor = await unitOfWork.Doctors.Query()
                .FirstOrDefaultAsync(
                    x => x.UserId == currentUserService.UserId,
                    cancellationToken);

            if (doctor == null)
            {
                return Result<List<PendingScanDto>>.Failure(
                    ResultStatus.NotFound,
                    "Doctor not found");
            }

            var scans = await unitOfWork.Scans.Query()
                .Include(x => x.Patient).ThenInclude(c => c.User)
                .Include(x => x.Detections)
                .Where(x =>
                    x.DoctorId == doctor.DoctorId &&
                    (x.Status == ScanStatus.Pending ||
                     x.Status == ScanStatus.InProgress))
                .OrderByDescending(x => x.UploadedAt)
                .Select(x => new PendingScanDto
                {
                    ScanId = x.Id,
                    PatientId = x.PatientId,
                    PatientName =
                      x.Patient.User.FullName,

                    ScanType = x.ScanType.ToString(),

                    Priority = x.Priority.ToString(),

                    Status = x.Status.ToString(),

                    UploadedAt = x.UploadedAt,

                    FileUrl = $"{_httpContextAccessor.HttpContext!.Request.Scheme}" +
                $"://{_httpContextAccessor.HttpContext!.Request.Host}" +
                $"/{x.FileUrl}",

                  

                   
                })
                .ToListAsync(cancellationToken);

            return Result<List<PendingScanDto>>.Success(scans);
        }
    }
}
