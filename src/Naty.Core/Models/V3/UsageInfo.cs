using System;

namespace Naty.Core.Models.V3
{
    /// <summary>Result of <c>GET /api/v3/usage</c>.</summary>
    public class UsageInfo
    {
        private int? _used, _limit;
        private DateTime? _resetAt;
        private string _subscriptionStatus;
        private DateTime? _subscriptionExpiresAt;

        public UsageMessages Messages { get; set; }
        public UsageSubscription Subscription { get; set; }

        // Convenience accessors over the nested objects (kept for backward compatibility).
        public int Used { get => _used ?? Messages?.Used ?? 0; set => _used = value; }
        public int Limit { get => _limit ?? Messages?.Limit ?? 0; set => _limit = value; }
        public DateTime ResetAt { get => _resetAt ?? Messages?.ResetAt ?? default; set => _resetAt = value; }
        public string SubscriptionStatus { get => _subscriptionStatus ?? Subscription?.Status; set => _subscriptionStatus = value; }
        public DateTime? SubscriptionExpiresAt { get => _subscriptionExpiresAt ?? Subscription?.ExpiresAt; set => _subscriptionExpiresAt = value; }
    }

    public class UsageMessages
    {
        public int Used { get; set; }
        public int Limit { get; set; }
        public int Remaining { get; set; }
        public DateTime? ResetAt { get; set; }
    }

    public class UsageSubscription
    {
        public string Status { get; set; }
        public DateTime? ExpiresAt { get; set; }
    }
}
