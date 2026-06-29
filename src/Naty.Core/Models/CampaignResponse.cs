using System;

namespace Naty.Core.Models
{
    public class CampaignResponse
    {
        public Guid CampaignId { get; set; }
        
        public string Name { get; set; }

        public int? ScheduledMessages { get; set; }
    }
}
