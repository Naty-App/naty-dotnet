using System;

namespace Naty.Core.V2.Requests.Commons
{
    public class RateLimiterInfo
    {
        public RateLimiterInfo(int limit, int remaining, DateTime reset)
        {
            Limit = limit;
            Remaining = remaining;
            Reset = reset;
        }

        public int Limit { get; }

        public int Remaining { get; }

        public DateTime Reset { get; }
    }
}
