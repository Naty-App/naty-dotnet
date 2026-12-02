using Microsoft.Extensions.Logging;
using Naty.Core.Interfaces;
using Naty.Core.Models.V3;
using Naty.Core.Services.V3.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Naty.Core.Services.V3
{
    public sealed class UserServiceV3 : V3ServiceBase, IUserServiceV3
    {
        public UserServiceV3(IV3HttpClient client) : base(client) { }
        public UserServiceV3(IV3HttpClient client, ILogger<V3ServiceBase> logger) : base(client, logger) { }

        public Task<PaginatedResult<UserInfoV3>> ListAsync(UserFilter filter)
        {
            var query = filter?.ToQueryParams() ?? new Dictionary<string, string>();
            return _client.GetPagedAsync<UserInfoV3>("api/v3/users", query);
        }

        public Task<UserInfoV3> GetAsync(Guid userId)
        {
            return _client.GetAsync<UserInfoV3>($"api/v3/users/{userId}", null);
        }

        public Task<UserInfoV3> ActivateAsync(Guid userId)
        {
            return _client.PatchAsync<object, UserInfoV3>($"api/v3/users/{userId}/activate", new object());
        }

        public Task<UserInfoV3> DeactivateAsync(Guid userId, UserOpenTicketsOptions options = null)
        {
            return _client.PatchAsync<UserOpenTicketsOptions, UserInfoV3>(
                $"api/v3/users/{userId}/deactivate", options ?? new UserOpenTicketsOptions());
        }

        public Task<UserDeletionResult> DeleteAsync(Guid userId, UserOpenTicketsOptions options = null)
        {
            var path = $"api/v3/users/{userId}";
            var query = new List<string>();
            if (!string.IsNullOrEmpty(options?.OpenTicketsAction))
                query.Add("openTicketsAction=" + Uri.EscapeDataString(options.OpenTicketsAction));
            if (options?.TargetUserId != null)
                query.Add("targetUserId=" + options.TargetUserId.Value);
            if (query.Count > 0)
                path += "?" + string.Join("&", query);

            return _client.DeleteAsync<UserDeletionResult>(path);
        }
    }
}
