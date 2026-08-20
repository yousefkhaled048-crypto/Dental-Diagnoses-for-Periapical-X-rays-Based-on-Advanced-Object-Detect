using GraduationProject.Data.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Data.Models
{
    public class SupportTicket
    {
        public int Id { get; set; }

        public string FullName { get; set; }
        public string Email { get; set; }

        public string Subject { get; set; }
        public string Message { get; set; }

        public SupportTicketStatus Status { get; set; }

        public string? AdminReply { get; set; }
        public DateTime? RepliedAt { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public string? UserId { get; set; }
    }
}
