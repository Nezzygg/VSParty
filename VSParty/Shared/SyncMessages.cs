using System;
using System.Collections.Generic;

namespace VSParty.Shared
{
    // DTOs for network synchronization (simple POCOs)
    public class CreateGuildRequest
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }

    public class GuildCreatedResponse
    {
        public string GuildId { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
    }

    public class GuildUpdateMessage
    {
        public string GuildId { get; set; } = string.Empty;
        public string PayloadJson { get; set; } = string.Empty; // serialized delta or full state
    }

    public class JoinPartyRequest
    {
        public string PartyId { get; set; } = string.Empty;
    }

    public class GuildListRequest { }

    public class GuildInfo
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public int MemberCount { get; set; }
    }

    public class GuildListResponse
    {
        public List<GuildInfo> Guilds { get; set; } = new List<GuildInfo>();
    }
}
