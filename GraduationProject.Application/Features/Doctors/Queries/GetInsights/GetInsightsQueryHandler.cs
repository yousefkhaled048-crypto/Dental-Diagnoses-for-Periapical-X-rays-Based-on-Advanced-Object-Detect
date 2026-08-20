using GraduationProject.Application.Common.Results;
using GraduationProject.Application.Contracts.Identity;
using GraduationProject.Application.Contracts.Repositories;
using GraduationProject.Application.Features.Doctors.Dtos;
using GraduationProject.Data.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Doctors.Queries.GetInsights
{

    public class GetInsightsQueryHandler
       : IRequestHandler<GetInsightsQuery, Result<InsightsDto>>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly ICurrentUserService currentUserService;

        public GetInsightsQueryHandler(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService)
        {
            this.unitOfWork = unitOfWork;
            this.currentUserService = currentUserService;
        }

        public async Task<Result<InsightsDto>> Handle(
            GetInsightsQuery request,
            CancellationToken cancellationToken)
        {
            if (!currentUserService.IsAuthenticated)
                return Result<InsightsDto>.Failure(ResultStatus.Unauthorized, "Unauthorized");

            var doctor = await unitOfWork.Doctors.Query()
                .Where(x => x.UserId == currentUserService.UserId)
                .Select(x => new
                {
                    x.DoctorId,
                    Price = x.price ?? 0
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (doctor == null)
                return Result<InsightsDto>.Failure(ResultStatus.NotFound, "Doctor not found");

            var now = DateTime.Now;

            var startCurrent = new DateTime(now.Year, now.Month, 1);
            var startLast = startCurrent.AddMonths(-1);

            double CalcChange(decimal current, decimal last)
            {
                if (last == 0)
                    return current == 0 ? 0 : 100;

                return Math.Round(((double)(current - last) / (double)last) * 100, 2);
            }

            #region PATIENTS
            var patients = unitOfWork.Patients.Query()
                .Where(p => p.AssignedDoctorId == doctor.DoctorId
                );

            var totalPatients = await patients.CountAsync(cancellationToken);

            var currentPatients = await patients
                .Where(p => p.CreatedAt >= startCurrent)
                .CountAsync(cancellationToken);

            var lastPatients = await patients
                .Where(p => p.CreatedAt >= startLast &&
                            p.CreatedAt < startCurrent)
                .CountAsync(cancellationToken);
            #endregion

            #region APPOINTMENTS
            var appointments = unitOfWork.Appointments.Query()
                .Where(a => a.DoctorId == doctor.DoctorId &&
                a.AppointmentStatus == AppointmentStatus.Completed);

            var totalAppointments = await appointments.CountAsync(cancellationToken);

            var currentAppointments = await appointments
                .Where(a => a.CreatedAt >= startCurrent)
                .CountAsync(cancellationToken);

            var lastAppointments = await appointments
                .Where(a => a.CreatedAt >= startLast &&
                            a.CreatedAt < startCurrent)
                .CountAsync(cancellationToken);
            #endregion

            #region SCANS
            var scans = unitOfWork.Scans.Query()
                .Where(s => s.DoctorId == doctor.DoctorId &&
                            s.Status == ScanStatus.Reviewed);

            var totalScans = await scans.CountAsync(cancellationToken);

            var currentScans = await scans
                .Where(s => s.CreatedAt >= startCurrent)
                .CountAsync(cancellationToken);

            var lastScans = await scans
                .Where(s => s.CreatedAt >= startLast &&
                            s.CreatedAt < startCurrent)
                .CountAsync(cancellationToken);
            #endregion

            #region REVENUE
            var totalRevenue = totalAppointments * doctor.Price;
            var currentRevenue = currentAppointments * doctor.Price;
            var lastRevenue = lastAppointments * doctor.Price;
            #endregion

            var result = new InsightsDto
            {
                TotalPatients = new InsightItemDto
                {
                    Value = totalPatients,
                    PreviousValue = 0,
                    Change = 0
                },

                Appointment = new InsightItemDto
                {
                    Value = totalAppointments,
                    PreviousValue = 0,
                    Change = 0
                },

                ScanProcessed = new InsightItemDto
                {
                    Value = totalScans,
                    PreviousValue = 0,
                    Change = 0
                },

                Revenue = new InsightItemDto
                {
                    Value = totalRevenue,
                    PreviousValue = 0,
                    Change = 0
                }
            };

            return Result<InsightsDto>.Success(result);
        }
    }

}

