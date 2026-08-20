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

namespace GraduationProject.Application.Features.StudentDoctors.Queries.GetPrescriptionDetails
{
    public class GetPrescriptionDetailsQueryHandler
      : IRequestHandler<
          GetPrescriptionDetailsQuery,
          Result<GetPrescriptionDetailsDto>>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly ICurrentUserService currentUserService;

        public GetPrescriptionDetailsQueryHandler(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService)
        {
            this.unitOfWork = unitOfWork;
            this.currentUserService = currentUserService;
        }

        public async Task<Result<GetPrescriptionDetailsDto>> Handle(
            GetPrescriptionDetailsQuery request,
            CancellationToken cancellationToken)
        {
            if (!currentUserService.IsAuthenticated)
            {
                return Result<GetPrescriptionDetailsDto>.Failure(
                    ResultStatus.Unauthorized,
                    "User is not authenticated");
            }

            var studentDoctor = await unitOfWork.StudentDoctors.Query()
                .FirstOrDefaultAsync(
                    x => x.UserId == currentUserService.UserId,
                    cancellationToken);

            if (studentDoctor is null)
            {
                return Result<GetPrescriptionDetailsDto>.Failure(
                    ResultStatus.NotFound,
                    "Student doctor not found");
            }

            var prescription = await unitOfWork.Prescriptions.Query()
                .Include(x => x.Patient)
                .ThenInclude(c => c.User)
                .Include(x => x.Items)
                .FirstOrDefaultAsync(
                    x =>
                        x.Id == request.PrescriptionId &&
                        x.StudentDoctorId == studentDoctor.StudentDoctorId,
                    cancellationToken);

            if (prescription is null)
            {
                return Result<GetPrescriptionDetailsDto>.Failure(
                    ResultStatus.NotFound,
                    "Prescription not found");
            }

            var result = new GetPrescriptionDetailsDto
            {
                PrescriptionId = prescription.Id,

                PatientId = prescription.PatientId,

                PatientName = prescription.Patient.User.FullName,

               

                Notes = prescription.Notes,

                Date = prescription.Date,

                Items = prescription.Items.Select(x =>
                    new PrescriptionItemDetailsDto
                    {
                        ItemId = x.Id,
                        MedicationName = x.MedicationName,
                        Dosage = x.Dosage,
                        Frequency = x.Frequency,
                        DurationInDays = x.DurationInDays
                    }).ToList()
            };

            return Result<GetPrescriptionDetailsDto>.Success(result);
        }
    }
}
