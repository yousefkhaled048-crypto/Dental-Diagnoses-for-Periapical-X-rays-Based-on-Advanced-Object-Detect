using GraduationProject.Application.Common.Results;
using GraduationProject.Application.Contracts.Identity;
using GraduationProject.Application.Contracts.Repositories;
using GraduationProject.Data.Enums;
using GraduationProject.Data.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.StudentDoctors.Commands.CreateMedicalRecordDraft
{
    public class CreateMedicalRecordDraftCommandHandler
        : IRequestHandler<CreateMedicalRecordDraftCommand, Result<string>>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly ICurrentUserService currentUserService;

        public CreateMedicalRecordDraftCommandHandler(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService)
        {
            this.unitOfWork = unitOfWork;
            this.currentUserService = currentUserService;
        }

        public async Task<Result<string>> Handle(
            CreateMedicalRecordDraftCommand request,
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
                .FirstOrDefaultAsync(x => x.UserId == userId, cancellationToken);

            if (studentDoctor is null)
            {
                return Result<string>.Failure(
                    ResultStatus.NotFound,
                    "Student doctor not found");
            }

            // check appointment exists
            var appointment = await unitOfWork.Appointments.Query()
                .Include(x => x.Patient)
                .Include(x => x.ScheduleSlot)
                .FirstOrDefaultAsync(
                    x => x.AppointmentId == request.AppointmentId,
                    cancellationToken);

            if (appointment is null)
            {
                return Result<string>.Failure(
                    ResultStatus.NotFound,
                    "Appointment not found");
            }

          
            var isAssigned = await unitOfWork.PatientCaseAssignments.Query()
                .AnyAsync(x =>
                    x.PatientId == appointment.PatientId &&
                    x.StudentDoctorId == studentDoctor.StudentDoctorId,
                    cancellationToken);

            if (!isAssigned)
            {
                return Result<string>.Failure(
                    ResultStatus.Failure,
                    "This patient is not assigned to you");
            }

          
            var record = new medicalRecord
            {
                AppointmentId = request.AppointmentId,
                DoctorId = appointment.DoctorId,
                StudentDoctorId = studentDoctor.StudentDoctorId,
                Title = request.Title,
                Notes = request.Notes,
                Diagnosis = request.Diagnosis,
                VisitDate = appointment.ScheduleSlot.Date,
                Status = MedicalRecordStatus.Draft
            };

            await unitOfWork.MedicalRecords.AddAsync(record);

            await unitOfWork.SaveAsync();

            return Result<string>.Success(
              
                "Medical record draft created successfully");
        }
    }
}
