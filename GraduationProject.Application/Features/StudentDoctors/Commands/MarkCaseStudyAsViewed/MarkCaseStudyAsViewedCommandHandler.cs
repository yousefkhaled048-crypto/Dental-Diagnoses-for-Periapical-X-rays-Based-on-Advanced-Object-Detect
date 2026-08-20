using GraduationProject.Application.Common.Results;
using GraduationProject.Application.Contracts.Identity;
using GraduationProject.Application.Contracts.Repositories;
using GraduationProject.Application.Contracts.Services;
using GraduationProject.Data.Enums;
using GraduationProject.Data.Identity;
using GraduationProject.Data.Models;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.StudentDoctors.Commands.MarkCaseStudyAsViewed
{
    public class MarkCaseStudyAsViewedCommandHandler
      : IRequestHandler<MarkCaseStudyAsViewedCommand, Result<ResponseMessage>>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly ICurrentUserService currentUserService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly INotificationService notificationService;

        public MarkCaseStudyAsViewedCommandHandler(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService,
            IHttpContextAccessor httpContextAccessor,
            INotificationService notificationService)
        {
            this.unitOfWork = unitOfWork;
            this.currentUserService = currentUserService;
            this._httpContextAccessor = httpContextAccessor;
            this.notificationService = notificationService;
        }

        public async Task<Result<ResponseMessage>> Handle(
            MarkCaseStudyAsViewedCommand request,
            CancellationToken cancellationToken)
        {

            if (!currentUserService.IsAuthenticated)
            {
                return Result<ResponseMessage>.Failure(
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
                return Result<ResponseMessage>.Failure(
                    ResultStatus.NotFound,
                    "Student doctor not found");
            }


           


          var caseStudy = await unitOfWork.CaseStudies.Query()
                .Include(c => c.Doctor)
                .FirstOrDefaultAsync(x => x.Id == request.CaseStudyId, cancellationToken);
            if(caseStudy is null)
                return Result<ResponseMessage>.Failure(
                  ResultStatus.NotFound,
                  "Case study not found");

            var view = new CaseStudyView
            {
                CaseStudyId = request.CaseStudyId,
                StudentDoctorId =
                    studentDoctor.StudentDoctorId,

                ViewedAt = DateTime.UtcNow
            };

            await unitOfWork.CaseStudyViews.AddAsync(view);

            await unitOfWork.SaveAsync();
            var studentUser = await unitOfWork.StudentDoctors.Query()
                .Include(x => x.User)
    .FirstOrDefaultAsync(x => x.UserId == studentDoctor.UserId, cancellationToken);

            var doctor = await unitOfWork.Doctors.Query()
                .FirstOrDefaultAsync(x => x.DoctorId == caseStudy.DoctorId, cancellationToken);

            if (doctor != null && studentUser != null)
            {
                await notificationService.SendToUserAsync(
                    doctor.UserId,
                    "Case Study Viewed",
                    $"Student {studentUser.User.FirstName} {studentUser.User.LastName} viewed your case study.",
                    NotificationType.Info
                );
            }
            var dto = new ResponseMessage
            {
                CaseUrl =
                $"{_httpContextAccessor.HttpContext!.Request.Scheme}://{_httpContextAccessor.HttpContext!.Request.Host}/{caseStudy.ScanUrl}",
                Message = "Case study marked as viewed successfully"
            };

            return Result<ResponseMessage>.Success(
               dto);
        }
    }
}
