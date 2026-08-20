using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Data.Models
{
    public class Conversation
    {
        public int Id { get; set; }

        public string PatientId { get; set; }

        public int DoctorId { get; set; }

        public DateTime CreatedAt { get; set; }

        public ICollection<ChatMessage> Messages { get; set; }
    }
}
