using GraduationProject.Api.Common.Responses;
using GraduationProject.Application.Common.PaginatedResults;
using GraduationProject.Application.Common.Results;
using GraduationProject.Application.Features.Appointments.Dtos;
using GraduationProject.Application.Features.Doctors.Queries.GetDoctorById;
using GraduationProject.Application.Features.Patients.commands.AddPatient;
using GraduationProject.Application.Features.Patients.commands.AddPatientAllergy;
using GraduationProject.Application.Features.Patients.commands.BookAppointment;
using GraduationProject.Application.Features.Patients.commands.CancelAppointment;
using GraduationProject.Application.Features.Patients.commands.ChangePatientStatus;
using GraduationProject.Application.Features.Patients.commands.JoinWaitingList;
using GraduationProject.Application.Features.Patients.commands.RescheduleAppointment;
using GraduationProject.Application.Features.Patients.commands.updatepationtcommand;
using GraduationProject.Application.Features.Patients.commands.VerifyEmail;
using GraduationProject.Application.Features.Patients.Dtos;
using GraduationProject.Application.Features.Patients.Queries.DoctorByID;
using GraduationProject.Application.Features.Patients.Queries.DoctorFilteraion;
using GraduationProject.Application.Features.Patients.Queries.DownloadPrescriptionPdf;
using GraduationProject.Application.Features.Patients.Queries.GetAppointmentDetails;
using GraduationProject.Application.Features.Patients.Queries.GetAvailableSlots;
using GraduationProject.Application.Features.Patients.Queries.GetDoctorAvailableDatesForBookAppointment;
using GraduationProject.Application.Features.Patients.Queries.GetDoctorBookingDetails;
using GraduationProject.Application.Features.Patients.Queries.GetDoctorProfile;
using GraduationProject.Application.Features.Patients.Queries.GetDoctors;
using GraduationProject.Application.Features.Patients.Queries.GetDoctorSlotsPerDay;
using GraduationProject.Application.Features.Patients.Queries.GetFeedbacks;
using GraduationProject.Application.Features.Patients.Queries.GetMedicalHistory;
using GraduationProject.Application.Features.Patients.Queries.GetMyAppointments;
using GraduationProject.Application.Features.Patients.Queries.GetMyDoctors;
using GraduationProject.Application.Features.Patients.Queries.GetPatientAppointmentsDashboard;
using GraduationProject.Application.Features.Patients.Queries.GetPatientDashboard;
using GraduationProject.Application.Features.Patients.Queries.GetPatientPrescriptions;
using GraduationProject.Data.Enums;






//using GraduationProject.Application.Features.Patients.Queries.GetAvaliableSlots;
//using GraduationProject.Application.Features.Patients.Queries.PatientDashborad;




//using GraduationProject.Application.Features.Patients.Commands.CreatePatient;

using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace GraduationProject.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PatientController : ControllerBase
    {
        private readonly IMediator _mediator;
        public PatientController(IMediator mediator)
        {
            _mediator = mediator;
        }

        //[HttpPost("Register-Patient")]
        //public async Task<IActionResult> CreatePatient(CreatePatientCommand createPatientCommand)
        //{
        //    var result=await mediator.Send(createPatientCommand);
        //    return Ok(result);
        //}


        //        [HttpPut("Patient/Profile/")]
        //        public async Task<IActionResult> EditPatientById([FromBody] updatepationtcommand dto)
        //        {
        //            var result = await _mediator.Send(dto);
        //            return result.ToActionResult();
        //        }

        //        [HttpGet("{id}")]
        //        public async Task<IActionResult> GetDoctorById(int id)
        //        {
        //            Result<DoctorById_Dto> result = await _mediator.Send(new GetDoctorByIdQuery { DoctorId = id });

        //            return result.ToActionResult();
        //        }

        //        [HttpGet("profile")]
        //        public async Task<IActionResult> GetProfile()
        //        {


        //            if (!int.TryParse(User.FindFirst("sub")?.Value, out int userId))
        //                return Unauthorized();

        //            var result = await _mediator.Send(new GetPatientProfileQuery { UserId = userId });

        //            return result.ToActionResult();
        //        }


        //        //[HttpGet("{id}/available-slots")]
        //        //public async Task<IActionResult> GetAvailableSlots(int id)
        //        //{
        //        //    var result = await _mediator.Send(new GetAvaliableSlotsQuery
        //        //    {
        //        //        DoctorId = id
        //        //    });

        //        //    return result.ToActionResult();
        //        //}

        //[HttpGet("Get/Doctors")]
        //public async Task<IActionResult> GetDoctor_Filteration([FromQuery] DoctorFilterationQuery query)
        //{
        //    Result<PagedResult<DoctorFDTO>> result = await _mediator.Send(query);
        //    return result.ToActionResult();
        //}

      //  [HttpGet("all-doctors")]
      //  [SwaggerOperation(
      //    Summary = "Get doctors list",
      //    Description = "Returns paginated list of doctors with filters, sorting, and availability status."
      //)]
      //  [ProducesResponseType(StatusCodes.Status200OK)]
      //  [ProducesResponseType(StatusCodes.Status400BadRequest)]
      //  public async Task<IActionResult> GetDoctors([FromQuery] GetDoctorsQuery query)
      //  {
      //      var result = await _mediator.Send(query);
      //      return result.ToActionResult();
      //  }




        [HttpPost("register")]
        [SwaggerOperation(
             Summary = "Register new patient",
             Description = "Creates a new patient profile and links it to the authenticated user."
         )]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> RegisterPatient([FromBody] AddPatientCommand command)
        {
            var result = await _mediator.Send(command);
            return result.ToActionResult();
        }

        [HttpPost("email-verify")]
        [SwaggerOperation(
         Summary = "Verify patient email",
         Description = "Verifies patient email using verification code and returns authentication token"
     )]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> VerifyEmail(VerifyPatientEmailCommand command)
        {
            var result = await _mediator.Send(command);
            return result.ToActionResult();
        }


        [HttpGet("dashboard")]
        [SwaggerOperation(
      Summary = "Get patient dashboard",
      Description = "Returns dashboard data for the logged-in patient including stats, upcoming appointments, available doctors, recent activities, and health reminders."
  )]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetDashboard()
        {
            var result = await _mediator.Send(new GetPatientDashboardQuery());

            return result.ToActionResult();
        }


        [HttpGet("my-appointments-dashboard")]
        [SwaggerOperation(
    Summary = "Get patient appointments dashboard",
    Description = "Returns patient appointments dashboard with statistics and recent appointments."
)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetMyAppointmentsDashboard(
    [FromQuery] GetPatientAppointmentsDashboardQuery query)
        {
            var result = await _mediator.Send(query);

            return result.ToActionResult();
        }






        [HttpGet("all-doctors")]
        [SwaggerOperation(
        Summary = "Get doctors with filtering and pagination",
        Description = "Returns a paginated list of doctors with support for filtering by specialization, experience, rating, availability, gender, and sorting."
    )]
        //[ProducesResponseType(typeof(Result<PaginatedResult<DoctorCardDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetDoctors([FromQuery] GetDoctorsQuery query)
        {
            var result = await _mediator.Send(query);
            return result.ToActionResult();
        }

        [HttpGet("doctor-profile/{id:int}")]
        [SwaggerOperation(
   Summary = "Get doctor profile",
   Description = "Returns detailed profile information for a specific doctor."
)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetDoctorProfile(int id)
        {
            var result = await _mediator.Send(new GetDoctorProfileQuery(id));
            return result.ToActionResult();
        }

        [HttpPost()]
        [SwaggerOperation(
    Summary = "Book an appointment",
    Description = "Allows a patient to book an available schedule slot."
)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> BookAppointment([FromBody] BookAppointmentCommand command, [FromQuery] AppointmentType appointmentType
        , [FromQuery] PaymentMethod paymentMethod)
        {
            command.appointmentType = appointmentType;
            command.PaymentMethod = paymentMethod;
            var result = await _mediator.Send(command);
            return result.ToActionResult();
        }

        [HttpGet("doctor-booking-details/{doctorid}")]
        [SwaggerOperation(
    Summary = "Get doctor booking details",
    Description = "Returns doctor information displayed in the appointment booking page."
)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetDoctorBookingDetails(
    int doctorid)
        {
            var result = await _mediator.Send(new GetDoctorBookingDetailsQuery { DoctorId=doctorid});

            return result.ToActionResult();
        }


        [HttpGet("available-dates")]
        [SwaggerOperation(
    Summary = "Get available doctor dates",
    Description = "Returns all available dates for booking appointments for a specific doctor starting from the current time and future dates only."
)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetAvailableDatesForBookAppointment(
    [FromQuery] GetDoctorAvailableDatesForBookAppointmentQuery query)
        {
            var result = await _mediator.Send(query);

            return result.ToActionResult();
        }


        [HttpGet("available-slots")]
        [SwaggerOperation(
    Summary = "Get available doctor slots",
    Description = "Returns all available appointment slots for a specific doctor on a selected date."
)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetAvailableSlots([FromQuery] GetAvailableSlotsQuery query)
        {
            var result = await _mediator.Send(query);
            return result.ToActionResult();
        }


    







     


     

       





        [HttpGet("{appointmentId:int}")]
        [SwaggerOperation(
         Summary = "Get appointment details",
         Description = "Returns full details of a specific appointment including doctor and clinic information."
     )]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetAppointmentDetails([FromRoute] int appointmentId)
        {
            var query = new GetAppointmentDetailsQuery
            {
                AppointmentId = appointmentId
            };

            var result = await _mediator.Send(query);
            return result.ToActionResult();
        }

        [HttpPut("reschedule-my-appointment")]
        [SwaggerOperation(
  Summary = "Reschedule appointment",
  Description = "Allows patient to reschedule an appointment to another available slot."
)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> RescheduleAppointment(
  [FromBody] RescheduleMyAppointmentCommand command)
        {
            var result = await _mediator.Send(command);

            return result.ToActionResult();
        }










        [HttpGet("doctor/{doctorId:int}/slots-per-day")]
        [SwaggerOperation(
    Summary = "Get doctor slots per day",
    Description = "Returns list of dates with number of available slots for a specific doctor."
)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetDoctorSlotsPerDay([FromRoute] int doctorId)
        {
            var query = new GetDoctorSlotsPerDayQuery
            {
                DoctorId = doctorId
            };

            var result = await _mediator.Send(query);
            return result.ToActionResult();
        }
      







        [HttpPut("cancel-my-appointment")]
        [SwaggerOperation(
    Summary = "Cancel appointment",
    Description = "Allows patient to cancel an appointment with optional reason."
)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> CancelAppointment(
    [FromBody] CancelAppointmentCommand command)
        {
            var result = await _mediator.Send(command);

            return result.ToActionResult();
        }




       



        [HttpGet("prescriptions")]
        [SwaggerOperation(
    Summary = "Get patient prescriptions",
    Description = "Retrieves all prescriptions for the currently authenticated patient."
)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetPatientPrescriptions(
   )
        {
            var result = await _mediator.Send(new GetPatientPrescriptionsQuery());
            return result.ToActionResult();
        }


   //     [HttpGet("{id:int}/download")]
   //     [SwaggerOperation(
   //    Summary = "Download prescription PDF",
   //    Description = "Downloads prescription as PDF file."
   //)]
   //     [Produces("application/pdf")]
   //     [ProducesResponseType(StatusCodes.Status200OK)]
   //     [ProducesResponseType(StatusCodes.Status404NotFound)]
   //     public async Task<IActionResult> DownloadPrescriptionPdf(
   //    [FromRoute] int id)
   //     {
   //         var pdfBytes = await _mediator.Send(
   //             new DownloadPrescriptionPdfQuery
   //             {
   //                 PrescriptionId = id
   //             });

   //         return File(
   //             pdfBytes,
   //             "application/pdf",
   //             $"Prescription-{id}.pdf");
   //     }







        [HttpGet("medical-history")]
        [SwaggerOperation(
    Summary = "Get patient medical history",
    Description = "Returns approved medical records with attachments for the authenticated patient."
)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetMedicalHistory()
        {
            var result = await _mediator.Send(new GetMedicalHistoryQuery());

            return result.ToActionResult();
        }


        [HttpGet("my-feedbacks")]
        [SwaggerOperation(
      Summary = "Get patient feedbacks",
      Description = "Returns all feedbacks written by the authenticated patient with pagination, search, and rating filter."
  )]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetMyFeedbacks(
      [FromQuery] string? search,
      [FromQuery] int pageNumber = 1,
      [FromQuery] int pageSize = 10,
      [FromQuery] int? rating = null)
        {
            var result = await _mediator.Send(new GetMyFeedbacksQuery
            {
                Search = search,
                PageNumber = pageNumber,
                PageSize = pageSize,
                Rating = rating
            });

            return result.ToActionResult();
        }




        [HttpPost("add-allergy")]
        [SwaggerOperation(
         Summary = "Add allergy to patient",
         Description = "Assigns an allergy to a specific patient with optional notes."
     )]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> AddPatientAllergy([FromBody] AddPatientAllergyCommand command)
        {
            var result = await _mediator.Send(command);
            return result.ToActionResult();
        }

        [HttpGet]
        [SwaggerOperation(
      Summary = "Get my appointments",
      Description = "Returns all appointments for the logged-in patient with filtering and pagination."
  )]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetMyAppointments(
      [FromQuery] GetMyAppointmentsQuery query)
        {
            var result = await _mediator.Send(query);

            return result.ToActionResult();
        }
        [HttpGet("my-doctors")]
        [SwaggerOperation(
            Summary = "Get my doctors",
            Description = "Returns all doctors that the current patient had appointments with (with pagination, search, and filters)."
        )]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetMyDoctors(
            [FromQuery] string? search,
            [FromQuery] int? specializationId,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10)
        {
            var result = await _mediator.Send(new GetMyDoctorsQuery
            {
                Search = search,
                SpecializationId = specializationId,
                PageNumber = pageNumber,
                PageSize = pageSize
            });

            return result.ToActionResult();
        }
        [HttpPost("{doctorId}/waiting-list")]
        [SwaggerOperation(
     Summary = "Join doctor waiting list",
     Description = "Allows a patient to join the waiting list of a specific doctor."
 )]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> JoinWaiting(int doctorId)
        {
            var result = await _mediator.Send(new JoinWaitingListCommand(doctorId));
            return result.ToActionResult();
        }
    }
}
