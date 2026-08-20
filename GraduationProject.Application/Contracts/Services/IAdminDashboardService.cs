using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Contracts.Services
{
    public interface IAdminDashboardService
    {
        Task<int> GetTotalPatientsAsync();

        Task<int> GetTotalDoctorsAsync();

        Task<int> GetTotalAppointmentsAsync();

        Task<decimal> GetTotalRevenueAsync();

        Task<decimal> GetTodayRevenueAsync();

        Task<decimal> GetMonthRevenueAsync();
    }
}
