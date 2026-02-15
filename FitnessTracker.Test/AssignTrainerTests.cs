using FitnessTracker.BL.Interfaces;
using FitnessTracker.DL.Interfaces;
using FitnessTracker.Models.Dto;
using Moq;

namespace FitnessTracker.Test
{
    public class AssignTrainerTests
    {
        Mock<IMemberCrudService> _memberCrudServiceMock;
        Mock<ITrainerRepository> _trainerRepositoryMock;


        [Fact]
        public void Assign_Return_Ok()
        {
            //arrange
            _memberCrudServiceMock = new Mock<IMemberCrudService>();
            _trainerRepositoryMock = new Mock<ITrainerRepository>();
            var expectedPrice = 10m + 25m; // 100 * 0.1 + 5 * 5

            _memberCrudServiceMock.Setup(x => x.GetById(It.IsAny<Guid>())).Returns(new Member
            {
                Id = Guid.NewGuid(),
                FirstName = "Ivan",
                LastName = "Petrov",
                Email = "ivan@gym.bg",
                Age = 25,
                MonthlyFee = 100m
            });

            _trainerRepositoryMock.Setup(x => x.GetById(It.IsAny<Guid>())).Returns(new Trainer
            {
                Id = Guid.NewGuid(),
                Name = "Stefan Metodiev",
                Specialization = "Strength Training",
                ExperienceYears = 5
            });

            var assignTrainerService = new BL.Services.AssignTrainer(_memberCrudServiceMock.Object, _trainerRepositoryMock.Object);

            //act
            var result = assignTrainerService.Assign(Guid.NewGuid(), Guid.NewGuid());

            //assert
            Assert.NotNull(result);
            Assert.Equal(expectedPrice, result.SessionPrice);
        }

        [Fact]
        public void Assign_When_Trainer_Missing()
        {
            //arrange
            _memberCrudServiceMock = new Mock<IMemberCrudService>();
            _trainerRepositoryMock = new Mock<ITrainerRepository>();

            _memberCrudServiceMock.Setup(x => x.GetById(It.IsAny<Guid>())).Returns(new Member
            {
                Id = Guid.NewGuid(),
                FirstName = "Ivan",
                LastName = "Petrov",
                Email = "ivan@gym.bg",
                Age = 25,
                MonthlyFee = 100m
            });

            _trainerRepositoryMock.Setup(x => x.GetById(It.IsAny<Guid>())).Returns((Trainer)null);

            var assignTrainerService = new BL.Services.AssignTrainer(_memberCrudServiceMock.Object, _trainerRepositoryMock.Object);

            //act + Assert
            var ex = Assert.Throws<ArgumentException>(() => assignTrainerService.Assign(Guid.NewGuid(), Guid.NewGuid()));
        }

    }
}
