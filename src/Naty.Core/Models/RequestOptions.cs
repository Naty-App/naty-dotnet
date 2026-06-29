using Naty.Core.Interfaces;

namespace Naty.Core.Models
{
    public sealed class RequestOptions : IRequestOptions
    {
        public int RetryAttempt { get; set; }

        public int MinMsgInterval { get; set; }

        public int MaxMsgInterval { get; set; }
    }
}
