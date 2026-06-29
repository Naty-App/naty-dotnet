using System;

namespace Naty.Core.Models
{
    public sealed class CampaignSummaryResponse
    {
        public Guid CampaignId { get; set; }

        public string Name { get; set; }

        public CampaignSummaryInfo Summary { get; set; }

    }
}
