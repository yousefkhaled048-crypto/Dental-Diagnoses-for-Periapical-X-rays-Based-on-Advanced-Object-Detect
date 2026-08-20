using GraduationProject.Application.Common.Results;
using GraduationProject.Application.Contracts.Identity;
using GraduationProject.Application.Contracts.Services;
using GraduationProject.Application.Features.Auth.Dtos;
using GraduationProject.Data.Identity;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace GraduationProject.Application.Features.Auth.Commands.Login
{
	public class LoginUserCommandHandler : IRequestHandler<LoginUserCommand, Result<AuthDto>>
	{
		private readonly UserManager<User> userManager;
		private readonly IAuthService authService;
        private readonly ICurrentUserService currentUserService;

        public LoginUserCommandHandler(UserManager<User> userManager, IAuthService authService,
			ICurrentUserService currentUserService)
		{
			this.userManager = userManager;
			this.authService = authService;
            this.currentUserService = currentUserService;
        }
		public async Task<Result<AuthDto>> Handle(LoginUserCommand request, CancellationToken cancellationToken)
		{
			var user = await userManager.FindByEmailAsync(request.Email);
			if (user == null || !await userManager.CheckPasswordAsync(user, request.Password))
				return Result<AuthDto>.Failure(ResultStatus.Failure, "Invalid email or password.");
			if (await userManager.IsLockedOutAsync(user))
				return Result<AuthDto>.Failure(ResultStatus.Failure, "User is locked");
			if (user.IsDeleted)
				return Result<AuthDto>.Failure(
					ResultStatus.Unauthorized,
					"Invalid email or password.");
			var roles = await userManager.GetRolesAsync(user);
			if(roles.Contains("DOCTOR_PENDINGAPPROVAL") )
                return Result<AuthDto>.Failure(
                    ResultStatus.Unauthorized,
                    "Your account is pending verification." +
                    " Please wait for an administrator to verify your account.");

            if (roles.Contains("student_doctor_pending"))
                return Result<AuthDto>.Failure(
                    ResultStatus.Unauthorized,
                    "Your account is pending verification." +
                    " Please wait for an doctor to verify your account.");

            if (roles.Contains("STUDENT_DOCTOR_PENDING"))
                return Result<AuthDto>.Failure(
                    ResultStatus.Unauthorized,
                    "Your account is pending verification." +
                    " Please wait for an doctor to verify your account.");

            var token = await authService.GenerateToken(user);
			var userRoles = await userManager.GetRolesAsync(user);
			var authDto = new AuthDto
			{
				Token = token,
				ExpiresOn = DateTime.Now.AddMinutes(60),
				Email = request.Email,
				IsAuthenticated = true,
				Roles = userRoles.FirstOrDefault() ?? string.Empty,
				Message = "You have logged in successfully",
				Username = request.Email
			};
			user.LastLoginDateUtc = DateTime.UtcNow;
			await userManager.UpdateAsync(user);
			return Result<AuthDto>.Success(authDto);
		}
	}
}
