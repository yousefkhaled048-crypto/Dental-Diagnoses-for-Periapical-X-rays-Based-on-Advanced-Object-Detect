using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Data.Models
{
    public class ChatMessage
    {
        public int Id { get; set; }

        public int ConversationId { get; set; }

        public string SenderId { get; set; }

        public string Message { get; set; }

        public DateTime SentAt { get; set; }

        public bool IsRead { get; set; }

        public Conversation Conversation { get; set; }
    }
}
