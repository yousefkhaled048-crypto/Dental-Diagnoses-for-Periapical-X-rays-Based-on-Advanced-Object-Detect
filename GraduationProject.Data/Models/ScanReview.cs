using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Data.Models
{
    public class ScanReview
    {
        public int Id { get; set; }

        public int ScanId { get; set; }
        public Scan Scan { get; set; } = null!;

        public int DoctorId { get; set; }
        public doctor Doctor { get; set; } = null!;

        public string Diagnosis { get; set; } = null!;
        public string Finding { get; set; } = null!;
        public string? Notes { get; set; }

        public string? Recommendations { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
