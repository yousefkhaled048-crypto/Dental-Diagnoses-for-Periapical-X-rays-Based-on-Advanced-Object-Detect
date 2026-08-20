using GraduationProject.Application.Common.Results;
using GraduationProject.Application.Contracts.Repositories;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.SupportTickets.Queries.GetSupportTicketById
{
    public class GetSupportTicketByIdQueryHandler
     : IRequestHandler<GetSupportTicketByIdQuery, Result<SupportTicketDetailsDto>>
    {
        private readonly IUnitOfWork unitOfWork;

        public GetSupportTicketByIdQueryHandler(IUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }

        public async Task<Result<SupportTicketDetailsDto>> Handle(
            GetSupportTicketByIdQuery request,
            CancellationToken cancellationToken)
        {
            var ticket = await unitOfWork.SupportTickets.Query()
                .FirstOrDefaultAsync(x => x.Id == request.TicketId, cancellationToken);

            if (ticket is null)
                return Result<SupportTicketDetailsDto>.Failure(
                    ResultStatus.NotFound,
                    "Ticket not found");

            var dto = new SupportTicketDetailsDto
            {
                Id = ticket.Id,
                FullName = ticket.FullName,
                Email = ticket.Email,
                Subject = ticket.Subject,
                Message = ticket.Message,
                AdminReply = ticket.AdminReply,
                Status = ticket.Status,
                CreatedAt = ticket.CreatedAt,
                RepliedAt = ticket.RepliedAt
            };

            return Result<SupportTicketDetailsDto>.Success(dto);
        }
    }
}
