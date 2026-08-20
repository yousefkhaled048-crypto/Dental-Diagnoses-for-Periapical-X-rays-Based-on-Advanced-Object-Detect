using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Data.Models
{
    public class CaseStudy
    {
        public int Id { get; set; }

        public string Title { get; set; }

        public string? Description { get; set; }

        public string? ScanUrl { get; set; }

        public int DoctorId { get; set; }
        public doctor Doctor { get; set; }

       
        public ICollection<CaseStudyView> Views { get; set; }
            = new List<CaseStudyView>();
    }

}
