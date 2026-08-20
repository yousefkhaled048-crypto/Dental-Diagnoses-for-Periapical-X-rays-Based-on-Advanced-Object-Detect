using GraduationProject.Application.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Admin.Queries.GetAdminDashboard
{
    public record GetAdminDashboardQuery
     : IRequest<Result<AdminDashboardDto>>;
    public class AdminDashboardDto
    {
        public int TotalPatients { get; set; }

        public int TotalDoctors { get; set; }

        public int TotalAppointments { get; set; }

        public decimal TotalRevenue { get; set; }

        public decimal TodayRevenue { get; set; }

        public decimal MonthRevenue { get; set; }
    }
}
