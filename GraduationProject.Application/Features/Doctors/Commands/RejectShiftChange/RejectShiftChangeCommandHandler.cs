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

namespace GraduationProject.Application.Features.Doctors.Commands.RejectShiftChange
{
    public class RejectShiftChangeCommandHandler
     : IRequestHandler<RejectShiftChangeCommand, Result<string>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUserService;
        private readonly INotificationService _notificationService;

        public RejectShiftChangeCommandHandler(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService,
            INotificationService notificationService)
        {
            _unitOfWork = unitOfWork;
            _currentUserService = currentUserService;
            _notificationService = notificationService;
        }

        public async Task<Result<string>> Handle(
            RejectShiftChangeCommand request,
            CancellationToken cancellationToken)
        {
            if (!_currentUserService.IsAuthenticated)
            {
                return Result<string>.Failure(ResultStatus.Unauthorized, "Unauthorized");
            }

            var doctor = await _unitOfWork.Doctors.Query()
                .FirstOrDefaultAsync(x => x.UserId == _currentUserService.UserId, cancellationToken);

            if (doctor == null)
            {
                return Result<string>.Failure(ResultStatus.NotFound, "Doctor not found");
            }

            
            var receptionist = await _unitOfWork.Receptionists.Query()
                .Include(x => x.User)
                .FirstOrDefaultAsync(x => x.ReceptionistId == request.ReceptionistId, cancellationToken);

            if (receptionist == null)
            {
                return Result<string>.Failure(ResultStatus.NotFound, "Receptionist not found");
            }

           
            if (receptionist.DoctorId != doctor.DoctorId)
            {
                return Result<string>.Failure(
                    ResultStatus.Forbidden,
                    "You are not allowed to reject this request");
            }

         
            await _notificationService.SendToUserAsync(
                receptionist.UserId,
                "Shift Change Rejected",
                $"Your shift change request was rejected by Dr. {doctor.FullName}. Reason: {request.Reason}",
                NotificationType.ShiftChangeRequest);

            return Result<string>.Success("Shift change request rejected successfully");
        }
    }
}
