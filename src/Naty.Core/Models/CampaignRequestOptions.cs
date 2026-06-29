using Naty.Core.Interfaces;

namespace Naty.Core.Models
{
    public class CampaignRequestOptions : IRequestOptions
    {
        public int RetryAttempt { get; set; }

        public int? MinBatchDelay { get; set; }

        public int? MaxBatchDelay { get; set; }

        public string StartTime { get; set; }

        public string EndTime { get; set; }

        public int MinMsgInterval { get; set; }

        public int MaxMsgInterval { get; set; }
    }
}
