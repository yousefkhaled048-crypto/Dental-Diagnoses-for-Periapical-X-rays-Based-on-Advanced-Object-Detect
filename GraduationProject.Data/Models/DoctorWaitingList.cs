using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Data.Models
{
    public class DoctorWaitingList : BaseEntity
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public Patient Patient { get; set; } = null!;

        public int DoctorId { get; set; }
        public doctor Doctor { get; set; } = null!;



        public bool IsNotified { get; set; } = false;
    }
}
