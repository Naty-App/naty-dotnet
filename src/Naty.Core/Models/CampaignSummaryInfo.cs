namespace Naty.Core.Models
{
    public class CampaignSummaryInfo
    {
        public int Scheduled { get; set; }

        public int Pending { get; set; }

        public int Sent { get; set; }
        
        public int Received { get; set; }
        
        public int Read { get; set; }

        public int InvalidNumber { get; set; }
    }
}
