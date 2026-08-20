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

namespace GraduationProject.Application.Features.Scans.Queries.GetAnnotatedImage
{
    public class GetAnnotatedImageQueryHandler
    : IRequestHandler<GetAnnotatedImageQuery, Result<string>>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly ICurrentUserService currentUserService;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public GetAnnotatedImageQueryHandler(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService,IHttpContextAccessor httpContextAccessor)
        {
            this.unitOfWork = unitOfWork;
            this.currentUserService = currentUserService;
            this._httpContextAccessor = httpContextAccessor;
        }

        public async Task<Result<string>> Handle(
            GetAnnotatedImageQuery request,
            CancellationToken cancellationToken)
        {
            var doctor = await unitOfWork.Doctors.Query()
                .FirstOrDefaultAsync(x =>
                    x.UserId == currentUserService.UserId,
                    cancellationToken);
            if(doctor == null)
            {
                return Result<string>.Failure(ResultStatus.NotFound,"Doctor not found.");
            }
            var scan = await unitOfWork.Scans.Query()
                .FirstOrDefaultAsync(x =>
                    x.Id == request.Id &&
                    x.DoctorId == doctor.DoctorId,
                    cancellationToken);
            if(scan == null || string.IsNullOrEmpty(scan.AnnotatedImageUrl))
            {
                return Result<string>.Failure(ResultStatus.Failure,"Annotated image not found.");
            }
            var imageUrl = $"{_httpContextAccessor.HttpContext!.Request.Scheme}" +
                $"://{_httpContextAccessor.HttpContext!.Request.Host}" +
                $"/{scan.AnnotatedImageUrl}";
            return Result<string>.Success(imageUrl);
        }
    }
}