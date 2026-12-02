using System.Threading;
using System;
using System.Threading.Tasks;

namespace Naty.Core.Services.V3.Interfaces
{
    public interface IChatFlowService
    {
        Task TriggerAsync(Guid chatFlowId, Guid whatsappId, string number, CancellationToken cancellationToken = default);
    }
}
