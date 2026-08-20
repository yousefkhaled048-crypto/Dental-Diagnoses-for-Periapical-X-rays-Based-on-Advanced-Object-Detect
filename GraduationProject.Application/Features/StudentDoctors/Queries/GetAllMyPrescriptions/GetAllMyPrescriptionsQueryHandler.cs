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

namespace GraduationProject.Application.Features.StudentDoctors.Queries.GetAllMyPrescriptions
{
    public class GetAllMyPrescriptionsQueryHandler
       : IRequestHandler<
           GetAllMyPrescriptionsQuery,
           Result<List<GetAllMyPrescriptionsDto>>>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly ICurrentUserService currentUserService;

        public GetAllMyPrescriptionsQueryHandler(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService)
        {
            this.unitOfWork = unitOfWork;
            this.currentUserService = currentUserService;
        }

        public async Task<Result<List<GetAllMyPrescriptionsDto>>> Handle(
            GetAllMyPrescriptionsQuery request,
            CancellationToken cancellationToken)
        {
            if (!currentUserService.IsAuthenticated)
            {
                return Result<List<GetAllMyPrescriptionsDto>>.Failure(
                    ResultStatus.Unauthorized,
                    "User is not authenticated");
            }

            var userId = currentUserService.UserId;

            var studentDoctor = await unitOfWork.StudentDoctors.Query()
                .FirstOrDefaultAsync(
                    x => x.UserId == userId,
                    cancellationToken);

            if (studentDoctor is null)
            {
                return Result<List<GetAllMyPrescriptionsDto>>.Failure(
                    ResultStatus.NotFound,
                    "Student doctor not found");
            }

            var prescriptions = await unitOfWork.Prescriptions.Query()
                .Include(x => x.Patient)
                .ThenInclude(c => c.User)
                .Include(x => x.Items)
                .Where(x => x.StudentDoctorId == studentDoctor.StudentDoctorId)
                .OrderByDescending(x => x.Date)
                .Select(x => new GetAllMyPrescriptionsDto
                {
                    PrescriptionId = x.Id,

                    PatientId = x.PatientId,

                    PatientName = x.Patient.User.FullName,

                  

                    Notes = x.Notes,

                    Date = x.Date,

                    Items = x.Items.Select(i => new PrescriptionItemDto
                    {
                        MedicationName = i.MedicationName,
                        Dosage = i.Dosage,
                        Frequency = i.Frequency,
                        DurationInDays = i.DurationInDays
                    }).ToList()
                })
                .ToListAsync(cancellationToken);

            return Result<List<GetAllMyPrescriptionsDto>>
                .Success(prescriptions);
        }
    }
}
