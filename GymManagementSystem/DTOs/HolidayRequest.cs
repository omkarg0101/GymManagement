using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.DTOs
{
    public class HolidayRequest
    {
        [StringLength(200)] public string HolidayName { get; set; } = null!;
        public DateOnly HolidayDate { get; set; }
        [StringLength(500)] public string? Description { get; set; }
    }
}
