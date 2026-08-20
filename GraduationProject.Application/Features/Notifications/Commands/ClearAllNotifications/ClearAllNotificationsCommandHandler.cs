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

namespace GraduationProject.Application.Features.Notifications.Commands.ClearAllNotifications
{

    public class ClearAllNotificationsCommandHandler
        : IRequestHandler<ClearAllNotificationsCommand, Result<string>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUser;

        public ClearAllNotificationsCommandHandler(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUser)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
        }

        public async Task<Result<string>> Handle(
            ClearAllNotificationsCommand request,
            CancellationToken cancellationToken)
        {
            if (!_currentUser.IsAuthenticated)
                return Result<string>.Failure(ResultStatus.Unauthorized, "Unauthorized");

            var userId = _currentUser.UserId;

            var notifications = await _unitOfWork.Notifications.Query()
                .Where(x => x.UserId == userId)
                .ToListAsync(cancellationToken);

            if (!notifications.Any())
                return Result<string>.Success("No notifications found.");

            _unitOfWork.Notifications.DeleteRange(notifications);

            await _unitOfWork.SaveAsync();

            return Result<string>.Success("All notifications cleared successfully.");
        }
    }
}
