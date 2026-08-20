using GraduationProject.Application.Common.Results;
using GraduationProject.Application.Contracts.Identity;
using GraduationProject.Application.Contracts.Repositories;
using GraduationProject.Data.Enums;

//using GraduationProject.Application.Features.Scans.Dtos;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Scans.Queries.GetScanDetails
{
    public class GetScanDetailsQueryHandler
         : IRequestHandler<GetScanDetailsQuery, Result<ScanDetailsDto>>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly ICurrentUserService currentUserService;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public GetScanDetailsQueryHandler(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService,
            IHttpContextAccessor httpContextAccessor)
        {
            this.unitOfWork = unitOfWork;
            this.currentUserService = currentUserService;
            this._httpContextAccessor = httpContextAccessor;
        }

        public async Task<Result<ScanDetailsDto>> Handle(
            GetScanDetailsQuery request,
            CancellationToken cancellationToken)
        {
            #region Auth

            if (!currentUserService.IsAuthenticated)
            {
                return Result<ScanDetailsDto>.Failure(
                    ResultStatus.Unauthorized,
                    "Unauthorized");
            }

            #endregion

            #region Doctor

            var doctor = await unitOfWork.Doctors.Query()
                .FirstOrDefaultAsync(
                    x => x.UserId == currentUserService.UserId,
                    cancellationToken);

            if (doctor == null)
            {
                return Result<ScanDetailsDto>.Failure(
                    ResultStatus.NotFound,
                    "Doctor not found");
            }

            #endregion

            #region Scan

            var scan = await unitOfWork.Scans.Query()
                .Include(x => x.Patient)
                .ThenInclude(x => x.User)
                .Include(x => x.Detections)
                .FirstOrDefaultAsync(
                    x => x.Id == request.ScanId
                      && x.DoctorId == doctor.DoctorId,
                    cancellationToken);

            if (scan == null)
            {
                return Result<ScanDetailsDto>.Failure(
                    ResultStatus.NotFound,
                    "Scan not found");
            }

            #endregion

            #region Update Status

            if (scan.Status == ScanStatus.Pending)
            {
                scan.Status = ScanStatus.InProgress;

                await unitOfWork.SaveAsync();
            }

            #endregion

            var result = new ScanDetailsDto
            {
                ScanId = scan.Id,

                PatientId = scan.PatientId,

                PatientName =
                   scan.Patient.User.FullName,

               
                PatientImage = $"{_httpContextAccessor.HttpContext!.Request.Scheme}" +
                $"://{_httpContextAccessor.HttpContext!.Request.Host}" +
                $"/{scan.Patient.User.ImageUrl}",
                ScanType = scan.ScanType.ToString(),

                Priority = scan.Priority.ToString(),

                Status = scan.Status.ToString(),

                AIStatus = scan.AIStatus.ToString(),

                FileUrl = scan.FileUrl,

                AnnotatedImageUrl = $"{_httpContextAccessor.HttpContext!.Request.Scheme}" +
                $"://{_httpContextAccessor.HttpContext!.Request.Host}" +
                $"/{scan.AnnotatedImageUrl}",

                UploadedAt = scan.UploadedAt,

                Detections = scan.Detections
                    .Select(d => new ScanDetectionDto
                    {
                        ClassName = d.ClassName,
                        Confidence = d.Confidence,
                        X1 = d.X1,
                        Y1 = d.Y1,
                        X2 = d.X2,
                        Y2 = d.Y2
                    })
                    .ToList()
            };

            return Result<ScanDetailsDto>.Success(result);
        }
    }
}
