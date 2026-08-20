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

namespace GraduationProject.Application.Features.StudentDoctors.Queries.GetStudentDoctorAppointmentDetails
{
    public class GetStudentDoctorAppointmentDetailsQueryHandler
     : IRequestHandler<
         GetStudentDoctorAppointmentDetailsQuery,
         Result<StudentDoctorAppointmentDetailsDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUser;

        public GetStudentDoctorAppointmentDetailsQueryHandler(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUser)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
        }

        public async Task<Result<StudentDoctorAppointmentDetailsDto>> Handle(
            GetStudentDoctorAppointmentDetailsQuery request,
            CancellationToken cancellationToken)
        {
            if (!_currentUser.IsAuthenticated)
            {
                return Result<StudentDoctorAppointmentDetailsDto>.Failure(
                    ResultStatus.Unauthorized,
                    "Unauthorized");
            }

            var studentDoctor = await _unitOfWork.StudentDoctors.Query()
                .FirstOrDefaultAsync(
                    x => x.UserId == _currentUser.UserId,
                    cancellationToken);

            if (studentDoctor is null)
            {
                return Result<StudentDoctorAppointmentDetailsDto>.Failure(
                    ResultStatus.NotFound,
                    "Student doctor not found");
            }

            var appointment = await _unitOfWork.Appointments.Query()
                .Include(x => x.Patient)
                    .ThenInclude(x => x.User)
                .Include(x => x.ScheduleSlot)
                .FirstOrDefaultAsync(
                    x => x.AppointmentId == request.AppointmentId,
                    cancellationToken);

            if (appointment is null)
            {
                return Result<StudentDoctorAppointmentDetailsDto>.Failure(
                    ResultStatus.NotFound,
                    "Appointment not found");
            }

            var hasAccess = await _unitOfWork.PatientCaseAssignments.Query()
                .AnyAsync(x =>
                    x.StudentDoctorId == studentDoctor.StudentDoctorId &&
                    x.PatientId == appointment.PatientId,
                    cancellationToken);

            if (!hasAccess)
            {
                return Result<StudentDoctorAppointmentDetailsDto>.Failure(
                    ResultStatus.Forbidden,
                    "You are not authorized to view this appointment");
            }

            return Result<StudentDoctorAppointmentDetailsDto>.Success(
                new StudentDoctorAppointmentDetailsDto
                {
                    AppointmentId = appointment.AppointmentId,
                    PatientId = appointment.PatientId,
                    PatientName = appointment.Patient.User.FullName,
                    AppointmentType = appointment.AppointmentType.ToString(),
                    BookingType = appointment.BookingType.ToString(),
                    AppointmentStatus = appointment.AppointmentStatus.ToString(),
                    Date = appointment.ScheduleSlot.Date,
                    StartTime = appointment.ScheduleSlot.StartTime,
                    EndTime = appointment.ScheduleSlot.EndTime,
                    Notes = appointment.Notes,
                    IsCheckedIn = appointment.IsCheckedIn
                });
        }
    }
}
