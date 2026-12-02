using System;
using System.Collections.Generic;

namespace Naty.Core.Models.V3
{
    public class UserInfoV3
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public bool IsActive { get; set; }
        public string Profile { get; set; }
        public string Status { get; set; }
        public DateTime? LastSeen { get; set; }
        public DateTime CreatedAt { get; set; }
        public IEnumerable<UserQueueRef> Queues { get; set; }
    }

    /// <summary>Allowed values for how open tickets are handled when a user is deactivated or deleted.</summary>
    public static class OpenTicketsActions
    {
        public const string Transfer = "transfer";
        public const string Unassign = "unassign";
    }

    public class UserOpenTicketsOptions
    {
        /// <summary><see cref="OpenTicketsActions.Transfer"/> or <see cref="OpenTicketsActions.Unassign"/>.</summary>
        public string OpenTicketsAction { get; set; }
        /// <summary>Required when <see cref="OpenTicketsAction"/> is transfer.</summary>
        public Guid? TargetUserId { get; set; }
    }

    public class UserDeletionResult
    {
        public Guid Id { get; set; }
        public bool DeletionQueued { get; set; }
        public int OpenTicketsCount { get; set; }
    }

    public class UserQueueRef
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public int? Position { get; set; }
    }
}
