using GraduationProject.Application.Common.Results;
using GraduationProject.Application.Contracts.Repositories;
using GraduationProject.Application.Contracts.Services;
using GraduationProject.Data.Enums;
using GraduationProject.Data.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.SupportTickets.Commands.CreateSupportTicket
{
    public class CreateSupportTicketCommandHandler
  : IRequestHandler<CreateSupportTicketCommand, Result<string>>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly INotificationService notificationService;

        public CreateSupportTicketCommandHandler(IUnitOfWork unitOfWork,
            INotificationService notificationService)
        {
            this.unitOfWork = unitOfWork;
            this.notificationService = notificationService;
        }

        public async Task<Result<string>> Handle(
            CreateSupportTicketCommand request,
            CancellationToken cancellationToken)
        {
            var ticket = new SupportTicket
            {
                FullName = request.FullName,
                Email = request.Email,
                Subject = request.Subject,
                Message = request.Message,
                Status = SupportTicketStatus.New,
                CreatedAt = DateTime.Now
            };

            
            await unitOfWork.SupportTickets.AddAsync(ticket);
            await unitOfWork.SaveAsync();
            await notificationService.SendToRoleAsync(
       "Admin",
       "New Support Ticket",
       $"New ticket from {request.FullName}: {request.Subject}",
       NotificationType.Info
   );
            return Result<string>.Success("Support ticket created successfully");
        }
    }

}
