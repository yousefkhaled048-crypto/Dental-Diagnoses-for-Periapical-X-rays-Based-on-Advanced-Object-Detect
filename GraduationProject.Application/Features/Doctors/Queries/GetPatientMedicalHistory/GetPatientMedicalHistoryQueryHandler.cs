using GraduationProject.Application.Common.Results;
using GraduationProject.Application.Contracts.Identity;
using GraduationProject.Application.Contracts.Repositories;
using GraduationProject.Application.Contracts.Services;
using GraduationProject.Application.Features.MedicalRecords.Commands.Dtos;
using GraduationProject.Application.Features.Scans.Queries.GetPatientScans;
using GraduationProject.Data.Enums;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Doctors.Queries.GetPatientMedicalHistory
{
    //public class GetPatientMedicalHistoryQueryHandler : IRequestHandler<GetPatientMedicalHistoryQuery, Result<List<MedicalRecordForDoctorDashboardDto>>>
    //{
    //    private readonly IUnitOfWork unitOfWork;
    //    private readonly ICurrentUserService currentUserService;
    //    private readonly INotificationService notificationService;

    //    public GetPatientMedicalHistoryQueryHandler(IUnitOfWork unitOfWork,ICurrentUserService currentUserService,INotificationService notificationService)
    //    {
    //        this.unitOfWork = unitOfWork;
    //        this.currentUserService = currentUserService;
    //        this.notificationService = notificationService;
    //    }
    //    public async Task<Result<List<MedicalRecordForDoctorDashboardDto>>> Handle(GetPatientMedicalHistoryQuery request, CancellationToken cancellationToken)
    //    {
    //        if (!currentUserService.IsAuthenticated)
    //            return Result<List<MedicalRecordForDoctorDashboardDto>>.Failure(ResultStatus.Unauthorized, "Unauthorized access. Please log in");
    //        var userId = currentUserService.UserId;
    //        var doctor = await unitOfWork.Doctors.Query()
    //            .FirstOrDefaultAsync(x => x.UserId == userId
    //            , cancellationToken);
    //        if (doctor is null)
    //            return Result<List<MedicalRecordForDoctorDashboardDto>>.Failure(ResultStatus.NotFound, "Doctor profile not found");
    //        var patient = await unitOfWork.Patients.Query()
    //            .Include(x => x.User)
    //            .FirstOrDefaultAsync(x => x.PatientId == request.PatientId
    //            , cancellationToken);

    //        if (patient is null)
    //            return Result<List<MedicalRecordForDoctorDashboardDto>>.Failure(ResultStatus.NotFound, "Patient profile not found");






    //        var medicalRecords = await unitOfWork.MedicalRecords.Query()
    //   .AsNoTracking()
    //   .Where(x => x.Appointment.PatientId == patient.PatientId
    //   && x.DoctorId == doctor.DoctorId)
    //   .OrderByDescending(x => x.Appointment.ScheduleSlot.Date)
    //   .Select(x => new MedicalRecordForDoctorDashboardDto
    //   {
    //       Id = x.RecordId,
    //       DoctorName = x.Doctor.FullName!,
    //       Date = x.Appointment.ScheduleSlot.Date,
    //       Title = x.Title,
    //       Description = x.Diagnosis!,
    //       Type = x.Appointment.AppointmentType.ToString(),

    //       Attachments = x.Attachments.Select(a => new AttachmentDto
    //       {
    //           FileName = a.FileName,
    //           Url = a.FilePath
    //       }).ToList()
    //   })
    //   .ToListAsync(cancellationToken);

    //        return Result<List<MedicalRecordForDoctorDashboardDto>>.Success(medicalRecords);
    //    }

    //}
    public class GetPatientMedicalHistoryQueryHandler
    : IRequestHandler<GetPatientMedicalHistoryQuery, Result<List<MedicalRecordForDoctorDashboardDto>>>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly ICurrentUserService currentUserService;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public GetPatientMedicalHistoryQueryHandler(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService,
            IHttpContextAccessor httpContextAccessor)
        {
            this.unitOfWork = unitOfWork;
            this.currentUserService = currentUserService;
            this._httpContextAccessor = httpContextAccessor;
        }

        public async Task<Result<List<MedicalRecordForDoctorDashboardDto>>> Handle(
            GetPatientMedicalHistoryQuery request,
            CancellationToken cancellationToken)
        {
            if (!currentUserService.IsAuthenticated)
                return Result<List<MedicalRecordForDoctorDashboardDto>>
                    .Failure(ResultStatus.Unauthorized, "Unauthorized access");

            var userId = currentUserService.UserId;

            var doctor = await unitOfWork.Doctors.Query()
                .FirstOrDefaultAsync(x => x.UserId == userId, cancellationToken);

            var studentDoctor = await unitOfWork.StudentDoctors.Query()
                .Include(x => x.Doctor)
                .FirstOrDefaultAsync(x => x.UserId == userId, cancellationToken);
            var Receptionist = await unitOfWork.Receptionists.Query()
              .Include(x => x.Doctor)
              .FirstOrDefaultAsync(
                  x => x.UserId == currentUserService.UserId,
                  cancellationToken);

            if (doctor is null && studentDoctor is null && Receptionist is null)
                return Result<List<MedicalRecordForDoctorDashboardDto>>
                    .Failure(ResultStatus.Unauthorized, "Unauthorized access");

            if (doctor is null)
            {
                if (studentDoctor is not null)
                    doctor = studentDoctor!.Doctor;
                else
                    doctor = Receptionist!.Doctor;
            }
            var patient = await unitOfWork.Patients.Query()
                .FirstOrDefaultAsync(x => x.PatientId == request.PatientId, cancellationToken);

            if (patient is null)
                return Result<List<MedicalRecordForDoctorDashboardDto>>
                    .Failure(ResultStatus.NotFound, "Patient not found");

            var medicalRecords = await unitOfWork.MedicalRecords.Query()
                .AsNoTracking()
                .Where(x =>
                    x.Appointment.PatientId == patient.PatientId &&
                    x.DoctorId == doctor.DoctorId)
                .Include(x => x.Attachments)
                .Include(x => x.Prescriptions)
                    .ThenInclude(p => p.Items)
                .OrderByDescending(x => x.Appointment.ScheduleSlot.Date)
                .Select(x => new MedicalRecordForDoctorDashboardDto
                {
                    Id = x.RecordId,
                    DoctorName = x.Doctor.FullName!,
                    Date = x.Appointment.ScheduleSlot.Date,
                    Title = x.Title,
                    Description = x.Diagnosis!,
                    Type = x.Appointment.AppointmentType.ToString(),

                    Attachments = x.Attachments.Select(a => new AttachmentDto
                    {
                        FileName = a.FileName,
                        Url = $"{_httpContextAccessor.HttpContext!.Request.Scheme}" +
                $"://{_httpContextAccessor.HttpContext!.Request.Host}" +
                $"/{a.FilePath}"
                    }).ToList(),

                    Prescriptions = x.Prescriptions.Select(p => new PrescriptionDto
                    {
                        Id = p.Id,
                        Notes = p.Notes,
                        Diagnosis = p.Diagnosis,

                        Items = p.Items.Select(i => new PrescriptionItemDto
                        {
                            MedicationName = i.MedicationName,
                            Dosage = i.Dosage,
                            Frequency = i.Frequency,
                            DurationInDays = i.DurationInDays
                        }).ToList()
                    }).ToList()
                })
                .ToListAsync(cancellationToken);

            return Result<List<MedicalRecordForDoctorDashboardDto>>
                .Success(medicalRecords);
        }
    }

}
