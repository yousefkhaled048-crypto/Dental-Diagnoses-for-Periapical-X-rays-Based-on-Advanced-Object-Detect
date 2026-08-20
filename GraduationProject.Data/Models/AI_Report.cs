using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Data.Models
{
    public class AI_Report
    {
        [Key]
        public int ReportId { get; set; }

        public int ScanId { get; set; }

        public Scan Scan { get; set; } = null!;

        public int DoctorId { get; set; }

        public doctor Doctor { get; set; } = null!;

        public string Summary { get; set; } = null!;

        public DateTime CreatedAt { get; set; }
            = DateTime.UtcNow;
    }

}
