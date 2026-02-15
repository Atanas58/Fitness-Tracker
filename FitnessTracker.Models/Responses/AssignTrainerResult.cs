using FitnessTracker.Models.Dto;

namespace FitnessTracker.Models.Responses
{
    public class AssignTrainerResult
    {
        public Member Member { get; set; }

        public Trainer Trainer { get; set; }

        public decimal SessionPrice { get; set; }
    }
}
