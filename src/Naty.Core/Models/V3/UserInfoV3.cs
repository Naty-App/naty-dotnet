using System;
using System.Collections.Generic;

namespace Naty.Core.Models.V3
{
    public class UserInfoV3
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Profile { get; set; }
        public string Status { get; set; }
        public DateTime? LastSeen { get; set; }
        public DateTime CreatedAt { get; set; }
        public IEnumerable<UserQueueRef> Queues { get; set; }
    }

    public class UserQueueRef
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public int Position { get; set; }
    }
}
