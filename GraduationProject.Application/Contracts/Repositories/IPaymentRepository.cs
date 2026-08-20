using GraduationProject.Data.Models;

namespace GraduationProject.Application.Contracts.Repositories
{
	public interface IPaymentRepository
    {
        IQueryable<Payment> Query();
        Task<Payment?> GetByIdAsync(Guid id);
		Task<Payment?> GetByIdempotencyKeyAsync(string key);
		Task<Payment?> GetByIntentIdAsync(string intentId);
		Task AddAsync(Payment payment);
		Task SaveChangesAsync();
	}
}
