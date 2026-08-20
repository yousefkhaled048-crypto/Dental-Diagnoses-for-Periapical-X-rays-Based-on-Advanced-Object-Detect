using GraduationProject.Application.Common.Results;
using GraduationProject.Application.Contracts.Identity;
using GraduationProject.Application.Contracts.Repositories;
using GraduationProject.Application.Contracts.Services;
using GraduationProject.Application.Features.StudentDoctors.Commands.CreateCaseStudy.GraduationProject.Data.Models;
using GraduationProject.Data.Enums;
using GraduationProject.Data.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.StudentDoctors.Commands.CreateCaseStudy
{
    public class CreateCaseStudyCommandHandler
      : IRequestHandler<CreateCaseStudyCommand, Result<string>>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly ICurrentUserService currentUserService;
        private readonly IFileServices fileServices;
        private readonly INotificationService notificationService;

        public CreateCaseStudyCommandHandler(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService,
            IFileServices fileServices,INotificationService notificationService)
        {
            this.unitOfWork = unitOfWork;
            this.currentUserService = currentUserService;
            this.fileServices = fileServices;
            this.notificationService = notificationService;
        }

        public async Task<Result<string>> Handle(
            CreateCaseStudyCommand request,
            CancellationToken cancellationToken)
        {
          
            if (!currentUserService.IsAuthenticated)
            {
                return Result<string>.Failure(
                    ResultStatus.Unauthorized,
                    "User is not authenticated");
            }

            var userId = currentUserService.UserId;

           
            var doctor = await unitOfWork.Doctors.Query()
                .FirstOrDefaultAsync(x => x.UserId == userId, cancellationToken);

            if (doctor is null)
            {
                return Result<string>.Failure(
                    ResultStatus.NotFound,
                    "Doctor not found");
            }

          var scan = await fileServices.UploadImageAsync(request.ScanUrl!);
            if(!scan.IsSuccess)
                return Result<string>.Failure(
                    ResultStatus.Failure,
                    "Failed to upload scan image");
            var caseStudy = new CaseStudy
            {
                Title = request.Title,
                Description = request.Description,
                ScanUrl = scan.Value!.FileUrl,
                DoctorId = doctor.DoctorId
            };

            await unitOfWork.CaseStudies.AddAsync(caseStudy);
            await unitOfWork.SaveAsync();
            var students = await unitOfWork.StudentDoctors.Query()
           .Where(x => x.DoctorId == doctor.DoctorId)
           .ToListAsync(cancellationToken);

           
            foreach (var student in students)
            {
                await notificationService.SendToUserAsync(
                    student.UserId,
                    "New Case Study",
                    $"Dr. added a new case study: {request.Title}",
                    NotificationType.Info
                );
            }

            return Result<string>.Success("Case study created successfully");
        }
    }
}
