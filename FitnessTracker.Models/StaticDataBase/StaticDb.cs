using FitnessTracker.Models.Dto;

namespace FitnessTracker.Models.StaticDataBase
{
    public static class StaticDb
    {
        public static List<Member> Members { get; set; } = new List<Member>()
        {
            new Member() { Id = Guid.NewGuid(), FirstName = "Ivan", LastName = "Petrov", Email = "ivan@gym.bg", Age = 25 },
            new Member() { Id = Guid.NewGuid(), FirstName = "Maria", LastName = "Ivanova", Email = "maria@gym.bg", Age = 30 },
            new Member() { Id = Guid.NewGuid(), FirstName = "Georgi", LastName = "Dimitrov", Email = "georgi@gym.bg", Age = 22 },
        };
    }
}
