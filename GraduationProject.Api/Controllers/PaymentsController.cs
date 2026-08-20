using GraduationProject.Application.Contracts.Repositories;
using GraduationProject.Application.Features.Payment.Commands.CreatePayment;
using GraduationProject.Data.Models;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Stripe;
using System.Security.Claims;

namespace DentalClinic.Api.Controllers
{
	[ApiController]
	[Route("api/payments")]
	// شيلنا الـ Authorize العام من هنا لضمان أمان الـ Webhook بنسبة 100%
	public class PaymentsController : ControllerBase
	{
		private readonly ISender _sender;
		private readonly IConfiguration _configuration;

		public PaymentsController(ISender sender, IConfiguration configuration)
		{
			_sender = sender;
			_configuration = configuration;
		}

		[HttpPost("create")]
		[Authorize(Roles = "Patient,Receptionist,Admin")] // المريض أو الموظف يقدروا يفتحوا شاشة الدفع أونلاين
		public async Task<IActionResult> Create([FromBody] CreatePaymentCommand command)
		{
			var result = await _sender.Send(command);
			return result.Success ? Ok(result) : BadRequest(result.Message);
		}

		[HttpPost("cash")]
		[Authorize(Roles = "Receptionist,Admin")] // حماية صارمة: مستحيل مريض يدخل هنا!
		public async Task<IActionResult> Cash([FromBody] MarkCashPaymentRequest request)
		{
			// سحب الـ ID أو اسم المستخدم الخاص بموظف الاستقبال من الـ JWT Token
			var receptionistId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
								 ?? User.FindFirst("id")?.Value
								 ?? User.FindFirst(ClaimTypes.Name)?.Value
								 ?? "Unknown Receptionist";

			// التعديل الصح: بناخد الـ IdempotencyKey اللي الفرونت إند مولده فوراً مع الضغطة
			var command = new MarkCashPaymentCommand(
				request.AppointmentId,
				request.PatientId,
				request.Amount,
				receptionistId, // باصينا اسم/ID الموظف للـ Audit Trail
				request.IdempotencyKey
			);

			var result = await _sender.Send(command);
			return result ? Ok(new { Message = "تم تسجيل الدفع الكاش بنجاح وتأكيد الحجز" }) : BadRequest("فشلت عملية تسجيل الكاش");
		}

		[HttpPost("webhook")]
		[AllowAnonymous] // Stripe بيكلم الـ Endpoint دي بدون Token
		public async Task<IActionResult> Webhook()
		{
			var json = await new StreamReader(HttpContext.Request.Body).ReadToEndAsync();
			var signature = Request.Headers["Stripe-Signature"];
			var webhookSecret = _configuration["Stripe:WebhookSecret"];

			try
			{
				var stripeEvent = EventUtility.ConstructEvent(json, signature, webhookSecret);

				if (stripeEvent.Type == "payment_intent.succeeded")
				{
					var intent = stripeEvent.Data.Object as PaymentIntent;
					if (intent != null)
					{
						using var scope = HttpContext.RequestServices.CreateScope();
						var repo = scope.ServiceProvider.GetRequiredService<IPaymentRepository>();
						var dbContext = scope.ServiceProvider.GetRequiredService<DbContext>();

						var payment = await repo.GetByIntentIdAsync(intent.Id);
						if (payment != null)
						{
							payment.ConfirmPayment(intent.AmountReceived / 100m);

							var appointment = await dbContext.Set<Appointment>().FindAsync(payment.AppointmentId);
							if (appointment != null)
							{
								appointment.PaymentStatus = GraduationProject.Data.Enums.PaymentStatus.Paid;
								appointment.PaymentMethod = GraduationProject.Data.Enums.PaymentMethod.Online;
								appointment.AppointmentStatus = GraduationProject.Data.Enums.AppointmentStatus.Confirmed; // لتأكيد الحجز تلقائياً

								// 🔥 السطر السحري الناقص: نبلغ الـ dbContext إن الموعد حصل فيه تعديل
								dbContext.Entry(appointment).State = EntityState.Modified;
							}

							// حفظ كل التغييرات معاً في قاعدة البيانات
							await repo.SaveChangesAsync();
							await dbContext.SaveChangesAsync(); // 🔥 حفظ تعديل الـ Appointment هنا حتمي!
						}
					}
				}
				return Ok();
			}
			catch (Exception ex)
			{
				return BadRequest(ex.Message);
			}
		}
	}

}