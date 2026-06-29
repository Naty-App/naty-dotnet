using System;

namespace Naty.Core.Exceptions
{
    public class NatyApiV3Exception : Exception
    {
        public int StatusCode { get; }
        public string RequestId { get; }
        public string ApiMessage { get; }

        public NatyApiV3Exception(int statusCode, string requestId, string apiMessage)
            : base($"[HTTP {statusCode}] {apiMessage}")
        {
            StatusCode = statusCode;
            RequestId = requestId;
            ApiMessage = apiMessage;
        }
    }
}
