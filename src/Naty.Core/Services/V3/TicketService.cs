using Microsoft.Extensions.Logging;
using Naty.Core.Interfaces;
using Naty.Core.Models.V3;
using Naty.Core.Services.V3.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Naty.Core.Services.V3
{
    public sealed class TicketService : V3ServiceBase, ITicketService
    {
        public TicketService(IV3HttpClient client) : base(client) { }
        public TicketService(IV3HttpClient client, ILogger<V3ServiceBase> logger) : base(client, logger) { }

        public Task<PaginatedResult<TicketInfo>> ListAsync(TicketFilter filter)
        {
            var query = filter?.ToQueryParams() ?? new Dictionary<string, string>();
            return _client.GetPagedAsync<TicketInfo>("api/v3/tickets", query);
        }

        public Task<TicketInfo> GetAsync(Guid ticketId)
        {
            return _client.GetAsync<TicketInfo>($"api/v3/tickets/{ticketId}", null);
        }

        public Task<TicketInfo> CreateAsync(TicketRequest request)
        {
            return _client.PostAsync<TicketRequest, TicketInfo>("api/v3/tickets", request);
        }

        public Task<TicketInfo> PatchAsync(Guid ticketId, TicketPatchRequest request)
        {
            return _client.PatchAsync<TicketPatchRequest, TicketInfo>($"api/v3/tickets/{ticketId}", request);
        }

        public Task<PaginatedResult<MessageInfoV3>> ListMessagesAsync(Guid ticketId, TicketMessagesFilter filter)
        {
            var query = filter?.ToQueryParams() ?? new Dictionary<string, string>();
            return _client.GetPagedAsync<MessageInfoV3>($"api/v3/tickets/{ticketId}/messages", query);
        }
    }
}
