using GraduationProject.Api.Common.Responses;
using GraduationProject.Application.Common.Results;
using GraduationProject.Application.Features.Allergies.Commands.AddAllergy;
using GraduationProject.Application.Features.Allergies.Queries.GetAllAllergies;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace GraduationProject.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AllergiesController : ControllerBase
    {
        private readonly IMediator mediator;

        public AllergiesController(IMediator mediator)
        {
            this.mediator = mediator;
        }
        [HttpGet]
        [SwaggerOperation(
    Summary = "Get all allergies",
    Description = "Retrieves all allergy records from the system."
)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetAllAllergies()
        {
            var result = await mediator.Send(new GetAllAllergiesQuery());

            return result.ToActionResult();
        }
        [HttpPost]
        [SwaggerOperation(
          Summary = "Add new allergy",
          Description = "Creates a new allergy record in the system."
      )]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> AddAllergy([FromBody] AddAllergyCommand command)
        {
            var result = await mediator.Send(command);

            return result.ToActionResult();
        }
    }
}
