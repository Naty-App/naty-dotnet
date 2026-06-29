namespace Naty.Core.Models
{
    public sealed class NatySettings : INatySettings
    {
        public NatySettings()
        {
            Name = nameof(NatySettings);
            Retry = 1;
            MinMsgInterval = 3000;
            MaxMsgInterval = 9000;
        }

        public string Name { get; }

        public string BaseUrl { get; set; }

        public string JwtToken { get; set; }

        public int Retry { get; set; }

        public int MinMsgInterval { get; set; }

        public int MaxMsgInterval { get; set; }
    }
}
