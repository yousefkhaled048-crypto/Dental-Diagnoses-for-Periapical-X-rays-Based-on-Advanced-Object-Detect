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

namespace GraduationProject.Application.Features.Receptionists.Queries.GetMyShift
{
    public class GetMyShiftQueryHandler
        : IRequestHandler<GetMyShiftQuery, Result<MyShiftDto>>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly ICurrentUserService currentUserService;

        public GetMyShiftQueryHandler(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService)
        {
            this.unitOfWork = unitOfWork;
            this.currentUserService = currentUserService;
        }

        public async Task<Result<MyShiftDto>> Handle(
            GetMyShiftQuery request,
            CancellationToken cancellationToken)
        {
            if (!currentUserService.IsAuthenticated)
            {
                return Result<MyShiftDto>.Failure(
                    ResultStatus.Unauthorized,
                    "Unauthorized");
            }

            var receptionist = await unitOfWork.Receptionists.Query()
                .FirstOrDefaultAsync(
                    x => x.UserId == currentUserService.UserId,
                    cancellationToken);

            if (receptionist == null)
            {
                return Result<MyShiftDto>.Failure(
                    ResultStatus.NotFound,
                    "Receptionist not found");
            }

            var result = new MyShiftDto
            {
                Shift = receptionist.Shift.ToString(),
                ShiftStart = receptionist.ShiftStart,
                ShiftEnd = receptionist.ShiftEnd
            };

            return Result<MyShiftDto>.Success(result);
        }
    }

}
