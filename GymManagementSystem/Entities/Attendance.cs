using System.Text.Json.Serialization;

namespace GymManagementSystem.Entities;

public class Attendance
{
    public int Id { get; set; }

    public int MemberId { get; set; }

    public DateTime CheckInUtc { get; set; }

    public string? MemberName => Member?.FullName;

    [JsonIgnore]
    public virtual Member Member { get; set; } = null!;
}
