using GymManagementSystem.Entities;
using GymManagementSystem.Interface;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<PaymentService> _logger;

        public PaymentService(ApplicationDbContext context, ILogger<PaymentService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IEnumerable<Payment>> GetAllAsync()
            => await _context.Payments
                   .AsNoTracking()
                   .OrderByDescending(p => p.PaymentDate)
                   .ToListAsync();

        public async Task<Payment?> GetByIdAsync(int id)
            => await _context.Payments
                   .AsNoTracking()
                   .FirstOrDefaultAsync(p => p.Id == id);

        public async Task<IEnumerable<Payment>> GetByMemberIdAsync(int memberId)
            => await _context.Payments
                   .AsNoTracking()
                   .Where(p => p.MemberId == memberId)
                   .OrderByDescending(p => p.PaymentDate)
                   .ToListAsync();

        public async Task<Payment> AddAsync(Payment payment)
        {
            bool memberExists = await _context.Members
                .AnyAsync(m => m.Id == payment.MemberId);

            if (!memberExists)
                throw new InvalidOperationException(
                    $"Member with Id '{payment.MemberId}' does not exist.");

            if (payment.Amount <= 0)
                throw new InvalidOperationException(
                    "Payment amount must be greater than zero.");


            _context.Payments.Add(payment);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Created payment {PaymentId} for member {MemberId}",
                payment.Id, payment.MemberId);

            return payment;
        }

        public async Task<Payment?> UpdateAsync(int id, Payment payment)
        {
            var existing = await _context.Payments.FindAsync(id);

            if (existing is null)
            {
                _logger.LogWarning("Update failed — payment {PaymentId} not found", id);
                return null;
            }

            if (payment.Amount <= 0)
                throw new InvalidOperationException(
                    "Payment amount must be greater than zero.");

            existing.Amount = payment.Amount;
            existing.PaymentMode = payment.PaymentMode;
            existing.Notes = payment.Notes;
            existing.PaymentDate = payment.PaymentDate;

            await _context.SaveChangesAsync();

            _logger.LogInformation("Updated payment {PaymentId}", id);

            return existing;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var payment = await _context.Payments
                .FirstOrDefaultAsync(p => p.Id == id);

            if (payment is null)
            {
                _logger.LogWarning("Delete failed — payment {PaymentId} not found", id);
                return false;
            }

            _context.Payments.Remove(payment);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Deleted payment {PaymentId}", id);

            return true;
        }
    }
}