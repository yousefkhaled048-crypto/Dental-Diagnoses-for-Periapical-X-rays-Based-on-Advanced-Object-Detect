using GraduationProject.Application.Common.Results;
using GraduationProject.Application.Contracts.Identity;
using GraduationProject.Application.Contracts.Repositories;
using GraduationProject.Application.Contracts.Services;
using GraduationProject.Data.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace GraduationProject.Application.Features.Patients.commands.CancelAppointment
{
	public class CancelAppointmentCommandHandler : IRequestHandler<CancelAppointmentCommand, Result<string>>
	{
		private readonly IUnitOfWork unitOfWork;
		private readonly ICurrentUserService currentUserService;
		private readonly IPaymentService _stripeService;
		private readonly IPaymentRepository _paymentRepo;

		public CancelAppointmentCommandHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUserService, IPaymentService stripeService, IPaymentRepository paymentRepo)
		{
			this.unitOfWork = unitOfWork;
			this.currentUserService = currentUserService;
			_stripeService = stripeService;
			_paymentRepo = paymentRepo;
		}

		public async Task<Result<string>> Handle(CancelAppointmentCommand request, CancellationToken cancellationToken)
		{
			if (!currentUserService.IsAuthenticated)
				return Result<string>.Failure(ResultStatus.Unauthorized, "User is not authenticated");

			var userId = currentUserService.UserId;
			var patient = await unitOfWork.Patients.Query()
				.FirstOrDefaultAsync(c => c.UserId == userId, cancellationToken);
			if (patient is null)
				return Result<string>.Failure(ResultStatus.NotFound, "Patient profile not found");

			var appointment = await unitOfWork.Appointments.Query()
				.FirstOrDefaultAsync(x => x.AppointmentId == request.AppointmentId && x.PatientId == patient.PatientId, cancellationToken);

			if (appointment is null)
				return Result<string>.Failure(ResultStatus.NotFound, "No appointment was found with the provided ID for this patient.");

			if (appointment.AppointmentStatus == AppointmentStatus.Cancelled)
				return Result<string>.Failure(ResultStatus.Conflict, "The appointment is already cancelled and cannot be modified.");

			if (appointment.AppointmentStatus == AppointmentStatus.Completed)
				return Result<string>.Failure(ResultStatus.Failure, "Cannot cancel a completed appointment.");

			var scheduleSlots = await unitOfWork.ScheduleSlots.Query()
				.FirstOrDefaultAsync(x => x.Id == appointment.ScheduleSlotId, cancellationToken);

			if (scheduleSlots is null)
				return Result<string>.Failure(ResultStatus.NotFound, "Schedule slot not found.");

			var slotDateTime = scheduleSlots.Date.ToDateTime(scheduleSlots.StartTime);

			if (appointment.AppointmentStatus == AppointmentStatus.Confirmed)
			{
				var now = DateTime.Now;
				var diff = slotDateTime - now;

				if (diff.TotalHours <= 2)
				{
					return Result<string>.Failure(ResultStatus.Conflict, "You cannot cancel a confirmed appointment within 2 hours of its scheduled time.");
				}
			}

			if (appointment.PaymentMethod == PaymentMethod.Online && appointment.PaymentStatus == PaymentStatus.Paid)
			{
				var payment = await _paymentRepo.GetByIntentIdAsync(appointment.AppointmentId.ToString());
				var existingPayment = await _paymentRepo.GetByIntentIdAsync(appointment.AppointmentId.ToString());

				// قراءة سطر الدفع لمعرفة الـ Intent ID الخاص بـ Stripe
				var livePayment = await _paymentRepo.GetByIdempotencyKeyAsync(appointment.AppointmentId.ToString());

				if (!string.IsNullOrEmpty(livePayment?.GatewayPaymentIntentId))
				{
					// طلب الاسترداد من Stripe
					var refundResult = await _stripeService.RefundPaymentAsync(livePayment.GatewayPaymentIntentId);

					if (!refundResult.IsSuccess)
					{
						return Result<string>.Failure(ResultStatus.Failure, $"Stripe Refund Failed: {refundResult.ErrorMessage}");
					}

					// شيلنا سطر livePayment.Status اليدوي تماماً لمنع الإيرور واحترام الـ private set

					// تحديث حالة الدفع في كائن الـ Appointment مباشرة
					appointment.PaymentStatus = PaymentStatus.Refunded;
				}
			}
			else
			{
				appointment.PaymentStatus = PaymentStatus.Cancelled;
			}

			// تنفيذ الإلغاء الفعلي للموعد والـ Slot
			appointment.AppointmentStatus = AppointmentStatus.Cancelled;
			appointment.CancellationReason = request.Reason;
			scheduleSlots.Status = SlotStatus.Available;

			// إجبار الـ unitOfWork على رؤية تعديل الموعد والـ Slot
			unitOfWork.Appointments.Update(appointment);
			unitOfWork.ScheduleSlots.Update(scheduleSlots);

			await _paymentRepo.SaveChangesAsync();
			await unitOfWork.SaveAsync();

			return Result<string>.Success("The appointment has been cancelled and your payment is being refunded successfully.");
		}
	}
}