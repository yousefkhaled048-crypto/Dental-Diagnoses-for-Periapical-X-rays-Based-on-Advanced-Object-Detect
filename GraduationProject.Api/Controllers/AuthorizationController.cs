using GraduationProject.Api.Common.Responses;
using GraduationProject.Application.Features.Authorization.Commands.AddRoleToUser;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace GraduationProject.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthorizationController : ControllerBase
    {
        private readonly IMediator mediator;

        public AuthorizationController(IMediator mediator)
        {
            this.mediator = mediator;
        }
        [HttpPost("AddRoleToUser")]
        [SwaggerOperation(
           Summary = "Assign role to user",
           Description = "Assign an existing role to a specific user."
       )]
        public async Task<IActionResult> AssignRoleToUser(AddRoleToUserCommand command)
        {
            var result = await mediator.Send(command);
            return result.ToActionResult();
        }
    }
}
