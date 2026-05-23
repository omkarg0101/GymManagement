namespace GymManagementSystem.DTOs
{
    public class MemberDto
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string Mobile { get; set; }

        public DateOnly? BirthDate { get; set; }

        public DateOnly StartDate { get; set; }

        public DateOnly EndDate { get; set; }

        public decimal AmountPaid { get; set; }

        public string? PhotoPath { get; set; }

        public string Email { get; set; }

        public string Address { get; set; }

        public string Gender { get; set; }

        public bool IsActive { get; set; }

        public DateTime CreatedDate { get; set; }
    }
}
