using GraduationProject.Application.Common.Results;
using GraduationProject.Application.Contracts.ExternalServices;
using GraduationProject.Application.Contracts.Identity;
using GraduationProject.Application.Contracts.Repositories;
using GraduationProject.Application.Contracts.Services;
using GraduationProject.Data.Identity;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Doctors.Commands.RejectStudentDoctor
{
    public class RejectStudentDoctorCommandHandler
        : IRequestHandler<RejectStudentDoctorCommand, Result<string>>
    {
        private readonly IEmailService emailService;
        private readonly IUnitOfWork unitOfWork;
        private readonly ICurrentUserService currentUserService;
        private readonly UserManager<User> userManager;
       

        public RejectStudentDoctorCommandHandler(
            IEmailService emailService,
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService,
            UserManager<User> userManager)
        {
            this.emailService = emailService;
            this.unitOfWork = unitOfWork;
            this.currentUserService = currentUserService;
            this.userManager = userManager;
           
        }

        public async Task<Result<string>> Handle(
            RejectStudentDoctorCommand request,
            CancellationToken cancellationToken)
        {
            if (!currentUserService.IsAuthenticated)
            {
                return Result<string>.Failure(
                    ResultStatus.Unauthorized,
                    "You are not authorized.");
            }

            var doctor = await unitOfWork.Doctors.Query()
                .FirstOrDefaultAsync(
                    x => x.UserId == currentUserService.UserId,
                    cancellationToken);

            if (doctor == null)
            {
                return Result<string>.Failure(
                    ResultStatus.NotFound,
                    "Doctor not found.");
            }

            var studentDoctor = await unitOfWork.StudentDoctors.Query()
                .Include(c => c.User)
                .FirstOrDefaultAsync(
                    x =>
                        x.StudentDoctorId == request.StudentDoctorId &&
                        x.DoctorId == doctor.DoctorId,
                    cancellationToken);

            if (studentDoctor == null)
            {
                return Result<string>.Failure(
                    ResultStatus.NotFound,
                    "Request not found or does not belong to this doctor.");
            }

            studentDoctor.IsApproved = false;

           

            await unitOfWork.SaveAsync();
            await emailService.SendEmailAsync(
        studentDoctor.User.Email,
        "Application Rejected",
        $@"
            <h3>Hello {studentDoctor.User.FullName},</h3>
            <p>Your request to join Dr. {doctor.FullName} has been <b>rejected</b>.</p>
            <p>You can try applying to another doctor.</p>
        "
    );


            return Result<string>.Success(
                "Student doctor request rejected successfully.");
        }
    }
}
