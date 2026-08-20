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

namespace GraduationProject.Application.Features.Receptionists.Queries.GetCheckedInAppointments
{
    public class GetCheckedInAppointmentsQueryHandler
    : IRequestHandler<
        GetCheckedInAppointmentsQuery,
        Result<List<CheckedInAppointmentDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUser;

        public GetCheckedInAppointmentsQueryHandler(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUser)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
        }

        public async Task<Result<List<CheckedInAppointmentDto>>> Handle(
            GetCheckedInAppointmentsQuery request,
            CancellationToken cancellationToken)
        {
            if (!_currentUser.IsAuthenticated)
                return Result<List<CheckedInAppointmentDto>>
                    .Failure(
                        ResultStatus.Unauthorized,
                        "Access denied."
                    );

            var receptionist = await _unitOfWork.Receptionists.Query()
                .FirstOrDefaultAsync(
                    x => x.UserId == _currentUser.UserId,
                    cancellationToken);

            if (receptionist is null)
                return Result<List<CheckedInAppointmentDto>>
                    .Failure(
                        ResultStatus.NotFound,
                        "Receptionist not found."
                    );
            var today = DateOnly.FromDateTime(DateTime.Today);
            var appointments = await _unitOfWork.Appointments.Query()
                .Include(x => x.ScheduleSlot)
                .Where(a =>
                    a.DoctorId == receptionist.DoctorId &&
                    a.IsCheckedIn &&
                    a.ScheduleSlot.Date == today)
                .Include(a => a.Patient)
                    .ThenInclude(p => p.User)
                .OrderBy(a => a.ArrivelTime)
                .Select(a => new CheckedInAppointmentDto
                {
                    AppointmentId = a.AppointmentId,
                    PatientId = a.PatientId,
                    PatientName = a.Patient.User.FullName,
                    Date = a.ScheduleSlot.Date,
                    StartTime = a.ScheduleSlot.StartTime,
                    ArrivedAt = a.ArrivedAt,
                    QueueStatus = a.QueueStatus.ToString()!
                })
                .ToListAsync(cancellationToken);

            return Result<List<CheckedInAppointmentDto>>
                .Success(appointments);
        }
    }
}
