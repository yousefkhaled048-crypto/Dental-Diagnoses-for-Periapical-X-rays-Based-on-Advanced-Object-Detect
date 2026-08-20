using GraduationProject.Application.Common.Results;
using GraduationProject.Application.Contracts.Identity;
using GraduationProject.Application.Contracts.Repositories;
using GraduationProject.Application.Contracts.Services;
using GraduationProject.Data.Enums;
using GraduationProject.Data.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.StudentDoctors.Commands.AssignPatientCase
{
    public class AssignPatientCaseCommandHandler
            : IRequestHandler<AssignPatientCaseCommand, Result<string>>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly ICurrentUserService currentUserService;
        private readonly INotificationService notificationService;

        public AssignPatientCaseCommandHandler(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService,
            INotificationService notificationService)
        {
            this.unitOfWork = unitOfWork;
            this.currentUserService = currentUserService;
            this.notificationService = notificationService;
        }

        public async Task<Result<string>> Handle(
            AssignPatientCaseCommand request,
            CancellationToken cancellationToken)
        {
            if (!currentUserService.IsAuthenticated)
            {
                return Result<string>.Failure(
                    ResultStatus.Unauthorized,
                    "User is not authenticated");
            }

            var userId = currentUserService.UserId;

          
            var doctor = await unitOfWork.Doctors.Query()
                .FirstOrDefaultAsync(
                    x => x.UserId == userId,
                    cancellationToken);

            if (doctor is null)
            {
                return Result<string>.Failure(
                    ResultStatus.NotFound,
                    "Doctor not found");
            }

           
            var patientExists = await unitOfWork.Patients.Query()
                .AnyAsync(
                    x => x.PatientId == request.PatientId,
                    cancellationToken);

            if (!patientExists)
            {
                return Result<string>.Failure(
                    ResultStatus.NotFound,
                    "Patient not found");
            }


            var currentDate = DateOnly.FromDateTime(DateTime.UtcNow);
            var currentTime = TimeOnly.FromDateTime(DateTime.UtcNow);
           
            var appointment = await unitOfWork.Appointments.Query()
     .Include(x => x.ScheduleSlot)
     .Include(x => x.Patient)
     .ThenInclude(c => c.User)
     .Where(
         x =>
             x.PatientId == request.PatientId &&
             x.DoctorId == doctor.DoctorId &&
             x.AppointmentStatus != AppointmentStatus.Cancelled 
             && x.AppointmentStatus != AppointmentStatus.NoShow &&
             x.AppointmentStatus != AppointmentStatus.Completed)
     .OrderBy(x => x.ScheduleSlot.Date)
     .ThenBy(x => x.ScheduleSlot.StartTime)
     .FirstOrDefaultAsync(cancellationToken);

            if (appointment is null)
            {
                return Result<string>.Failure(
                    ResultStatus.Failure,
                    "Patient does not have a current or upcoming appointment with this doctor.");
            }




            var studentDoctor = await unitOfWork.StudentDoctors.Query()
                .FirstOrDefaultAsync(
                    x => x.StudentDoctorId == request.StudentDoctorId,
                    cancellationToken);

            if (studentDoctor is null)
            {
                return Result<string>.Failure(
                    ResultStatus.NotFound,
                    "Student doctor not found");
            }
            if(studentDoctor.DoctorId != doctor.DoctorId)
            {
                return Result<string>.Failure(
                    ResultStatus.Forbidden,
                    "Student doctor does not belong to the current doctor");
            }

           

            var assignment = new PatientCaseAssignment
            {
                PatientId = request.PatientId,
                StudentDoctorId = request.StudentDoctorId,
                DoctorId = doctor.DoctorId,
                Date = appointment.ScheduleSlot.Date,
                AppointmentId = appointment.AppointmentId,
                Notes = request.Notes
            };

            await unitOfWork.PatientCaseAssignments.AddAsync(assignment);

            await unitOfWork.SaveAsync();

            await notificationService.SendToUserAsync(
    studentDoctor.UserId,
    "New Patient Case Assigned",
    $"A new patient case has been assigned to you by Dr. {doctor.FullName}. " +
    $"Appointment Date: {appointment.ScheduleSlot.Date}, " +
    $"Start Time: {appointment.ScheduleSlot.StartTime}.",
    NotificationType.Info);



            return Result<string>.Success(
                "Patient case assigned successfully");
        }
    }
}
