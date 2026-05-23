using GymManagementSystem.Entities;
using GymManagementSystem.Interface;
using Microsoft.EntityFrameworkCore;
using System;

namespace GymManagementSystem.Services
{
    public class MemberService : IMemberService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<MemberService> _logger;

        public MemberService(ApplicationDbContext context, ILogger<MemberService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IEnumerable<Member>> GetAllAsync(int gymTenantId)
        => await _context.Members
               .AsNoTracking()
               .Where(m => m.GymTenantId == gymTenantId)
               .OrderByDescending(m => m.CreatedDate)
               .ToListAsync();

        public async Task<Member?> GetByIdAsync(int id)
            => await _context.Members
                   .AsNoTracking()
                   .FirstOrDefaultAsync(m => m.Id == id);

        public async Task<IEnumerable<Member>> GetActiveAsync(int gymTenantId)
        => await _context.Members
               .AsNoTracking()
               .Where(m => m.GymTenantId == gymTenantId && m.IsActive)
               .OrderByDescending(m => m.CreatedDate)
               .ToListAsync();

        public async Task<Member> AddAsync(Member member)
        {
            bool gymExists = await _context.GymTenants
                .AnyAsync(x => x.Id == member.GymTenantId);

            if (!gymExists)
                throw new InvalidOperationException(
                    $"GymTenant with Id '{member.GymTenantId}' does not exist.");

            member.CreatedDate = DateTime.UtcNow;
            member.ModifyDate = null;
            member.SubscriptionEndDate = null;

            _context.Members.Add(member);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Created member {MemberId} for tenant {TenantId}",
                member.Id, member.GymTenantId);

            return member;
        }

        public async Task<Member?> UpdateAsync(int id, Member member)
        {
            var existing = await _context.Members.FindAsync(id);

            if (existing is null)
            {
                _logger.LogWarning("Update failed — member {MemberId} not found", id);
                return null;
            }

            existing.FullName = member.FullName;
            existing.Mobile = member.Mobile;
            existing.BirthDate = member.BirthDate;
            existing.PhotoPath = member.PhotoPath;
            existing.Email = member.Email;
            existing.Address = member.Address;
            existing.Gender = member.Gender;
            existing.IsActive = member.IsActive;
            existing.SubscriptionEndDate = member.SubscriptionEndDate;
            existing.ModifyDate = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            _logger.LogInformation("Updated member {MemberId}", member.Id);

            return existing;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var member = await _context.Members
                .FirstOrDefaultAsync(m => m.Id == id);

            if (member is null)
            {
                _logger.LogWarning("Delete failed — member {MemberId} not found", id);
                return false;
            }

            _context.Members.Remove(member);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Deleted member {MemberId}", id);

            return true;
        }

        //public async Task<IEnumerable<Member>> ExpiringMembersAsync(int gymTenantId)
        //{
        //    var today = DateOnly.FromDateTime(DateTime.UtcNow);
        //    var nextWeek = today.AddDays(7);

        //    return await _context.Members
        //        .AsNoTracking()
        //        .Where(m => m.GymTenantId == gymTenantId
        //                 && m.IsActive
        //                 && m.EndDate >= today
        //                 && m.EndDate <= nextWeek)
        //        .OrderBy(m => m.EndDate)
        //        .ToListAsync();
        //}
    }
}
