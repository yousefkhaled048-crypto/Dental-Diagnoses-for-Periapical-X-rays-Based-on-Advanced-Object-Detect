namespace GraduationProject.Application.Features.Payment.Commands.CreatePayment
{
	public class MarkCashPaymentRequest
	{
		public int AppointmentId { get; set; }
		public int PatientId { get; set; }
		public decimal Amount { get; set; }
		public string IdempotencyKey { get; set; } = null!; // الفرونت إند بيولده كـ Guid
	}
}
