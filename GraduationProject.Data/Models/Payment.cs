using GraduationProject.Data.Enums;

namespace GraduationProject.Data.Models
{
	public class Payment
	{
		public Guid Id { get; private set; } = Guid.NewGuid();
		public int AppointmentId { get; private set; } // تم التعديل لـ int
		public int PatientId { get; private set; }     // تم التعديل لـ int
		public decimal AmountDue { get; private set; }
		public decimal AmountPaid { get; private set; }
		public string Currency { get; private set; } = "EGP";
		public PaymentStatus Status { get; private set; } = PaymentStatus.Pending;
		public PaymentMethod Method { get; private set; }
		public string IdempotencyKey { get; private set; } = null!;
		public string? GatewayPaymentIntentId { get; private set; }
		public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
		public DateTime UpdatedAt { get; private set; } = DateTime.UtcNow;
		public string CreatedBy { get; private set; } = null!;

		public List<PaymentTransaction> Transactions { get; private set; } = new();

		private Payment() { }  // مخصص لـ EF Core

		public static Payment CreateOnline(int appointmentId, int patientId, decimal amount, string idempotencyKey, string createdBy, string currency = "EGP")
		{
			if (amount <= 0) throw new ArgumentException("المبلغ يجب أن يكون أكبر من صفر");
			return new Payment
			{
				AppointmentId = appointmentId,
				PatientId = patientId,
				AmountDue = amount,
				Currency = currency,
				Method = PaymentMethod.Online,
				IdempotencyKey = idempotencyKey,
				CreatedBy = createdBy
			};
		}

		public static Payment CreateCash(int appointmentId, int patientId, decimal amount, string idempotencyKey, string createdBy)
		{
			if (amount <= 0) throw new ArgumentException("المبلغ يجب أن يكون أكبر من صفر");
			return new Payment
			{
				AppointmentId = appointmentId,
				PatientId = patientId,
				AmountDue = amount,
				Method = PaymentMethod.Cash,
				IdempotencyKey = idempotencyKey,
				CreatedBy = createdBy,
				Status = PaymentStatus.Paid,
				AmountPaid = amount
			};
		}

		public void SetGatewayIntent(string intentId)
		{
			GatewayPaymentIntentId = intentId;
			UpdatedAt = DateTime.UtcNow;
		}

		public void ConfirmPayment(decimal amount)
		{
			if (Status == PaymentStatus.Paid) return;
			AmountPaid += amount;
			Status = AmountPaid >= AmountDue ? PaymentStatus.Paid : PaymentStatus.PartiallyPaid;
			UpdatedAt = DateTime.UtcNow;
		}

		public void MarkFailed()
		{
			Status = PaymentStatus.Failed;
			UpdatedAt = DateTime.UtcNow;
		}
	}
}
