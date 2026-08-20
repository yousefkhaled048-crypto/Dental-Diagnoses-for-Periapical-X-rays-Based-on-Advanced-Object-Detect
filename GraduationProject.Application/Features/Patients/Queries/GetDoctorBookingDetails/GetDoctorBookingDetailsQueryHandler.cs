using GraduationProject.Application.Common.Results;
using GraduationProject.Application.Contracts.Repositories;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Patients.Queries.GetDoctorBookingDetails
{
    public class GetDoctorBookingDetailsHandler
        : IRequestHandler<
            GetDoctorBookingDetailsQuery,
            Result<DoctorBookingDetailsDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public GetDoctorBookingDetailsHandler(
            IUnitOfWork unitOfWork,
            IHttpContextAccessor httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<Result<DoctorBookingDetailsDto>> Handle(
            GetDoctorBookingDetailsQuery request,
            CancellationToken cancellationToken)
        {
            var doctor = await _unitOfWork.Doctors.Query()

                .Include(x => x.Specialization)

                .Include(x => x.User)

                .Include(x => x.DoctorSchedules)

                .FirstOrDefaultAsync(
                    x => x.DoctorId == request.DoctorId,
                    cancellationToken);

            if (doctor is null)
            {
                return Result<DoctorBookingDetailsDto>
                    .Failure(ResultStatus.NotFound,"Doctor not found");
            }

            //var activeSchedule = doctor.DoctorSchedules
            //    .FirstOrDefault(x => x.IsActive);

            var dto = new DoctorBookingDetailsDto
            {
                DoctorId = doctor.DoctorId,

                Name = doctor.FullName!,

                ImageUrl = doctor.User.ImageUrl == null
                    ? null
                    : $"{_httpContextAccessor.HttpContext!.Request.Scheme}://{_httpContextAccessor.HttpContext!.Request.Host}/{doctor.User.ImageUrl}",

                Specialization = doctor.Specialization.Name,

                Rating = doctor.Rating,

                ExperienceYears = doctor.YearsOfExperience,

                ConsultationFee = (decimal)doctor.price!,

                ClinicName = doctor.ClinicName!,
                ClinicEmail = doctor.ClinicEmail!,
                ClinicHours = doctor.ClinicHours!,
                ClinicPhoneNumber = doctor.ClinicPhoneNumber!,
                ClinicWebsite = doctor.ClinicWebsite!,
                Governorates = doctor.myGovernments?.ToList() ?? new List<string>(),

                Languages = doctor.Languages?.ToList() ?? new List<string>(),
                Address = doctor.ClinicLocation!,

                WorkingHours = doctor.ClinicHours!,
                
            };

            return Result<DoctorBookingDetailsDto>
                .Success(dto);
        }
    }
}
