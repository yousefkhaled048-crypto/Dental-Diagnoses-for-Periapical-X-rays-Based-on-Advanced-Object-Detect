using GraduationProject.Data.Enums;
using GraduationProject.Data.Identity;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace GraduationProject.Data.Models
{
    [Table("Doctors")]
    //[Index(nameof(SupervisingNumber), IsUnique = true)]
    public class doctor
    {
        public int DoctorId { get; set; }
        public string? FullName { get; set; }
        public string MedicalLicenseNumber { get; set; } = null!;
        public string? ClinicName { get; set; }
        public string? ClinicLocation { get; set; }
        // Profile
        public string? About { get; set; }
        public string? ImageUrl { get; set; }
        public string? DoctorCertificate { get; set; } = null!;
        public int YearsOfExperience { get; set; }
        public Gender? Gender { get; set; }

        // Address
        public string Country { get; set; }
        public string City { get; set; }
        public string Street { get; set; }
        public string Details { get; set; }

        // Medical Info
        public DoctorDegree Degree { get; set; }

        // Verification
        public DoctorVerificationStatus VerificationStatus { get; set; }
            = DoctorVerificationStatus.NotSubmitted;

        public DateTime? VerifiedAt { get; set; }
        public string? RejectionReason { get; set; }

        // Statistics
        public int NumberOfPatientsSeen { get; set; } = 0;
        public double Rating { get; set; } = 0;
        public int RatingCount { get; set; } = 0;

       

        public string? Education { get; set; }
        public List<string>? Languages { get; set; }
        public int? SpecializationId { get; set; }
        public Specialization Specialization { get; set; }
     
        public string SupervisingNumber { get; set; } = null!;


        public string? ClinicEmail { get; set; }
        public string? ClinicWebsite { get; set; }
        public string? ClinicHours { get; set; }
     
       public List<string>? myGovernments { get; set; }

        public string? ClinicPhoneNumber { get; set; }

        // Relations
        [ForeignKey(nameof(UserId))]

        public User User { get; set; }

        public string UserId { get; set; }
        public ICollection<medicalRecord> MedicalRecords { get; set; }
        public ICollection<Feedback> Feedbacks { get; set; }
        public ICollection<AI_Report> AIReports { get; set; }
       public ICollection<StudentDoctor> StudentDoctors { get; set; }
        public ICollection<Verification> Verifications { get; set; }
        public ICollection<doctorSchedule> DoctorSchedules { get; set; } = new List<doctorSchedule>();
        public ICollection<Appointment> Appointments { get; set; } = new HashSet<Appointment>();
       public ICollection<Receptionist> Receptionists { get; set; } = new HashSet<Receptionist>();
        public ICollection<Patient> Patients { get; set; } = new HashSet<Patient>();
        public decimal? price { get; set; }
        public ICollection<TrainingSession> TrainingSessions { get; set; }
        = new List<TrainingSession>();

        public ICollection<CaseStudy> CaseStudies { get; set; }
            = new List<CaseStudy>();
        //public decimal? Price { get; set; }

        public ICollection<ScanReview> ScanReviews { get; set; }
       = new List<ScanReview>();
        public int YearsOfService { get; set; }
        public ICollection<Prescription> Prescriptions { get; set; } = new List<Prescription>();
    }

}

