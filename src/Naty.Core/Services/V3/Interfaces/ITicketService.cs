using System.Threading;
using Naty.Core.Models.V3;
using System;
using System.Threading.Tasks;

namespace Naty.Core.Services.V3.Interfaces
{
    public interface ITicketService
    {
        Task<PaginatedResult<TicketInfo>> ListAsync(TicketFilter filter, CancellationToken cancellationToken = default);
        Task<TicketInfo> GetAsync(Guid ticketId, CancellationToken cancellationToken = default);
        Task<TicketInfo> CreateAsync(TicketRequest request, CancellationToken cancellationToken = default);
        Task<TicketInfo> PatchAsync(Guid ticketId, TicketPatchRequest request, CancellationToken cancellationToken = default);
        Task<PaginatedResult<MessageInfoV3>> ListMessagesAsync(Guid ticketId, TicketMessagesFilter filter, CancellationToken cancellationToken = default);
    }
}
