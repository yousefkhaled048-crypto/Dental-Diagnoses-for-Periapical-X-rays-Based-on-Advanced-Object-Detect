using GraduationProject.Application.Common.Results;
using GraduationProject.Application.Contracts.ExternalServices;
using GraduationProject.Application.Contracts.Identity;
using GraduationProject.Application.Contracts.Repositories;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Doctors.Commands.ApproveStudentDoctor
{
    public class ApproveStudentDoctorCommandHandler
        : IRequestHandler<ApproveStudentDoctorCommand, Result<string>>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly ICurrentUserService currentUserService;
     

        public ApproveStudentDoctorCommandHandler(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService)
        {
            this.unitOfWork = unitOfWork;
            this.currentUserService = currentUserService;
          
        }

        public async Task<Result<string>> Handle(
            ApproveStudentDoctorCommand request,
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
                .FirstOrDefaultAsync(
                    x =>
                        x.StudentDoctorId == request.StudentDoctorId ,
                        
                    cancellationToken);

            if (studentDoctor == null)
            {
                return Result<string>.Failure(
                    ResultStatus.NotFound,
                    "Request not found or does not belong to this doctor.");
            }
            if(studentDoctor.IsApproved)
                {
                return Result<string>.Failure(
                    ResultStatus.Conflict,
                    "This student doctor request has already been approved.");
                }

            studentDoctor.IsApproved = true;

           

            await unitOfWork.SaveAsync();

            return Result<string>.Success(
                "Student doctor request approved successfully.");
        }
    }
}
