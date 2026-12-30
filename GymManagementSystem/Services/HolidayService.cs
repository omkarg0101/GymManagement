using GymManagementSystem.DTOs;
using GymManagementSystem.Entities;
using GymManagementSystem.Rules;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Services
{
    public class HolidayService
    {
        private readonly ApplicationDbContext _context;

        public HolidayService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Holiday>> GetAllAsync()
            => await _context.Holidays.AsNoTracking().OrderBy(h => h.HolidayDate).ToListAsync();

        public async Task<Holiday?> GetByIdAsync(int id)
            => await _context.Holidays.AsNoTracking().FirstOrDefaultAsync(h => h.Id == id);

        public async Task<Holiday> AddAsync(HolidayRequest request)
        {
            await EnsureDateFreeAsync(request.HolidayDate, 0);

            var holiday = new Holiday { GymTenantId = _context.CurrentGymId, CreatedDate = DateTime.UtcNow };
            Apply(holiday, request);

            _context.Holidays.Add(holiday);
            await _context.SaveChangesAsync();
            return holiday;
        }

        public async Task<Holiday?> UpdateAsync(int id, HolidayRequest request)
        {
            var existing = await _context.Holidays.FirstOrDefaultAsync(h => h.Id == id);
            if (existing is null) return null;

            await EnsureDateFreeAsync(request.HolidayDate, id);
            Apply(existing, request);

            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var holiday = await _context.Holidays.FirstOrDefaultAsync(h => h.Id == id);
            if (holiday is null) return false;

            _context.Holidays.Remove(holiday);
            await _context.SaveChangesAsync();
            return true;
        }

        private async Task EnsureDateFreeAsync(DateOnly date, int ownId)
        {
            if (await _context.Holidays.AnyAsync(h => h.HolidayDate == date && h.Id != ownId))
                throw new RuleException("A holiday already exists on this date.");
        }

        private static void Apply(Holiday holiday, HolidayRequest request)
        {
            holiday.HolidayName = request.HolidayName;
            holiday.HolidayDate = request.HolidayDate;
            holiday.Description = request.Description;
        }
    }
}
