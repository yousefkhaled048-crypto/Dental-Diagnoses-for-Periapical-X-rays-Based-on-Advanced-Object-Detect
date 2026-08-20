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

namespace GraduationProject.Application.Features.Doctors.Queries.GetConsultationPrice
{
    public class GetConsultationPriceQueryHandler
         : IRequestHandler<GetConsultationPriceQuery, Result<decimal>>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly ICurrentUserService currentUserService;

        public GetConsultationPriceQueryHandler(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService)
        {
            this.unitOfWork = unitOfWork;
            this.currentUserService = currentUserService;
        }

        public async Task<Result<decimal>> Handle(
            GetConsultationPriceQuery request,
            CancellationToken cancellationToken)
        {
            if (!currentUserService.IsAuthenticated)
            {
                return Result<decimal>.Failure(
                    ResultStatus.Unauthorized,
                    "You are not authorized.");
            }

            var doctor = await unitOfWork.Doctors.Query()
                .FirstOrDefaultAsync(
                    x => x.UserId == currentUserService.UserId,
                    cancellationToken);

            var receptionist = await unitOfWork.Receptionists.Query()
                .Include(x => x.Doctor)
                .FirstOrDefaultAsync(
                    x => x.UserId == currentUserService.UserId,
                    cancellationToken);
            if (doctor is null && receptionist is null)
            {
                return Result<decimal>.Failure(
                    ResultStatus.Forbidden,
                    "your not authorized");
            }
            if(doctor is null)
                doctor = receptionist!.Doctor;
            return Result<decimal>.Success(
                doctor.price ?? 0,
                "Consultation price retrieved successfully.");
        }
    }
}
