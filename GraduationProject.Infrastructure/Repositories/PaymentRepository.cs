using GraduationProject.Application.Contracts.Repositories;
using GraduationProject.Data.Models;
using GraduationProject.Infrastructure.Context; // الـ using الصحيح للـ Context بتاعك
using Microsoft.EntityFrameworkCore;

namespace GraduationProject.Infrastructure.Repositories
{
	public class PaymentRepository : IPaymentRepository
	{


		private readonly ApplicationDbContext _context;

		public PaymentRepository(ApplicationDbContext context)
		{
			_context = context;
		}
        public IQueryable<Payment> Query()
        {
            return _context.Payments.AsQueryable();
        }
        public async Task<Payment?> GetByIdAsync(Guid id)
			=> await _context.Payments.Include(p => p.Transactions).FirstOrDefaultAsync(p => p.Id == id);

		public async Task<Payment?> GetByIdempotencyKeyAsync(string key)
			=> await _context.Payments.FirstOrDefaultAsync(p => p.IdempotencyKey == key);

		public async Task<Payment?> GetByIntentIdAsync(string intentId)
			=> await _context.Payments.Include(p => p.Transactions).FirstOrDefaultAsync(p => p.GatewayPaymentIntentId == intentId);

		public async Task AddAsync(Payment payment) => await _context.Payments.AddAsync(payment);

		public async Task SaveChangesAsync() => await _context.SaveChangesAsync();
	}
}