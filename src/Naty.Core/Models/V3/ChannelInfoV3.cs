using System;
using System.Text.Json.Serialization;
using System.Collections.Generic;

namespace Naty.Core.Models.V3
{
    public class ChannelInfoV3
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public DateTime CreatedAt { get; set; }

        /// <summary>Connections of the channel (the API field is <c>connections</c>).</summary>
        public IEnumerable<ChannelConnectionRef> Connections { get; set; }

        /// <summary>Alias of <see cref="Connections"/> kept for backward compatibility.</summary>
        [Obsolete("The API returns 'connections'. Use Connections instead.")]
        [JsonIgnore]
        public IEnumerable<ChannelConnectionRef> Whatsapps
        {
            get => Connections;
            set => Connections = value;
        }
    }

    public class ChannelConnectionRef
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Status { get; set; }
    }
}
