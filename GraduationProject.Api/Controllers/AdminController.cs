using GraduationProject.Api.Common.Responses;
using GraduationProject.Application.Common.Results;
using GraduationProject.Application.Contracts.Identity;
using GraduationProject.Application.Features.Admin.Commands.CreateAIModel;
using GraduationProject.Application.Features.Admin.Commands.DeleteAIModel;
using GraduationProject.Application.Features.Admin.Commands.RejectDoctor;
using GraduationProject.Application.Features.Admin.Commands.RejectUser;
using GraduationProject.Application.Features.Admin.Commands.SendEmail;
using GraduationProject.Application.Features.Admin.Commands.ToggleUserStatus;
using GraduationProject.Application.Features.Admin.Commands.UpdateAIModel;
using GraduationProject.Application.Features.Admin.Commands.VerifyDoctor;
using GraduationProject.Application.Features.Admin.DTOs;
using GraduationProject.Application.Features.Admin.Queries.GetAdminAnalysiz;
using GraduationProject.Application.Features.Admin.Queries.GetAdminDashboard;
using GraduationProject.Application.Features.Admin.Queries.GetAIModelById;
using GraduationProject.Application.Features.Admin.Queries.GetAllAIModels;
using GraduationProject.Application.Features.Admin.Queries.GetAllUsers;
using GraduationProject.Application.Features.Admin.Queries.GetDoctorsByStatus;
using GraduationProject.Application.Features.Admin.Queries.GetDoctorsOnly;
using GraduationProject.Application.Features.Admin.Queries.GetFilteredPendingDoctors;
using GraduationProject.Application.Features.Admin.Queries.GetPatients;
using GraduationProject.Application.Features.Admin.Queries.GetPendingDoctorById;
using GraduationProject.Application.Features.Admin.Queries.GetPendingUsers;
using GraduationProject.Application.Features.Admin.Queries.GetReceptionists;
using GraduationProject.Application.Features.Admin.Queries.GetRejectedDoctors;
using GraduationProject.Application.Features.Admin.Queries.GetRejectedUsers;
using GraduationProject.Application.Features.Admin.Queries.GetStats;
using GraduationProject.Application.Features.Admin.Queries.GetStudents;
using GraduationProject.Application.Features.Admin.Queries.GetUserById;
using GraduationProject.Application.Features.Admin.Queries.GetVerifiedDoctors;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace GraduationProject.Api.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	[Authorize(Roles = "Admin")] 
	public class AdminController : ControllerBase
	{
		private readonly IMediator _mediator;
		private readonly ICurrentUserService _currentUserService;

		public AdminController(IMediator mediator, ICurrentUserService currentUserService)
		{
			_mediator = mediator;
			_currentUserService = currentUserService;
		}

		#region Dashboard & Statistics

		[HttpGet("stats/summary")]
		public async Task<IActionResult> GetStats()
		{
			
			var result = await _mediator.Send(new GetDashboardStatsQuery());
			return result.ToActionResult();
		}

		#endregion

		#region User Verification (Doctors & Students)

		[HttpGet("doctors/pending")]
		public async Task<IActionResult> GetPendingUsers()
		{
			var result = await _mediator.Send(new GetPendingUsersQuery());
			return result.ToActionResult();
		}

		[HttpGet("pendingById/{id}")]
		public async Task<IActionResult> GetPendingDoctorById(int id)
		{
			var result = await _mediator.Send(new GetPendingDoctorByIdQuery(id));

			if (result.Status == ResultStatus.NotFound) return NotFound(result);

			return Ok(result);
		}

		[HttpPost("pending-doctors/filter")]
		public async Task<IActionResult> FilterPendingDoctors([FromBody] FilterPendingDoctorsQuery query)
		{
			var result = await _mediator.Send(query);
			return Ok(result);
		}

		[HttpPost("doctors/{id}/verify")]
		public async Task<IActionResult> Verify(string id, [FromBody] VerifyUserRequest request)
		{
			
			var result = await _mediator.Send(new VerifyUserCommand(id, request.Note));
			return result.ToActionResult();
		}

		[HttpPost("doctors/{id}/reject")]
		public async Task<IActionResult> Reject(string id, [FromBody] RejectUserRequest request)
		{
			var result = await _mediator.Send(new RejectUserCommand(id, request.Reason));
			return result.ToActionResult();
		}

		[HttpGet("doctors/rejected")]
		public async Task<IActionResult> GetRejected()
		{
			var result = await _mediator.Send(new GetRejectedUsersQuery());
			return result.ToActionResult();
		}

		#endregion

		#region User Management (All Roles)

		[HttpPost("users/all")]
		public async Task<IActionResult> GetAllUsers([FromQuery] GetAllUsersQuery filter)
		{
			var result = await _mediator.Send(filter);
			return result.ToActionResult();
		}

		[HttpGet("users/{id}")]
		public async Task<IActionResult> GetUserById(string id)
		{
			var result = await _mediator.Send(new GetUserByIdQuery(id));

			return result.Status switch
			{
				ResultStatus.Success => Ok(result),
				ResultStatus.NotFound => NotFound(result),
				_ => BadRequest(result)
			};
		}

		[HttpGet("doctors-only")]
		public async Task<IActionResult> GetDoctorsOnly()
		{
			var result = await _mediator.Send(new GetDoctorsQuery());
			return Ok(result);
		}

		[HttpPost("doctors/status")] 
		public async Task<IActionResult> GetDoctorsByStatus([FromBody] GetDoctorsByStatusQuery request)
		{
			var result = await _mediator.Send(request);
			return Ok(result);
		}

		[HttpGet("users/patients")]
		public async Task<IActionResult> GetPatients()
		{
			var result = await _mediator.Send(new GetPatientsQuery());
			return result.ToActionResult();
		}

		[HttpGet("users/students")]
		public async Task<IActionResult> GetStudents()
		{
			var result = await _mediator.Send(new GetStudentsQuery());
			return result.ToActionResult();
		}

		[HttpGet("users/receptionists")]
		public async Task<IActionResult> GetReceptionists()
		{
			var result = await _mediator.Send(new GetReceptionistsQuery());
			return result.ToActionResult();
		}

		[HttpPut("users/{id}/toggle-status")]
		public async Task<IActionResult> ToggleStatus(string id)
		{
			var result = await _mediator.Send(new ToggleUserStatusCommand(id));
			return result.ToActionResult();
		}

		#endregion

		#region Communications

		[HttpPost("broadcast-email")]
		public async Task<IActionResult> SendBroadcastEmail([FromBody] SendEmailCommand command)
		{
			
			var result = await _mediator.Send(command);
			return result.ToActionResult();
		}
        [HttpGet("verified")]
		[Authorize(Roles ="Admin")] 
        [SwaggerOperation(
    Summary = "Get verified doctors",
    Description = "Retrieves all doctors whose verification status is approved."
)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetVerifiedDoctors()
        {
            var result = await _mediator.Send(new GetVerifiedDoctorsQuery());

            return result.ToActionResult();
        }
        [HttpGet("rejected-doctors")]
        [SwaggerOperation(
    Summary = "Get rejected doctors",
    Description = "Retrieves all rejected doctors."
)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetRejectedDoctors()
        {
            var result = await _mediator.Send(new GetRejectedDoctorsQuery());

            return result.ToActionResult();
        }

		[Authorize(Roles = "Admin")]
        [HttpGet("dashboard")]
        [SwaggerOperation(
    Summary = "Get admin dashboard statistics",
    Description = "Returns dashboard statistics including patients, doctors, appointments and revenue."
)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetAdminDashboard()
        {
            var result = await _mediator.Send(new GetAdminDashboardQuery());
            return result.ToActionResult();
        }


        [HttpPost("verify-doctor/{doctorId}")]
        [SwaggerOperation(
            Summary = "Verify doctor account",
            Description = "Approves and verifies a doctor account by Admin."
        )]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> VerifyDoctor(int doctorId)
        {
            var command = new VerifyDoctorCommand(doctorId);

            var result = await _mediator.Send(command);
            return result.ToActionResult();
        }

        [HttpPost("reject-doctor/{doctorId}")]
        [SwaggerOperation(
    Summary = "Reject doctor account",
    Description = "Rejects a doctor account by Admin with a reason."
)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> RejectDoctor(int doctorId, [FromBody] string reason)
        {
            var command = new RejectDoctorCommand(doctorId, reason);

            var result = await _mediator.Send(command);
            return result.ToActionResult();
        }


        [HttpPost("create")]
        [SwaggerOperation(
        Summary = "Create AI Model",
        Description = "Creates a new AI model record with training and deployment details."
    )]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateAIModel([FromBody] CreateAIModelCommand command)
        {
            var result = await _mediator.Send(command);
            return result.ToActionResult();
        }
        [HttpGet]
        [SwaggerOperation(
          Summary = "Get all AI models",
          Description = "Returns a list of all trained AI models with basic information."
      )]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllAIModels()
        {
            var query = new GetAllAIModelsQuery();

            var result = await _mediator.Send(query);

            return result.ToActionResult();
        }
        [HttpGet("{id}")]
        [SwaggerOperation(
          Summary = "Get AI model by id",
          Description = "Returns full AI model details including training information."
      )]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetAIModelById(int id)
        {
            var query = new GetAIModelByIdQuery(id);

            var result = await _mediator.Send(query);

            return result.ToActionResult();
        }
        [HttpPut("{id}")]
        [SwaggerOperation(
          Summary = "Update AI model",
          Description = "Updates an existing AI model including training and performance details."
      )]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateAIModel(int id, [FromBody] UpdateAIModelCommand command)
        {
            var updatedCommand = command with { Id = id };

            var result = await _mediator.Send(updatedCommand);

            return result.ToActionResult();
        }
        [HttpDelete("{id}")]
        [SwaggerOperation(
           Summary = "Delete AI model",
           Description = "Deletes an AI model permanently from the system."
       )]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteAIModel(int id)
        {
            var command = new DeleteAIModelCommand(id);

            var result = await _mediator.Send(command);

            return result.ToActionResult();
        }

        [HttpGet("dashboard-analysis")]
        [SwaggerOperation(
    Summary = "Get admin dashboard analytics",
    Description = "Returns dashboard statistics, patient growth, appointments chart, top doctors, and revenue chart data."
)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetAdminDashboardAnalytics()
        {
            var query = new GetAdminAnalysizQuery();

            var result = await _mediator.Send(query);

            return result.ToActionResult();
        }
        #endregion
    }
}
