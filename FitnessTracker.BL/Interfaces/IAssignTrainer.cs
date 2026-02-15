using FitnessTracker.Models.Responses;

namespace FitnessTracker.BL.Interfaces
{
    internal interface IAssignTrainer
    {
        AssignTrainerResult Assign(Guid memberId, Guid trainerId);
    }
}
