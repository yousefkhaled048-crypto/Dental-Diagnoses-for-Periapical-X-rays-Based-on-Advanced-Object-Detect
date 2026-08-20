using GraduationProject.Application.Common.Results;
using GraduationProject.Application.Contracts.Identity;
using GraduationProject.Application.Contracts.Repositories;
using GraduationProject.Data.Enums;
using GraduationProject.Data.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Scans.Commands.AddReviewScan
{
    public class AddReviewScanCommandHandler : IRequestHandler<AddReviewScanCommand, Result<string>>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly ICurrentUserService currentUserService;

        public AddReviewScanCommandHandler(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService)
        {
            this.unitOfWork = unitOfWork;
            this.currentUserService = currentUserService;
        }

        public async Task<Result<string>> Handle(
            AddReviewScanCommand request,
            CancellationToken cancellationToken)
        {
            #region Auth

            if (!currentUserService.IsAuthenticated)
            {
                return Result<string>.Failure(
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
                return Result<string>.Failure(
                    ResultStatus.NotFound,
                    "Doctor not found");
            }

            #endregion

            #region Scan

            var scan = await unitOfWork.Scans.Query()
                .FirstOrDefaultAsync(
                    x => x.Id == request.ScanId
                      && x.DoctorId == doctor.DoctorId,
                    cancellationToken);

            if (scan == null)
            {
                return Result<string>.Failure(
                    ResultStatus.NotFound,
                    "Scan not found");
            }

            #endregion

            #region Check Existing Review

            var existingReview =
                await unitOfWork.ScanReviews.Query()
                .FirstOrDefaultAsync(
                    x => x.ScanId == scan.Id,
                    cancellationToken);

            if (existingReview != null)
            {
                return Result<string>.Failure(
                    ResultStatus.Failure,
                    "This scan already has a review");
            }

            #endregion

            #region Create Review

            var review = new ScanReview
            {
                ScanId = scan.Id,
                DoctorId = doctor.DoctorId,

                Finding = request.Findings,
                Diagnosis = request.Diagnosis,

                Notes = request.Notes,
                Recommendations = request.Recommendations,

                CreatedAt = DateTime.UtcNow
            };

            await unitOfWork.ScanReviews.AddAsync(review);

            #endregion

            #region Update Scan Status

            scan.Status = ScanStatus.Complete;

            #endregion

            await unitOfWork.SaveAsync();

            return Result<string>.Success(
                "Scan reviewed successfully");
        }
    }
}

