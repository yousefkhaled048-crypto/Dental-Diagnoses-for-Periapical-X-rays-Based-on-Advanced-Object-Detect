using GraduationProject.Application.Common.Results;
using GraduationProject.Application.Contracts.ExternalServices;
using GraduationProject.Application.Contracts.Repositories;
using GraduationProject.Application.Contracts.Services;
using GraduationProject.Data.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.SupportTickets.Commands.ReplySupportTicket
{
    public class ReplySupportTicketCommandHandler
        : IRequestHandler<ReplySupportTicketCommand, Result<string>>
    {
        private readonly IUnitOfWork unitOfWork;
      
        private readonly IEmailService emailService;

        public ReplySupportTicketCommandHandler(
            IUnitOfWork unitOfWork,
           
            IEmailService emailService)
        {
            this.unitOfWork = unitOfWork;
            
            this.emailService = emailService;
        }

        public async Task<Result<string>> Handle(
            ReplySupportTicketCommand request,
            CancellationToken cancellationToken)
        {
            var ticket = await unitOfWork.SupportTickets.Query()
                .FirstOrDefaultAsync(x => x.Id == request.TicketId, cancellationToken);

            if (ticket is null)
                return Result<string>.Failure(ResultStatus.NotFound, "Ticket not found");

            if (!string.IsNullOrEmpty(ticket.AdminReply))
                return Result<string>.Failure(ResultStatus.Conflict, "Ticket already answered");

            ticket.AdminReply = request.Reply;
            ticket.Status = SupportTicketStatus.Resolved;
            ticket.RepliedAt = DateTime.Now;

            await unitOfWork.SaveAsync();

            await emailService.SendEmailAsync(
      ticket.Email,
      "Support Ticket Reply",
      $"Your ticket has been answered:\n\n{request.Reply}"
  );

            return Result<string>.Success("Reply sent successfully");
        }
    }
}
