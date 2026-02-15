using FitnessTracker.DL.Interfaces;
using FitnessTracker.DL.LocalDb;
using FitnessTracker.Models.Dto;

namespace FitnessTracker.DL.Repositories
{
    internal class TrainerLocalRepository : ITrainerRepository
    {
        public void AddTrainer(Trainer trainer)
        {
            StaticDb.Trainers.Add(trainer);
        }

        public void DeleteTrainer(Guid id)
        {
            StaticDb.Trainers.RemoveAll(t => t.Id == id);
        }

        public List<Trainer> GetAllTrainers()
        {
            return StaticDb.Trainers;
        }

        public Trainer? GetById(Guid id)
        {
            return StaticDb.Trainers
                .FirstOrDefault(t =>
                    t.Id == id);
        }
    }
}
