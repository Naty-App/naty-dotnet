using System;
using System.Collections.Generic;

namespace Naty.Core.Models
{
    public class QueueResponse
    {
        public Guid Id { get; set; }

        public string Name { get; set; }

        public IEnumerable<UserInfo> Users { get; set; }
    }
}
