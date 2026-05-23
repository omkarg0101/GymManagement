using GymManagementSystem.Entities;
using System.Security.Claims;

namespace GymManagementSystem.Interface
{
    public interface IJwtService
    {
        string GenerateToken(GymTenant user);
        ClaimsPrincipal? ValidateToken(string token);
    }
}
