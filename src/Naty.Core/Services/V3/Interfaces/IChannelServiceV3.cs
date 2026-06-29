using Naty.Core.Models.V3;
using System;
using System.Threading.Tasks;

namespace Naty.Core.Services.V3.Interfaces
{
    public interface IChannelServiceV3
    {
        Task<PaginatedResult<ChannelInfoV3>> ListAsync(PaginationRequest pagination);
        Task<ChannelInfoV3> GetAsync(Guid channelId);
    }
}
