using GraduationProject.Application.Common.Results;
using GraduationProject.Application.Contracts.Identity;
using GraduationProject.Application.Contracts.Repositories;
using GraduationProject.Application.Contracts.Services;
using GraduationProject.Data.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.StudentDoctors.Commands.ContactSupervisor
{
    public class ContactSupervisorCommandHandler
      : IRequestHandler<ContactSupervisorCommand, Result<string>>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly ICurrentUserService currentUserService;
        private readonly INotificationService notificationService;

        public ContactSupervisorCommandHandler(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService,
            INotificationService notificationService)
        {
            this.unitOfWork = unitOfWork;
            this.currentUserService = currentUserService;
            this.notificationService = notificationService;
        }

        public async Task<Result<string>> Handle(
            ContactSupervisorCommand request,
            CancellationToken cancellationToken)
        {
            if (!currentUserService.IsAuthenticated)
            {
                return Result<string>.Failure(
                    ResultStatus.Unauthorized,
                    "User is not authenticated");
            }

            var userId = currentUserService.UserId;

            
            var studentDoctor = await unitOfWork.StudentDoctors.Query()
                .Include(x => x.Doctor)
                    .ThenInclude(d => d.User)
                .FirstOrDefaultAsync(
                    x => x.UserId == userId,
                    cancellationToken);

            if (studentDoctor is null)
            {
                return Result<string>.Failure(
                    ResultStatus.NotFound,
                    "Student doctor not found");
            }

            if (studentDoctor.Doctor is null)
            {
                return Result<string>.Failure(
                    ResultStatus.NotFound,
                    "No supervisor assigned");
            }

            var supervisorUserId = studentDoctor.Doctor.UserId;

          
            await notificationService.SendToUserAsync(
                supervisorUserId,
                request.Subject,
                request.Message,
                NotificationType.Message);

            return Result<string>.Success(
                "Message sent to supervisor successfully");
        }
    }
}
