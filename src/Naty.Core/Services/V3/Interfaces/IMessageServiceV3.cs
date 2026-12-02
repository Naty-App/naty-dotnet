using System.Threading;
using Naty.Core.Models.V3;
using System;
using System.Threading.Tasks;

namespace Naty.Core.Services.V3.Interfaces
{
    public interface IMessageServiceV3
    {
        Task<MessageInfoV3> SendAsync(SendMessageRequestV3 request, CancellationToken cancellationToken = default);
        Task<MessageDetailV3> GetAsync(Guid messageId, CancellationToken cancellationToken = default);
    }
}
