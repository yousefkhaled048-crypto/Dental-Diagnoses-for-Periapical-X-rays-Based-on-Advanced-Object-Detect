namespace GraduationProject.Data.Enums
{
	public enum PaymentStatus
	{
		Pending = 0,
		Paid = 1,
		Failed = 2,
		Refunded = 3,
		PartiallyPaid = 4,
		Cancelled = 5
	}

	public enum PaymentMethod
	{
		Online = 0,
		Cash = 1
	}

	public enum TransactionType
	{
		Charge = 0,
		Refund = 1,
		PartialCharge = 2
	}

	public enum TransactionStatus
	{
		Pending = 0,
		Succeeded = 1,
		Failed = 2
	}
}
