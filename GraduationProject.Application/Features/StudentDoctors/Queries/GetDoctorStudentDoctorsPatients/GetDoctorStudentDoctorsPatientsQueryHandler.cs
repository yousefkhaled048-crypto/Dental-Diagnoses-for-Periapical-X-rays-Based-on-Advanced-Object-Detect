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

namespace GraduationProject.Application.Features.StudentDoctors.Queries.GetDoctorStudentDoctorsPatients
{
    public class GetDoctorStudentDoctorsPatientsQueryHandler
     : IRequestHandler<GetStudentDoctorsPrescriptionsQuery, Result<List<DoctorStudentDoctorsPatientsDto>>>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly ICurrentUserService currentUserService;

        public GetDoctorStudentDoctorsPatientsQueryHandler(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService)
        {
            this.unitOfWork = unitOfWork;
            this.currentUserService = currentUserService;
        }

        public async Task<Result<List<DoctorStudentDoctorsPatientsDto>>> Handle(
            GetStudentDoctorsPrescriptionsQuery request,
            CancellationToken cancellationToken)
        {
            if (!currentUserService.IsAuthenticated)
            {
                return Result<List<DoctorStudentDoctorsPatientsDto>>.Failure(
                    ResultStatus.Unauthorized,
                    "Unauthorized");
            }

            var userId = currentUserService.UserId;

            var doctor = await unitOfWork.Doctors.Query()
                .FirstOrDefaultAsync(x => x.UserId == userId, cancellationToken);

            if (doctor is null)
            {
                return Result<List<DoctorStudentDoctorsPatientsDto>>.Failure(
                    ResultStatus.NotFound,
                    "Doctor not found");
            }

            var result = await unitOfWork.StudentDoctors.Query()
                .Where(sd => sd.DoctorId == doctor.DoctorId)
                .Select(sd => new DoctorStudentDoctorsPatientsDto
                {
                    StudentDoctorId = sd.StudentDoctorId,
                    StudentDoctorName = sd.User.FullName,

                    Patients = unitOfWork.PatientCaseAssignments.Query()
                        .Where(pca => pca.StudentDoctorId == sd.StudentDoctorId)
                        .GroupBy(pca => pca.PatientId)
                        .Select(g => new StudentDoctorPatientDto
                        {
                            PatientId = g.Key,
                            PatientName = g.First().Patient.User.FullName,

                            Prescriptions = unitOfWork.Prescriptions.Query()
                                .Where(p => p.PatientId == g.Key && p.StudentDoctorId == sd.StudentDoctorId)
                                .Select(p => new PrescriptionDto
                                {
                                    PrescriptionId = p.Id,
                                    MedicalRecordId = p.MedicalRecordId,
                                    Status = p.Status.ToString(),
                                    Diagnosis = p.Diagnosis,
                                    Date = p.Date,

                                    Items = p.Items.Select(i => new PrescriptionItemDtoo
                                    {
                                        MedicationName = i.MedicationName,
                                        Dosage = i.Dosage,
                                        Frequency = i.Frequency,
                                        DurationInDays = i.DurationInDays
                                    }).ToList()
                                }).ToList()
                        }).ToList()
                })
                .ToListAsync(cancellationToken);

            return Result<List<DoctorStudentDoctorsPatientsDto>>.Success(result);
        }
    }
}
