using GraduationProject.Application.Common.Results;
using GraduationProject.Application.Contracts.Identity;
using GraduationProject.Application.Contracts.Repositories;
using GraduationProject.Application.Features.Appointments.Dtos;
using GraduationProject.Application.Features.MedicalRecord.Dtos;
using GraduationProject.Application.Features.Patients.Dtos;
using GraduationProject.Application.Features.Prescriptions.Dtos;
using GraduationProject.Application.Features.Scans.Queries.GetPatientScans;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Doctors.Queries.GetPatientInfo
{
    public class GetPatientInfoQueryHandler : IRequestHandler<GetPatientInfoQuery, Result<PatientDetailsDto>>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly ICurrentUserService currentUserService;

        public GetPatientInfoQueryHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUserService)
        {
            this.unitOfWork = unitOfWork;
            this.currentUserService = currentUserService;
        }
        public async Task<Result<PatientDetailsDto>> Handle(GetPatientInfoQuery request, CancellationToken cancellationToken)
        {
            if (!currentUserService.IsAuthenticated)
                return Result<PatientDetailsDto>.Failure(ResultStatus.Unauthorized, "Unauthorized access. Please log in");

            var userId = currentUserService.UserId;

            var doctor = await unitOfWork.Doctors.Query()
                .Include(x => x.User)
                .FirstOrDefaultAsync(x => x.UserId == userId, cancellationToken);
            var Receptionist = await unitOfWork.Receptionists.Query()
               .Include(x => x.Doctor)
               .ThenInclude(c => c.User)
               .FirstOrDefaultAsync(
                   x => x.UserId == currentUserService.UserId,
                   cancellationToken);
            var studentDoctor = await unitOfWork.StudentDoctors.Query()
                .Include(c => c.Doctor)
                .ThenInclude(c => c.User)
                .FirstOrDefaultAsync(x => x.UserId == userId, cancellationToken);

          


            if (doctor is null && studentDoctor is null && Receptionist is null)
                return Result<PatientDetailsDto>
                    .Failure(ResultStatus.Unauthorized, "Unauthorized access");

            if (doctor is null)
            {
                if (studentDoctor is not null)
                    doctor = studentDoctor!.Doctor;
                else
                    doctor = Receptionist!.Doctor;
            }

            var appointmentsIdss = unitOfWork.Appointments.Query()
             .Where(x => x.PatientId == request.Id && x.DoctorId
             == doctor!.DoctorId).Select(x => x.AppointmentId)
             .ToList();

            var patient = await unitOfWork.Patients.Query()
                     .Include(x => x.MedicalRecords)
                     .Where(x => x.PatientId == request.Id
                     )
                     .Select(x => new PatientDetailsDto
                     {
                         PersonalInfo = new PersonalInfoDto
                         {
                             FullName = x.User.FullName,
                             Email = x.User.Email!,
                             Phone = x.User.PhoneNumber!,
                             Address = x.Address!,
                             Age = DateTime.Today.Year - x.DateOfBirth.Year - (DateTime.Today.DayOfYear < x.DateOfBirth.DayOfYear ? 1 : 0),
                             BloodType = x.BloodType.ToString()!,
                             Gender = x.Gender.ToString()!
                         },
                         Allergies = x.PatientAllergies.Where(x => x.PatientId == request.Id)
                             .Select(a => a.Allergy.Name).ToList(),

                         Prescriptions = x.Prescriptions.SelectMany(x => x.Items)
                             .Where(x => x.Prescription.DoctorId == doctor!.DoctorId)
                             .Select(c => new PrescriptionDto
                             {
                                 Dosage = c.Dosage,
                                 DoctorName = x.AssignedDoctor!.User.FullName,
                                 Frequency = c.Frequency,
                                 MedicationName = c.MedicationName,
                                 Date = c.Prescription.Date,
                             }).ToList(),

                         Appointments = x.Appointments
                             .Where(a => a.DoctorId == doctor!.DoctorId)
                             .OrderByDescending(c => c.ScheduleSlot.Date)
                             .Take(5)
                             .Select(a => new AppointmentDtoForDoctorDashboard
                             {
                                 DoctorName = doctor!.User.FullName,
                                 Status = a.AppointmentStatus.ToString(),
                                 Date = a.ScheduleSlot.Date,
                                 Title = a.AppointmentType.ToString(),
                             }).ToList(),
                         MedicalHistories = x.Appointments
     .Where(a =>
         a.DoctorId == doctor!.DoctorId &&
         a.MedicalRecord != null &&
         appointmentsIdss.Any(id => id == a.AppointmentId)
     )
     .Select(a => new MedicalHistoryDto
     {
         Diagnosis = a.MedicalRecord!.Diagnosis!,
         DiagnosedDate = a.MedicalRecord.VisitDate,
         CreatedBy = currentUserService.UserName!,
         DoctorNotes = a.MedicalRecord.Notes!,
     })
     .ToList()
                     })
                     .FirstOrDefaultAsync(cancellationToken);

            if (patient is null)
                return Result<PatientDetailsDto>.Failure(ResultStatus.NotFound,
                    "Patient not found or not assigned to you");

            return Result<PatientDetailsDto>.Success(patient);

        

            //        if (doctor is null)
            //        {
            //            var doc = await unitOfWork.Doctors.Query()
            //           .Include(x => x.User)
            //           .FirstOrDefaultAsync(x => x.DoctorId == studentDoctor.DoctorId
            //           , cancellationToken);
            //            if (doc is null)
            //                return Result<PatientDetailsDto>.Failure(ResultStatus.NotFound, "Doctor profile not found");
            //            var appointmentsIdss =  unitOfWork.Appointments.Query()
            //           .Where(x => x.PatientId == request.Id && x.DoctorId 
            //           == doc.DoctorId).Select(x => x.AppointmentId)
            //           .ToList();
            //            var patient = await unitOfWork.Patients.Query()
            //                .Include(x => x.MedicalRecords)
            //                .Where(x => x.PatientId == request.Id
            //                )
            //                .Select(x => new PatientDetailsDto
            //                {
            //                    PersonalInfo = new PersonalInfoDto
            //                    {
            //                        FullName = x.User.FullName,
            //                        Email = x.User.Email!,
            //                        Phone = x.User.PhoneNumber!,
            //                        Address = x.Address!,
            //                        Age = DateTime.Today.Year - x.DateOfBirth.Year - (DateTime.Today.DayOfYear < x.DateOfBirth.DayOfYear ? 1 : 0),
            //                        BloodType = x.BloodType.ToString()!,
            //                        Gender = x.Gender.ToString()!
            //                    },
            //                    Allergies = x.PatientAllergies.Where(x => x.PatientId == request.Id)
            //                        .Select(a => a.Allergy.Name).ToList(),

            //                    Prescriptions = x.Prescriptions.SelectMany(x => x.Items)
            //                        .Where(x => x.Prescription.DoctorId == doc.DoctorId)
            //                        .Select(c => new PrescriptionDto
            //                        {
            //                            Dosage = c.Dosage,
            //                            DoctorName = x.AssignedDoctor!.User.FullName,
            //                            Frequency = c.Frequency,
            //                            MedicationName = c.MedicationName,
            //                            Date = c.Prescription.Date,
            //                        }).ToList(),

            //                    Appointments = x.Appointments
            //                        .Where(a => a.DoctorId == doc.DoctorId)
            //                        .OrderByDescending(c => c.ScheduleSlot.Date)
            //                        .Take(5)
            //                        .Select(a => new AppointmentDtoForDoctorDashboard
            //                        {
            //                            DoctorName = doc!.User.FullName,
            //                            Status = a.AppointmentStatus.ToString(),
            //                            Date = a.ScheduleSlot.Date,
            //                            Title = a.AppointmentType.ToString(),
            //                        }).ToList(),
            //                    MedicalHistories = x.Appointments
            //.Where(a =>
            //    a.DoctorId == doc.DoctorId &&
            //    a.MedicalRecord != null &&
            //    appointmentsIdss.Any(id => id == a.AppointmentId)
            //)
            //.Select(a => new MedicalHistoryDto
            //{
            //    Diagnosis = a.MedicalRecord!.Diagnosis!,
            //    DiagnosedDate = a.MedicalRecord.VisitDate,
            //    CreatedBy = currentUserService.UserName!,
            //    DoctorNotes = a.MedicalRecord.Notes!,
            //})
            //.ToList()
            //                })
            //                .FirstOrDefaultAsync(cancellationToken);

            //            if (patient is null)
            //                return Result<PatientDetailsDto>.Failure(ResultStatus.NotFound,
            //                    "Patient not found or not assigned to you");

            //            return Result<PatientDetailsDto>.Success(patient);
            //        }

            //        var appointmentsIds = unitOfWork.Appointments.Query()
            //              .Where(x => x.PatientId == request.Id && x.DoctorId
            //              == doctor.DoctorId).Select(x =>  x.AppointmentId)
            //              .ToList();
            //        var patientt = await unitOfWork.Patients.Query()
            //              .Where(x => x.PatientId == request.Id
            //              )
            //              .Select(x => new PatientDetailsDto
            //              {
            //                  PersonalInfo = new PersonalInfoDto
            //                  {
            //                      FullName = x.User.FullName,
            //                      Email = x.User.Email!,
            //                      Phone = x.User.PhoneNumber!,
            //                      Address = x.Address!,
            //                      Age = DateTime.Today.Year - x.DateOfBirth.Year - (DateTime.Today.DayOfYear < x.DateOfBirth.DayOfYear ? 1 : 0),
            //                      BloodType = x.BloodType.ToString()!,
            //                      Gender = x.Gender.ToString()!
            //                  },
            //                  Allergies = x.PatientAllergies.Where(x => x.PatientId == request.Id)
            //                      .Select(a => a.Allergy.Name).ToList(),

            //                  Prescriptions = x.Prescriptions.SelectMany(x => x.Items)
            //                      .Where(x => x.Prescription.DoctorId == doctor.DoctorId)
            //                      .Select(c => new PrescriptionDto
            //                      {
            //                          Dosage = c.Dosage,
            //                          DoctorName = x.AssignedDoctor!.User.FullName,
            //                          Frequency = c.Frequency,
            //                          MedicationName = c.MedicationName,
            //                          Date = c.Prescription.Date,
            //                      }).ToList(),

            //                  Appointments = x.Appointments
            //                      .Where(a => a.DoctorId == doctor.DoctorId)
            //                      .OrderByDescending(c => c.ScheduleSlot.Date)
            //                      .Take(5)
            //                      .Select(a => new AppointmentDtoForDoctorDashboard
            //                      {
            //                          DoctorName = doctor!.User.FullName,
            //                          Status = a.AppointmentStatus.ToString(),
            //                          Date = a.ScheduleSlot.Date,
            //                          Title = a.AppointmentType.ToString(),
            //                      }).ToList(),

            //                  MedicalHistories = x.Appointments
            //.Where(a =>
            //    a.DoctorId == doctor.DoctorId &&
            //    a.MedicalRecord != null &&
            //    appointmentsIds.Any(id => id == a.AppointmentId)
            //)
            //.Select(a => new MedicalHistoryDto
            //{
            //    Diagnosis = a.MedicalRecord!.Diagnosis!,
            //    DiagnosedDate = a.MedicalRecord.VisitDate,
            //    CreatedBy = currentUserService.UserName!,
            //    DoctorNotes = a.MedicalRecord.Notes!,
            //})
            //.ToList()
            //              })
            //              .FirstOrDefaultAsync(cancellationToken);

            //            if (patientt is null)
            //                return Result<PatientDetailsDto>.Failure(ResultStatus.NotFound,
            //                    "Patient not found or not assigned to you");

            //            return Result<PatientDetailsDto>.Success(patientt);
        }
           
        
        //public async Task<Result<PatientDetailsDto>> Handle(GetPatientInfoQuery request, CancellationToken cancellationToken)
        //{
        //    if (!currentUserService.IsAuthenticated)
        //        return Result<PatientDetailsDto>.Failure(ResultStatus.Unauthorized, "Unauthorized access. Please log in");
        //    var userId = currentUserService.UserId;
        //    var doctor = await unitOfWork.Doctors.Query()
        //        .FirstOrDefaultAsync(x => x.UserId == userId, cancellationToken);
        //    if (doctor is null)
        //        return Result<PatientDetailsDto>.Failure(ResultStatus.NotFound, "Doctor profile not found");

        //    var patient = await unitOfWork.Patients.Query()
        //        .Where(x => x.PatientId == request.Id
        //        && x.AssignedDoctorId == doctor.DoctorId)
        //        .Select(x => new PatientDetailsDto
        //        {
        //            PersonalInfo = new PersonalInfoDto
        //            {
        //                FullName = x.User.FullName,
        //                Email = x.User.Email!,
        //                Phone = x.User.PhoneNumber!,
        //                Address = x.Address!,
        //                Age = DateTime.Today.Year - x.DateOfBirth.Year - (DateTime.Today.DayOfYear < x.DateOfBirth.DayOfYear ? 1 : 0),
        //                BloodType = x.BloodType.ToString()!,
        //                Gender = x.Gender.ToString()!
        //            }
        //            ,
        //            Allergies = x.PatientAllergies.Where(x => x.PatientId
        //            == request.Id).Select(a => a.Allergy.Name).ToList(),
        //            Prescriptions = x.Prescriptions.SelectMany(x => x.Items)
        //            .Where(x => x.Prescription.DoctorId == doctor.DoctorId
        //            ).Select(c => new PrescriptionDto
        //            {
        //                Dosage = c.Dosage,
        //                DoctorName = x.AssignedDoctor!.User.FullName,
        //                Frequency = c.Frequency,
        //                MedicationName = c.MedicationName,
        //                Date = c.Prescription.Date,


        //            }).ToList()
        //            ,
        //            Appointments = x.Appointments
        //            .Where(a => a.DoctorId == doctor.DoctorId)
        //            .OrderByDescending(c => c.ScheduleSlot.Date)
        //            .Take(5)
        //            .Select(a => new AppointmentDtoForDoctorDashboard
        //            {
        //                DoctorName = x.AssignedDoctor!.User.FullName,
        //                Status = a.AppointmentStatus.ToString(),
        //                Date = a.ScheduleSlot.Date,
        //                Title = a.AppointmentType.ToString(),

        //            }).ToList(),
        //            // .Where(x => x.DoctorId ==doctor.DoctorId)
        //            MedicalHistories = x.AssignedDoctor!.MedicalRecords
        //            .Where(m => m.DoctorId == doctor.DoctorId)
        //            .Select(m => new MedicalHistoryDto
        //            {
        //               Diagnosis = m.Diagnosis!,
        //               DiagnosedDate = m.VisitDate,
        //               CreatedBy = currentUserService.UserName!,
        //               DoctorNotes = m.Notes!,
        //            }).ToList()
        //            ,


        //        }).FirstOrDefaultAsync(cancellationToken);

        //    if(patient is null)
        //        return Result<PatientDetailsDto>.Failure(ResultStatus.NotFound, "Patient not found or not assigned to you");
        //    return Result<PatientDetailsDto>.Success(patient);
        //}
    }
}
