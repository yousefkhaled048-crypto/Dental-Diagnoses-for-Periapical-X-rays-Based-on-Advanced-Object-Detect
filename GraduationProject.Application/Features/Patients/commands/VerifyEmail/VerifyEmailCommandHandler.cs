using GraduationProject.Application.Common.Results;
using GraduationProject.Application.Contracts.Repositories;
using GraduationProject.Application.Contracts.Services;
using GraduationProject.Data.Identity;
using MediatR;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Patients.commands.VerifyEmail
{
    public class VerifyEmailCommandHandler : IRequestHandler<VerifyPatientEmailCommand, Result<AuthhDtoo>>
    {
        private readonly UserManager<User> userManager;
        private readonly IUnitOfWork unitOfWork;
        private readonly IAuthService authService;

        public VerifyEmailCommandHandler(UserManager<User> userManager, IUnitOfWork unitOfWork,IAuthService authService)
        {
            this.userManager = userManager;
            this.unitOfWork = unitOfWork;
            this.authService = authService;
        }
        public async Task<Result<AuthhDtoo>> Handle(VerifyPatientEmailCommand request, CancellationToken cancellationToken)
        {
            var user = await userManager.FindByEmailAsync(request.Email);
            if (user == null)
                return Result<AuthhDtoo>.Failure(ResultStatus.NotFound, "User not found.");
            var verification = await unitOfWork.EmailVerificationRepository.GetVerifications();
            var emailVerification = verification.FirstOrDefault(v => v.UserId == user.Id && v.Code == request.Code && !v.IsUsed && v.ExpireAt > DateTime.UtcNow);
            if (emailVerification == null)
                return Result<AuthhDtoo>.Failure(ResultStatus.ValidationError, "Invalid or expired verification code.");
            emailVerification.IsUsed = true;
            user.EmailVerified = true;
            await userManager.UpdateAsync(user);
            //await unitOfWork.EmailVerificationRepository.UpdateVerification(emailVerification);

            await unitOfWork.SaveAsync();
            var dto = new AuthhDtoo
            {
                Message = "Email verified successfully.",
                Token = await authService.GenerateToken(user)
            };
            return Result<AuthhDtoo>.Success(dto);

        }
    }
}
