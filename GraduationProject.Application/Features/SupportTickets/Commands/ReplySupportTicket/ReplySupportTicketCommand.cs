using GraduationProject.Application.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.SupportTickets.Commands.ReplySupportTicket
{
    public class ReplySupportTicketCommand : IRequest<Result<string>>
    {
        public int TicketId { get; set; }
        public string Reply { get; set; } = string.Empty;
    }
}
