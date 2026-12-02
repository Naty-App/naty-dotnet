using System.Threading;
using Microsoft.Extensions.Logging;
using Naty.Core.Interfaces;
using Naty.Core.Services.V3.Interfaces;
using System;
using System.Threading.Tasks;

namespace Naty.Core.Services.V3
{
    public sealed class ChatFlowService : V3ServiceBase, IChatFlowService
    {
        public ChatFlowService(IV3HttpClient client) : base(client) { }
        public ChatFlowService(IV3HttpClient client, ILogger<V3ServiceBase> logger) : base(client, logger) { }

        public Task TriggerAsync(Guid chatFlowId, Guid whatsappId, string number, CancellationToken cancellationToken = default)
        {
            var body = new { whatsappId, number };
            return _client.PostAsync<object>($"api/v3/chatflow/{chatFlowId}/webhook", body, cancellationToken);
        }
    }
}
