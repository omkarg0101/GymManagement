using System.Security.Claims;

namespace GymManagementSystem.Helpers
{
    public static class ClaimsExtensions
    {
        public static int GymTenantId(this ClaimsPrincipal user)
            => int.Parse(user.FindFirst("GymTenantId")!.Value);

        public static int UserId(this ClaimsPrincipal user)
            => int.Parse(user.FindFirst("UserId")!.Value);
    }
}
