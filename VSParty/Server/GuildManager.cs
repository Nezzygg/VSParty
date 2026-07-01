using System;
using System.Collections.Generic;
using VSParty.Domain;

namespace VSParty.Server
{
    public class GuildManager
    {
        private readonly Dictionary<string, Guild> guilds = new Dictionary<string, Guild>();

        public event Action<Guild>? OnGuildCreated;
        public event Action<Guild>? OnGuildUpdated;

        public GuildManager()
        {
        }

        public Guild CreateGuild(string name, string description)
        {
            var g = new Guild
            {
                Name = name,
                Description = description
            };

            // default role
            g.Roles.Add(new Role { Name = "Leader", Permissions = PermissionFlags.ManageGuild | PermissionFlags.ManageRoles | PermissionFlags.Invite | PermissionFlags.Kick | PermissionFlags.Promote });
            g.Roles.Add(new Role { Name = "Member", Permissions = PermissionFlags.None });

            guilds[g.Id] = g;

            OnGuildCreated?.Invoke(g);
            return g;
        }

        public bool TryGetGuild(string id, out Guild? guild)
        {
            return guilds.TryGetValue(id, out guild);
        }

        public IEnumerable<Guild> GetAllGuilds() => guilds.Values;

        public bool AddMember(string guildId, Member member)
        {
            if (!guilds.TryGetValue(guildId, out var g)) return false;
            if (g.Members.Exists(m => m.PlayerUid == member.PlayerUid)) return false;
            g.Members.Add(member);
            OnGuildUpdated?.Invoke(g);
            return true;
        }

        public bool HasPermission(string guildId, string playerUid, PermissionFlags flag)
        {
            if (!guilds.TryGetValue(guildId, out var g)) return false;
            var member = g.Members.Find(m => m.PlayerUid == playerUid);
            if (member == null) return false;
            var role = g.Roles.Find(r => r.Id == member.RoleId) ?? g.Roles.Find(r => r.Name == "Member");
            if (role == null) return false;
            return (role.Permissions & flag) == flag;
        }

        public bool RemoveGuild(string id)
        {
            if (!guilds.Remove(id)) return false;
            // note: could raise event for deletion
            return true;
        }
    }
}
