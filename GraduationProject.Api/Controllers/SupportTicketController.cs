using GraduationProject.Api.Common.Responses;
using GraduationProject.Application.Common.Results;
using GraduationProject.Application.Features.SupportTickets.Commands.CreateSupportTicket;
using GraduationProject.Application.Features.SupportTickets.Commands.ReplySupportTicket;
using GraduationProject.Application.Features.SupportTickets.Queries.GetSupportTicketById;
using GraduationProject.Application.Features.SupportTickets.Queries.GetSupportTickets;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace GraduationProject.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SupportTicketController : ControllerBase
    {
        private readonly IMediator mediator;

        public SupportTicketController(IMediator mediator)
        {
            this.mediator = mediator;
        }
        [HttpPost("create-support-ticket")]
        [AllowAnonymous] 
        [SwaggerOperation(
    Summary = "Create support ticket",
    Description = "Allows user to create a support ticket by sending full details."
)]
        [ProducesResponseType(typeof(Result<string>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateSupportTicket([FromBody] CreateSupportTicketCommand command)
        {
            var result = await mediator.Send(command);

            return result.ToActionResult();
        }

        [HttpGet("support-tickets")]
        [Authorize(Roles = "Admin")] // لو الداتا دي للإدمن فقط (اختياري)
        [SwaggerOperation(
    Summary = "Get support tickets",
    Description = "Retrieves a list of support tickets with optional filters."
)]
        [ProducesResponseType(typeof(Result<List<SupportTicketDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetTickets([FromQuery] GetSupportTicketsQuery query)
        {
            var result = await mediator.Send(query);

            return result.ToActionResult();
        }

        [HttpGet("support-tickets/{id}")]
        [Authorize(Roles = "Admin")] 
        [SwaggerOperation(
    Summary = "Get support ticket by id",
    Description = "Retrieves a specific support ticket using its unique identifier."
)]
        [ProducesResponseType(typeof(Result<SupportTicketDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetTicketById(int id)
        {
            var result = await mediator.Send(new GetSupportTicketByIdQuery
            {
                TicketId = id
            });

            return result.ToActionResult();
        }
        [HttpPost("support-tickets/reply")]
        [Authorize(Roles = "Admin")]
        [SwaggerOperation(
    Summary = "Reply to support ticket",
    Description = "Allows admin to send a reply to a specific support ticket."
)]
        [ProducesResponseType(typeof(Result<string>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> ReplySupportTicket([FromBody] ReplySupportTicketCommand command)
        {
            var result = await mediator.Send(command);

            return result.ToActionResult();
        }
    }
}
