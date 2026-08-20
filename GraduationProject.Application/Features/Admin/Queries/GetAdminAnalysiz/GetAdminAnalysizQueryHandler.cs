using GraduationProject.Application.Common.Results;
using GraduationProject.Application.Contracts.Repositories;
using GraduationProject.Data.Enums;
using GraduationProject.Data.Identity;
using GraduationProject.Data.Models;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Admin.Queries.GetAdminAnalysiz
{
    public class GetAdminAnalysizHandler
       : IRequestHandler<GetAdminAnalysizQuery, Result<AdminDashboardResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<User> userManager;
        private readonly IPaymentRepository _paymentRepository;

        public GetAdminAnalysizHandler(
            IUnitOfWork unitOfWork,
            UserManager<User> userManager,
            IPaymentRepository paymentRepository)
        {
            _unitOfWork = unitOfWork;
            this.userManager = userManager;
            _paymentRepository = paymentRepository;
        }

        public async Task<Result<AdminDashboardResponse>> Handle(
            GetAdminAnalysizQuery request,
            CancellationToken cancellationToken)
        {
            var today = DateTime.UtcNow.Date;
            var fromDate = today.AddDays(-6);

            var response = new AdminDashboardResponse();

            #region Statistics

            response.Statistics = new DashboardStatisticsDto
            {
                TotalUsers = await userManager.Users.CountAsync(cancellationToken),

                ActiveDoctors = await _unitOfWork.Doctors.Query()
                    .CountAsync(cancellationToken),

                AppointmentsToday = await _unitOfWork.Appointments.Query()
                    .CountAsync(a =>
                        a.ScheduleSlot.Date == DateOnly.FromDateTime(today),
                        cancellationToken),

                TotalScans = await _unitOfWork.Scans.Query()
                    .CountAsync(cancellationToken)
            };

            #endregion

            #region Patient Growth

            var patientData = await _unitOfWork.Patients.Query()
                .Where(x => x.CreatedAt.Date >= fromDate)
                .GroupBy(x => x.CreatedAt.Date)
                .Select(g => new
                {
                    Date = g.Key,
                    Count = g.Count()
                })
                .ToListAsync(cancellationToken);

            response.PatientGrowth = Enumerable.Range(0, 7)
                .Select(i =>
                {
                    var day = fromDate.AddDays(i);

                    return new PatientGrowthDto
                    {
                        Date = day.ToString("ddd"),
                        Count = patientData.FirstOrDefault(x => x.Date == day)?.Count ?? 0
                    };
                })
                .ToList();

            #endregion

            #region Appointments Chart

            var appointmentData = await _unitOfWork.Appointments.Query()
                .Where(a => a.ScheduleSlot.Date >= DateOnly.FromDateTime(fromDate))
                .GroupBy(a => a.ScheduleSlot.Date)
                .Select(g => new
                {
                    Date = g.Key,
                    Count = g.Count()
                })
                .ToListAsync(cancellationToken);

            response.AppointmentsChart = Enumerable.Range(0, 7)
                .Select(i =>
                {
                    var day = DateOnly.FromDateTime(fromDate.AddDays(i));

                    return new AppointmentsChartDto
                    {
                        Date = day.ToString(),
                        Count = appointmentData.FirstOrDefault(x => x.Date == day)?.Count ?? 0
                    };
                })
                .ToList();

            #endregion

            #region Top Doctors

            response.TopDoctors = await _unitOfWork.Appointments.Query()
                .GroupBy(x => new
                {
                    x.DoctorId,
                    x.Doctor.FullName
                })
                .Select(g => new TopDoctorDto
                {
                    DoctorId = g.Key.DoctorId,
                    DoctorName = g.Key.FullName!,
                    TotalAppointments = g.Count()
                })
                .OrderByDescending(x => x.TotalAppointments)
                .Take(7)
                .ToListAsync(cancellationToken);

            #endregion

            #region Revenue

            var sixMonthsAgo = DateTime.UtcNow.AddMonths(-5);

            var revenueData = await _paymentRepository.Query()
                .Where(p =>
                    p.Status == PaymentStatus.Paid &&
                    p.CreatedAt >= sixMonthsAgo)
                .GroupBy(p => new
                {
                    p.CreatedAt.Year,
                    p.CreatedAt.Month
                })
                .Select(g => new
                {
                    g.Key.Year,
                    g.Key.Month,
                    Revenue = g.Sum(x => x.AmountPaid)
                })
                .ToListAsync(cancellationToken);

            response.RevenueChart = Enumerable.Range(0, 6)
                .Select(i =>
                {
                    var monthDate = new DateTime(
                        sixMonthsAgo.Year,
                        sixMonthsAgo.Month,
                        1).AddMonths(i);

                    var revenue = revenueData.FirstOrDefault(x =>
                        x.Year == monthDate.Year &&
                        x.Month == monthDate.Month);

                    return new RevenueChartDto
                    {
                        Month = monthDate.ToString("MMM"),
                        Revenue = revenue?.Revenue ?? 0
                    };
                })
                .ToList();

            #endregion

            return Result<AdminDashboardResponse>.Success(response);
        }
    }
 
}
