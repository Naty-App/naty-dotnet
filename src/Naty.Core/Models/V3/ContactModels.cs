using System;
using System.Text.Json.Serialization;
using System.Collections.Generic;

namespace Naty.Core.Models.V3
{
    public class ContactInfoV3
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string TreatmentName { get; set; }
        public string Number { get; set; }
        public string Email { get; set; }
        public Guid? DefaultChannelId { get; set; }
        public bool SkipBot { get; set; }
        public bool SkipFarewellMessage { get; set; }
        public string WhatsappNumber { get; set; }
        public string ProfilePicUrl { get; set; }
        public bool IsVerified { get; set; }
        public bool IsBlocked { get; set; }
        public DateTime? BlockedUntil { get; set; }
        public bool IsArchived { get; set; }
        public bool IsGroup { get; set; }

        /// <summary>Custom fields as returned by the API (<c>customFields</c>).</summary>
        public IEnumerable<ContactCustomFieldValue> CustomFields { get; set; }

        /// <summary>Never populated by the API; use <see cref="CustomFields"/>.</summary>
        [Obsolete("The API returns 'customFields'. Use CustomFields instead.")]
        [JsonIgnore]
        public IEnumerable<ContactExtraField> ExtraInfo { get; set; }
        public IEnumerable<ContactExtraField> ExternalCodes { get; set; }
        public IEnumerable<ContactTagRef> Tags { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    public class ContactTagRef
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Color { get; set; }
    }

    public class ContactExtraField
    {
        public string Name { get; set; }
        public string Value { get; set; }

        /// <summary>Custom fields only: id of the field definition (alternative to <see cref="Name"/>).</summary>
        public Guid? DefinitionId { get; set; }

        /// <summary>Custom fields only: key of the field definition (alternative to <see cref="Name"/>).</summary>
        public string Key { get; set; }
    }

    public class ContactRequest
    {
        public string Name { get; set; }
        public string Number { get; set; }
        public string TreatmentName { get; set; }
        public string Email { get; set; }
        public Guid? DefaultChannelId { get; set; }
        public bool? SkipBot { get; set; }
        public bool? SkipFarewellMessage { get; set; }
        public IEnumerable<Guid> Tags { get; set; }
        public IEnumerable<ContactExtraField> CustomFields { get; set; }
        public IEnumerable<ContactExtraField> ExternalCodes { get; set; }
    }
}
