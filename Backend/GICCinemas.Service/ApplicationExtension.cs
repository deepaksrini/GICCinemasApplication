using System.Reflection;
using FluentValidation;
using GICCinemas.DataAccess.UnitOfWork;
using GICCinemas.Service.Configuration;
using GICCinemas.Service.Helpers;
using GICCinemas.Service.Strategies;
using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace GICCinemas.Service
{
    public static class ApplicationExtension
    {
        public static IServiceCollection AddCinemaServices(this IServiceCollection services, IConfiguration configuration)
        {
            // Configuration
            services.Configure<SeatConfig>(configuration.GetSection("SeatConfig"));

            // MediatR Handlers
            services.AddMediatR(cfg =>
            {
                cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());
                cfg.LicenseKey = configuration.GetValue<string>("MediatR:LicenseKey");
            
            });
            // FluentValidation
            services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
            services.AddScoped(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

            // Logging
            services.AddLogging(configure => configure.AddConsole());
            services.AddSingleton<ILoggerFactory, LoggerFactory>();

            // Repositories + Unit of Work (centralized)
            services.AddSingleton<IUnitOfWork>(provider =>
            {
                var loggerFactory = provider.GetRequiredService<ILoggerFactory>();
                return new UnitOfWork(loggerFactory);
            });

            // Strategy pattern for seat selection
            services.AddSingleton<ISeatSelectionStrategy, DefaultSeatSelectionStrategy>();

            // Background service for releasing seats
            services.AddHostedService<SeatReleaseBackgroundService>();

            return services;
        }
    }
}
