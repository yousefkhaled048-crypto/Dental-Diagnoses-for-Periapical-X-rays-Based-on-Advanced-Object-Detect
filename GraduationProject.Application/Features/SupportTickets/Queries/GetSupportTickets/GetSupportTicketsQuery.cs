using GraduationProject.Application.Common.Results;
using GraduationProject.Data.Enums;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.SupportTickets.Queries.GetSupportTickets
{
    public class GetSupportTicketsQuery : IRequest<Result<List<SupportTicketDto>>>
    {
        public SupportTicketStatus? Status { get; set; }
        public string? Search { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
    public class SupportTicketDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public SupportTicketStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
