using GraduationProject.Application.Common.Results;
using GraduationProject.Application.Contracts.Repositories;
using GraduationProject.Application.Contracts.Services;
using GraduationProject.Data.Enums;
using GraduationProject.Data.Identity;
using GraduationProject.Data.Models;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.StudentDoctors.Commands.CompleteStudentDoctorProfile
{
    public class CompleteStudentDoctorProfileCommandHandler
     : IRequestHandler<CompleteStudentDoctorProfileCommand, Result<string>>
    {
        private readonly IAuthService authService;
        private readonly UserManager<User> userManager;
        private readonly IUnitOfWork unitOfWork;
        private readonly IFileServices fileServices;
        private readonly INotificationService notificationService;

        public CompleteStudentDoctorProfileCommandHandler(
            IAuthService authService,
            UserManager<User> userManager,
            IUnitOfWork unitOfWork ,
            IFileServices fileServices,
            INotificationService notificationService)
        {
            this.authService = authService;
            this.userManager = userManager;
            this.unitOfWork = unitOfWork;
            this.fileServices = fileServices;
            this.notificationService = notificationService;
        }

        public async Task<Result<string>> Handle(CompleteStudentDoctorProfileCommand request, CancellationToken cancellationToken)
        {
           
            var user = await userManager.FindByEmailAsync(request.Email);

            if (user == null)
                return Result<string>.Failure(ResultStatus.NotFound, "User not found");

           
            if (!user.EmailVerified)
                return Result<string>.Failure(ResultStatus.Failure, "Email not verified");

          
            var doctor = await unitOfWork.Doctors.Query()
                .FirstOrDefaultAsync(d => d.SupervisingNumber == request.SupervisingNumber);

            if (doctor == null)
                return Result<string>.Failure(ResultStatus.NotFound, "Invalid supervising code");

           
            var existingStudent = await unitOfWork.StudentDoctors.Query()
                .FirstOrDefaultAsync(s => s.UserId == user.Id);

            if (existingStudent != null)
                return Result<string>.Failure(ResultStatus.Conflict, "Profile already completed");

            var uploadImageResult = await fileServices.UploadImageAsync(request.Image);
         if(!uploadImageResult.IsSuccess)
                return Result<string>.Failure(ResultStatus.Failure, uploadImageResult.Error);

            var uploadCertificateResult = await fileServices.UploadImageAsync(request.CertificateFile);
            if (!uploadCertificateResult.IsSuccess)
                return Result<string>.Failure(ResultStatus.Failure, uploadCertificateResult.Error);
            var studentDoctor = new StudentDoctor
            {
                UserId = user.Id,
              
                NationalId = request.NationalId,
                YearsOfStudy = request.YearsOfStudy,
                ImageUrl = uploadImageResult.Value!.FileUrl,
                CertificationDocument = uploadCertificateResult.Value!.FileUrl,
                 University = request.University,
                 VerificationStatus = Data.Enums.DoctorVerificationStatus.NotSubmitted,
                SupervisingNumber = request.SupervisingNumber
            };

            await unitOfWork.StudentDoctors.AddAsync(studentDoctor);
            await unitOfWork.SaveAsync();

            await notificationService.SendToUserAsync(
    doctor.UserId,
    "New Student Doctor Request",
    $"{user.FirstName} {user.LastName} has submitted a request to join under your supervision.",
    NotificationType.Info
);
            return Result<string>.Success(
     "Student Doctor profile completed successfully. Please wait for the doctor's approval email."
 );
        }
    }
}
