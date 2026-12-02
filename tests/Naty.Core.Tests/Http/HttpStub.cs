using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Naty.Core.Tests.Http
{
    /// <summary>Scripted HttpMessageHandler that records every request it receives.</summary>
    internal sealed class StubHandler : HttpMessageHandler
    {
        private readonly Queue<Func<HttpRequestMessage, HttpResponseMessage>> _responses =
            new Queue<Func<HttpRequestMessage, HttpResponseMessage>>();

        public List<RecordedRequest> Requests { get; } = new List<RecordedRequest>();

        /// <summary>Cancellation tokens received by the handler, one per request.</summary>
        public List<System.Threading.CancellationToken> Tokens { get; } = new List<System.Threading.CancellationToken>();

        public StubHandler Enqueue(Func<HttpRequestMessage, HttpResponseMessage> response)
        {
            _responses.Enqueue(response);
            return this;
        }

        public StubHandler Enqueue(string json, HttpStatusCode code = HttpStatusCode.OK) =>
            Enqueue(_ => Json(json, code));

        public static HttpResponseMessage Json(string json, HttpStatusCode code = HttpStatusCode.OK) =>
            new HttpResponseMessage(code) { Content = new StringContent(json, Encoding.UTF8, "application/json") };

        public RecordedRequest Last => Requests[Requests.Count - 1];

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            Tokens.Add(ct);
            ct.ThrowIfCancellationRequested();
            Requests.Add(new RecordedRequest
            {
                Method = request.Method.Method,
                Path = request.RequestUri.PathAndQuery,
                Body = request.Content == null ? null : await request.Content.ReadAsStringAsync(),
                ContentType = request.Content?.Headers.ContentType?.MediaType,
                HasContent = request.Content != null,
            });

            if (_responses.Count == 0)
                return Json("{}");

            return _responses.Count == 1 ? _responses.Peek()(request) : _responses.Dequeue()(request);
        }
    }

    internal sealed class RecordedRequest
    {
        public string Method { get; set; }
        public string Path { get; set; }
        public string Body { get; set; }
        public string ContentType { get; set; }
        public bool HasContent { get; set; }
    }
}
