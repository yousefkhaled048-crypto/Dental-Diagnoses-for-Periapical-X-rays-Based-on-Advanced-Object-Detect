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

namespace GraduationProject.Application.Features.Admin.Commands.RejectDoctor
{
    public class RejectDoctorCommandHandler
       : IRequestHandler<RejectDoctorCommand, Result<string>>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly UserManager<User> userManager;
        private readonly IEmailService emailService;

        public RejectDoctorCommandHandler(
            IUnitOfWork unitOfWork,
            UserManager<User> userManager,
            IEmailService emailService)
        {
            this.unitOfWork = unitOfWork;
            this.userManager = userManager;
            this.emailService = emailService;
        }

        public async Task<Result<string>> Handle(
            RejectDoctorCommand request,
            CancellationToken cancellationToken)
        {
            var doctor = await unitOfWork.Doctors.Query()
                .FirstOrDefaultAsync(
                    x => x.DoctorId == request.DoctorId,
                    cancellationToken);

            if (doctor is null)
                return Result<string>.Failure(ResultStatus.NotFound, "Doctor not found");

            var user = await userManager.FindByIdAsync(doctor.UserId);

            if (user is null)
                return Result<string>.Failure(ResultStatus.NotFound, "Associated user not found");

            
          if(doctor.VerificationStatus != DoctorVerificationStatus.Pending)
                return Result<string>.Failure(ResultStatus.Failure, "Only pending verification requests can be rejected");
          

          
            await userManager.AddToRoleAsync(user, "DOCTOR_PENDINGAPPROVAL");

            doctor.VerificationStatus = DoctorVerificationStatus.Rejected;
            doctor.RejectionReason = request.Reason; 

            await unitOfWork.SaveAsync();

            await emailService.SendEmailAsync(
                user.Email,
                "Doctor Verification Rejected",
                $"Dear Dr. {doctor.FullName},\n\n" +
                $"Your verification request has been rejected.\n" +
                $"Reason: {request.Reason}\n\n" +
                $"Please update your documents and try again."
            );

            return Result<string>.Success("Doctor rejected successfully");
        }
    }
}

