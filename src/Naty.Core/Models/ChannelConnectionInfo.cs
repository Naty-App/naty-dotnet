using System;
using System.Collections.Generic;
using System.Text;

namespace Naty.Core.Models
{
    public sealed class ChannelConnectionInfo
    {
        public Guid Id { get; set; }

        public string Name { get; set; }

        public string Status { get; set; }
    }
}
