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

namespace GraduationProject.Application.Features.FavoriteDoctors.Commands.RemoveDoctorFromFavorites
{
    public class RemoveDoctorFromFavoritesCommandHandler
       : IRequestHandler<RemoveDoctorFromFavoritesCommand, Result<string>>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly ICurrentUserService currentUserService;

        public RemoveDoctorFromFavoritesCommandHandler(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService)
        {
            this.unitOfWork = unitOfWork;
            this.currentUserService = currentUserService;
        }

        public async Task<Result<string>> Handle(
            RemoveDoctorFromFavoritesCommand request,
            CancellationToken cancellationToken)
        {
            if (!currentUserService.IsAuthenticated)
                return Result<string>.Failure(
                    ResultStatus.Unauthorized,
                    "You must be logged in.");

            var patient = await unitOfWork.Patients.Query()
                .FirstOrDefaultAsync(
                    x => x.UserId == currentUserService.UserId,
                    cancellationToken);

            if (patient is null)
                return Result<string>.Failure(
                    ResultStatus.NotFound,
                    "Patient not found.");

            var favorite = await unitOfWork.FavoriteDoctors.Query()
                .FirstOrDefaultAsync(
                    x => x.PatientId == patient.PatientId &&
                         x.DoctorId == request.DoctorId,
                    cancellationToken);

            if (favorite is null)
                return Result<string>.Failure(
                    ResultStatus.NotFound,
                    "Doctor is not in favorites.");

            unitOfWork.FavoriteDoctors.Delete(favorite);

            await unitOfWork.SaveAsync();

            return Result<string>.Success(
                "Doctor removed from favorites successfully.");
        }
    }
}
