using GraduationProject.Application.Contracts.Repositories;
using GraduationProject.Data.Models;
using GraduationProject.Infrastructure.Context;
using static System.Reflection.Metadata.BlobBuilder;

namespace GraduationProject.Infrastructure.Repositories
{

	public class UnitOfWork : IUnitOfWork, IDisposable
	{
		private readonly ApplicationDbContext _context;

		public IAdminRepository Admins { get; }
		public IAI_ReportRepository AI_Reports { get; }
		public IAppointmentRepository Appointments { get; }
		public IDoctorRepository Doctors { get; }
		public IDoctorScheduleRepository DoctorSchedules { get; }
		public IFeedbackRepository Feedbacks { get; }
		public IMedicalRecordRepository MedicalRecords { get; }
		public IPatientRepository Patients { get; }
		public IReceptionstRepository Receptionists { get; }
		public IStudentDoctorRepository StudentDoctors { get; }
		public IVerificationRepository Verifications { get; }
		public IEmailVerificationRepository emailVerification { get; }

		public IEmailVerificationRepository EmailVerificationRepository { get; }
		public ICaseStudyViewRepository CaseStudyViews{ get; }
		
        public ISpecializationRepository Specialization { get; }

        public IScheduleSlotRepository ScheduleSlots {  get; }

        public IScanRepository Scans { get; }

        public IAllergyRepository Allergies { get; }

        public IPatientAllergyRepository PatientAllergies { get; }

        public IPrescriptionRepository Prescriptions { get; }

        public IPrescriptionItemRepository PrescriptionItems { get; }
		public IMedicalRecordAttachmentRepository MedicalRecordAttachments { get; }
		public ITrainSessionViewRepository TrainSessionViews { get; }
        public INotificationRepository Notifications { get; }

        public IDoctorBreakRepository DoctorBreaks { get; }
        public ITrainingSessionRepository TrainingSessions { get; }
		public ITrainingSessionAssignmentRepository TrainingSessionAssignments { get; }
        public ICaseStudyRepository CaseStudies { get; }

        public IPatientCaseAssignmentRepository PatientCaseAssignments { get; }

        public IScanDetectionsRepository ScanDetections { get; }

        public IScanReviewRepository ScanReviews { get; }

        public ITreatmentRecommendationRepository TreatmentRecommendations { get; }

        public IFavoriteDoctorRepository FavoriteDoctors { get; }

        public IDoctorWaitingListRepository DoctorWaitingLists { get; }

        public IAIModelRepository AIModels { get; }

        public IAIModelTrainingDetailRepository AIModelTrainings { get; }

        public IChatMessageRepository ChatMessages { get; }

        public IConversationRepository Conversations { get; }

        public ISupportTicketRepository SupportTickets { get; }

        public UnitOfWork(
            ISupportTicketRepository SupportTickets,
            IAIModelRepository AIModels,
            IConversationRepository Conversations,
            IChatMessageRepository ChatMessages,
            IAIModelTrainingDetailRepository AIModelTrainings,
            ApplicationDbContext context,
            IFavoriteDoctorRepository FavoriteDoctors,
            IDoctorWaitingListRepository DoctorWaitingLists,
            ITreatmentRecommendationRepository treatmentRecommendationRepository,
            IScanDetectionsRepository ScanDetections,
            IScanReviewRepository ScanReviews,
            IPatientCaseAssignmentRepository patientCaseAssignmentRepository,
            IDoctorBreakRepository doctorBreakRepository,
			INotificationRepository notificationRepository,
            IPrescriptionItemRepository prescriptionRepository1,
			ICaseStudyViewRepository caseStudyViewRepository,
			ICaseStudyRepository caseStudyRepository,
			ITrainingSessionRepository trainingSessionRepository,
            IAllergyRepository allergyRepository,
            IAdminRepository adminRepository,
			IMedicalRecordAttachmentRepository medicalRecordAttachmentRepository,
			IPrescriptionRepository prescriptionRepository,
            IAI_ReportRepository aiReportRepository,
			IPatientAllergyRepository patientAllergyRepository,
            IAppointmentRepository appointmentRepository,
			IDoctorRepository doctorRepository,
			IDoctorScheduleRepository doctorScheduleRepository,
			IFeedbackRepository feedbackRepository,
			IMedicalRecordRepository medicalRecordRepository,
			IPatientRepository patientRepository,
			IReceptionstRepository receptionistRepository,
			IStudentDoctorRepository studentDoctorRepository,
			IVerificationRepository verificationRepository,
			IEmailVerificationRepository emailVerification,
			IEmailVerificationRepository emailVerificationRepository,

			IScheduleSlotRepository scheduleSlotRepository,
			ISpecializationRepository Specialization,
			IScanRepository scanRepository,
			ITrainingSessionAssignmentRepository trainingSessionAssignmentRepository,
            ITrainSessionViewRepository trainSessionView
		)
		{
			this.SupportTickets = SupportTickets;
			this.Conversations = Conversations;
			this.ChatMessages = ChatMessages;
            this.AIModelTrainings = AIModelTrainings;	
            this.AIModels = AIModels;
			this.DoctorWaitingLists = DoctorWaitingLists;
            this.FavoriteDoctors = FavoriteDoctors;
            this.ScanReviews = ScanReviews;
            _context = context;
			Notifications = notificationRepository;
            TreatmentRecommendations = treatmentRecommendationRepository;
            CaseStudies = caseStudyRepository;
			TrainingSessions = trainingSessionRepository;
            Admins = adminRepository;
			CaseStudyViews = caseStudyViewRepository;
				MedicalRecordAttachments = medicalRecordAttachmentRepository;
			TrainingSessionAssignments = trainingSessionAssignmentRepository;
            Allergies = allergyRepository;
            AI_Reports = aiReportRepository;
			this.ScanDetections = ScanDetections;
			PatientAllergies = patientAllergyRepository;
			PrescriptionItems = prescriptionRepository1;
			Appointments = appointmentRepository;
			DoctorBreaks = doctorBreakRepository;
			Doctors = doctorRepository;
			Prescriptions = prescriptionRepository;
			DoctorSchedules = doctorScheduleRepository;
			Scans = scanRepository;
			Feedbacks = feedbackRepository;
			MedicalRecords = medicalRecordRepository;
			TrainSessionViews = trainSessionView;
      PatientCaseAssignments = patientCaseAssignmentRepository;
            Patients = patientRepository;
			Receptionists = receptionistRepository;
			StudentDoctors = studentDoctorRepository;
			Verifications = verificationRepository;
			this.emailVerification = emailVerification;
			EmailVerificationRepository = emailVerificationRepository;
			this.Specialization = Specialization;
			this.ScheduleSlots = scheduleSlotRepository;
		}

		public async Task<int> SaveAsync()
		{
			return await _context.SaveChangesAsync();
		}

		public void Dispose()
		{
			_context.Dispose();
		}
	}
}