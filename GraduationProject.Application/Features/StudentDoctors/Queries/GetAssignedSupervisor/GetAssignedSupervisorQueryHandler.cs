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

namespace GraduationProject.Application.Features.StudentDoctors.Queries.GetAssignedSupervisor
{
    public class GetAssignedSupervisorQueryHandler
       : IRequestHandler<GetAssignedSupervisorQuery,
           Result<AssignedSupervisorDto>>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly ICurrentUserService currentUserService;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public GetAssignedSupervisorQueryHandler(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService,IHttpContextAccessor httpContextAccessor)
        {
            this.unitOfWork = unitOfWork;
            this.currentUserService = currentUserService;
            this._httpContextAccessor = httpContextAccessor;
        }

        public async Task<Result<AssignedSupervisorDto>> Handle(
            GetAssignedSupervisorQuery request,
            CancellationToken cancellationToken)
        {
            if (!currentUserService.IsAuthenticated)
            {
                return Result<AssignedSupervisorDto>.Failure(
                    ResultStatus.Unauthorized,
                    "User is not authenticated");
            }

            var userId = currentUserService.UserId;

            
            var studentDoctor = await unitOfWork.StudentDoctors.Query()
                .Include(x => x.Doctor)
                .ThenInclude(c => c.Specialization)
                    .Include(x => x.Doctor)
                    .ThenInclude(x => x.User)
                    
                    
                    
                    
                    
                    
                    
                .FirstOrDefaultAsync(
                    x => x.UserId == userId,
                    cancellationToken);

            if (studentDoctor is null)
            {
                return Result<AssignedSupervisorDto>.Failure(
                    ResultStatus.NotFound,
                    "Student doctor not found");
            }

            if (studentDoctor.Doctor is null)
            {
                return Result<AssignedSupervisorDto>.Failure(
                    ResultStatus.NotFound,
                    "No supervisor assigned");
            }

            var supervisor = studentDoctor.Doctor;

            var dto = new AssignedSupervisorDto
            {
                Name = supervisor.User.FullName,
                Email = supervisor.User.Email!,
                Phone = supervisor.User.PhoneNumber,
                Specialty = supervisor.Specialization.Name,
                ImageUrl = $"{_httpContextAccessor.HttpContext!.Request.Scheme}" +
                $"://{_httpContextAccessor.HttpContext!.Request.Host}" +
                $"/{supervisor.User.ImageUrl}",
              
            };

            return Result<AssignedSupervisorDto>.Success(dto);
        }
    }
}
