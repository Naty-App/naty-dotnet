namespace Naty.Core.Models
{
    public sealed class StartCampaignResponse
    {
        public string Message { get; set; }

        public string CampaignId { get; set; }

        public string Name { get; set; }

        public int ProcessedMessages { get; set; }

        public int ScheduledMessages { get; set; }

        public string SentFrom { get; set; }

        public BatchDelay BatchDelay { get; set; }
        
        public Interval IntervalBetweenMessages { get; set; }        
    }
}
