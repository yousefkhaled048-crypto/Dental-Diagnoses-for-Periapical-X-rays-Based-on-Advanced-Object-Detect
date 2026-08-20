using GraduationProject.Application.Contracts.Repositories;
using GraduationProject.Data.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace GraduationProject.Application.Features.Payment.Commands.CreatePayment
{
	public class MarkCashPaymentCommandHandler : IRequestHandler<MarkCashPaymentCommand, bool>
	{
		private readonly IPaymentRepository _repo;
		private readonly DbContext _context;

		public MarkCashPaymentCommandHandler(IPaymentRepository repo, DbContext context)
		{
			_repo = repo;
			_context = context;
		}

		public async Task<bool> Handle(MarkCashPaymentCommand request, CancellationToken cancellationToken)
		{
			// 1. التحقق من الـ IdempotencyKey لمنع التكرار
			var existing = await _repo.GetByIdempotencyKeyAsync(request.IdempotencyKey);
			if (existing is not null) return true;

			// 2. إنشاء كائن الدفع الكاش
			var payment = GraduationProject.Data.Models.Payment.CreateCash(
				request.AppointmentId,
				request.PatientId,
				request.Amount,
				request.IdempotencyKey,
				request.ReceivedBy
			);

			// 3. إنشاء المعاملة وتأكيد نجاحها فوراً للكاش
			var transaction = PaymentTransaction.Create(payment.Id, request.Amount);
			transaction.MarkSucceeded("CASH-" + Guid.NewGuid().ToString()[..8].ToUpper());
			payment.Transactions.Add(transaction);

			// 4. إضافة الدفع في الـ Repository
			await _repo.AddAsync(payment);

			// 5. تحديث حالة الموعد والـ Slot في جدول الـ Appointment
			var appointment = await _context.Set<Appointment>()
				.FirstOrDefaultAsync(x => x.AppointmentId == request.AppointmentId, cancellationToken);

			if (appointment != null)
			{
				appointment.PaymentStatus = GraduationProject.Data.Enums.PaymentStatus.Paid;
				appointment.PaymentMethod = GraduationProject.Data.Enums.PaymentMethod.Cash;
				appointment.AppointmentStatus = GraduationProject.Data.Enums.AppointmentStatus.Confirmed; // تأكيد الحجز تلقائياً لأن الكاش اندفع

				// 🔥 تحديث حالة الـ Slot التابع للموعد ده عشان يتأكد ويقفل
				var slot = await _context.Set<ScheduleSlot>()
					.FirstOrDefaultAsync(x => x.Id == appointment.ScheduleSlotId, cancellationToken);
				if (slot != null)
				{
					slot.Status = GraduationProject.Data.Enums.SlotStatus.Booked;
				}

				// 🔥 السطر السحري: إعلام الـ EF Core صراحةً بأن الموعد تم تعديله
				_context.Entry(appointment).State = EntityState.Modified;
			}

			// 6. 🔥 الحفظ النهائي المشترك
			await _repo.SaveChangesAsync();      // حفظ سطر الدفع والـ Transaction
			await _context.SaveChangesAsync(cancellationToken); // حفظ تعديل الـ Appointment والـ Slot في قاعدة البيانات

			return true;
		}
	}
}