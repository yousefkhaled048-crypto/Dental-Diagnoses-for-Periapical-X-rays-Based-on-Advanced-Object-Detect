using GraduationProject.Data.Identity;
using GraduationProject.Data.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace GraduationProject.Infrastructure.Context
{
	public class ApplicationDbContext : IdentityDbContext<User>
	{
		public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }
		public DbSet<Admin> Admins { get; set; }
		public DbSet<FavoriteDoctor> FavoriteDoctors { get; set; }
		public DbSet<DoctorWaitingList> DoctorWaitingLists { get; set; }
        public DbSet<AI_Report> AI_Reports { get; set; }
		public DbSet<Appointment> Appointments { get; set; }
		public DbSet<ScheduleSlot> ScheduleSlots { get; set; }
		public DbSet<doctor> Doctors { get; set; }
		public DbSet<doctorSchedule> DoctorSchedules { get; set; }
		public DbSet<Feedback> Feedbacks { get; set; }
		public DbSet<medicalRecord> MedicalRecords { get; set; }
        public DbSet<Conversation> Conversations { get; set; }
		public DbSet<SupportTicket> SupportTickets { get; set; }

        public DbSet<ChatMessage> ChatMessages { get; set; }
        public DbSet<AIModel> AIModels { get; set; }

        public DbSet<AIModelTrainingDetails> AIModelTrainingDetails { get; set; }
        public DbSet<Patient> Patients { get; set; }
		public DbSet<Receptionist> Receptionists { get; set; }
		public DbSet<MedicalRecordAttachment> MedicalRecordAttachments { get; set; }
		public DbSet<StudentDoctor> StudentDoctors { get; set; }
		public DbSet<Verification> Verifications { get; set; }
		public DbSet<EmailVerification> EmailVerifications { get; set; }
		public DbSet<TrainingSession> TrainingSessions { get; set; }
		public DbSet<CaseStudyView> CaseStudyViews { get; set; }
		public DbSet<PatientCaseAssignment> PatientCaseAssignments { get; set; }
		public DbSet<TrainingSessionView> TrainingSessionViews { get; set; }
		public DbSet<CaseStudy> CaseStudies { get; set; }
		public DbSet<DoctorBreak> DoctorBreaks { get; set; }
		public DbSet<ScanDetection> ScanDetections { get; set; }
		public DbSet<ScanReview> ScanReviews { get; set; }
		public DbSet<TrainingSessionAssignment> TrainingSessionAssignments { get; set; }
		public DbSet<Allergy> Allergies { get; set; }
		public DbSet<TreatmentRecommendation>
	TreatmentRecommendations
		{ get; set; }
		public DbSet<PatientAllergy> PatientAllergies { get; set; }
		public DbSet<Prescription> Prescriptions { get; set; }
		public DbSet<PrescriptionItem> PrescriptionItems { get; set; }
		public DbSet<Specialization> Specializations { get; set; }
		public DbSet<Notification> Notifications { get; set; }
		public DbSet<Scan> Scans { get; set; }
		public DbSet<Payment> Payments { get; set; }
		public DbSet<PaymentTransaction> PaymentTransactions { get; set; }

		protected override void OnModelCreating(ModelBuilder builder)
		{
			base.OnModelCreating(builder);

			// ==================== Doctors ====================
			builder.Entity<doctor>()
				.HasOne(d => d.User)
				.WithMany()
				.HasForeignKey(d => d.UserId)
				.OnDelete(DeleteBehavior.Restrict);
			//     builder.Entity<doctor>()
			//.HasIndex(d => d.SupervisingNumber)
			//.IsUnique();

			builder.Entity<doctor>()
				.HasMany(d => d.AIReports)
				.WithOne(r => r.Doctor)
				.HasForeignKey(r => r.DoctorId)
				.OnDelete(DeleteBehavior.Restrict);




			builder.Entity<Prescription>()
	.HasOne(p => p.MedicalRecord)
	.WithMany(m => m.Prescriptions)
	.HasForeignKey(p => p.MedicalRecordId)
	.OnDelete(DeleteBehavior.Restrict);

			builder.Entity<ScanReview>()
				.HasOne(x => x.Scan)
				.WithMany(x => x.ScanReviews)
				.HasForeignKey(x => x.ScanId)
				.OnDelete(DeleteBehavior.Cascade);

			builder.Entity<ScanReview>()
				.HasOne(x => x.Doctor)
				.WithMany(x => x.ScanReviews)
				.HasForeignKey(x => x.DoctorId)
				.OnDelete(DeleteBehavior.Restrict);















			builder.Entity<doctor>()
				.HasMany(d => d.Feedbacks)
				.WithOne(f => f.Doctor)
				.HasForeignKey(f => f.DoctorId)
				.OnDelete(DeleteBehavior.Restrict);
			builder.Entity<medicalRecord>()
	.HasOne(m => m.Appointment)
	.WithMany()
	.HasForeignKey(m => m.AppointmentId)
	.OnDelete(DeleteBehavior.NoAction);


			//        builder.Entity<TrainingSessionView>()
			//.HasOne(x => x.TrainingSession)
			//.WithMany(x => x.Views)
			//.HasForeignKey(x => x.TrainingSessionId)
			//.OnDelete(DeleteBehavior.Cascade); // 👈 خلي دي

			builder.Entity<TrainingSessionView>()
				.HasOne(x => x.StudentDoctor)
				.WithMany(x => x.TrainingSessionViews)
				.HasForeignKey(x => x.StudentDoctorId)
				.OnDelete(DeleteBehavior.NoAction); // 👈 المهم





			builder.Entity<doctor>()
				.HasMany(d => d.Verifications)
				.WithOne(v => v.Doctor)
				.HasForeignKey(v => v.DoctorId)
				.OnDelete(DeleteBehavior.Restrict);

			builder.Entity<doctor>()
				.HasMany(d => d.DoctorSchedules)
				.WithOne(s => s.Doctor)
				.HasForeignKey(s => s.DoctorId)
				.OnDelete(DeleteBehavior.Restrict);



			// ==================== Patients ====================
			builder.Entity<Patient>()
				.HasOne(p => p.User)
				.WithMany()
				.HasForeignKey(p => p.UserId)
				.OnDelete(DeleteBehavior.Restrict);




			builder.Entity<Patient>()
				.HasMany(p => p.Feedbacks)
				.WithOne(f => f.Patient)
				.HasForeignKey(f => f.PatientId)
				.OnDelete(DeleteBehavior.Restrict);

			builder.Entity<Patient>()
				.HasMany(p => p.Appointments)
				.WithOne(a => a.Patient)
				.HasForeignKey(a => a.PatientId)
				.OnDelete(DeleteBehavior.Restrict);

			// ==================== StudentDoctors ====================
			builder.Entity<StudentDoctor>()
				.HasOne(s => s.User)
				.WithMany()
				.HasForeignKey(s => s.UserId)
				.OnDelete(DeleteBehavior.Restrict);



			// ==================== Receptionists ====================
			builder.Entity<Receptionist>()
				.HasOne(r => r.User)
				.WithMany()
				.HasForeignKey(r => r.UserId)
				.OnDelete(DeleteBehavior.Restrict);

			// ==================== Admins ====================
			builder.Entity<Admin>()
				.HasOne(a => a.User)
				.WithMany()
				.HasForeignKey(a => a.UserId)
				.OnDelete(DeleteBehavior.Restrict);

			builder.Entity<Admin>()
				.HasMany(a => a.Verifications)
				.WithOne(v => v.Admin)
				.HasForeignKey(v => v.AdminId)
				.OnDelete(DeleteBehavior.Restrict);

			// ==================== Verifications ====================
			builder.Entity<Verification>()
				.HasOne(v => v.Doctor)
				.WithMany(d => d.Verifications)
				.HasForeignKey(v => v.DoctorId)
				.OnDelete(DeleteBehavior.Restrict);

			builder.Entity<medicalRecord>()
	.HasOne(m => m.Appointment)
	.WithOne(a => a.MedicalRecord)
	.HasForeignKey<medicalRecord>(m => m.AppointmentId)
	.OnDelete(DeleteBehavior.NoAction);

			builder.Entity<doctor>()
	.HasOne(d => d.User)
	.WithOne() // أو WithMany() لو User ممكن يكون عنده أكثر من doctor
	.HasForeignKey<doctor>(d => d.UserId)
	.OnDelete(DeleteBehavior.Cascade);

			builder.Entity<Verification>()
				.HasOne(v => v.Admin)
				.WithMany(a => a.Verifications)
				.HasForeignKey(v => v.AdminId)
				.OnDelete(DeleteBehavior.Restrict);

			// ==================== DoctorSchedules ====================






			builder.Entity<StudentDoctor>()
				.HasMany(s => s.Verifications)
				.WithOne(v => v.StudentDoctor)
				.HasForeignKey(v => v.StudentDoctorId)
				.OnDelete(DeleteBehavior.SetNull);


			builder.Entity<PatientAllergy>()
	.HasKey(pa => new { pa.PatientId, pa.AllergyId });

			builder.Entity<PatientAllergy>()
				.HasOne(pa => pa.Patient)
				.WithMany(p => p.PatientAllergies)
				.HasForeignKey(pa => pa.PatientId);

			builder.Entity<PatientAllergy>()
				.HasOne(pa => pa.Allergy)
				.WithMany(a => a.PatientAllergies)
				.HasForeignKey(pa => pa.AllergyId);

			builder.Entity<Allergy>()
				.Property(a => a.Name)
				.IsRequired()
				.HasMaxLength(100);

			// ==================== Payments ====================


			// كود إعداد جدول المدفوعات وربطه بالجداول الحالية بتاعتك (int)
			builder.Entity<Payment>(entity =>
			{
				entity.ToTable("Payments");
				entity.HasKey(p => p.Id);
				entity.Property(p => p.AmountDue).HasColumnType("decimal(18,2)");
				entity.Property(p => p.AmountPaid).HasColumnType("decimal(18,2)");

				// ربط الدفع بالموعد الحالي (int)
				entity.HasOne<Appointment>()
					  .WithMany()
					  .HasForeignKey(p => p.AppointmentId)
					  .OnDelete(DeleteBehavior.Restrict);
			});

			// كود إعداد جدول حركات الدفع (Transactions)
			builder.Entity<PaymentTransaction>(entity =>
			{
				entity.ToTable("PaymentTransactions");
				entity.HasKey(t => t.Id);
				entity.Property(t => t.Amount).HasColumnType("decimal(18,2)");

				entity.HasOne(t => t.Payment)
					  .WithMany(p => p.Transactions)
					  .HasForeignKey(t => t.PaymentId);
			});

		}
	}
}



