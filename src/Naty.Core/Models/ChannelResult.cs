using System;
using System.Collections.Generic;

namespace Naty.Core.Models
{
    public sealed class ChannelResult
    {
        public Guid Id { get; set; }

        public string Name { get; set; }

        public IEnumerable<ChannelConnectionInfo> Connections { get; set; }
    }
}
