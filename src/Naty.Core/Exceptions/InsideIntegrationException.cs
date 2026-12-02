using System;
using System.Text.Json;

namespace Naty.Core.Exceptions
{
    public class InsideIntegrationException : Exception
    {
        public InsideIntegrationException(int statusCode, string error, string apiMessage, JsonElement? details)
            : base($"[HTTP {statusCode}] {apiMessage}")
        {
            StatusCode = statusCode;
            Error = error;
            ApiMessage = apiMessage;
            Details = details;
        }

        public int StatusCode { get; }

        public string Error { get; }

        public string ApiMessage { get; }

        public JsonElement? Details { get; }
    }
}
