using GraduationProject.Application.Common.Results;
using GraduationProject.Application.Contracts.ExternalServices;
using GraduationProject.Application.Contracts.Repositories;
using GraduationProject.Data.Enums;
using GraduationProject.Data.Identity;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Admin.Commands.VerifyDoctor
{
    public class VerifyDoctorCommandHandler
      : IRequestHandler<VerifyDoctorCommand, Result<string>>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly UserManager<User> userManager;
        private readonly IEmailService emailService;

        public VerifyDoctorCommandHandler(
            IUnitOfWork unitOfWork,UserManager<User> userManager,
            IEmailService emailService)
        {
            this.unitOfWork = unitOfWork;
            this.userManager = userManager;
            this.emailService = emailService;
        }

     

        public async Task<Result<string>> Handle(
            VerifyDoctorCommand request,
            CancellationToken cancellationToken)
        {
            var doctor = await unitOfWork.Doctors.Query()
                .FirstOrDefaultAsync(
                    x => x.DoctorId == request.DoctorId,
                    cancellationToken);
         
          
            if (doctor is null)
            {
                return Result<string>.Failure(
                    ResultStatus.NotFound,
                    "Doctor not found");
            }

            var user = await userManager.FindByIdAsync(doctor.UserId);
            if (user is null) 
                {
                return Result<string>.Failure(
                    ResultStatus.NotFound,
                    "Associated user not found");
            }

            if (doctor.VerificationStatus ==
                DoctorVerificationStatus.Approved)
            {
                return Result<string>.Failure(
                    ResultStatus.Failure,
                    "Doctor already verified");
            }

            await userManager.RemoveFromRoleAsync(user, "DOCTOR_PENDINGAPPROVAL");
            var result = await userManager.AddToRoleAsync(user, "Doctor");

            if(!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                return Result<string>.Failure(ResultStatus.Failure, $"Failed to assign Doctor role: {errors}");
            }
            await userManager.UpdateAsync(user);
            string code;

            do
            {
                code = GenerateCode();
            }
            while (await unitOfWork.Doctors.Query()
                .AnyAsync(
                    d => d.SupervisingNumber == code,
                    cancellationToken));

            doctor.VerificationStatus =
                DoctorVerificationStatus.Approved;

            doctor.SupervisingNumber = code;

            await unitOfWork.SaveAsync();
            await emailService.SendEmailAsync(
    user.Email,
    "Doctor Verification Approved",
    $"Congratulations Dr. {doctor.FullName}, your account has been approved. " +
    $"Your Supervising Number is: {code}"
);

            return Result<string>.Success("Doctor verified successfully");
        }

        private string GenerateCode()
        {
            const string chars =
                "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

            var random = new Random();

            return new string(
                Enumerable.Range(0, 6)
                .Select(_ => chars[random.Next(chars.Length)])
                .ToArray());
        }
    }
}
