using GraduationProject.Application.Common.Results;
using GraduationProject.Application.Contracts.Identity;
using GraduationProject.Application.Contracts.Repositories;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Patients.Queries.GetPatientPrescriptions
{
    public class GetPatientPrescriptionsQueryHandler : IRequestHandler<GetPatientPrescriptionsQuery, Result<List<PatientPrescriptionDto>>>
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUnitOfWork unitOfWork;
        private readonly ICurrentUserService currentUserService;

        public GetPatientPrescriptionsQueryHandler(IHttpContextAccessor httpContextAccessor,
            IUnitOfWork unitOfWork, ICurrentUserService currentUserService)
        {
            this._httpContextAccessor = httpContextAccessor;
            this.unitOfWork = unitOfWork;
            this.currentUserService = currentUserService;
        }
        public async Task<Result<List<PatientPrescriptionDto>>> Handle(GetPatientPrescriptionsQuery request, CancellationToken cancellationToken)
        {
            if (!currentUserService.IsAuthenticated)
                return Result<List<PatientPrescriptionDto>>.Failure(ResultStatus.Unauthorized, "User is not authenticated");
            var prescriptionDtos = await unitOfWork.Prescriptions.Query()
                .Include(x => x.Patient)
                .Include(x => x.Doctor).ThenInclude(c => c.User)
           .Where(x => x.Patient.UserId == currentUserService.UserId)
           .Select(x => new PatientPrescriptionDto
           {
               Id = x.Id,
              
               DoctorId = x.DoctorId,
               DoctorName = x.Doctor.FullName!,
               DoctorImage = $"{_httpContextAccessor.HttpContext!.Request.Scheme}" +
                $"://{_httpContextAccessor.HttpContext!.Request.Host}" +
                $"/{x.Doctor.User.ImageUrl}",
               MedicalRecordId = x.MedicalRecordId,
               Diagnosis = x.Diagnosis,
               Date = DateOnly.FromDateTime(x.Date),
               Medications = x.Items.Select(i => new MedicationDto
               {
                   Name = i.MedicationName,
                   Dosage = i.Dosage,
                   Frequency = i.Frequency,
                   DurationInDays = i.DurationInDays
               }).ToList(),
               Notes = x.Notes
           }).ToListAsync(cancellationToken);

          return Result<List<PatientPrescriptionDto>>.Success(prescriptionDtos);
        }
    }
}
