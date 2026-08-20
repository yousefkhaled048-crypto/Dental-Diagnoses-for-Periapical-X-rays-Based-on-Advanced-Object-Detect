namespace GraduationProject.Application.Contracts.Services
{
	public interface IPaymentService
	{
		Task<(bool IsSuccess, string? IntentId, string? ClientSecret, string? ErrorMessage)> CreatePaymentIntentAsync(
			decimal amount, string currency, string idempotencyKey);

		Task<(bool IsSuccess, string? RefundId, string? ErrorMessage)> RefundPaymentAsync(string paymentIntentId);
	}
}
