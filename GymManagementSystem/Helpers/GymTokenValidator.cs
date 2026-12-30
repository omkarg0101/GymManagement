using System.Security.Claims;
using GymManagementSystem.Entities;
using GymManagementSystem.Rules;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Helpers
{
    // Runs on every authenticated request, so deactivation and password changes apply at once.
    public static class GymTokenValidator
    {
        public static async Task ValidateAsync(TokenValidatedContext context)
        {
            var principal = context.Principal!;
            if (principal.IsInRole(Roles.Admin)) return;

            var db = context.HttpContext.RequestServices.GetRequiredService<ApplicationDbContext>();

            if (!int.TryParse(principal.FindFirst("UserId")?.Value, out var userId) ||
                !int.TryParse(principal.FindFirst("TokenVersion")?.Value, out var version) ||
                !await db.GymUsers.AnyAsync(u => u.Id == userId && u.TokenVersion == version
                                              && u.IsActive && u.GymTenant.IsActive))
            {
                context.Fail("Session is no longer valid.");
                return;
            }

            var gymTenantId = principal.GymTenantId();
            var today = context.HttpContext.RequestServices.GetRequiredService<GymCalendar>().Today;

            if (await db.GymSubscriptions.Running(gymTenantId, today).AnyAsync())
                ((ClaimsIdentity)principal.Identity!).AddClaim(new Claim(ClaimTypes.Role, Roles.Subscribed));
        }
    }
}
