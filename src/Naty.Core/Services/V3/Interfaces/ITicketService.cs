using Naty.Core.Models.V3;
using System;
using System.Threading.Tasks;

namespace Naty.Core.Services.V3.Interfaces
{
    public interface ITicketService
    {
        Task<PaginatedResult<TicketInfo>> ListAsync(TicketFilter filter);
        Task<TicketInfo> GetAsync(Guid ticketId);
        Task<TicketInfo> CreateAsync(TicketRequest request);
        Task<TicketInfo> PatchAsync(Guid ticketId, TicketPatchRequest request);
        Task<PaginatedResult<MessageInfoV3>> ListMessagesAsync(Guid ticketId, TicketMessagesFilter filter);
    }
}
