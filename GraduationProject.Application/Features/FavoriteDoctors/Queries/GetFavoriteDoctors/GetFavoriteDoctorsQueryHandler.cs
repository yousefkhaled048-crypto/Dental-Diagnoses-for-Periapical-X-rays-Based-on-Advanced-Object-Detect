using GraduationProject.Application.Common.Results;
using GraduationProject.Application.Contracts.Identity;
using GraduationProject.Application.Contracts.Repositories;
using GraduationProject.Data.Enums;
using GraduationProject.Data.Models;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.FavoriteDoctors.Queries.GetFavoriteDoctors
{
    public class GetFavoriteDoctorsQueryHandler
        : IRequestHandler<GetFavoriteDoctorsQuery, Result<List<FavoriteDoctorDto>>>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly ICurrentUserService currentUserService;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public GetFavoriteDoctorsQueryHandler(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService,
            IHttpContextAccessor httpContextAccessor)
        {
            this.unitOfWork = unitOfWork;
            this.currentUserService = currentUserService;
            this._httpContextAccessor = httpContextAccessor;
        }

        public async Task<Result<List<FavoriteDoctorDto>>> Handle(
            GetFavoriteDoctorsQuery request,
            CancellationToken cancellationToken)
        {
            if (!currentUserService.IsAuthenticated)
                return Result<List<FavoriteDoctorDto>>.Failure(
                    ResultStatus.Unauthorized,
                    "You must be logged in.");

            var patient = await unitOfWork.Patients.Query()
                .FirstOrDefaultAsync(
                    x => x.UserId == currentUserService.UserId,
                    cancellationToken);

            if (patient is null)
                return Result<List<FavoriteDoctorDto>>.Failure(
                    ResultStatus.NotFound,
                    "Patient not found.");

            var favorites = await unitOfWork.FavoriteDoctors.Query()
                .Where(x => x.PatientId == patient.PatientId)
                .Include(x => x.Doctor)
                .ThenInclude(x => x.DoctorSchedules)
                .Include(x => x.Doctor)
                .ThenInclude(c => c.Specialization)
                .Select(x => new FavoriteDoctorDto
                {
                    DoctorId = x.DoctorId,  
                    DoctorName = x.Doctor.FullName!,
                    ImageUrl = $"{_httpContextAccessor.HttpContext!.Request.Scheme}" +
                $"://{_httpContextAccessor.HttpContext!.Request.Host}" +
                $"/{x.Doctor.User.ImageUrl}",
                    Specialization = x.Doctor.Specialization.Name,
                    Rating =(decimal) x.Doctor.Rating,
                    Experience = x.Doctor.YearsOfExperience,
                    ConsultationFee =(decimal) x.Doctor.price!  ,
                    ClinicEmail = x.Doctor.ClinicEmail!,
                    ClinicHours = x.Doctor.ClinicHours!,
                    ClinicLocation = x.Doctor.ClinicLocation!,
                    ClinicName = x.Doctor.ClinicName!,
                    ClinicPhoneNumber = x.Doctor.ClinicPhoneNumber!,
                    ClinicWebsite = x.Doctor.ClinicWebsite!,
                    Governments = x.Doctor.myGovernments!,
                    Languages = x.Doctor.Languages!,
                    
                })
                .ToListAsync(cancellationToken);

            return Result<List<FavoriteDoctorDto>>.Success(favorites);
        }
    }
}
