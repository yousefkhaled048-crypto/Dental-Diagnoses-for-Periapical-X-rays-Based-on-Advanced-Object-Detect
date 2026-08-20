using GraduationProject.Application.Common.Results;
using GraduationProject.Application.Contracts.Identity;
using GraduationProject.Application.Contracts.Repositories;
using GraduationProject.Application.Contracts.Services;
using GraduationProject.Data.Enums;
using GraduationProject.Data.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.FavoriteDoctors.Commands.AddDoctorToFavorites
{
    public class AddDoctorToFavoritesCommandHandler
         : IRequestHandler<AddDoctorToFavoritesCommand, Result<string>>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly ICurrentUserService currentUserService;
        private readonly INotificationService notificationService;

        public AddDoctorToFavoritesCommandHandler(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService,
            INotificationService notificationService)
        {
            this.unitOfWork = unitOfWork;
            this.currentUserService = currentUserService;
            this.notificationService = notificationService;
        }

        public async Task<Result<string>> Handle(
            AddDoctorToFavoritesCommand request,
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
                    "Patient profile not found.");

            var doctor = await unitOfWork.Doctors.Query()
                .FirstOrDefaultAsync(
                    x => x.DoctorId == request.DoctorId,
                    cancellationToken);

            if (doctor is null)
                return Result<string>.Failure(
                    ResultStatus.NotFound,
                    "Doctor not found.");


            var alreadyFavorite = await unitOfWork.FavoriteDoctors.Query()
                .AnyAsync(
                    x => x.PatientId == patient.PatientId
                      && x.DoctorId == request.DoctorId,
                    cancellationToken);

            if (alreadyFavorite)
                return Result<string>.Failure(
                    ResultStatus.Conflict,
                    "Doctor is already in favorites.");

            var favoriteDoctor = new FavoriteDoctor
            {
                PatientId = patient.PatientId,
                DoctorId = doctor.DoctorId,
                CreatedAt = DateTime.Now,
                CreatedBy = currentUserService.UserName
            };

            await unitOfWork.FavoriteDoctors.AddAsync(favoriteDoctor);

            await unitOfWork.SaveAsync();
            var patientUser = await unitOfWork.Patients.Query()
                .Include(c => c.User)
    .FirstOrDefaultAsync(x => x.UserId == patient.UserId, cancellationToken);

            if (patientUser != null)
            {
                await notificationService.SendToUserAsync(
                    doctor.UserId,
                    "New Favorite Added",
                    $"{patientUser.User.FirstName} {patientUser.User.LastName} added you to their favorites.",
                    NotificationType.Info
                );
            }
            return Result<string>.Success(
                "Doctor added to favorites successfully.");
        }
    }
}



//        var hasCompletedAppointment = await unitOfWork.Appointments.Query()
//.AnyAsync(x =>
//    x.PatientId == patient.PatientId &&
//    x.DoctorId == request.DoctorId &&
//    x.AppointmentStatus == AppointmentStatus.Completed,
//    cancellationToken);

//        if (!hasCompletedAppointment)
//        {
//            return Result<string>.Failure(
//                ResultStatus.Conflict,
//                "You can only add doctors to favorites after completing at least one appointment with them.");
//        }