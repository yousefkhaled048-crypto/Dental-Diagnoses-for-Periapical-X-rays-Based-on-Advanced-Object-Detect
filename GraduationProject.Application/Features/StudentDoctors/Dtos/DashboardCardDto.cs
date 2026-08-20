using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.StudentDoctors.Dtos
{
    public class DashboardCardDto
    {
        public int Observations { get; set; }

        public int Patients { get; set; }

        public int Scans { get; set; }

        public double CompletionRate { get; set; }

        public int TotalSessions { get; set; }

        public int CompletedSessions { get; set; }
       
        public double AttendanceRate { get; set; }
        public int AttendedSessions { get; set; }
        public int AbsentSessions { get; set; } 

        public double AverageScore { get; set; }

        public int ActiveSessions { get; set; }

        public int PendingMedicalRecords { get; set; }

        public int ApprovedMedicalRecords { get; set; }

        public int RejectedMedicalRecords { get; set; }
    }
}
