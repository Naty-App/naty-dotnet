using System.Threading;
using Naty.Core.Models.V3;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Naty.Core.Services.V3.Interfaces
{
    /// <summary>Manages contact custom-field groups and definitions (<c>/api/v3/contacts/custom-field-*</c>).</summary>
    public interface IContactCustomFieldService
    {
        Task<IEnumerable<CustomFieldGroupInfo>> ListGroupsAsync(CustomFieldGroupListOptions options = null, CancellationToken cancellationToken = default);
        Task<CustomFieldGroupInfo> CreateGroupAsync(CustomFieldGroupRequest request, CancellationToken cancellationToken = default);
        Task<CustomFieldGroupInfo> UpdateGroupAsync(Guid groupId, CustomFieldGroupRequest request, CancellationToken cancellationToken = default);
        Task<IEnumerable<CustomFieldGroupInfo>> ReorderGroupsAsync(IEnumerable<Guid> orderedGroupIds, CancellationToken cancellationToken = default);
        Task DeleteGroupAsync(Guid groupId, CancellationToken cancellationToken = default);

        Task<IEnumerable<CustomFieldDefinitionInfo>> ListDefinitionsAsync(bool includeInactive = false, CancellationToken cancellationToken = default);
        Task<CustomFieldDefinitionInfo> CreateDefinitionAsync(CustomFieldDefinitionRequest request, CancellationToken cancellationToken = default);
        Task<CustomFieldDefinitionInfo> UpdateDefinitionAsync(Guid definitionId, CustomFieldDefinitionRequest request, CancellationToken cancellationToken = default);
        Task<IEnumerable<CustomFieldDefinitionInfo>> ReorderDefinitionsAsync(CustomFieldDefinitionReorderRequest request, CancellationToken cancellationToken = default);
        Task DeleteDefinitionAsync(Guid definitionId, CancellationToken cancellationToken = default);
    }
}
