using System;
using System.Collections.Generic;
using System.Linq;

namespace Naty.Core.Exceptions
{
    /// <summary>A field-level validation detail returned by the API.</summary>
    public class NatyApiErrorDetail
    {
        public NatyApiErrorDetail(string field, string message)
        {
            Field = field;
            Message = message;
        }

        public string Field { get; }
        public string Message { get; }

        public override string ToString() => string.IsNullOrEmpty(Field) ? Message : $"{Field}: {Message}";
    }

    public class NatyApiV3Exception : Exception
    {
        public int StatusCode { get; }
        public string RequestId { get; }
        public string ApiMessage { get; }

        /// <summary>Machine-readable error code from the API (e.g. <c>VALIDATION_ERROR</c>), when provided.</summary>
        public string Code { get; }

        /// <summary>Field-level details (validation failures), possibly empty.</summary>
        public IReadOnlyList<NatyApiErrorDetail> Details { get; }

        public NatyApiV3Exception(int statusCode, string requestId, string apiMessage)
            : this(statusCode, requestId, apiMessage, null, null)
        {
        }

        public NatyApiV3Exception(
            int statusCode,
            string requestId,
            string apiMessage,
            string code,
            IEnumerable<NatyApiErrorDetail> details)
            : base(BuildMessage(statusCode, code, apiMessage, details))
        {
            StatusCode = statusCode;
            RequestId = requestId;
            ApiMessage = apiMessage;
            Code = code;
            Details = (details ?? Enumerable.Empty<NatyApiErrorDetail>()).ToList();
        }

        private static string BuildMessage(int statusCode, string code, string apiMessage, IEnumerable<NatyApiErrorDetail> details)
        {
            var text = string.IsNullOrEmpty(code)
                ? $"[HTTP {statusCode}] {apiMessage}"
                : $"[HTTP {statusCode}] {code}: {apiMessage}";

            var list = details?.ToList();
            return list != null && list.Count > 0 ? text + " (" + string.Join("; ", list) + ")" : text;
        }
    }
}
