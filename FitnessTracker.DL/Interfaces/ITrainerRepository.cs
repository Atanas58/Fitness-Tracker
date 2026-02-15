using FitnessTracker.Models.Dto;

namespace FitnessTracker.DL.Interfaces
{
    public interface ITrainerRepository
    {
        void AddTrainer(Trainer trainer);

        void DeleteTrainer(Guid id);

        List<Trainer> GetAllTrainers();

        Trainer? GetById(Guid id);
    }
}
