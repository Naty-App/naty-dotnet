using System;

namespace Naty.Core.Models
{
    public sealed class DeleteCampaignResponse
    {
        public string Message { get; set; }

        public Guid CampaignId { get; set; }
    }
}
