using GymManagementSystem.Entities;
using GymManagementSystem.DTOs;
using GymManagementSystem.Rules;
using Microsoft.EntityFrameworkCore;
using System;

namespace GymManagementSystem.Services
{
    public class MemberService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<MemberService> _logger;
        private readonly GymCalendar _calendar;
        private readonly string _photoRoot; // outside wwwroot, so photos are never public

        public MemberService(ApplicationDbContext context, ILogger<MemberService> logger, IWebHostEnvironment environment, GymCalendar calendar)
        {
            _context = context;
            _logger = logger;
            _calendar = calendar;
            _photoRoot = Path.Combine(environment.ContentRootPath, "Uploads", "members");
        }

        private static IQueryable<Member> WithMembership(IQueryable<Member> query)
            => query.Include(m => m.MemberSubscriptions).ThenInclude(s => s.MembershipPlan);

        public async Task<(IEnumerable<Member> Items, int Total)> GetAllAsync(
            string? search, int page, int pageSize)
        {
            IQueryable<Member> query = _context.Members.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(m => m.FullName.Contains(search) || (m.Mobile != null && m.Mobile.Contains(search)));

            var total = await query.CountAsync();
            var items = await WithMembership(query)
                .OrderByDescending(m => m.CreatedDate).ThenByDescending(m => m.Id)
                .Skip((page - 1) * pageSize).Take(pageSize)
                .ToListAsync();

            return (items, total);
        }

        public async Task<Member?> GetByIdAsync(int id)
            => await WithMembership(_context.Members)
                   .AsNoTracking()
                   .FirstOrDefaultAsync(m => m.Id == id);

        public async Task<IEnumerable<Member>> GetActiveAsync()
        => await WithMembership(_context.Members)
               .AsNoTracking()
               .Where(m => m.IsActive)
               .OrderByDescending(m => m.CreatedDate)
               .ToListAsync();

        public async Task<Member> AddAsync(MemberRequest request)
        {
            var member = new Member
            {
                GymTenantId = _context.CurrentGymId,
                IsActive = request.IsActive ?? true,
                CreatedDate = DateTime.UtcNow
            };
            Apply(member, request);

            _context.Members.Add(member);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Created member {MemberId} for tenant {TenantId}",
                member.Id, member.GymTenantId);

            return member;
        }

        public async Task<Member?> UpdateAsync(int id, MemberRequest request, bool isOwner)
        {
            var existing = await WithMembership(_context.Members).FirstOrDefaultAsync(m => m.Id == id);

            if (existing is null)
            {
                _logger.LogWarning("Update failed — member {MemberId} not found", id);
                return null;
            }

            if (request.IsActive is { } active && active != existing.IsActive)
            {
                if (!isOwner)
                    throw new ForbiddenException("Only the owner can activate or deactivate a member.");
                existing.IsActive = active;
            }

            Apply(existing, request);
            existing.ModifyDate = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            _logger.LogInformation("Updated member {MemberId}", id);

            return existing;
        }

        private static void Apply(Member member, MemberRequest request)
        {
            member.FullName = request.FullName;
            member.Mobile = request.Mobile;
            member.BirthDate = request.BirthDate;
            member.Email = request.Email;
            member.Address = request.Address;
            member.Gender = request.Gender;
            member.EmergencyMobile = request.EmergencyMobile;
        }

        // Deactivates only: payment history must survive.
        public async Task<bool> DeleteAsync(int id)
        {
            var member = await _context.Members
                .FirstOrDefaultAsync(m => m.Id == id);

            if (member is null)
            {
                _logger.LogWarning("Delete failed — member {MemberId} not found", id);
                return false;
            }

            member.IsActive = false;
            member.ModifyDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            _logger.LogInformation("Deactivated member {MemberId}", id);

            return true;
        }

        public async Task<bool> SavePhotoAsync(int id, IFormFile photo)
        {
            var member = await _context.Members
                .FirstOrDefaultAsync(m => m.Id == id);
            if (member is null) return false;

            if (photo.Length is 0 or > 2 * 1024 * 1024)
                throw new RuleException("Photo must be 2 MB or smaller.");

            using var buffer = new MemoryStream();
            await photo.CopyToAsync(buffer);
            var bytes = buffer.ToArray();

            // Judged by content; the client's file name and type are not trusted.
            var extension = bytes.AsSpan().StartsWith(new byte[] { 0xFF, 0xD8, 0xFF }) ? ".jpg"
                : bytes.AsSpan().StartsWith(new byte[] { 0x89, 0x50, 0x4E, 0x47 }) ? ".png"
                : throw new RuleException("Photo must be a JPG or PNG image.");

            var fileName = $"{id}{extension}";
            Directory.CreateDirectory(_photoRoot);
            await File.WriteAllBytesAsync(Path.Combine(_photoRoot, fileName), bytes);

            if (member.PhotoPath != null && member.PhotoPath != fileName)
                File.Delete(Path.Combine(_photoRoot, Path.GetFileName(member.PhotoPath)));

            member.PhotoPath = fileName;
            member.ModifyDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<string?> GetPhotoFileAsync(int id)
        {
            var name = (await GetByIdAsync(id))?.PhotoPath;
            if (name is null) return null;

            var path = Path.Combine(_photoRoot, Path.GetFileName(name));
            return File.Exists(path) ? path : null;
        }

        // Active members whose latest membership ends within the next `days` days.
        public async Task<IEnumerable<Member>> GetExpiringAsync(int days)
        {
            var today = _calendar.Today;
            var until = today.AddDays(days);

            var members = await WithMembership(_context.Members)
                .AsNoTracking()
                .Where(m => m.IsActive
                         && m.MemberSubscriptions.Any(s => s.SubscriptionEndDate >= today && s.SubscriptionEndDate <= until)
                         && !m.MemberSubscriptions.Any(s => s.SubscriptionEndDate > until))
                .ToListAsync();

            return members.OrderBy(m => m.ExpiryDate).ThenBy(m => m.FullName).ToList();
        }
    }
}
