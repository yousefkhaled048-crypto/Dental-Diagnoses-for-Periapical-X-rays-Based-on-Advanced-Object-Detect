using GraduationProject.Api.Common.Responses;
using GraduationProject.Application.Common.Results;
using GraduationProject.Application.Features.FavoriteDoctors.Commands.AddDoctorToFavorites;
using GraduationProject.Application.Features.FavoriteDoctors.Commands.RemoveDoctorFromFavorites;
using GraduationProject.Application.Features.FavoriteDoctors.Queries.GetFavoriteDoctors;
using GraduationProject.Infrastructure.Migrations;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace GraduationProject.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FavoriteDoctorsController : ControllerBase
    {
        private readonly IMediator mediator;

        public FavoriteDoctorsController(IMediator mediator)
        {
            this.mediator = mediator;
        }
        [HttpPost("{doctorId}")]
        [Authorize(Roles = "Patient")]
        [SwaggerOperation(
    Summary = "Add doctor to favorites",
    Description = "Allows a patient to add a doctor to their favorite doctors list."
)]
        [ProducesResponseType(typeof(Result<string>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> AddToFavorites(int doctorId)
        {
            var result = await mediator.Send(
                new AddDoctorToFavoritesCommand(doctorId));

            return result.ToActionResult();
        }
        [HttpGet]
        [Authorize(Roles = "Patient")]
        [SwaggerOperation(
    Summary = "Get favorite doctors",
    Description = "Returns all doctors marked as favorite by the current patient."
)]
        [ProducesResponseType(typeof(Result<List<FavoriteDoctorDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetFavorites()
        {
            var result = await mediator.Send(new GetFavoriteDoctorsQuery());

            return result.ToActionResult();
        }
        [HttpDelete("{doctorId}")]
        [Authorize(Roles = "Patient")]
        [SwaggerOperation(
    Summary = "Remove doctor from favorites",
    Description = "Removes a doctor from the patient's favorite list."
)]
        [ProducesResponseType(typeof(Result<string>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> RemoveFromFavorites(int doctorId)
        {
            var result = await mediator.Send(
                new RemoveDoctorFromFavoritesCommand(doctorId));

            return result.ToActionResult();
        }
    }
}
