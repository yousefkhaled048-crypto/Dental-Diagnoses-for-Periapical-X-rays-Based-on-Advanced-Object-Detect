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

namespace GraduationProject.Application.Features.Doctors.Commands.UpdateReceptionistShift
{
    public class UpdateReceptionistShiftCommandHandler
    : IRequestHandler<UpdateReceptionistShiftCommand, Result<string>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUserService;
        private readonly INotificationService notificationService;

        public UpdateReceptionistShiftCommandHandler(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService,
            INotificationService notificationService)
        {
            _unitOfWork = unitOfWork;
            _currentUserService = currentUserService;
            this.notificationService = notificationService;
        }

        public async Task<Result<string>> Handle(
            UpdateReceptionistShiftCommand request,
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
                .FirstOrDefaultAsync(x => x.ReceptionistId == request.ReceptionistId, cancellationToken);

            if (receptionist == null)
            {
                return Result<string>.Failure(ResultStatus.NotFound, "Receptionist not found");
            }

           
            if (receptionist.DoctorId != doctor.DoctorId)
            {
                return Result<string>.Failure(
                    ResultStatus.Forbidden,
                    "You are not allowed to update this receptionist");
            }

            var oldShift = receptionist.Shift.ToString();   

            receptionist.Shift = request.RequestedShift;
            receptionist.ShiftStart = request.RequestedStart;
            receptionist.ShiftEnd = request.RequestedEnd;
          
            await _unitOfWork.SaveAsync();
            await notificationService.SendToUserAsync(
             receptionist.UserId,
             "Shift Updated",
             $"Your shift has been updated from {oldShift} to {receptionist.Shift} by Dr. {doctor.FullName}.",
             NotificationType.ShiftChangeRequest);

            return Result<string>.Success("Shift updated successfully");
        }
    }
}
