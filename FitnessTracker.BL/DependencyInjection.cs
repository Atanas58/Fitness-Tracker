using FitnessTracker.BL.Interfaces;
using FitnessTracker.BL.Services;
using Microsoft.Extensions.DependencyInjection;

namespace FitnessTracker.BL
{
    public static class DependencyInjection
    {
        public static IServiceCollection
            AddBusinessLayer(this IServiceCollection services)
        {
            // Register business layer services here
            services.AddSingleton<IMemberCrudService, MemberCrudService>();
            services.AddSingleton<IAssignTrainer, AssignTrainer>();

            return services;
        }
    }
}
