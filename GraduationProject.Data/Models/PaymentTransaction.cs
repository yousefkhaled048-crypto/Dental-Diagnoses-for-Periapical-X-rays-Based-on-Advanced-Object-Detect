using GraduationProject.Data.Enums;

namespace GraduationProject.Data.Models
{
	public class PaymentTransaction
	{
		public Guid Id { get; private set; } = Guid.NewGuid();
		public Guid PaymentId { get; private set; }
		public decimal Amount { get; private set; }
		public TransactionType Type { get; private set; }
		public TransactionStatus Status { get; private set; } = TransactionStatus.Pending;
		public string? GatewayTransactionId { get; private set; }
		public string? FailureReason { get; private set; }
		public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
		public Payment Payment { get; private set; } = null!;

		private PaymentTransaction() { }

		public static PaymentTransaction Create(Guid paymentId, decimal amount, TransactionType type = TransactionType.Charge)
		{
			return new PaymentTransaction
			{
				PaymentId = paymentId,
				Amount = amount,
				Type = type
			};
		}

		public void MarkSucceeded(string gatewayTxId)
		{
			Status = TransactionStatus.Succeeded;
			GatewayTransactionId = gatewayTxId;
		}

		public void MarkFailed(string reason)
		{
			Status = TransactionStatus.Failed;
			FailureReason = reason;
		}
	}
}
