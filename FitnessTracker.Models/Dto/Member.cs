namespace FitnessTracker.Models.Dto
{
    public class Member
    {
        public Guid Id { get; set; }

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public int Age { get; set; }

        public decimal MonthlyFee { get; set; }
    }
}
