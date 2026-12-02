using Microsoft.Extensions.Configuration;

namespace Naty.Example.Cli
{
    public class ConfigurationManager
    {
        private readonly IConfiguration _configuration;
        private readonly AppSettings _appSettings;

        public ConfigurationManager()
        {
            // Use AppContext.BaseDirectory to get the directory where the executable is located
            // instead of Directory.GetCurrentDirectory() which returns where the command was run from
            var basePath = AppContext.BaseDirectory;

            _configuration = new ConfigurationBuilder()
                .SetBasePath(basePath)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                // Keep secrets out of the repo: appsettings.local.json (git-ignored) or NATY_NatySettings__JwtToken=...
                .AddJsonFile("appsettings.local.json", optional: true, reloadOnChange: true)
                .AddEnvironmentVariables(prefix: "NATY_")
                .Build();

            _appSettings = new AppSettings();
            _configuration.Bind(_appSettings);
        }

        public AppSettings GetAppSettings() => _appSettings;

        public IConfiguration GetConfiguration() => _configuration;

        public void ValidateConfiguration()
        {
            if (string.IsNullOrWhiteSpace(_appSettings.NatySettings.BaseUrl))
            {
                ConsoleHelper.WriteError("BaseUrl is not configured in appsettings.json");
                throw new InvalidOperationException("BaseUrl is required in NatySettings section");
            }

            if (string.IsNullOrWhiteSpace(_appSettings.NatySettings.JwtToken))
            {
                ConsoleHelper.WriteWarning("JwtToken is not configured in appsettings.json");
                ConsoleHelper.WriteWarning("You will need to provide authentication token for API calls");
            }
        }
    }
}
