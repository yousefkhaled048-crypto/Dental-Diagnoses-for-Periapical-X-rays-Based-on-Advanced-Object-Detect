using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Data.Models
{
    public class TreatmentRecommendation
    {
        public int Id { get; set; }

        public int ScanId { get; set; }

        public Scan Scan { get; set; } = null!;

        public string Recommendation { get; set; } = null!;

        public bool IsApprovedByDoctor { get; set; } = false;
        public string Finding { get; set; }

        public string Severity { get; set; }

        public string Specialist { get; set; }

      
        public DateTime CreatedAt { get; set; }
            = DateTime.Now;
    }
}
