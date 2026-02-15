using FitnessTracker.Models.Dto;

namespace FitnessTracker.DL.LocalDb
{
    internal static class StaticDb
    {
        public static List<Member> Members = new List<Member>
        {
            new Member { Id = Guid.NewGuid(), FirstName = "Petar", LastName = "Stoyanov", Email = "petar@fitness.bg", Age = 28 },
            new Member { Id = Guid.NewGuid(), FirstName = "Elena", LastName = "Georgieva", Email = "elena@fitness.bg", Age = 24 },
            new Member { Id = Guid.NewGuid(), FirstName = "Dimitar", LastName = "Kolev", Email = "dimitar@fitness.bg", Age = 35 }
        };

        public static List<Trainer> Trainers =
            new List<Trainer>()
            {
                new Trainer()
                {
                    Id = Guid.NewGuid(),
                    Name = "Stefan Metodiev",
                    Specialization = "Strength Training",
                    ExperienceYears = 5
                },
                new Trainer()
                {
                    Id = Guid.NewGuid(),
                    Name = "Anna Todorova",
                    Specialization = "Yoga",
                    ExperienceYears = 8
                }
            };
    }
}
