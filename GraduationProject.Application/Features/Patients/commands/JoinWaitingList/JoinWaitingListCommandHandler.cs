using GraduationProject.Application.Common.Results;
using GraduationProject.Application.Contracts.Identity;
using GraduationProject.Application.Contracts.Repositories;
using GraduationProject.Data.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Patients.commands.JoinWaitingList
{
    public class JoinWaitingListCommandHandler
      : IRequestHandler<JoinWaitingListCommand, Result<string>>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly ICurrentUserService currentUserService;

        public JoinWaitingListCommandHandler(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService)
        {
            this.unitOfWork = unitOfWork;
            this.currentUserService = currentUserService;
        }

        public async Task<Result<string>> Handle(
            JoinWaitingListCommand request,
            CancellationToken cancellationToken)
        {
            var patient = await unitOfWork.Patients.Query()
                .FirstOrDefaultAsync(x => x.UserId == currentUserService.UserId);

            if (patient is null)
                return Result<string>.Failure(ResultStatus.NotFound, "Patient not found");

            var exists = await unitOfWork.DoctorWaitingLists.Query()
                .AnyAsync(x =>
                    x.PatientId == patient.PatientId &&
                    x.DoctorId == request.DoctorId &&
                    !x.IsNotified);

            if (exists)
                return Result<string>.Failure(ResultStatus.Conflict, "Already in waiting list");

            var entity = new DoctorWaitingList
            {
                PatientId = patient.PatientId,
                DoctorId = request.DoctorId,
                CreatedAt = DateTime.Now,
                IsNotified = false,
               
            };

            await unitOfWork.DoctorWaitingLists.AddAsync(entity);
            await unitOfWork.SaveAsync();

            return Result<string>.Success("Added to waiting list");
        }
    }
}
