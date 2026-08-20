using GraduationProject.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Contracts.Repositories
{
    public interface IUnitOfWork : IDisposable
    {
        IAdminRepository Admins { get; }
        IAI_ReportRepository AI_Reports { get; }
            INotificationRepository Notifications { get; }
        IMedicalRecordAttachmentRepository MedicalRecordAttachments { get; }
        IAppointmentRepository Appointments { get; }
        IDoctorRepository Doctors { get; }
        IDoctorScheduleRepository DoctorSchedules { get; }
        ITrainSessionViewRepository TrainSessionViews { get; }
        IPatientCaseAssignmentRepository PatientCaseAssignments { get; }
        ITrainingSessionAssignmentRepository TrainingSessionAssignments { get; }
        ICaseStudyViewRepository CaseStudyViews { get; }
        IDoctorBreakRepository DoctorBreaks { get; }
        ITrainingSessionRepository TrainingSessions { get; }
        ICaseStudyRepository CaseStudies { get; }
        IFeedbackRepository Feedbacks { get; }
        IMedicalRecordRepository MedicalRecords { get; }
        IScanDetectionsRepository ScanDetections { get; }
        IPatientRepository Patients { get; }
      IScanReviewRepository ScanReviews { get; }
        ITreatmentRecommendationRepository TreatmentRecommendations { get; }
        IReceptionstRepository Receptionists { get; }
        IStudentDoctorRepository StudentDoctors { get; }
        IVerificationRepository Verifications { get; }
        ISpecializationRepository Specialization { get; }
        IScheduleSlotRepository ScheduleSlots { get; }
        IPrescriptionRepository Prescriptions { get; }
        IPrescriptionItemRepository PrescriptionItems { get; }  
       IFavoriteDoctorRepository FavoriteDoctors { get; }
        IDoctorWaitingListRepository DoctorWaitingLists { get; }
        IAIModelRepository AIModels { get; }
        IChatMessageRepository ChatMessages { get; }
        IConversationRepository Conversations { get; }  
        ISupportTicketRepository SupportTickets { get; }    
        IEmailVerificationRepository EmailVerificationRepository { get; }
        IScanRepository Scans { get; }
        IPatientAllergyRepository PatientAllergies { get; }
        IAIModelTrainingDetailRepository AIModelTrainings { get; }
        IAllergyRepository Allergies { get; }
        Task<int> SaveAsync();
    }
}
