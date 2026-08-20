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

namespace GraduationProject.Application.Features.Receptionists.Commands.RequestShiftChange
{
    public class RequestShiftChangeCommandHandler
      : IRequestHandler<RequestShiftChangeCommand, Result<string>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUserService;
        private readonly INotificationService _notificationService;

        public RequestShiftChangeCommandHandler(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService,
            INotificationService notificationService)
        {
            _unitOfWork = unitOfWork;
            _currentUserService = currentUserService;
            _notificationService = notificationService;
        }

        public async Task<Result<string>> Handle(
      RequestShiftChangeCommand request,
      CancellationToken cancellationToken)
        {
          
            if (!_currentUserService.IsAuthenticated)
            {
                return Result<string>.Failure(
                    ResultStatus.Unauthorized,
                    "Unauthorized");
            }

          
            var receptionist = await _unitOfWork.Receptionists.Query()
                .Include(x => x.Doctor)
                .Include(x => x.User) 
                .FirstOrDefaultAsync(
                    x => x.UserId == _currentUserService.UserId,
                    cancellationToken);

            if (receptionist == null)
            {
                return Result<string>.Failure(
                    ResultStatus.NotFound,
                    "Receptionist not found");
            }

           
            if (receptionist.Doctor == null ||
                string.IsNullOrWhiteSpace(receptionist.Doctor.UserId))
            {
                return Result<string>.Failure(
                    ResultStatus.NotFound,
                    "Associated doctor not found");
            }

           
            var receptionistEmail = receptionist.User?.Email ?? "Unknown Email";

       
            var message =
                $"Receptionist ({receptionistEmail}) requested changing shift " +
                $"from {receptionist.Shift} " +
                $"to {request.RequestedShift} " +
                $"({request.RequestedStart:hh\\:mm} - {request.RequestedEnd:hh\\:mm}).";

        
            await _notificationService.SendToUserAsync(
                receptionist.Doctor.UserId,
                "Shift Change Request",
                message,
                NotificationType.ShiftChangeRequest);

            return Result<string>.Success(
                "Shift change request sent successfully.");
        }
    }
}
