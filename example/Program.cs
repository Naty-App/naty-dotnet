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

                if (args.Contains("--help") || args.Contains("-h"))
                {
                    PrintUsage();
                    return;
                }

                if (args.Contains("--smoke"))
                {
                    Environment.ExitCode = await RunSmokeAsync(serviceProvider, appSettings, args);
                    return;
                }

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

        private static void PrintUsage()
        {
            Console.WriteLine("Naty CLI");
            Console.WriteLine();
            Console.WriteLine("  dotnet run                         interactive menu");
            Console.WriteLine("  dotnet run -- --smoke              non-interactive READ-ONLY contract check of the SDK");
            Console.WriteLine("  dotnet run -- --smoke --write      also runs a scenario that creates and removes its own test data");
            Console.WriteLine("                  [--yes]            skip the confirmation prompt (required when input is redirected)");
            Console.WriteLine("                  [--timeout 120]    overall timeout in seconds (default 180)");
            Console.WriteLine();
            Console.WriteLine("Configuration: appsettings.json, appsettings.local.json (git-ignored) or env var NATY_NatySettings__JwtToken.");
            Console.WriteLine("Exit code: 0 = all checks passed (skips allowed), 1 = at least one failure, 2 = not run.");
        }

        private static async Task<int> RunSmokeAsync(IServiceProvider services, AppSettings settings, string[] args)
        {
            if (string.IsNullOrWhiteSpace(settings.NatySettings.JwtToken))
            {
                ConsoleHelper.WriteError("JwtToken is empty. Set NATY_NatySettings__JwtToken or appsettings.local.json.");
                return 2;
            }

            var write = args.Contains("--write");
            var timeoutSeconds = 180;
            var idx = Array.IndexOf(args, "--timeout");
            if (idx >= 0 && idx + 1 < args.Length && int.TryParse(args[idx + 1], out var t) && t > 0)
                timeoutSeconds = t;

            Console.WriteLine($"Target: {settings.NatySettings.BaseUrl}");
            if (write)
            {
                ConsoleHelper.WriteWarning("WRITE mode creates a tag, a custom-field group/definition and a contact (then deletes them).");
                ConsoleHelper.WriteWarning("It never sends messages or campaigns. Use a homologation/test company.");
                if (!args.Contains("--yes"))
                {
                    if (Console.IsInputRedirected)
                    {
                        ConsoleHelper.WriteError("Input is redirected: pass --yes to confirm WRITE mode.");
                        return 2;
                    }
                    Console.Write("Type YES to continue: ");
                    if (!string.Equals(Console.ReadLine()?.Trim(), "YES", StringComparison.Ordinal))
                    {
                        Console.WriteLine("Aborted.");
                        return 2;
                    }
                }
            }

            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(timeoutSeconds));
            Console.CancelKeyPress += (_, e) =>
            {
                e.Cancel = true;
                Console.WriteLine("\nCtrl+C — cancelling (cleanup still runs)...");
                cts.Cancel();
            };

            return await new SmokeRunner(services.GetRequiredService<INatyClient>()).RunAsync(write, cts.Token);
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

