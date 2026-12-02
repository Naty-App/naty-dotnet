using System;
using System.Collections.Generic;
using System.Text.Json;

namespace Naty.Core.Models.V3
{
    /// <summary>A custom field value on a contact. <see cref="Value"/> may be a string, boolean or string array depending on <see cref="FieldType"/>.</summary>
    public class ContactCustomFieldValue
    {
        public long? Id { get; set; }
        public Guid? DefinitionId { get; set; }
        public string Name { get; set; }
        public string Key { get; set; }
        public JsonElement Value { get; set; }
        public string FieldType { get; set; }
        public bool? Required { get; set; }
        public int? Order { get; set; }
        public IEnumerable<string> Options { get; set; }
        public int? MaxLength { get; set; }
        public bool? Visible { get; set; }
        public CustomFieldGroupRef Group { get; set; }
    }

    public class CustomFieldGroupRef
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public int Order { get; set; }
        public bool CollapsedByDefault { get; set; }
    }

    public class ContactBlockRequest
    {
        /// <summary>Future date (with timezone) until which the contact stays blocked; null blocks indefinitely.</summary>
        public DateTimeOffset? BlockedUntil { get; set; }
    }

    public class ContactAttachmentInfo
    {
        public Guid Id { get; set; }
        public Guid ContactId { get; set; }
        public string MediaKey { get; set; }
        public string Filename { get; set; }
        public string MimeType { get; set; }
        public string MediaType { get; set; }
        public Guid? CreatedByUserId { get; set; }
        public string TempUrl { get; set; }
        public bool IsAvailable { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }

    public class CustomFieldGroupInfo
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public int Order { get; set; }
        public bool CollapsedByDefault { get; set; }
        public bool IsActive { get; set; }
        public IEnumerable<CustomFieldDefinitionInfo> Definitions { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }

    public class CustomFieldGroupRequest
    {
        public string Name { get; set; }
        public int? Order { get; set; }
        public bool? CollapsedByDefault { get; set; }
    }

    public class CustomFieldGroupReorderRequest
    {
        public IEnumerable<Guid> OrderedGroupIds { get; set; }
    }

    public class CustomFieldGroupListOptions
    {
        public bool IncludeInactive { get; set; }
        public bool IncludeDefinitions { get; set; }
    }

    public class CustomFieldDefinitionInfo
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Key { get; set; }
        public string FieldType { get; set; }
        public Guid? GroupId { get; set; }
        public bool Required { get; set; }
        public int Order { get; set; }
        public IEnumerable<string> Options { get; set; }
        public int? MaxLength { get; set; }
        public bool Visible { get; set; }
        public bool IsActive { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }

    public class CustomFieldDefinitionRequest
    {
        public string Name { get; set; }
        public string Key { get; set; }
        /// <summary>See <see cref="CustomFieldTypes"/>.</summary>
        public string FieldType { get; set; }
        public Guid? GroupId { get; set; }
        public bool? Required { get; set; }
        public int? Order { get; set; }
        public IEnumerable<string> Options { get; set; }
        public int? MaxLength { get; set; }
        public bool? Visible { get; set; }
    }

    public class CustomFieldDefinitionReorderRequest
    {
        public IEnumerable<Guid> OrderedDefinitionIds { get; set; }
        public Guid? GroupId { get; set; }
    }

    public static class CustomFieldTypes
    {
        public const string Text = "text";
        public const string LongText = "long_text";
        public const string Number = "number";
        public const string Date = "date";
        public const string Checkbox = "checkbox";
        public const string SingleSelect = "single_select";
        public const string MultiSelect = "multi_select";
    }
}
