using System.Threading;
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

        public async Task<IEnumerable<CustomFieldGroupInfo>> ListGroupsAsync(CustomFieldGroupListOptions options = null, CancellationToken cancellationToken = default)
        {
            var query = new Dictionary<string, string>();
            if (options != null && options.IncludeInactive) query["includeInactive"] = "true";
            if (options != null && options.IncludeDefinitions) query["includeDefinitions"] = "true";
            return await _client.GetRawAsync<List<CustomFieldGroupInfo>>(GroupsPath, query, cancellationToken);
        }

        public Task<CustomFieldGroupInfo> CreateGroupAsync(CustomFieldGroupRequest request, CancellationToken cancellationToken = default)
        {
            return _client.PostRawAsync<CustomFieldGroupRequest, CustomFieldGroupInfo>(GroupsPath, request, cancellationToken);
        }

        public Task<CustomFieldGroupInfo> UpdateGroupAsync(Guid groupId, CustomFieldGroupRequest request, CancellationToken cancellationToken = default)
        {
            return _client.PutRawAsync<CustomFieldGroupRequest, CustomFieldGroupInfo>($"{GroupsPath}/{groupId}", request, cancellationToken);
        }

        public async Task<IEnumerable<CustomFieldGroupInfo>> ReorderGroupsAsync(IEnumerable<Guid> orderedGroupIds, CancellationToken cancellationToken = default)
        {
            if (orderedGroupIds == null) throw new ArgumentNullException(nameof(orderedGroupIds));
            return await _client.PatchRawAsync<CustomFieldGroupReorderRequest, List<CustomFieldGroupInfo>>(
                $"{GroupsPath}/reorder",
                new CustomFieldGroupReorderRequest { OrderedGroupIds = orderedGroupIds }, cancellationToken);
        }

        public Task DeleteGroupAsync(Guid groupId, CancellationToken cancellationToken = default)
        {
            return _client.DeleteAsync($"{GroupsPath}/{groupId}", cancellationToken);
        }

        public async Task<IEnumerable<CustomFieldDefinitionInfo>> ListDefinitionsAsync(bool includeInactive = false, CancellationToken cancellationToken = default)
        {
            var query = includeInactive ? new Dictionary<string, string> { ["includeInactive"] = "true" } : null;
            return await _client.GetRawAsync<List<CustomFieldDefinitionInfo>>(DefinitionsPath, query, cancellationToken);
        }

        public Task<CustomFieldDefinitionInfo> CreateDefinitionAsync(CustomFieldDefinitionRequest request, CancellationToken cancellationToken = default)
        {
            return _client.PostRawAsync<CustomFieldDefinitionRequest, CustomFieldDefinitionInfo>(DefinitionsPath, request, cancellationToken);
        }

        public Task<CustomFieldDefinitionInfo> UpdateDefinitionAsync(Guid definitionId, CustomFieldDefinitionRequest request, CancellationToken cancellationToken = default)
        {
            return _client.PutRawAsync<CustomFieldDefinitionRequest, CustomFieldDefinitionInfo>($"{DefinitionsPath}/{definitionId}", request, cancellationToken);
        }

        public async Task<IEnumerable<CustomFieldDefinitionInfo>> ReorderDefinitionsAsync(CustomFieldDefinitionReorderRequest request, CancellationToken cancellationToken = default)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));
            return await _client.PatchRawAsync<CustomFieldDefinitionReorderRequest, List<CustomFieldDefinitionInfo>>(
                $"{DefinitionsPath}/reorder", request, cancellationToken);
        }

        public Task DeleteDefinitionAsync(Guid definitionId, CancellationToken cancellationToken = default)
        {
            return _client.DeleteAsync($"{DefinitionsPath}/{definitionId}", cancellationToken);
        }
    }
}
