using FitnessTracker.BL.Interfaces;
using FitnessTracker.DL.Interfaces;
using FitnessTracker.Models.Responses;

namespace FitnessTracker.BL.Services
{
    internal class AssignTrainer : IAssignTrainer
    {
        private readonly IMemberCrudService _memberCrudService;
        private readonly ITrainerRepository _trainerRepository;

        public AssignTrainer(IMemberCrudService memberCrudService, ITrainerRepository trainerRepository)
        {
            _memberCrudService = memberCrudService;
            _trainerRepository = trainerRepository;
        }

        public AssignTrainerResult Assign(Guid memberId, Guid trainerId)
        {
            var member = _memberCrudService.GetById(memberId);

            var trainer = _trainerRepository.GetById(trainerId);

            if (member == null || trainer == null)
            {
                throw new ArgumentException($"Member with ID {memberId} or Trainer with ID {trainerId} not found.");
            }

            var sessionPrice = member.MonthlyFee * 0.1m + trainer.ExperienceYears * 5;

            return new AssignTrainerResult
            {
                SessionPrice = sessionPrice,
                Member = member,
                Trainer = trainer
            };
        }
    }
}
