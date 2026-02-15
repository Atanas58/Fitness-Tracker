using FitnessTracker.DL.Interfaces;
using FitnessTracker.DL.Repositories;
using FitnessTracker.Models.Configurations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Bson.Serialization.Serializers;
using MongoDB.Bson.Serialization;
using MongoDB.Bson;

namespace FitnessTracker.DL
{
    public static class DependencyInjection
    {
        public static IServiceCollection
            AddDataLayer(this IServiceCollection services, IConfiguration configs)
        {
            BsonSerializer.RegisterSerializer(new GuidSerializer(GuidRepresentation.Standard));

            // Register data layer services here
            services
                .AddConfigurations(configs)
                .AddSingleton<IMemberRepository, MemberMongoRepository>()
                .AddSingleton<ITrainerRepository, TrainerLocalRepository>();

            return services;
        }

        private static IServiceCollection
           AddConfigurations(this IServiceCollection services, IConfiguration configs)
        {
            // Register data layer services here
            services.Configure<MongoDbConfiguration>(configs.GetSection(nameof(MongoDbConfiguration)));

            return services;
        }
    }
}
