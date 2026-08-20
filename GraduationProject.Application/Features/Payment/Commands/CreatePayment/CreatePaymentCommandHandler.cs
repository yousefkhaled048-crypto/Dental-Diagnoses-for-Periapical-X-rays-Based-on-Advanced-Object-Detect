using GraduationProject.Application.Contracts.Repositories;
using GraduationProject.Application.Contracts.Services;
using MediatR;
// عملنا Alias هنا عشان نحدد إننا نقصد الـ Model بتاع الداتا بيز بالظبط
using PaymentModel = GraduationProject.Data.Models.Payment;

namespace GraduationProject.Application.Features.Payment.Commands.CreatePayment
{
	public class CreatePaymentCommandHandler : IRequestHandler<CreatePaymentCommand, CreatePaymentResponse>
	{
		private readonly IPaymentRepository _repo;
		private readonly IPaymentService _stripeService;

		public CreatePaymentCommandHandler(IPaymentRepository repo, IPaymentService stripeService)
		{
			_repo = repo;
			_stripeService = stripeService;
		}

		public async Task<CreatePaymentResponse> Handle(CreatePaymentCommand request, CancellationToken cancellationToken)
		{
			// التحقق من تكرار الطلب (Idempotency)
			var existing = await _repo.GetByIdempotencyKeyAsync(request.IdempotencyKey);
			if (existing is not null)
			{
				return new CreatePaymentResponse(true, existing.Id, existing.GatewayPaymentIntentId, "طلب مكرر - تم استرجاع البيانات السابقة");
			}

			// إنشاء الـ Intent من Stripe
			var stripeResult = await _stripeService.CreatePaymentIntentAsync(request.Amount, request.Currency, request.IdempotencyKey);
			if (!stripeResult.IsSuccess)
			{
				return new CreatePaymentResponse(false, null, null, stripeResult.ErrorMessage);
			}

			// استخدمنا الاسم المستعار هنا لحل المشكلة الزوجية في الـ Namespace
			var payment = PaymentModel.CreateOnline(request.AppointmentId, request.PatientId, request.Amount, request.IdempotencyKey, request.CreatedBy, request.Currency);
			payment.SetGatewayIntent(stripeResult.IntentId!);

			var transaction = Data.Models.PaymentTransaction.Create(payment.Id, request.Amount);
			payment.Transactions.Add(transaction);

			await _repo.AddAsync(payment);
			await _repo.SaveChangesAsync();

			return new CreatePaymentResponse(true, payment.Id, stripeResult.ClientSecret, "تم إنشاء عملية الدفع بنجاح");
		}
	}
}