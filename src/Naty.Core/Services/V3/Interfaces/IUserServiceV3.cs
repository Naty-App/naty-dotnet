using Naty.Core.Models.V3;
using System;
using System.Threading.Tasks;

namespace Naty.Core.Services.V3.Interfaces
{
    public interface IUserServiceV3
    {
        Task<PaginatedResult<UserInfoV3>> ListAsync(UserFilter filter);
        Task<UserInfoV3> GetAsync(Guid userId);

        Task<UserInfoV3> ActivateAsync(Guid userId);

        /// <summary>Deactivates a user. If the user has open tickets, <paramref name="options"/> must say whether to transfer or unassign them.</summary>
        Task<UserInfoV3> DeactivateAsync(Guid userId, UserOpenTicketsOptions options = null);

        /// <summary>Requests deletion of a user (asynchronous: the API replies 202 and queues the deletion).</summary>
        Task<UserDeletionResult> DeleteAsync(Guid userId, UserOpenTicketsOptions options = null);
    }
}
