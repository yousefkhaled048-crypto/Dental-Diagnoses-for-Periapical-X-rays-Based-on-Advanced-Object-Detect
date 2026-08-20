using GraduationProject.Application.Common.Results;
using GraduationProject.Application.Contracts.Repositories;
using GraduationProject.Application.Contracts.Services;
using GraduationProject.Data.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Admin.Queries.GetAdminDashboard
{
    public class GetAdminDashboardQueryHandler
     : IRequestHandler<GetAdminDashboardQuery,
         Result<AdminDashboardDto>>
    {
        private readonly IAdminDashboardService _dashboardService;

        public GetAdminDashboardQueryHandler(
            IAdminDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        public async Task<Result<AdminDashboardDto>> Handle(
            GetAdminDashboardQuery request,
            CancellationToken cancellationToken)
        {
            var dto = new AdminDashboardDto
            {
                TotalPatients =
                    await _dashboardService.GetTotalPatientsAsync(),

                TotalDoctors =
                    await _dashboardService.GetTotalDoctorsAsync(),

                TotalAppointments =
                    await _dashboardService.GetTotalAppointmentsAsync(),

                TotalRevenue =
                    await _dashboardService.GetTotalRevenueAsync(),

                TodayRevenue =
                    await _dashboardService.GetTodayRevenueAsync(),

                MonthRevenue =
                    await _dashboardService.GetMonthRevenueAsync()
            };

            return Result<AdminDashboardDto>.Success(dto);
        }
    }
}