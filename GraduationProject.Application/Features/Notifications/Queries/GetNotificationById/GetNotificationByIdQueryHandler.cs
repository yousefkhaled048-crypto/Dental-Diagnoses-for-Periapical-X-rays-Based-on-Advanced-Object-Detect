using GraduationProject.Application.Common.Results;
using GraduationProject.Application.Contracts.Identity;
using GraduationProject.Application.Contracts.Repositories;
using GraduationProject.Application.Features.Notifications.Dtos;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Notifications.Queries.GetNotificationById
{
    public class GetNotificationByIdQueryHandler
        : IRequestHandler<GetNotificationByIdQuery, Result<NotificationDto>>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly ICurrentUserService currentUserService;

        public GetNotificationByIdQueryHandler(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService)
        {
            this.unitOfWork = unitOfWork;
            this.currentUserService = currentUserService;
        }

        public async Task<Result<NotificationDto>> Handle(
            GetNotificationByIdQuery request,
            CancellationToken cancellationToken)
        {
            if (!currentUserService.IsAuthenticated)
                return Result<NotificationDto>.Failure(
                    ResultStatus.Unauthorized,
                    "User is not authenticated");

            var userId = currentUserService.UserId;
            var roles = currentUserService.Roles;

            var notification = await unitOfWork.Notifications.Query()
                .Where(x =>
                    x.Id == request.Id &&
                    (
                        x.UserId == userId ||
                        roles.Contains(x.Role)
                    ))
                .Select(x => new NotificationDto
                {
                    Id = x.Id,
                    Title = x.Title,
                    Message = x.Message,
                    Type = x.Type.ToString(),
                    CreatedAt = x.CreatedAt,
                    IsRead = x.IsRead,
                    TimeAgo = GetTimeAgo(x.CreatedAt)
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (notification == null)
                return Result<NotificationDto>.Failure(
                    ResultStatus.NotFound,
                    "Notification not found");

            return Result<NotificationDto>.Success(notification);
        }

        private static string GetTimeAgo(DateTime dateTime)
        {
            var span = DateTime.Now - dateTime;

            if (span.TotalMinutes < 1)
                return "Just now";

            if (span.TotalMinutes < 60)
                return $"{(int)span.TotalMinutes} min ago";

            if (span.TotalHours < 24)
                return $"{(int)span.TotalHours} hours ago";

            return $"{(int)span.TotalDays} days ago";
        }
    }
}
