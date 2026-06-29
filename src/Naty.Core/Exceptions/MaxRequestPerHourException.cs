using System;

namespace Naty.Core.Exceptions
{
    public class MaxRequestPerHourException : Exception
    {
        public MaxRequestPerHourException(string message, int limit, int remaining, DateTime reset) : base(message)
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
