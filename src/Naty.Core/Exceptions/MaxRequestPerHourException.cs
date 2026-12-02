using System;

namespace Naty.Core.Exceptions
{
    public class MaxRequestPerHourException : Exception
    {
        public MaxRequestPerHourException(string message, int limit, int remaining, DateTime reset)
            : this(message, limit, remaining, reset, TimeSpan.Zero)
        {
        }

        public MaxRequestPerHourException(string message, int limit, int remaining, DateTime reset, TimeSpan retryAfter) : base(message)
        {
            Limit = limit;
            Remaining = remaining;
            Reset = reset;
            RetryAfter = retryAfter;
        }

        public int Limit { get; }

        public int Remaining { get; }

        public DateTime Reset { get; }

        /// <summary>How long the server asked the client to wait before retrying (zero when unknown).</summary>
        public TimeSpan RetryAfter { get; }
    }
}
