using Vintagestory.API.Client;
using Vintagestory.API.Common;
using Vintagestory.API.Config;
using Vintagestory.API.Server;
using System.Linq;
using VSParty.Server;
using VSParty.Persistence;
using VSParty.Networking;
using VSParty.Client.UI;

namespace VSParty
{
    public class VSPartyModSystem : ModSystem
    {
        public GuildManager? Guilds { get; private set; }
        public PartyManager? Parties { get; private set; }
        public PersistenceService? Persistence { get; private set; }
        public NetHandlers? Network { get; private set; }
        public GuildsGui? Gui { get; private set; }

        // Called on server and client
        // Useful for registering block/entity classes on both sides
        public override void Start(ICoreAPI api)
        {
            Mod.Logger.Notification("VSParty initializing on: " + api.Side);

            // create common instances
            Guilds ??= new GuildManager();
            Parties ??= new PartyManager();
            Persistence ??= new PersistenceService();
            Network ??= new NetHandlers();

            Network.Register(api);

            // expose managers for singleplayer testing via shared static state
            ModState.Guilds = Guilds;
            ModState.Parties = Parties;
            ModState.Network = Network;
        }

        public override void StartServerSide(ICoreServerAPI api)
        {
            Mod.Logger.Notification("VSParty server starting: " + Lang.Get("vsparty:hello"));

            // Load persisted state when server starts
            Persistence?.LoadAllAsync(Guilds!, Parties!).Wait();

            // Smoke test: create a default guild if none exist
            if (!Guilds!.GetAllGuilds().Any())
            {
                var g = Guilds.CreateGuild("The First Guild", "Auto-created on server start");
                api.Logger.Notification($"VSParty: created sample guild '{g.Name}' id={g.Id}");
            }
        }

        public override void StartClientSide(ICoreClientAPI api)
        {
            Mod.Logger.Notification("VSParty client starting: " + Lang.Get("vsparty:hello"));
            Gui = new GuildsGui(api);

            api.Input.RegisterHotKey("vsparty.openui", "Open VS Party UI", GlKeys.P, HotkeyType.GUIOrOtherControls, false, false, false);
            api.Input.SetHotKeyHandler("vsparty.openui", combo =>
            {
                Gui?.Toggle();
                return true;
            });
        }
    }
}
