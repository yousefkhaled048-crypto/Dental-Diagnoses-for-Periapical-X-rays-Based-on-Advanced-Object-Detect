using GraduationProject.Application.Common.Results;
using GraduationProject.Application.Contracts.Identity;
using GraduationProject.Application.Contracts.Repositories;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Scans.Queries.GetMyScans
{
    public class GetMyScansQueryHandler
      : IRequestHandler<GetMyScansQuery, Result<List<ScanListDto>>>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly ICurrentUserService currentUserService;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public GetMyScansQueryHandler(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService,
            IHttpContextAccessor _httpContextAccessor)
        {
            this.unitOfWork = unitOfWork;
            this.currentUserService = currentUserService;
            this._httpContextAccessor = _httpContextAccessor;
        }

        public async Task<Result<List<ScanListDto>>> Handle(
            GetMyScansQuery request,
            CancellationToken cancellationToken)
        {
            #region AUTH

            if (!currentUserService.IsAuthenticated)
            {
                return Result<List<ScanListDto>>.Failure(
                    ResultStatus.Unauthorized,
                    "Unauthorized");
            }

            #endregion

            #region DOCTOR

            var doctor = await unitOfWork.Doctors.Query()
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    x => x.UserId == currentUserService.UserId,
                    cancellationToken);

            if (doctor == null)
            {
                return Result<List<ScanListDto>>.Failure(
                    ResultStatus.NotFound,
                    "Doctor not found");
            }

            #endregion

            var scans = await unitOfWork.Scans.Query()
                .AsNoTracking()
                .Where(x => x.DoctorId == doctor.DoctorId)
                .Include(x => x.Patient)
                .ThenInclude(c => c.User)
                .OrderByDescending(x => x.CreatedAt)
                .Select(x => new ScanListDto
                {
                    ScanId = x.Id,
                    PatientId = x.PatientId,
                    PatientName =
                       x.Patient.User.FullName,

                    ScanType = x.ScanType.ToString(),
                    Priority = x.Priority.ToString(),

                    Status = x.Status.ToString(),
                    AIStatus = x.AIStatus.ToString(),

                    UploadedAt = x.UploadedAt,

                    AnnotatedImageUrl = $"{_httpContextAccessor.HttpContext!.Request.Scheme}" +
                    $"://{_httpContextAccessor.HttpContext!.Request.Host}" +
                    $"/{x.AnnotatedImageUrl}"
                })
                .ToListAsync(cancellationToken);

            return Result<List<ScanListDto>>
                .Success(scans);
        }
    }
}
