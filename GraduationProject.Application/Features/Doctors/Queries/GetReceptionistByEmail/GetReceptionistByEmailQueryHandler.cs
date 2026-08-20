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

namespace GraduationProject.Application.Features.Doctors.Queries.GetReceptionistByEmail
{
    public class GetReceptionistByEmailQueryHandler
     : IRequestHandler<GetReceptionistByEmailQuery, Result<ReceptionistDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUserService;

        public GetReceptionistByEmailQueryHandler(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService)
        {
            _unitOfWork = unitOfWork;
            _currentUserService = currentUserService;
        }

        public async Task<Result<ReceptionistDto>> Handle(
            GetReceptionistByEmailQuery request,
            CancellationToken cancellationToken)
        {
            if (!_currentUserService.IsAuthenticated)
            {
                return Result<ReceptionistDto>.Failure(ResultStatus.Unauthorized, "Unauthorized");
            }

           
            var doctor = await _unitOfWork.Doctors.Query()
                .FirstOrDefaultAsync(x => x.UserId == _currentUserService.UserId, cancellationToken);

            if (doctor == null)
            {
                return Result<ReceptionistDto>.Failure(ResultStatus.NotFound, "Doctor not found");
            }

           
            var receptionist = await _unitOfWork.Receptionists.Query()
                .Include(x => x.User)
                .FirstOrDefaultAsync(
                    x => x.User.Email == request.Email
                         && x.DoctorId == doctor.DoctorId,
                    cancellationToken);

            if (receptionist == null)
            {
                return Result<ReceptionistDto>.Failure(
                    ResultStatus.NotFound,
                    "Receptionist not found or not assigned to you");
            }

            var result = new ReceptionistDto
            {
                Id = receptionist.ReceptionistId,
                Email = receptionist.User.Email!,
                Name = receptionist.User.UserName! 
            };

            return Result<ReceptionistDto>.Success(result);
        }
    }
}
