using GraduationProject.Application.Common.Results;
using GraduationProject.Application.Features.Doctors.Dtos;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Admin.Queries.GetAdminAnalysiz
{
    public class GetAdminAnalysizQuery : IRequest<Result<AdminDashboardResponse>>
    {
    }
    public class AdminDashboardResponse
    {
        public DashboardStatisticsDto Statistics { get; set; }

        public List<PatientGrowthDto> PatientGrowth { get; set; }

        public List<AppointmentsChartDto> AppointmentsChart { get; set; }

        public List<TopDoctorDto> TopDoctors { get; set; }

        public List<RevenueChartDto> RevenueChart { get; set; }
    }
    public class DashboardStatisticsDto
    {
        public int TotalUsers { get; set; }

        public int ActiveDoctors { get; set; }

        public int AppointmentsToday { get; set; }

        public int TotalScans { get; set; }
    }
    public class PatientGrowthDto
    {
        public string Date { get; set; }

        public int Count { get; set; }
    }
    public class AppointmentsChartDto
    {
        public string Date { get; set; }

        public int Count { get; set; }
    }
    public class TopDoctorDto
    {
        public int DoctorId { get; set; }

        public string DoctorName { get; set; }

        public int TotalAppointments { get; set; }
    }
    public class RevenueChartDto
    {
        public string Month { get; set; }

        public decimal Revenue { get; set; }
    }
}
