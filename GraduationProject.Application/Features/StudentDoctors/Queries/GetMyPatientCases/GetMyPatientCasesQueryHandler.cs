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

namespace GraduationProject.Application.Features.StudentDoctors.Queries.GetMyPatientCases
{
    public class GetMyPatientCasesQueryHandler
      : IRequestHandler<
          GetMyPatientCasesQuery,
          Result<List<PatientCaseDto>>>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly ICurrentUserService currentUserService;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public GetMyPatientCasesQueryHandler(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService,
            IHttpContextAccessor httpContextAccessor)
        {
            this.unitOfWork = unitOfWork;
            this.currentUserService = currentUserService;
            this._httpContextAccessor = httpContextAccessor;
        }

        public async Task<Result<List<PatientCaseDto>>> Handle(
            GetMyPatientCasesQuery request,
            CancellationToken cancellationToken)
        {
            if (!currentUserService.IsAuthenticated)
            {
                return Result<List<PatientCaseDto>>.Failure(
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
                return Result<List<PatientCaseDto>>.Failure(
                    ResultStatus.NotFound,
                    "Student doctor not found");
            }


            //var cases = await unitOfWork.PatientCaseAssignments.Query()
            //    .Where(x =>
            //        x.StudentDoctorId == studentDoctor.StudentDoctorId)
            //    .Include(x => x.Patient)
            //        .ThenInclude(x => x.User)
            //    .Include(x => x.Doctor)
            //        .ThenInclude(x => x.User)
            //    .OrderByDescending(x => x.AssignedAt)
            //    .Select(x => new PatientCaseDto
            //    {
            //        PatientId = x.Patient.PatientId,

            //        PatientName = x.Patient.User.FullName,
            //        AppointmentId = x.AppointmentId,

            //        ImageUrl =
            //        $"{_httpContextAccessor.HttpContext!.Request.Scheme}" +
            //        $"://{_httpContextAccessor.HttpContext!.Request.Host}" +
            //        $"/{x.Patient.User.ImageUrl}",
            //        LastInteractionDate =x.Date,

            //        DoctorName = x.Doctor.User.FullName
            //    })
            //    .ToListAsync(cancellationToken);
            var cases = await unitOfWork.PatientCaseAssignments.Query()
          .Where(x => x.StudentDoctorId == studentDoctor.StudentDoctorId)
          .GroupBy(x => x.PatientId)
          .Select(g => g
              .OrderByDescending(x => x.Date)
              .Select(x => new PatientCaseDto
              {
                  PatientId = x.Patient.PatientId,
                  PatientName = x.Patient.User.FullName,
                  AppointmentId = x.AppointmentId,
                  ImageUrl =
                      $"{_httpContextAccessor.HttpContext!.Request.Scheme}://" +
                      $"{_httpContextAccessor.HttpContext!.Request.Host}" +
                      $"/{x.Patient.User.ImageUrl}",
                  LastInteractionDate = x.Date,
                  DoctorName = x.Doctor.User.FullName
              })
              .FirstOrDefault()
          )
          .ToListAsync(cancellationToken);

            return Result<List<PatientCaseDto>>
                .Success(cases);
        }
    }
}
