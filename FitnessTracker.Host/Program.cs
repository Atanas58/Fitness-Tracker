using FitnessTracker.BL;
using FitnessTracker.DL;
using FitnessTracker.Host.Healthchecks;
using FitnessTracker.Host.Validators;
using FluentValidation;
using Mapster;
using MapsterMapper;
using Microsoft.OpenApi.Models;
using Serilog;
using Serilog.Sinks.SystemConsole.Themes;

namespace FitnessTracker.Host
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            Log.Logger = new LoggerConfiguration()
            .ReadFrom.Configuration(builder.Configuration)
            .Enrich.FromLogContext()
            .WriteTo.Console(theme: AnsiConsoleTheme.Code)
            .CreateLogger();

            // Add services to the container.
            builder.Services
                .AddDataLayer(builder.Configuration)
                .AddBusinessLayer();

            var config = TypeAdapterConfig.GlobalSettings;
            builder.Services.AddSingleton(config);
            builder.Services.AddScoped<IMapper, ServiceMapper>();

            builder.Services
                .AddValidatorsFromAssemblyContaining<AddMemberRequestValidator>();

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();

            builder.Services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("v1", new OpenApiInfo { Title = "Fitness Tracker", Version = "v1" });
            });

            builder.Host.UseSerilog();

            builder.Services
                .AddHealthChecks()
                .AddCheck<MongoHealthcheck>("sample");

            var app = builder.Build();

            app.MapHealthChecks("/healthz");

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            //app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
