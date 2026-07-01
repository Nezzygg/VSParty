using System;
using System.Collections.Generic;

namespace VSParty.Domain
{
    public enum PermissionFlags
    {
        None = 0,
        Invite = 1,
        Kick = 2,
        Promote = 4,
        ManageRoles = 8,
        ManageGuild = 16
    }

    public class Member
    {
        public string PlayerUid { get; set; } = string.Empty; // player unique id
        public string Name { get; set; } = string.Empty;
        public string RoleId { get; set; } = string.Empty;
        public DateTime JoinedAt { get; set; } = DateTime.UtcNow;
    }

    public class Role
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Name { get; set; } = "Member";
        public PermissionFlags Permissions { get; set; } = PermissionFlags.None;
    }

    public class Guild
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Name { get; set; } = "New Guild";
        public string Description { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public List<Role> Roles { get; set; } = new List<Role>();
        public List<Member> Members { get; set; } = new List<Member>();
    }

    public class Party
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Name { get; set; } = "New Party";
        public List<Member> Members { get; set; } = new List<Member>();
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
