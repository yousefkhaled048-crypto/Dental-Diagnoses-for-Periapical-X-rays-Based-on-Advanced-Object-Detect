using GraduationProject.Application.Contracts.Services;
using GraduationProject.Data.Enums;
using GraduationProject.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Infrastructure.Services
{
    public class AdminDashboardService : IAdminDashboardService
    {
        private readonly ApplicationDbContext _context;

        public AdminDashboardService(
            ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<int> GetTotalPatientsAsync()
            => await _context.Patients.CountAsync();

        public async Task<int> GetTotalDoctorsAsync()
            => await _context.Doctors.CountAsync();

        public async Task<int> GetTotalAppointmentsAsync()
            => await _context.Appointments.CountAsync();

        public async Task<decimal> GetTotalRevenueAsync()
        {
            return await _context.Payments
                .Where(x => x.Status == PaymentStatus.Paid)
                .SumAsync(x => (decimal?)x.AmountPaid) ?? 0;
        }

        public async Task<decimal> GetTodayRevenueAsync()
        {
            var today = DateTime.UtcNow.Date;

            return await _context.Payments
                .Where(x =>
                    x.Status == PaymentStatus.Paid &&
                    x.UpdatedAt.Date == today)
                .SumAsync(x => (decimal?)x.AmountPaid) ?? 0;
        }

        public async Task<decimal> GetMonthRevenueAsync()
        {
            var firstDayOfMonth =
                new DateTime(
                    DateTime.UtcNow.Year,
                    DateTime.UtcNow.Month,
                    1);

            return await _context.Payments
                .Where(x =>
                    x.Status == PaymentStatus.Paid &&
                    x.UpdatedAt >= firstDayOfMonth)
                .SumAsync(x => (decimal?)x.AmountPaid) ?? 0;
        }
    }
}
