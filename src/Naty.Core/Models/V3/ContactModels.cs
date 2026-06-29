using System;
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
