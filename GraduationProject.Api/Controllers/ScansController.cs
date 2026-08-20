using GraduationProject.Api.Common.Responses;
using GraduationProject.Application.Common.Results;
using GraduationProject.Application.Contracts.Services;
using GraduationProject.Application.Features.Scans.Commands.AddReviewScan;
using GraduationProject.Application.Features.Scans.Commands.AnalyzePatientSymptoms;
using GraduationProject.Application.Features.Scans.Commands.CreateScan;
using GraduationProject.Application.Features.Scans.Commands.GenerateTreatmentRecommendation;
using GraduationProject.Application.Features.Scans.Commands.RejectScan;
using GraduationProject.Application.Features.Scans.Commands.ReopenScan;
using GraduationProject.Application.Features.Scans.Commands.StartReview;
using GraduationProject.Application.Features.Scans.Queries.GetAnnotatedImage;

//using GraduationProject.Application.Features.Scans.Dtos;
using GraduationProject.Application.Features.Scans.Queries.GetMyScans;
using GraduationProject.Application.Features.Scans.Queries.GetPatientScans;
using GraduationProject.Application.Features.Scans.Queries.GetScanDetails;
using GraduationProject.Application.Features.Scans.Queries.GetScanReport;
using GraduationProject.Application.Features.Scans.Queries.GetScanReview;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace GraduationProject.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ScansController : ControllerBase
    {
        private readonly IMediator mediator;

        public ScansController(IMediator mediator)
        {
            this.mediator = mediator;
        }
        [HttpPost]
        [Authorize(Roles = "Doctor")]
        [SwaggerOperation(
          Summary = "Upload scan",
          Description = "Uploads a medical scan file and links it to a patient."
      )]
        [ProducesResponseType(typeof(Result<int>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Create([FromForm] CreateScanCommand command)
        {
            var result = await mediator.Send(command);

            return result.ToActionResult();
        }
        [HttpGet("my-scans")]
        [Authorize(Roles = "Doctor")]
        [SwaggerOperation(
    Summary = "Get my scans",
    Description = "Returns all scans that belong to the currently logged-in doctor."
)]
        //[ProducesResponseType(typeof(Result<List<GetMyScansResponse>>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetMyScans()
        {
            var result = await mediator.Send(new GetMyScansQuery());

            return result.ToActionResult();
        }
        [HttpGet("{scanId}")]
        
        [SwaggerOperation(
    Summary = "Get scan details",
    Description = "Returns detailed information about a specific scan that belongs to the currently logged-in doctor."
)]
        
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetDetails(int scanId)
        {
            var result = await mediator.Send(
                new GetScanDetailsQuery(scanId));

            return result.ToActionResult();
        }


        [HttpPost("review")]
       
        [SwaggerOperation(
          Summary = "Add scan review",
          Description = "Allows doctor to add findings and recommendations for a scan."
      )]
        [ProducesResponseType(typeof(Result<string>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> AddReview( [FromBody] AddReviewScanCommand command)
        {
           

            var result = await mediator.Send(command);

            return result.ToActionResult();
        }
        [HttpGet("{scanId}/review")]
     
        [SwaggerOperation(
    Summary = "Get scan review",
    Description = "Returns the doctor's review for a specific scan, including diagnosis, notes, findings, and recommendations."
)]
        
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetReview([FromRoute] int scanId)
        {
            var result = await mediator.Send(
                new GetScanReviewQuery(scanId));

            return result.ToActionResult();
        }


        [HttpGet("patient/{patientId}")]
       
        [SwaggerOperation(
    Summary = "Get patient scans",
    Description = "Returns all scans associated with a specific patient."
)]
        
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetPatientScans([FromRoute] int patientId)
        {
            var result = await mediator.Send(
                new GetPatientScansQuery(patientId));

            return result.ToActionResult();
        }

        [HttpGet("{id}/annotated-image")]
        [Authorize(Roles = "Doctor")]
        [SwaggerOperation(
    Summary = "Get annotated scan image",
    Description = "Returns the AI-annotated image for a specific scan."
)]
        [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetAnnotatedImage([FromRoute] int id)
        {
          var result = await mediator.Send(new  GetAnnotatedImageQuery(id));
            return result.ToActionResult();
        }
        [HttpGet("{id}/report")]
        
        [SwaggerOperation(
    Summary = "Get scan report",
    Description = "Returns the AI-generated report for a specific scan including diagnosis, findings, and recommendations."
)]
        
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetReport([FromRoute] int id)
        {
            var result = await mediator.Send(
                new GetScanReportQuery(id));

            return result.ToActionResult();
        }
        [HttpPost("treatment-recommendation")]
        public async Task<IActionResult> GenerateTreatmentRecommendation(IFormFile formFile)
        {
            var result = await mediator.Send(
                new GenerateTreatmentRecommendationCommand { File = formFile });


            return result.ToActionResult();
        }

        [HttpPost("analyze-symptoms")]
        public async Task<IActionResult> AnalyzeSymptoms(
    [FromBody] SymptomAnalysisRequest request)
        {
            var result = await mediator.Send(
                new AnalyzePatientSymptomsCommand(request));

            return Ok(result);
        }
        //   [HttpGet("{id}")]
        //   [Authorize(Roles = "Doctor,Receptionist")]
        //   [SwaggerOperation(
        //     Summary = "Get scan details",
        //     Description = "Returns detailed information about a specific scan."
        // )]
        //   [ProducesResponseType(typeof(Result<ScanDetailsDto>), StatusCodes.Status200OK)]
        //   [ProducesResponseType(StatusCodes.Status404NotFound)]
        //   [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        //   public async Task<IActionResult> GetById(int id)
        //   {
        //       var query = new GetScanDetailsQuery { Id = id };

        //       var result = await mediator.Send(query);

        //       return result.ToActionResult();
        //   }



        //   [HttpPatch("{scanId}/start-review")]
        //   [Authorize(Roles = "Doctor")]
        //   [SwaggerOperation(
        //     Summary = "Start scan review",
        //     Description = "Marks scan as in-review so doctor can begin analyzing it."
        // )]
        //   [ProducesResponseType(typeof(Result<string>), StatusCodes.Status200OK)]
        //   [ProducesResponseType(StatusCodes.Status404NotFound)]
        //   [ProducesResponseType(StatusCodes.Status403Forbidden)]
        //   public async Task<IActionResult> StartReview(int scanId)
        //   {
        //       var command = new StartReviewCommand(scanId);

        //       var result = await mediator.Send(command);

        //       return result.ToActionResult();
        //   }

        //   [HttpPatch("{scanId}/reject")]
        //   [Authorize(Roles = "Doctor")]
        //   [SwaggerOperation(
        //     Summary = "Reject scan",
        //     Description = "Marks scan as rejected if it's not valid for medical review."
        // )]
        //   [ProducesResponseType(typeof(Result<string>), StatusCodes.Status200OK)]
        //   [ProducesResponseType(StatusCodes.Status404NotFound)]
        //   [ProducesResponseType(StatusCodes.Status403Forbidden)]
        //   public async Task<IActionResult> Reject(int scanId)
        //   {
        //       var command = new RejectScanCommand(scanId);

        //       var result = await mediator.Send(command);

        //       return result.ToActionResult();
        //   }
        //   [HttpPatch("{scanId}/reopen")]
        //   [Authorize(Roles = "Doctor")]
        //   [SwaggerOperation(
        //    Summary = "Reopen scan",
        //    Description = "Reopens a previously rejected or reviewed scan for further processing."
        //)]
        //   [ProducesResponseType(typeof(Result<string>), StatusCodes.Status200OK)]
        //   [ProducesResponseType(StatusCodes.Status404NotFound)]
        //   [ProducesResponseType(StatusCodes.Status403Forbidden)]
        //   public async Task<IActionResult> Reopen(int scanId)
        //   {
        //       var command = new ReopenScanCommand(scanId);

        //       var result = await mediator.Send(command);

        //       return result.ToActionResult();
        //   }
    }
}
