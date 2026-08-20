using GraduationProject.Api.Common.Responses;
using GraduationProject.Application.Common.Results;
using GraduationProject.Application.Features.FeedBacks.Commands.CreateFeedback;
using GraduationProject.Application.Features.FeedBacks.Commands.DeleteFeedback;
using GraduationProject.Application.Features.FeedBacks.Commands.UpdateFeedback;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace GraduationProject.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FeedBacksController : ControllerBase
    {
        private readonly IMediator mediator;

        public FeedBacksController(IMediator mediator)
        {
            this.mediator = mediator;
        }

        [HttpPost]
        [Authorize]
        [SwaggerOperation(
    Summary = "Create feedback",
    Description = "Allows user to submit feedback for a doctor or service."
)]
        [ProducesResponseType(typeof(Result<int>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Create([FromBody] CreateFeedbackCommand command)
        {
            var result = await mediator.Send(command);

            return result.ToActionResult();
        }
        [HttpPut]
        [Authorize]
        [SwaggerOperation(
    Summary = "Update feedback",
    Description = "Allows user to update existing feedback for an appointment."
)]
        [ProducesResponseType(typeof(Result<string>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Update([FromBody] UpdateFeedbackCommand command)
        {
            var result = await mediator.Send(command);

            return result.ToActionResult();
        }

        [HttpDelete("{appointmentId}")]
        [Authorize]
        [SwaggerOperation(
    Summary = "Delete feedback",
    Description = "Allows user to delete feedback for a specific appointment."
)]
        [ProducesResponseType(typeof(Result<string>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Delete(int appointmentId)
        {
            var result = await mediator.Send(new DeleteFeedbackCommand
            {
                AppointmentId = appointmentId
            });

            return result.ToActionResult();
        }
    }
}
