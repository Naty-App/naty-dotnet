namespace Naty.Example.Cli
{
    public class AppSettings
    {
        public NatySettingsConfig NatySettings { get; set; } = new();
        public TestDefaultsConfig TestDefaults { get; set; } = new();
    }

    public class NatySettingsConfig
    {
        public string BaseUrl { get; set; } = string.Empty;
        public string JwtToken { get; set; } = string.Empty;
        public int Retry { get; set; } = 1;
        public int MinMsgInterval { get; set; } = 3000;
        public int MaxMsgInterval { get; set; } = 9000;
    }

    public class TestDefaultsConfig
    {
        public string WhatsappId { get; set; } = string.Empty;
        public string QueueId { get; set; } = string.Empty;
        public string ChannelId { get; set; } = string.Empty;
        public string UserId { get; set; } = string.Empty;
        public string TestPhoneNumber { get; set; } = string.Empty;
    }
}
