using MediatR;

namespace GraduationProject.Application.Features.Payment.Commands.CreatePayment
{
	public record CreatePaymentCommand(
	int AppointmentId, // int تطابقاً مع الداتا بيز
	int PatientId,     // int تطابقاً مع الداتا بيز
	decimal Amount,
	string Currency,
	string IdempotencyKey,
	string CreatedBy) : IRequest<CreatePaymentResponse>;

	public record CreatePaymentResponse(bool Success, Guid? PaymentId, string? ClientSecret, string? Message);
}
