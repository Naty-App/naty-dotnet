using Naty.Core.Models.V3;
using System;
using System.Threading.Tasks;

namespace Naty.Core.Services.V3.Interfaces
{
    public interface IUserServiceV3
    {
        Task<PaginatedResult<UserInfoV3>> ListAsync(UserFilter filter);
        Task<UserInfoV3> GetAsync(Guid userId);
    }
}
