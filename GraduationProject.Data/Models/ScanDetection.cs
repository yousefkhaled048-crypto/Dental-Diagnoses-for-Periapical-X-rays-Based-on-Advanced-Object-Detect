using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Data.Models
{
    public class ScanDetection
    {
        public int Id { get; set; }

        public int ScanId { get; set; }

        public Scan Scan { get; set; } = null!;

        public string ClassName { get; set; } = null!;

        public double Confidence { get; set; }

        public double X1 { get; set; }

        public double Y1 { get; set; }

        public double X2 { get; set; }

        public double Y2 { get; set; }

        public DateTime CreatedAt { get; set; }
            = DateTime.UtcNow;
    }
}
