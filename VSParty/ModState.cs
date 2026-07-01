using VSParty.Server;

namespace VSParty
{
    // Static holder to make testing in singleplayer simple: share managers via static fields
    public static class ModState
    {
        public static GuildManager? Guilds { get; set; }
        public static PartyManager? Parties { get; set; }
        public static VSParty.Networking.NetHandlers? Network { get; set; }
    }
}
