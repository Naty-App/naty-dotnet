using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Naty.Core;
using Naty.Core.Enums;
using Naty.Core.Interfaces;
using Naty.Core.Models;

namespace Naty.Example.Cli
{
    /// <summary>
    /// Naty CLI - Professional Testing Console for Naty.Core Library
    /// Version: 2.0.0
    /// </summary>
    public class Program
    {
        static async Task Main(string[] args)
        {
            try
            {
                // Load configuration
                var configManager = new ConfigurationManager();
                configManager.ValidateConfiguration();
                var appSettings = configManager.GetAppSettings();

                // Setup dependency injection
                var serviceProvider = ConfigureServices(appSettings, configManager.GetConfiguration());

                // Get logger
                var logger = serviceProvider.GetRequiredService<ILogger<Program>>();
                logger.LogInformation("Naty CLI v2.0.0 starting...");

                // Run application
                var menuManager = serviceProvider.GetRequiredService<MenuManager>();
                await menuManager.RunAsync();

                logger.LogInformation("Naty CLI exiting normally");
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\n✗ Fatal Error: {ex.Message}");
                Console.WriteLine($"\nDetails: {ex}");
                Console.ResetColor();
                Environment.Exit(1);
            }
        }

        private static ServiceProvider ConfigureServices(AppSettings appSettings, Microsoft.Extensions.Configuration.IConfiguration configuration)
        {
            var services = new ServiceCollection();

            // Logging
            services.AddLogging(builder =>
            {
                builder.AddConfiguration(configuration.GetSection("Logging"));
                builder.AddConsole();
            });

            // Naty Client
            services.AddSingleton<INatyClient>(provider =>
            {
                var loggerFactory = provider.GetRequiredService<ILoggerFactory>();
                var settings = new NatySettings
                {
                    BaseUrl = appSettings.NatySettings.BaseUrl,
                    JwtToken = appSettings.NatySettings.JwtToken,
                    Retry = appSettings.NatySettings.Retry,
                    MinMsgInterval = appSettings.NatySettings.MinMsgInterval,
                    MaxMsgInterval = appSettings.NatySettings.MaxMsgInterval
                };

                return new NatyClient(ApiVersion.V2, settings, loggerFactory);
            });

            // Application services
            services.AddSingleton(appSettings);
            services.AddSingleton<TestDataBuilder>();
            services.AddSingleton<MenuManager>();

            return services.BuildServiceProvider();
        }
    }
}

