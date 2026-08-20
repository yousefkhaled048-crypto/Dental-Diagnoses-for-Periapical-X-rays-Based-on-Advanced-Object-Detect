using GraduationProject.Application.Common.Results;
using GraduationProject.Application.Contracts.Identity;
using GraduationProject.Application.Contracts.Repositories;
using GraduationProject.Data.Models;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Scans.Queries.GetScanReview
{
    public class GetScanReviewQueryHandler
        : IRequestHandler<GetScanReviewQuery, Result<ScanReviewDetailsDto>>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly ICurrentUserService currentUserService;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public GetScanReviewQueryHandler(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService,
            IHttpContextAccessor httpContextAccessor)
        {
            this.unitOfWork = unitOfWork;
            this.currentUserService = currentUserService;
            this._httpContextAccessor = httpContextAccessor;
        }

        public async Task<Result<ScanReviewDetailsDto>> Handle(
            GetScanReviewQuery request,
            CancellationToken cancellationToken)
        {
            #region Auth

            if (!currentUserService.IsAuthenticated)
            {
                return Result<ScanReviewDetailsDto>.Failure(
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
                return Result<ScanReviewDetailsDto>.Failure(
                    ResultStatus.NotFound,
                    "Doctor not found");
            }

            #endregion

            #region Review

            var review = await unitOfWork.ScanReviews.Query()
                .Include(x => x.Scan)
                    .ThenInclude(x => x.Patient).ThenInclude(c => c.User)
                .Include(x => x.Doctor)
                .FirstOrDefaultAsync(
                    x => x.ScanId == request.ScanId
                      && x.Scan.DoctorId == doctor.DoctorId,
                    cancellationToken);

            if (review == null)
            {
                return Result<ScanReviewDetailsDto>.Failure(
                    ResultStatus.NotFound,
                    "Review not found");
            }

            #endregion

            var result = new ScanReviewDetailsDto
            {
                ScanId = review.ScanId,
                PatientId = review.Scan.PatientId,
                PatientName =
                  review.Scan.Patient.User.FullName,
                PatientImage = $"{_httpContextAccessor.HttpContext!.Request.Scheme}" +
                $"://{_httpContextAccessor.HttpContext!.Request.Host}" +
                $"/{review.Scan.Patient.User.ImageUrl}",
                DoctorName =
                  review.Doctor.FullName!,

                Finding = review.Finding,

                Diagnosis = review.Diagnosis,

                Notes = review.Notes,

                Recommendations = review.Recommendations,

                ReviewDate = review.CreatedAt
            };

            return Result<ScanReviewDetailsDto>.Success(result);
        }
    }
}
