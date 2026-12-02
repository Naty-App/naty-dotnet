using System.Threading;
using Naty.Core.Models.V3;
using System;
using System.Threading.Tasks;

namespace Naty.Core.Services.V3.Interfaces
{
    public interface IUserServiceV3
    {
        Task<PaginatedResult<UserInfoV3>> ListAsync(UserFilter filter, CancellationToken cancellationToken = default);
        Task<UserInfoV3> GetAsync(Guid userId, CancellationToken cancellationToken = default);

        Task<UserInfoV3> ActivateAsync(Guid userId, CancellationToken cancellationToken = default);

        /// <summary>Deactivates a user. If the user has open tickets, <paramref name="options"/> must say whether to transfer or unassign them.</summary>
        Task<UserInfoV3> DeactivateAsync(Guid userId, UserOpenTicketsOptions options = null, CancellationToken cancellationToken = default);

        /// <summary>Requests deletion of a user (asynchronous: the API replies 202 and queues the deletion).</summary>
        Task<UserDeletionResult> DeleteAsync(Guid userId, UserOpenTicketsOptions options = null, CancellationToken cancellationToken = default);
    }
}
