using System.Threading;
using Microsoft.Extensions.Logging;
using Naty.Core.Interfaces;
using Naty.Core.Models.V3;
using Naty.Core.Services.V3.Interfaces;
using System;
using System.Threading.Tasks;

namespace Naty.Core.Services.V3
{
    public sealed class MessageServiceV3 : V3ServiceBase, IMessageServiceV3
    {
        public MessageServiceV3(IV3HttpClient client) : base(client) { }
        public MessageServiceV3(IV3HttpClient client, ILogger<V3ServiceBase> logger) : base(client, logger) { }

        public Task<MessageInfoV3> SendAsync(SendMessageRequestV3 request, CancellationToken cancellationToken = default)
        {
            return _client.PostAsync<SendMessageRequestV3, MessageInfoV3>("api/v3/messages", request, cancellationToken);
        }

        public Task<MessageDetailV3> GetAsync(Guid messageId, CancellationToken cancellationToken = default)
        {
            return _client.GetAsync<MessageDetailV3>($"api/v3/messages/{messageId}", null, cancellationToken);
        }
    }
}
