using GraduationProject.Application.Common.Results;
using GraduationProject.Application.Contracts.Repositories;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.SupportTickets.Queries.GetSupportTickets
{
    public class GetSupportTicketsQueryHandler
     : IRequestHandler<GetSupportTicketsQuery, Result<List<SupportTicketDto>>>
    {
        private readonly IUnitOfWork unitOfWork;

        public GetSupportTicketsQueryHandler(IUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }

        public async Task<Result<List<SupportTicketDto>>> Handle(
            GetSupportTicketsQuery request,
            CancellationToken cancellationToken)
        {
            var query = unitOfWork.SupportTickets.Query();

            
            if (request.Status.HasValue)
            {
                query = query.Where(x => x.Status == request.Status.Value);
            }

            
            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                query = query.Where(x =>
                    x.FullName.Contains(request.Search) ||
                    x.Email.Contains(request.Search) ||
                    x.Subject.Contains(request.Search));
            }

            
            var tickets = await query
                .OrderByDescending(x => x.CreatedAt)
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(x => new SupportTicketDto
                {
                    Id = x.Id,
                    FullName = x.FullName,
                    Email = x.Email,
                    Subject = x.Subject,
                    Status = x.Status,
                    CreatedAt = x.CreatedAt
                })
                .ToListAsync(cancellationToken);

            return Result<List<SupportTicketDto>>.Success(tickets);
        }
    }
}
