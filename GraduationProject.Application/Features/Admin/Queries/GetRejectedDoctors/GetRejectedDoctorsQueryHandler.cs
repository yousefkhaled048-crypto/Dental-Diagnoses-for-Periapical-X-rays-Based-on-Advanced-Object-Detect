using GraduationProject.Application.Common.Results;
using GraduationProject.Application.Contracts.Repositories;
using GraduationProject.Application.Features.Admin.Queries.GetVerifiedDoctors;
using GraduationProject.Data.Enums;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Admin.Queries.GetRejectedDoctors
{
    public class GetRejectedDoctorsQueryHandler
         : IRequestHandler<GetRejectedDoctorsQuery, Result<List<VerifiedDoctorDto>>>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IHttpContextAccessor httpContextAccessor;

        public GetRejectedDoctorsQueryHandler(
            IUnitOfWork unitOfWork,
            IHttpContextAccessor httpContextAccessor)
        {
            this.unitOfWork = unitOfWork;
            this.httpContextAccessor = httpContextAccessor;
        }

        public async Task<Result<List<VerifiedDoctorDto>>> Handle(
            GetRejectedDoctorsQuery request,
            CancellationToken cancellationToken)
        {
            var requestInfo = httpContextAccessor.HttpContext!.Request;

            var baseUrl =
                $"{requestInfo.Scheme}://{requestInfo.Host}";

            var doctors = await unitOfWork.Doctors.Query()
                .Include(d => d.User)
                .Include(d => d.Specialization)
                .Where(d => d.VerificationStatus == DoctorVerificationStatus.Rejected)
                .Select(d => new VerifiedDoctorDto
                {
                    DoctorId = d.DoctorId,
                    FullName = d.User.FullName,
                    Email = d.User.Email,
                    PhoneNumber = d.User.PhoneNumber,

                    Gender = d.User.Gender.ToString(),
                    BirthDate = d.User.BirthDate,

                    MedicalLicenseNumber = d.MedicalLicenseNumber,
                    RejectionReason = d.RejectionReason,

                    ClinicName = d.ClinicName,
                    ClinicLocation = d.ClinicLocation,
                    ClinicPhoneNumber = d.ClinicPhoneNumber,

                    About = d.About,

                    YearsOfExperience = d.YearsOfExperience,

                    Country = d.Country,
                    City = d.City,
                    Street = d.Street,
                    Details = d.Details,

                    

                    Education = d.Education,
                    Languages = d.Languages,

                    Price =(decimal) d.price,

                    FullProfileImageUrl =
                        string.IsNullOrEmpty(d.User.ImageUrl)
                            ? null
                            : $"{baseUrl}/{d.User.ImageUrl}",

                    FullCertificateUrl =
                        string.IsNullOrEmpty(d.DoctorCertificate)
                            ? null
                            : $"{baseUrl}/{d.DoctorCertificate}",

                   
                })
                .ToListAsync(cancellationToken);

            return Result<List<VerifiedDoctorDto>>.Success(doctors);
        }
    }
}
