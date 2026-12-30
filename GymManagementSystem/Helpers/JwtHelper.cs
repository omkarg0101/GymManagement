using GymManagementSystem.Entities;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace GymManagementSystem.Helpers
{
    public class JwtHelper
    {
        private readonly IConfiguration _configuration;

        public JwtHelper(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public string GenerateToken(GymUser user, string gymShortName)
        {
            var claims = new List<Claim>
            {
                new Claim("UserId", user.Id.ToString()),
                new Claim("GymTenantId", user.GymTenantId.ToString()),
                new Claim("TokenVersion", user.TokenVersion.ToString()),
                new Claim(ClaimTypes.Name, user.Username),
                new Claim("GymShortName", gymShortName),
                new Claim(ClaimTypes.Role, Roles.Gym),
                new Claim(ClaimTypes.Role, user.Role)
            };

            return Create(claims);
        }

        public string GenerateAdminToken()
            => Create(new[] { new Claim(ClaimTypes.Role, Roles.Admin) });

        private string Create(IEnumerable<Claim> claims)
        {
            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddDays(1),
                signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
