using FitnessTracker.DL.Interfaces;
using FitnessTracker.Models.Configurations;
using FitnessTracker.Models.Dto;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace FitnessTracker.DL.Repositories
{
    internal class MemberMongoRepository : IMemberRepository
    {
        private readonly IOptionsMonitor<MongoDbConfiguration> _mongoDbConfiguration;
        private readonly ILogger<MemberMongoRepository> _logger;
        private readonly IMongoCollection<Member> _membersCollection;

        public MemberMongoRepository(
            IOptionsMonitor<MongoDbConfiguration> mongoDbConfiguration,
            ILogger<MemberMongoRepository> logger)
        {
            _mongoDbConfiguration = mongoDbConfiguration;
            _logger = logger;

            var client = new MongoClient(_mongoDbConfiguration.CurrentValue.ConnectionString);

            var database = client.GetDatabase(_mongoDbConfiguration.CurrentValue.DatabaseName);

            _membersCollection = database.GetCollection<Member>($"{nameof(Member)}s");
        }

        public void AddMember(Member member)
        {
            if (member == null) return;

            try
            {
                _membersCollection.InsertOne(member);
            }
            catch (Exception e)
            {
                _logger.LogError("Error adding member to the DB:{0}-{1}", e.Message, e.StackTrace);
            }
        }

        public void DeleteMember(Guid? id)
        {
            if (id == null || id == Guid.Empty) return;

            try
            {
                var result = _membersCollection.DeleteOne(m => m.Id == id);

                if (result.DeletedCount == 0)
                {
                    _logger.LogWarning($"No member found with Id: {id} to delete.");
                }
            }
            catch (Exception e)
            {
                _logger.LogError($"Error in method {nameof(DeleteMember)}:{e.Message}-{e.StackTrace}");
            }
        }

        public List<Member> GetAllMembers()
        {
            return _membersCollection.Find(_ => true).ToList();
        }

        public Member? GetById(Guid? id)
        {
            if (id == null || id == Guid.Empty) return default;

            try
            {
                return _membersCollection.Find(m => m.Id == id).FirstOrDefault();
            }
            catch (Exception e)
            {
                _logger.LogError($"Error in method {nameof(GetById)}:{e.Message}-{e.StackTrace}");
            }

            return default;
        }
    }
}
