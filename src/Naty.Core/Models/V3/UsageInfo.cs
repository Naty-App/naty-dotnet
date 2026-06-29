using System;

namespace Naty.Core.Models.V3
{
    public class UsageInfo
    {
        public int Used { get; set; }
        public int Limit { get; set; }
        public DateTime ResetAt { get; set; }
        public string SubscriptionStatus { get; set; }
        public DateTime? SubscriptionExpiresAt { get; set; }
    }
}
