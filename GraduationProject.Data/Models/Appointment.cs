using GraduationProject.Data.Enums;

namespace GraduationProject.Data.Models
{

    public class Appointment : BaseEntity
    {
        public int AppointmentId { get; set; }

        public AppointmentStatus AppointmentStatus { get; set; } = AppointmentStatus.Pending;

        public string? Notes { get; set; }

        public BookingType BookingType { get; set; } = BookingType.Online;

        public PaymentMethod PaymentMethod { get; set; } = PaymentMethod.Cash;

        public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Pending;
        public string ? Reason { get; set; }
        public int PatientId { get; set; }
        public Patient Patient { get; set; } = null!;
        public AppointmentType AppointmentType { get; set; }
        public int DoctorId { get; set; }
        public doctor Doctor { get; set; } = null!;
        public int ScheduleSlotId { get; set; }
        public ScheduleSlot ScheduleSlot { get; set; } = null!;
        public PatientStatus PatientStatus { get; set; }
        public TimeOnly ArrivelTime { get; set; }
        public medicalRecord? MedicalRecord { get; set; }
        public bool IsCheckedIn { get; set; } = false;

        public TimeOnly? ArrivedAt { get; set; }
        public string? RescheduleReason { get; set; }   
        public string? CancellationReason { get; set; }
        public int? QueueNumber { get; set; }
        public QueueStatus? QueueStatus { get; set; }
        public bool IsReminderSent { get; set; } = false;
        public bool IsFeedbackGiven { get; set; } = false;
    }

}
