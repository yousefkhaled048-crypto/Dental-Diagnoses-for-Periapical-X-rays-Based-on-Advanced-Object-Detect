using GraduationProject.Api.Common.Responses;
using GraduationProject.Application.Common.Results;
using GraduationProject.Application.Features.StudentDoctors.Commands.ApproveMedicalRecord;
using GraduationProject.Application.Features.StudentDoctors.Commands.ApprovePrescription;
using GraduationProject.Application.Features.StudentDoctors.Commands.AssignPatientCase;
using GraduationProject.Application.Features.StudentDoctors.Commands.AssignStudentsToTrainingSession;
using GraduationProject.Application.Features.StudentDoctors.Commands.BulkMarkAttendance;
using GraduationProject.Application.Features.StudentDoctors.Commands.CancelSession;
using GraduationProject.Application.Features.StudentDoctors.Commands.CompleteStudentDoctorProfile;
using GraduationProject.Application.Features.StudentDoctors.Commands.CompleteTrainingSession;
using GraduationProject.Application.Features.StudentDoctors.Commands.ContactSupervisor;
using GraduationProject.Application.Features.StudentDoctors.Commands.CreateCaseStudy.GraduationProject.Data.Models;
using GraduationProject.Application.Features.StudentDoctors.Commands.CreateMedicalRecordDraft;
using GraduationProject.Application.Features.StudentDoctors.Commands.CreateStudentDoctor;
using GraduationProject.Application.Features.StudentDoctors.Commands.CreateTrainingSession;
using GraduationProject.Application.Features.StudentDoctors.Commands.EvaluateStudent;
//using GraduationProject.Application.Features.StudentDoctors.Commands.EvaluateTrainingSession;
using GraduationProject.Application.Features.StudentDoctors.Commands.MarkAttendance;
using GraduationProject.Application.Features.StudentDoctors.Commands.MarkCaseStudyAsViewed;
using GraduationProject.Application.Features.StudentDoctors.Commands.MarkTrainingSessionAsViewed;
using GraduationProject.Application.Features.StudentDoctors.Commands.RejectMedicalRecord;
using GraduationProject.Application.Features.StudentDoctors.Commands.RejectPrescription;
using GraduationProject.Application.Features.StudentDoctors.Commands.StartSession;
using GraduationProject.Application.Features.StudentDoctors.Commands.StudentDoctorAddPrescription;
using GraduationProject.Application.Features.StudentDoctors.Commands.SubmitMedicalRecord;
using GraduationProject.Application.Features.StudentDoctors.Commands.UpdateMedicalRecordDraft;
using GraduationProject.Application.Features.StudentDoctors.Commands.UpdatePrescription;
using GraduationProject.Application.Features.StudentDoctors.Commands.VerifyStudentDoctorEmail;
using GraduationProject.Application.Features.StudentDoctors.Queries.GetAllCaseStudies;
using GraduationProject.Application.Features.StudentDoctors.Queries.GetAllMyPrescriptions;
using GraduationProject.Application.Features.StudentDoctors.Queries.GetAssignedSupervisor;
using GraduationProject.Application.Features.StudentDoctors.Queries.GetCaseStudyById;
using GraduationProject.Application.Features.StudentDoctors.Queries.GetCaseStudyViewers;
using GraduationProject.Application.Features.StudentDoctors.Queries.GetDashboardCard;
using GraduationProject.Application.Features.StudentDoctors.Queries.GetDoctorMedicalRecordDrafts;
using GraduationProject.Application.Features.StudentDoctors.Queries.GetDoctorStudentDoctorsPatients;
using GraduationProject.Application.Features.StudentDoctors.Queries.GetLearningProgress;
using GraduationProject.Application.Features.StudentDoctors.Queries.GetLearningSessionsForDoctor;
using GraduationProject.Application.Features.StudentDoctors.Queries.GetMedicalRecordDraft;
using GraduationProject.Application.Features.StudentDoctors.Queries.GetMedicalRecordDraftDetails;
using GraduationProject.Application.Features.StudentDoctors.Queries.GetMyAssignedCaseStudies;
using GraduationProject.Application.Features.StudentDoctors.Queries.GetMyPatientCases;
using GraduationProject.Application.Features.StudentDoctors.Queries.GetPendingMedicalRecordsForDoctor;
using GraduationProject.Application.Features.StudentDoctors.Queries.GetPrescriptionDetails;
using GraduationProject.Application.Features.StudentDoctors.Queries.GetScansForLearning;
using GraduationProject.Application.Features.StudentDoctors.Queries.GetStudentDoctorAppointmentDetails;
using GraduationProject.Application.Features.StudentDoctors.Queries.GetStudentDoctorAppointmentsDashboard;
using GraduationProject.Application.Features.StudentDoctors.Queries.GetStudentDoctorTrainingSessions;

//using GraduationProject.Application.Features.StudentDoctors.Queries.GetStudentSessions;
using GraduationProject.Application.Features.StudentDoctors.Queries.GetTodayObservations;
using GraduationProject.Application.Features.StudentDoctors.Queries.GetTrainingSessionById;
using GraduationProject.Data.Enums;

//using GraduationProject.Application.Features.StudentDoctors.Queries.GetTodayStudentSessions;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace GraduationProject.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentDoctorController : ControllerBase
    {
        private readonly IMediator mediator;

        public StudentDoctorController(IMediator mediator)
        {
            this.mediator = mediator;
        }
        //        [HttpPost("register")]
        //        [SwaggerOperation(
        //          Summary = "Create Student Doctor Account",
        //          Description = "Registers a new student doctor and sends email verification code"
        //      )]
        //        [ProducesResponseType(StatusCodes.Status200OK)]
        //        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        //        public async Task<IActionResult> Register([FromForm] CreateStudentDoctorCommand command)
        //        {
        //            var result = await mediator.Send(command);
        //            return result.ToActionResult();
        //        }

        //        [HttpPost("verify-email")]
        //        [SwaggerOperation(
        //          Summary = "Verify Student Doctor Email",
        //          Description = "Verifies email using code sent to user"
        //      )]
        //        public async Task<IActionResult> VerifyEmail([FromBody] VerifyStudentDoctorEmailCommand command)
        //        {
        //            var result = await mediator.Send(command);
        //            return result.ToActionResult();
        //        }

        //        [HttpPost("complete-profile")]
        //        [SwaggerOperation(
        //          Summary = "Complete Student Doctor Profile",
        //          Description = "Adds NationalId, YearsOfStudy and assigns doctor using SupervisingNumber"
        //      )]
        //        public async Task<IActionResult> CompleteProfile([FromForm] CompleteStudentDoctorProfileCommand completeStudentDoctorProfileCommand)
        //        {
        //            var result = await mediator.Send(completeStudentDoctorProfileCommand);
        //            return result.ToActionResult();
        //        }

        //        [HttpPost("training-session")]
        //        [SwaggerOperation(
        //    Summary = "Create training session for student doctor",
        //    Description = "Doctor creates a training session for a specific student doctor"
        //)]
        //        public async Task<IActionResult> CreateTrainingSession([FromBody] CreateTrainingSessionCommand command)
        //        {
        //            var result = await mediator.Send(command);
        //            return result.ToActionResult();
        //        }





        //        [HttpPost("assign-students")]
        //        [SwaggerOperation(
        //         Summary = "Assign students to training session",
        //         Description = "Assigns multiple student doctors to a training session."
        //     )]
        //        [ProducesResponseType(StatusCodes.Status200OK)]
        //        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        //        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        //        public async Task<IActionResult> AssignStudents(
        //         [FromBody] AssignStudentsCommand command)
        //        {
        //            var result = await mediator.Send(command);

        //            return result.ToActionResult();
        //        }


        //        [HttpPost("{id}/start")]
        //        [SwaggerOperation(
        //          Summary = "Start training session",
        //          Description = "Starts a scheduled training session if the doctor is authorized."
        //      )]
        //        [ProducesResponseType(StatusCodes.Status200OK)]
        //        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        //        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        //        [ProducesResponseType(StatusCodes.Status404NotFound)]
        //        public async Task<IActionResult> StartSession(int id)
        //        {
        //            var result = await mediator.Send(new StartSessionCommand
        //            {
        //                SessionId = id
        //            });

        //            return result.ToActionResult();
        //        }
        //        [HttpPost("{id}/complete")]
        //        [SwaggerOperation(
        //          Summary = "Complete training session",
        //          Description = "Marks a session as completed and calculates duration."
        //      )]
        //        public async Task<IActionResult> CompleteSession(int id)
        //        {
        //            var result = await mediator.Send(new CompleteTrainingSessionCommand { Id = id});


        //            return result.ToActionResult();
        //        }

        //        [HttpPut("{id}/cancel")]
        //        [SwaggerOperation(
        //            Summary = "Cancel training session",
        //            Description = "Cancels a session with optional reason."
        //        )]
        //        public async Task<IActionResult> CancelSession(
        //            int id,
        //            [FromBody] CancelSessionCommand command)
        //        {
        //            command.SessionId = id;

        //            var result = await mediator.Send(command);

        //            return result.ToActionResult();
        //        }



        //        [HttpPost("{sessionId}/attendance/single/attendence")]
        //        [SwaggerOperation(
        //      Summary = "Mark attendance",
        //      Description = "Mark attendance for a student in a training session"
        //  )]
        //        [ProducesResponseType(StatusCodes.Status200OK)]
        //        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        //        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        //        [ProducesResponseType(StatusCodes.Status404NotFound)]
        //        public async Task<IActionResult> MarkAttendance(
        //      int sessionId,
        //      [FromBody] MarkAttendanceCommand command)
        //        {
        //            command.SessionId = sessionId;

        //            var result = await mediator.Send(command);

        //            return result.ToActionResult();
        //        }
        //        [HttpPost("attendance/bulk/{sessionId}")]
        //        [SwaggerOperation(
        //           Summary = "Bulk mark attendance",
        //           Description = "Mark attendance for multiple students in a session"
        //       )]
        //        public async Task<IActionResult> BulkMarkAttendance(
        //           int sessionId,
        //           [FromBody] BulkMarkAttendanceCommand command)
        //        {
        //            command.SessionId = sessionId;

        //            var result = await mediator.Send(command);

        //            return result.ToActionResult();
        //        }





        //       [HttpPost("register")]
        //       [SwaggerOperation(
        //    Summary = "Create Student Doctor Account",
        //    Description = "Registers a new student doctor account and sends an email verification code."
        //)]
        //       [ProducesResponseType(StatusCodes.Status200OK)]
        //       [ProducesResponseType(StatusCodes.Status400BadRequest)]
        //       public async Task<IActionResult> Register(
        //    [FromForm] CreateStudentDoctorCommand command)
        //       {
        //           var result = await mediator.Send(command);

        //           return result.ToActionResult();
        //       }

        //       [HttpPost("verify-email")]
        //       [SwaggerOperation(
        //           Summary = "Verify Student Doctor Email",
        //           Description = "Verifies the student doctor's email using the verification code."
        //       )]
        //       [ProducesResponseType(StatusCodes.Status200OK)]
        //       [ProducesResponseType(StatusCodes.Status400BadRequest)]
        //       public async Task<IActionResult> VerifyEmail(
        //           [FromBody] VerifyStudentDoctorEmailCommand command)
        //       {
        //           var result = await mediator.Send(command);

        //           return result.ToActionResult();
        //       }

        //       [HttpPost("complete-profile")]
        //       [SwaggerOperation(
        //           Summary = "Complete Student Doctor Profile",
        //           Description = "Completes the student doctor profile and assigns the supervising doctor."
        //       )]
        //       [ProducesResponseType(StatusCodes.Status200OK)]
        //       [ProducesResponseType(StatusCodes.Status400BadRequest)]
        //       [ProducesResponseType(StatusCodes.Status404NotFound)]
        //       public async Task<IActionResult> CompleteProfile(
        //           [FromForm] CompleteStudentDoctorProfileCommand command)
        //       {
        //           var result = await mediator.Send(command);

        //           return result.ToActionResult();
        //       }


        //       // =========================================================
        //       // Training Sessions
        //       // =========================================================

        //       [HttpPost("training-sessions")]
        //       [SwaggerOperation(
        //           Summary = "Create Training Session",
        //           Description = "Creates a new training session for student doctors."
        //       )]
        //       [ProducesResponseType(StatusCodes.Status200OK)]
        //       [ProducesResponseType(StatusCodes.Status400BadRequest)]
        //       [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        //       public async Task<IActionResult> CreateTrainingSession(
        //           [FromBody] CreateTrainingSessionCommand command)
        //       {
        //           var result = await mediator.Send(command);

        //           return result.ToActionResult();
        //       }

        //       [HttpPost("start")]
        //       [SwaggerOperation(
        //           Summary = "Start Training Session",
        //           Description = "Starts a scheduled training session if the doctor is authorized."
        //       )]
        //       [ProducesResponseType(StatusCodes.Status200OK)]
        //       [ProducesResponseType(StatusCodes.Status400BadRequest)]
        //       [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        //       [ProducesResponseType(StatusCodes.Status404NotFound)]
        //       public async Task<IActionResult> StartSession([FromQuery] int sessionId)
        //       {
        //           var result = await mediator.Send(new StartSessionCommand
        //           {
        //               SessionId = sessionId
        //           });

        //           return result.ToActionResult();
        //       }

        //       [HttpPost("complete-train-session/{int sessionId}")]
        //       [SwaggerOperation(
        //           Summary = "Complete Training Session",
        //           Description = "Marks the training session as completed and calculates the session duration."
        //       )]
        //       [ProducesResponseType(StatusCodes.Status200OK)]
        //       [ProducesResponseType(StatusCodes.Status400BadRequest)]
        //       [ProducesResponseType(StatusCodes.Status404NotFound)]
        //       public async Task<IActionResult> CompleteSession(int sessionId)
        //       {
        //           var result = await mediator.Send(new CompleteTrainingSessionCommand
        //           {
        //               Id = sessionId
        //           });

        //           return result.ToActionResult();
        //       }

        //       [HttpPut("training-sessions/{sessionId}/cancel")]
        //       [SwaggerOperation(
        //           Summary = "Cancel Training Session",
        //           Description = "Cancels a training session with an optional cancellation reason."
        //       )]
        //       [ProducesResponseType(StatusCodes.Status200OK)]
        //       [ProducesResponseType(StatusCodes.Status400BadRequest)]
        //       [ProducesResponseType(StatusCodes.Status404NotFound)]
        //       public async Task<IActionResult> CancelSession(
        //           int sessionId,
        //           [FromBody] CancelSessionCommand command)
        //       {
        //           command.SessionId = sessionId;

        //           var result = await mediator.Send(command);

        //           return result.ToActionResult();
        //       }


        //       // =========================================================
        //       // Student Assignments
        //       // =========================================================

        //       [HttpPost("assign")]
        //       [SwaggerOperation(
        //           Summary = "Assign Students To Training Session",
        //           Description = "Assigns multiple student doctors to a specific training session."
        //       )]
        //       [ProducesResponseType(StatusCodes.Status200OK)]
        //       [ProducesResponseType(StatusCodes.Status400BadRequest)]
        //       [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        //       [ProducesResponseType(StatusCodes.Status404NotFound)]
        //       public async Task<IActionResult> AssignStudents(

        //           [FromBody] AssignStudentsCommand command)
        //       {


        //           var result = await mediator.Send(command);

        //           return result.ToActionResult();
        //       }


        //       // =========================================================
        //       // Attendance
        //       // =========================================================

        //       [HttpPost("single")]
        //       [SwaggerOperation(
        //           Summary = "Mark Student Attendance",
        //           Description = "Marks attendance for a single student doctor in a training session."
        //       )]
        //       [ProducesResponseType(StatusCodes.Status200OK)]
        //       [ProducesResponseType(StatusCodes.Status400BadRequest)]
        //       [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        //       [ProducesResponseType(StatusCodes.Status404NotFound)]
        //       public async Task<IActionResult> MarkAttendance(
        //           int sessionId,
        //           [FromBody] MarkAttendanceCommand command)
        //       {
        //           command.SessionId = sessionId;

        //           var result = await mediator.Send(command);

        //           return result.ToActionResult();
        //       }

        //       [HttpPost("bulk")]
        //       [SwaggerOperation(
        //           Summary = "Bulk Mark Attendance",
        //           Description = "Marks attendance for multiple student doctors in a training session."
        //       )]
        //       [ProducesResponseType(StatusCodes.Status200OK)]
        //       [ProducesResponseType(StatusCodes.Status400BadRequest)]
        //       [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        //       [ProducesResponseType(StatusCodes.Status404NotFound)]
        //       public async Task<IActionResult> BulkMarkAttendance(

        //           [FromBody] BulkMarkAttendanceCommand command)
        //       {


        //           var result = await mediator.Send(command);

        //           return result.ToActionResult();
        //       }

        [HttpPost("register")]
        [SwaggerOperation(
    Summary = "Create Student Doctor Account",
    Description = "Registers a new student doctor account and sends an email verification code."
)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Register(
    [FromForm] CreateStudentDoctorCommand command)
        {
            var result = await mediator.Send(command);

            return result.ToActionResult();
        }

        [HttpPost("verify-email")]
        [SwaggerOperation(
            Summary = "Verify Student Doctor Email",
            Description = "Verifies the student doctor's email using the verification code."
        )]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> VerifyEmail(
            [FromBody] VerifyStudentDoctorEmailCommand command)
        {
            var result = await mediator.Send(command);

            return result.ToActionResult();
        }

        [HttpPost("complete-profile")]
        [SwaggerOperation(
            Summary = "Complete Student Doctor Profile",
            Description = "Completes the student doctor profile and assigns the supervising doctor."
        )]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> CompleteProfile(
            [FromForm] CompleteStudentDoctorProfileCommand command)
        {
            var result = await mediator.Send(command);

            return result.ToActionResult();
        }


        // =========================================================
        // Training Sessions
        // =========================================================

        [HttpPost("createtrainsession")]
        [SwaggerOperation(
            Summary = "Create Training Session",
            Description = "Creates a new training session for student doctors."
        )]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> CreateTrainingSession(
            [FromBody] CreateTrainingSessionCommand command)
        {
            var result = await mediator.Send(command);

            return result.ToActionResult();
        }

        [HttpPost("starttrainsession")]
        [SwaggerOperation(
            Summary = "Start Training Session",
            Description = "Starts a scheduled training session if the doctor is authorized."
        )]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> StartSession([FromQuery] int sessionId)
        {
            var result = await mediator.Send(new StartSessionCommand
            {
                SessionId = sessionId
            });

            return result.ToActionResult();
        }


        [HttpPost("completetrainsession/{sessionId}")]
        [SwaggerOperation(
            Summary = "Complete Training Session",
            Description = "Marks the training session as completed and calculates the session duration."
        )]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> CompleteSession(int sessionId)
        {
            var result = await mediator.Send(new CompleteTrainingSessionCommand
            {
                Id = sessionId
            });

            return result.ToActionResult();
        }


        [HttpPut("canceltrainsession/{sessionId}")]
        [SwaggerOperation(
            Summary = "Cancel Training Session",
            Description = "Cancels a training session with an optional cancellation reason."
        )]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> CancelSession(
            int sessionId,
            [FromBody] CancelSessionCommand command)
        {
            command.SessionId = sessionId;

            var result = await mediator.Send(command);

            return result.ToActionResult();
        }


        // =========================================================
        // Student Assignments
        // =========================================================

        [HttpPost("assign")]
        [SwaggerOperation(
            Summary = "Assign Students To Training Session",
            Description = "Assigns multiple student doctors to a specific training session."
        )]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> AssignStudents(
            [FromBody] AssignStudentsCommand command)
        {
            var result = await mediator.Send(command);

            return result.ToActionResult();
        }


        // =========================================================
        // Attendance
        // =========================================================

        [HttpPost("single/{sessionId}")]
        [SwaggerOperation(
            Summary = "Mark Student Attendance",
            Description = "Marks attendance for a single student doctor in a training session."
        )]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> MarkAttendance(
            int sessionId,
          [FromQuery] AttendanceStatus status,
            [FromBody] MarkAttendanceCommand command)
        {
            command.SessionId = sessionId;
            command.Status = status;
            var result = await mediator.Send(command);

            return result.ToActionResult();
        }
        [HttpPost("{sessionId}/evaluate")]
        [SwaggerOperation(
    Summary = "Evaluate student",
    Description = "Evaluate a student after completing the training session"
)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> EvaluateStudent(
    int sessionId,
    [FromBody] EvaluateStudentCommand command)
        {
            command.SessionId = sessionId;

            var result = await mediator.Send(command);

            return result.ToActionResult();
        }

        //[HttpPost("bulk")]
        //[SwaggerOperation(
        //    Summary = "Bulk Mark Attendance",
        //    Description = "Marks attendance for multiple student doctors in a training session."
        //)]
        //[ProducesResponseType(StatusCodes.Status200OK)]
        //[ProducesResponseType(StatusCodes.Status400BadRequest)]
        //[ProducesResponseType(StatusCodes.Status401Unauthorized)]
        //[ProducesResponseType(StatusCodes.Status404NotFound)]
        //public async Task<IActionResult> BulkMarkAttendance(
        //    [FromBody] BulkMarkAttendanceCommand command)
        //{
        //    var result = await mediator.Send(command);

        //    return result.ToActionResult();
        //}














































        [HttpPut("training-sessions/{id}/complete")]
        [SwaggerOperation(
    Summary = "Doctor change training session status to complete",
    Description = "Marks a training session as completed"
)]
        public async Task<IActionResult> CompleteTrainingSession(int id)
        {
            var command = new CompleteTrainingSessionCommand
            {
                Id = id
            };

            var result = await mediator.Send(command);
            return result.ToActionResult();
        }


        //        [HttpPut("training-sessions/{id}/mark-as-viewed")]
        //        [SwaggerOperation(
        //    Summary = "Mark training session as viewed",
        //    Description = "Marks a training session as viewed by the student doctor (used for notifications or tracking seen sessions)"
        //)]
        //        public async Task<IActionResult> MarkAsViewed(int id)
        //        {
        //            var command = new MarkTrainingSessionAsViewedCommand
        //            {
        //                TrainingSessionId = id
        //            };

        //            var result = await mediator.Send(command);
        //            return result.ToActionResult();
        //        }


        [HttpPost("case-study")]
        [SwaggerOperation(
    Summary = "Create case study for student doctor",
    Description = "Allows DOCTOR only to create a case study for a specific student doctor"
)]
        public async Task<IActionResult> CreateCaseStudy(

    [FromForm] CreateCaseStudyCommand command)
        {


            var result = await mediator.Send(command);
            return result.ToActionResult();
        }


        [HttpGet]
        [SwaggerOperation(
          Summary = "Get all case studies",
          Description = "Retrieve all case studies with title, description, scan URL, doctor name, and viewed status."
      )]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAllCaseStudies()
        {
            var result = await mediator.Send(new GetAllCaseStudiesQuery());

            return result.ToActionResult();
        }

        [HttpPost("mark-as-viewed")]
        [SwaggerOperation(
        Summary = "Mark case study as viewed",
        Description = "Marks a specific case study as viewed by the student doctor."
    )]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> MarkAsViewed([FromBody] MarkCaseStudyAsViewedCommand command)
        {
            if (command == null || command.CaseStudyId <= 0)
                return BadRequest("Valid CaseStudyId is required.");

            var result = await mediator.Send(command);

            return result.ToActionResult();
        }
        [HttpGet("{id}")]
        [SwaggerOperation(
            Summary = "Get case study by ID",
            Description = "Retrieve detailed information for a specific case study by its ID."
        )]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetCaseStudyById(int id)
        {
            if (id <= 0)
                return BadRequest("Valid case study ID is required.");

            var query = new GetCaseStudyByIdQuery
            {
                Id = id
            };

            var result = await mediator.Send(query);

            return result.ToActionResult();
        }
        [HttpGet("dashboard-card")]
        [SwaggerOperation(
      Summary = "Get student doctor dashboard card",
      Description = "Returns observations, patients, scans and completion rate"
  )]
        public async Task<IActionResult> GetDashboardCard()
        {
            var result = await mediator.Send(new GetDashboardCardQuery());
            return result.ToActionResult();
        }

        [HttpGet("today")]
        [SwaggerOperation(
           Summary = "Get today's observations",
           Description = "Retrieve all observations assigned for today including doctor name, specialty, time, supervisor, and status."
       )]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetTodayObservations()
        {
            var result = await mediator.Send(new GetTodayObservationsQuery());

            return result.ToActionResult();
        }
        [HttpGet("for-learning")]
        [SwaggerOperation(
          Summary = "Get scans for learning",
          Description = "Retrieve all scans available for learning, including type, case study number, note, and status."
      )]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetScansForLearning()
        {
            var result = await mediator.Send(new GetScansForLearningQuery());

            return result.ToActionResult();
        }
        [HttpGet("progress")]
        [SwaggerOperation(
        Summary = "Get learning progress",
        Description = "Retrieve the student's learning progress including completed and total observations and case studies."
    )]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetLearningProgress()
        {
            var result = await mediator.Send(new GetLearningProgressQuery());

            return result.ToActionResult();
        }
        [HttpPost("assign-patient-case")]
        [SwaggerOperation(
          Summary = "Assign patient case to student doctor",
          Description = "Assigns a patient case to a student doctor with optional notes."
      )]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> AssignPatientCase(
          [FromBody] AssignPatientCaseCommand command)
        {
            var result = await mediator.Send(command);

            return result.ToActionResult();
        }
        [HttpGet("my-patient-cases")]
        [SwaggerOperation(
    Summary = "Get my patient cases",
    Description = "Returns all patient cases assigned to the logged-in student doctor."
)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetMyPatientCases()
        {
            var result = await mediator.Send(new GetMyPatientCasesQuery());

            return result.ToActionResult();
        }
        [HttpPost("medical-record-draft")]
        [SwaggerOperation(
    Summary = "Create medical record draft",
    Description = "Creates a draft medical record for an appointment by the student doctor."
)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> CreateMedicalRecordDraft(
    [FromBody] CreateMedicalRecordDraftCommand command)
        {
            var result = await mediator.Send(command);

            return result.ToActionResult();
        }
        [HttpPost("medical-records/{id}/submit")]
        [SwaggerOperation(
    Summary = "Submit medical record",
    Description = "Submits a draft medical record and changes its status to Submitted."
)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> SubmitMedicalRecord(int id)
        {
            var result = await mediator.Send(new SubmitMedicalRecordCommand
            {
                Id = id
            });

            return result.ToActionResult();
        }
        [HttpPost("medical-records/{id}/approve")]
        [SwaggerOperation(
    Summary = "Approve medical record",
    Description = "Approves a submitted medical record and marks it as approved."
)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> ApproveMedicalRecord(int id)
        {
            var result = await mediator.Send(new ApproveMedicalRecordCommand
            {
                Id = id
            });

            return result.ToActionResult();
        }
        [HttpPost("medical-records/{id}/reject")]
        [SwaggerOperation(
    Summary = "Reject medical record",
    Description = "Rejects a submitted medical record with a reason."
)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> RejectMedicalRecord(int id, [FromBody] RejectMedicalRecordCommand command)
        {
            command.Id = id;

            var result = await mediator.Send(command);

            return result.ToActionResult();
        }
        [HttpGet("pending-for-doctor")]
        [SwaggerOperation(
           Summary = "Get pending medical records for doctor",
           Description = "Returns all medical records that are submitted and waiting for doctor review."
       )]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetPendingMedicalRecordsForDoctor()
        {
            var result = await mediator.Send(new GetPendingMedicalRecordsForDoctorQuery());

            return result.ToActionResult();
        }
        [HttpGet("assigned-supervisor")]
        [SwaggerOperation(
         Summary = "Get assigned supervisor",
         Description = "Returns the supervisor assigned to the logged-in student doctor."
     )]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetAssignedSupervisor()
        {
            var result = await mediator.Send(new GetAssignedSupervisorQuery());

            return result.ToActionResult();
        }
        [HttpPost("contact-supervisor")]
        [SwaggerOperation(
        Summary = "Contact supervisor",
        Description = "Sends a message from student doctor to assigned supervisor."
    )]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> ContactSupervisor(
        [FromBody] ContactSupervisorCommand command)
        {
            var result = await mediator.Send(command);

            return result.ToActionResult();
        }
     
        [HttpGet("my-case-studies")]
        [SwaggerOperation(
    Summary = "Get my assigned case studies",
    Description = "Returns all case studies assigned to the authenticated student doctor"
)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetMyAssignedCaseStudies()
        {
            var result = await mediator.Send(new GetMyAssignedCaseStudiesQuery());

            return result.ToActionResult();
        }





        [HttpGet("doctor-learning-sessions")]
        [SwaggerOperation(
        Summary = "Get doctor learning sessions",
        Description = "Returns all learning sessions for the authenticated doctor"
    )]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetDoctorLearningSessions()
        {
            var result = await mediator.Send(
                new GetLearningSessionsForDoctorQuery());

            return result.ToActionResult();
        }
        [HttpGet("case-studies/{caseStudyId}/viewers")]
        [SwaggerOperation(
    Summary = "Get case study viewers",
    Description = "Returns all student doctors who viewed the specified case study"
)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetCaseStudyViewers(int caseStudyId)
        {
            var result = await mediator.Send(
                new GetCaseStudyViewersQuery(caseStudyId));

            return result.ToActionResult();
        }

        [HttpGet("student-doctor/training-sessions")]
        [SwaggerOperation(
    Summary = "Get student doctor training sessions",
    Description = "Returns all training sessions assigned to the authenticated student doctor"
)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetStudentDoctorTrainingSessions()
        {
            var result = await mediator.Send(
                new GetStudentDoctorTrainingSessionsQuery());

            return result.ToActionResult();
        }
        [HttpPost("training-sessions/attendance/bulk")]
        [SwaggerOperation(
    Summary = "Bulk mark attendance",
    Description = "Marks attendance for multiple student doctors in a training session"
)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> BulkMarkAttendance(
    [FromBody] BulkMarkAttendanceCommand command)
        {
            var result = await mediator.Send(command);

            return result.ToActionResult();
        }

        [HttpGet("learning-sessions/{id}")]
        [SwaggerOperation(
    Summary = "Get training session details for doctor",
    Description = "Returns training session details with assigned students"
)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetTrainingSessionById(int id)
        {
            var result = await mediator.Send(
                new GetTrainingSessionByIdQuery(id));

            return result.ToActionResult();
        }

        [HttpGet("medical-record-drafts")]
        [SwaggerOperation(
    Summary = "Get medical record drafts",
    Description = "Returns all medical record drafts for the current student doctor"
)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetMedicalRecordDrafts()
        {
            var result = await mediator.Send(
                new GetMedicalRecordDraftsQuery());

            return result.ToActionResult();
        }


        [HttpGet("medical-record-drafts/{id}")]
        [SwaggerOperation(
        Summary = "Get medical record draft details",
        Description = "Returns details of a specific medical record draft"
    )]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetMedicalRecordDraftDetails(int id)
        {
            var result = await mediator.Send(
                new GetMedicalRecordDraftDetailsQuery(id));

            return result.ToActionResult();
        }

        [HttpPut("medical-record-drafts/{id}")]
        [SwaggerOperation(
    Summary = "Update medical record draft",
    Description = "Updates a specific medical record draft"
)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateMedicalRecordDraft(
    int id,
    UpdateMedicalRecordDraftCommand command)
        {
            command.DraftId = id;

            var result = await mediator.Send(command);

            return result.ToActionResult();
        }

        [HttpGet("medical-record-drafts-for-doctor")]
        [SwaggerOperation(
    Summary = "Get medical record drafts for doctor",
    Description = "Returns all medical record drafts created by student doctors under the current doctor"
)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetMedicalRecordDraftss()
        {
            var result = await mediator.Send(
                new GetDoctorMedicalRecordDraftsQuery());

            return result.ToActionResult();
        }

        [HttpPost("prescriptions")]
        [SwaggerOperation(
    Summary = "Add prescription by student doctor",
    Description = "Allows a student doctor to create a prescription for assigned patients"
)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> AddPrescription(
    StudentDoctorAddPrescriptionCommand command)
        {
            var result = await mediator.Send(command);

            return result.ToActionResult();
        }

        [HttpPut("prescriptions/{prescriptionId}/approve")]
        [SwaggerOperation(
    Summary = "Approve prescription by doctor",
    Description = "Allows a doctor to approve a prescription created by a student doctor"
)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> ApprovePrescription(int prescriptionId)
        {
            var command = new ApprovePrescriptionCommand
            {
                PrescriptionId = prescriptionId
            };

            var result = await mediator.Send(command);

            return result.ToActionResult();
        }

        [HttpPut("prescriptions/{id}/reject")]
        [SwaggerOperation(
    Summary = "Reject prescription",
    Description = "Allows doctor to reject a pending prescription"
)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> RejectPrescription(
    int id,
    RejectPrescriptionCommand command)
        {
            command.PrescriptionId = id;

            var result = await mediator.Send(command);

            return result.ToActionResult();
        }
        [HttpGet("my-prescriptions")]
        [SwaggerOperation(
    Summary = "Get all my prescriptions",
    Description = "Returns all prescriptions created by the logged-in student doctor"
)]
        [ProducesResponseType(typeof(Result<List<GetAllMyPrescriptionsDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllMyPrescriptions()
        {
            var result = await mediator.Send(new GetAllMyPrescriptionsQuery());

            return result.ToActionResult();
        }
        [HttpGet("prescriptions/{id}")]
        [SwaggerOperation(
    Summary = "Get prescription details",
    Description = "Returns prescription details for the logged-in student doctor"
)]
        [ProducesResponseType(typeof(Result<GetPrescriptionDetailsDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetPrescriptionDetails(int id)
        {
            var result = await mediator.Send(
                new GetPrescriptionDetailsQuery
                {
                    PrescriptionId = id
                });

            return result.ToActionResult();
        }
        [HttpPut("prescriptions/{id}")]
        [SwaggerOperation(
    Summary = "Update prescription",
    Description = "Updates a pending prescription for the logged-in student doctor"
)]
        [ProducesResponseType(typeof(Result<string>), StatusCodes.Status200OK)]
        public async Task<IActionResult> UpdatePrescription(
    int id,
    UpdatePrescriptionCommand command)
        {
            command.PrescriptionId = id;

            var result = await mediator.Send(command);

            return result.ToActionResult();
        }


        [HttpGet("appointments-dashboard")]
        [SwaggerOperation(
     Summary = "Get appointments dashboard",
     Description = "Returns dashboard summary of student doctor appointments with filtering options."
 )]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetDashboard(
     [FromQuery] GetStudentDoctorAppointmentsDashboardQuery query)
        {
            var result = await mediator.Send(query);

            return result.ToActionResult();
        }





        [HttpGet("appointments/{id}")]
        [SwaggerOperation(
    Summary = "Get appointment details",
    Description = "Returns appointment details for the logged-in student doctor"
)]
        [ProducesResponseType(
    typeof(Result<StudentDoctorAppointmentDetailsDto>),
    StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAppointmentDetails(int id)
        {
            var result = await mediator.Send(
                new GetStudentDoctorAppointmentDetailsQuery(id));

            return result.ToActionResult();
        }
       
    }
}
