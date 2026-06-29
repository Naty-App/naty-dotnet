using System;
using System.Collections.Generic;

namespace Naty.Core.Models.V3
{
    public class ChannelInfoV3
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public DateTime CreatedAt { get; set; }
        public IEnumerable<ChannelConnectionRef> Whatsapps { get; set; }
    }

    public class ChannelConnectionRef
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Status { get; set; }
    }
}
