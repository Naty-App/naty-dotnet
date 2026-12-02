using Microsoft.Extensions.Logging;
using Naty.Core.Interfaces;
using Naty.Core.Models.V3;
using Naty.Core.Services.V3.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Naty.Core.Services.V3
{
    /// <remarks>These endpoints return the payload directly (no <c>{ data }</c> envelope), hence the Raw client calls.</remarks>
    public sealed class ContactCustomFieldService : V3ServiceBase, IContactCustomFieldService
    {
        private const string GroupsPath = "api/v3/contacts/custom-field-groups";
        private const string DefinitionsPath = "api/v3/contacts/custom-field-definitions";

        public ContactCustomFieldService(IV3HttpClient client) : base(client) { }
        public ContactCustomFieldService(IV3HttpClient client, ILogger<V3ServiceBase> logger) : base(client, logger) { }

        public async Task<IEnumerable<CustomFieldGroupInfo>> ListGroupsAsync(CustomFieldGroupListOptions options = null)
        {
            var query = new Dictionary<string, string>();
            if (options != null && options.IncludeInactive) query["includeInactive"] = "true";
            if (options != null && options.IncludeDefinitions) query["includeDefinitions"] = "true";
            return await _client.GetRawAsync<List<CustomFieldGroupInfo>>(GroupsPath, query);
        }

        public Task<CustomFieldGroupInfo> CreateGroupAsync(CustomFieldGroupRequest request)
        {
            return _client.PostRawAsync<CustomFieldGroupRequest, CustomFieldGroupInfo>(GroupsPath, request);
        }

        public Task<CustomFieldGroupInfo> UpdateGroupAsync(Guid groupId, CustomFieldGroupRequest request)
        {
            return _client.PutRawAsync<CustomFieldGroupRequest, CustomFieldGroupInfo>($"{GroupsPath}/{groupId}", request);
        }

        public async Task<IEnumerable<CustomFieldGroupInfo>> ReorderGroupsAsync(IEnumerable<Guid> orderedGroupIds)
        {
            if (orderedGroupIds == null) throw new ArgumentNullException(nameof(orderedGroupIds));
            return await _client.PatchRawAsync<CustomFieldGroupReorderRequest, List<CustomFieldGroupInfo>>(
                $"{GroupsPath}/reorder",
                new CustomFieldGroupReorderRequest { OrderedGroupIds = orderedGroupIds });
        }

        public Task DeleteGroupAsync(Guid groupId)
        {
            return _client.DeleteAsync($"{GroupsPath}/{groupId}");
        }

        public async Task<IEnumerable<CustomFieldDefinitionInfo>> ListDefinitionsAsync(bool includeInactive = false)
        {
            var query = includeInactive ? new Dictionary<string, string> { ["includeInactive"] = "true" } : null;
            return await _client.GetRawAsync<List<CustomFieldDefinitionInfo>>(DefinitionsPath, query);
        }

        public Task<CustomFieldDefinitionInfo> CreateDefinitionAsync(CustomFieldDefinitionRequest request)
        {
            return _client.PostRawAsync<CustomFieldDefinitionRequest, CustomFieldDefinitionInfo>(DefinitionsPath, request);
        }

        public Task<CustomFieldDefinitionInfo> UpdateDefinitionAsync(Guid definitionId, CustomFieldDefinitionRequest request)
        {
            return _client.PutRawAsync<CustomFieldDefinitionRequest, CustomFieldDefinitionInfo>($"{DefinitionsPath}/{definitionId}", request);
        }

        public async Task<IEnumerable<CustomFieldDefinitionInfo>> ReorderDefinitionsAsync(CustomFieldDefinitionReorderRequest request)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));
            return await _client.PatchRawAsync<CustomFieldDefinitionReorderRequest, List<CustomFieldDefinitionInfo>>(
                $"{DefinitionsPath}/reorder", request);
        }

        public Task DeleteDefinitionAsync(Guid definitionId)
        {
            return _client.DeleteAsync($"{DefinitionsPath}/{definitionId}");
        }
    }
}
