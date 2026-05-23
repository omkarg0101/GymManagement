using GymManagementSystem.Entities;
using GymManagementSystem.Interface;
using Microsoft.EntityFrameworkCore;
using System;

namespace GymManagementSystem.Services
{
    public class HolidayService : IHolidayService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<HolidayService> _logger;

        public HolidayService(ApplicationDbContext context, ILogger<HolidayService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IEnumerable<Holiday>> GetAllAsync()
            => await _context.Holidays
                   .AsNoTracking()
                   .OrderBy(h => h.HolidayDate)
                   .ToListAsync();

        public async Task<Holiday?> GetByIdAsync(int id)
            => await _context.Holidays
                   .AsNoTracking()
                   .FirstOrDefaultAsync(h => h.Id == id);

        public async Task<Holiday> AddAsync(Holiday holiday)
        {
            bool gymExists = await _context.GymTenants
                .AnyAsync(x => x.Id == holiday.GymTenantId);

            if (!gymExists)
                throw new InvalidOperationException(
                    $"GymTenant with Id '{holiday.GymTenantId}' does not exist.");

            holiday.CreatedDate = DateTime.UtcNow;

            _context.Holidays.Add(holiday);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Created holiday {HolidayId} for tenant {TenantId}",
                holiday.Id, holiday.GymTenantId);

            return holiday;
        }

        public async Task<Holiday?> UpdateAsync(int id, Holiday holiday)
        {
            var existing = await _context.Holidays.FindAsync(id);

            if (existing is null)
            {
                _logger.LogWarning("Update failed — holiday {HolidayId} not found", id);
                return null;
            }

            existing.HolidayName = holiday.HolidayName;
            existing.HolidayDate = holiday.HolidayDate;
            existing.Description = holiday.Description;

            await _context.SaveChangesAsync();

            _logger.LogInformation("Updated holiday {HolidayId}", id);

            return existing;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var holiday = await _context.Holidays
                .FirstOrDefaultAsync(h => h.Id == id);

            if (holiday is null)
            {
                _logger.LogWarning("Delete failed — holiday {HolidayId} not found", id);
                return false;
            }

            _context.Holidays.Remove(holiday);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Deleted holiday {HolidayId}", id);

            return true;
        }
    }
}
