using Naty.Core.Models.V3;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Naty.Core.Services.V3.Interfaces
{
    /// <summary>Manages contact custom-field groups and definitions (<c>/api/v3/contacts/custom-field-*</c>).</summary>
    public interface IContactCustomFieldService
    {
        Task<IEnumerable<CustomFieldGroupInfo>> ListGroupsAsync(CustomFieldGroupListOptions options = null);
        Task<CustomFieldGroupInfo> CreateGroupAsync(CustomFieldGroupRequest request);
        Task<CustomFieldGroupInfo> UpdateGroupAsync(Guid groupId, CustomFieldGroupRequest request);
        Task<IEnumerable<CustomFieldGroupInfo>> ReorderGroupsAsync(IEnumerable<Guid> orderedGroupIds);
        Task DeleteGroupAsync(Guid groupId);

        Task<IEnumerable<CustomFieldDefinitionInfo>> ListDefinitionsAsync(bool includeInactive = false);
        Task<CustomFieldDefinitionInfo> CreateDefinitionAsync(CustomFieldDefinitionRequest request);
        Task<CustomFieldDefinitionInfo> UpdateDefinitionAsync(Guid definitionId, CustomFieldDefinitionRequest request);
        Task<IEnumerable<CustomFieldDefinitionInfo>> ReorderDefinitionsAsync(CustomFieldDefinitionReorderRequest request);
        Task DeleteDefinitionAsync(Guid definitionId);
    }
}
