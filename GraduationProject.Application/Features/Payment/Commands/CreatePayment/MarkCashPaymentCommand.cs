using MediatR;

namespace GraduationProject.Application.Features.Payment.Commands.CreatePayment
{
	public record MarkCashPaymentCommand(
		int AppointmentId,
		int PatientId,
		decimal Amount,
		string ReceivedBy,
		string IdempotencyKey) : IRequest<bool>;
}