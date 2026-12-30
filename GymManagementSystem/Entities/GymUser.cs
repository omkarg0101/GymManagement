using System.Text.Json.Serialization;

namespace GymManagementSystem.Entities;

public class GymUser
{
    public int Id { get; set; }

    public int GymTenantId { get; set; }

    public string Username { get; set; } = null!;

    [JsonIgnore]
    public string PasswordHash { get; set; } = null!;

    public string Role { get; set; } = null!;

    public bool IsActive { get; set; } = true;

    // Bumped on password change or deactivation; tokens carrying an older value are rejected.
    [JsonIgnore]
    public int TokenVersion { get; set; }

    public DateTime CreatedDate { get; set; }

    [JsonIgnore]
    public virtual GymTenant GymTenant { get; set; } = null!;
}
