using GraduationProject.Application.Contracts.Services;
using Microsoft.Extensions.Configuration;
using Stripe;

namespace GraduationProject.Infrastructure.ExternalServices
{
	public class StripePaymentService : IPaymentService
	{
		public StripePaymentService(IConfiguration configuration)
		{
			StripeConfiguration.ApiKey = configuration["Stripe:SecretKey"];
		}

		public async Task<(bool IsSuccess, string? IntentId, string? ClientSecret, string? ErrorMessage)> CreatePaymentIntentAsync(
			decimal amount, string currency, string idempotencyKey)
		{
			try
			{
				var options = new PaymentIntentCreateOptions
				{
					Amount = (long)(amount * 100), // تحويل القيمة لأصغر وحدة عملة (القرش)
					Currency = currency.ToLower(),
					PaymentMethodTypes = new List<string> { "card" }
				};

				var requestOptions = new RequestOptions { IdempotencyKey = idempotencyKey };
				var service = new PaymentIntentService();
				var intent = await service.CreateAsync(options, requestOptions);

				return (true, intent.Id, intent.ClientSecret, null);
			}
			catch (StripeException ex)
			{
				return (false, null, null, ex.StripeError?.Message ?? ex.Message);
			}
		}

		public async Task<(bool IsSuccess, string? RefundId, string? ErrorMessage)> RefundPaymentAsync(string paymentIntentId)
		{
			try
			{
				var options = new RefundCreateOptions
				{
					PaymentIntent = paymentIntentId // بنباصي هنا الـ ID بتاع العملية الأصلية
				};

				var service = new RefundService();
				var refund = await service.CreateAsync(options);

				return (true, refund.Id, null);
			}
			catch (StripeException ex)
			{
				return (false, null, ex.StripeError?.Message ?? ex.Message);
			}
		}
	}


}
