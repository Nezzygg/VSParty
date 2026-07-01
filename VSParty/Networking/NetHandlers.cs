using System;
using System.IO;
using System.Text;
using System.Text.Json;
using Vintagestory.API.Common;
using Vintagestory.API.Server;
using Vintagestory.API.Client;
using VSParty.Shared;
using VSParty.Domain;

namespace VSParty.Networking
{
    public class NetHandlers
    {
        private const string ChannelName = "vsparty:channel";

        public void Register(ICoreAPI api)
        {
            try
            {
                if (api is ICoreServerAPI sApi)
                {
                    // register server-side handler via reflection if Network API is available
                    try
                    {
                        var networkProp = sApi.GetType().GetProperty("Network");
                        if (networkProp != null)
                        {
                            var network = networkProp.GetValue(sApi);
                            var regMethod = network?.GetType().GetMethod("RegisterChannel");
                            if (regMethod != null)
                            {
                                // call RegisterChannel(channelname)
                                regMethod.Invoke(network, new object[] { ChannelName });
                            }

                            var regHandler = network?.GetType().GetMethod("RegisterMessageHandler");
                            // best-effort: if exists, register handler that reads bytes and responds
                            if (regHandler != null)
                            {
                                // TODO: complex reflection binding omitted; rely on singleplayer fallback
                            }
                        }
                    }
                    catch { }
                }
                else if (api is ICoreClientAPI cApi)
                {
                    // client side: best-effort registration of the same channel to avoid 'improperly configured mod' warnings
                    try
                    {
                        var networkProp = cApi.GetType().GetProperty("Network");
                        if (networkProp != null)
                        {
                            var network = networkProp.GetValue(cApi);
                            var regMethod = network?.GetType().GetMethod("RegisterChannel");
                            if (regMethod != null)
                            {
                                regMethod.Invoke(network, new object[] { ChannelName });
                                try
                                {
                                    // register a simple handler if API supports RegisterChannelHandler or RegisterChannelListener
                                    var regHandler = network?.GetType().GetMethod("RegisterChannelHandler")
                                                  ?? network?.GetType().GetMethod("RegisterChannelListener");
                                    if (regHandler != null)
                                    {
                                        // attempt to add a handler that logs incoming bytes
                                        Action<string, byte[]> handler = (chan, data) =>
                                        {
                                            try
                                            {
                                                cApi.World.Logger.Notification($"vsparty: received {data?.Length ?? 0} bytes on {chan}");
                                            }
                                            catch { }
                                        };
                                        regHandler.Invoke(network, new object[] { ChannelName, handler });
                                    }
                                }
                                catch { }
                            }
                        }
                    }
                    catch { }
                }
            }
            catch
            {
                // swallow - fallback to singleplayer direct calls
            }
        }

        // Client calls this to request guild list from server. If in singleplayer, resolve locally.
        public void RequestGuildList(ICoreClientAPI clientApi)
        {
            try
            {
                // If ModState has guilds (singleplayer), no network needed
                if (ModState.Guilds != null)
                {
                    var resp = new GuildListResponse();
                    foreach (var g in ModState.Guilds.GetAllGuilds())
                    {
                        resp.Guilds.Add(new GuildInfo { Id = g.Id, Name = g.Name, MemberCount = g.Members.Count });
                    }
                    // directly call client handler to simulate network response
                    OnGuildListResponse(clientApi, resp);
                    return;
                }

                // For multiplayer: best-effort try to send via api.Network if available
                var networkProp = clientApi.GetType().GetProperty("Network");
                if (networkProp != null)
                {
                    var network = networkProp.GetValue(clientApi);
                    var sendMethod = network?.GetType().GetMethod("SendPacketToServer");
                    if (sendMethod != null)
                    {
                        var req = new GuildListRequest();
                        var data = JsonSerializer.SerializeToUtf8Bytes(req);
                        sendMethod.Invoke(network, new object[] { ChannelName, data });
                        return;
                    }
                }
            }
            catch { }
        }

        // Server should call this to send GuildListResponse to a specific client (best-effort)
        public void SendGuildListToClient(ICoreServerAPI serverApi, GuildListResponse resp, IServerPlayer? player)
        {
            try
            {
                if (player == null) return;
                var networkProp = serverApi.GetType().GetProperty("Network");
                if (networkProp != null)
                {
                    var network = networkProp.GetValue(serverApi);
                    var sendMethod = network?.GetType().GetMethod("SendPacket");
                    if (sendMethod != null)
                    {
                        var data = JsonSerializer.SerializeToUtf8Bytes(resp);
                        sendMethod.Invoke(network, new object[] { ChannelName, data, player });
                    }
                }
            }
            catch { }
        }

        // When client receives response locally (singleplayer) or via network, this method is used
        public void OnGuildListResponse(ICoreClientAPI clientApi, GuildListResponse resp)
        {
            try
            {
                var sb = new StringBuilder();
                sb.AppendLine("VSParty: guild list:");
                foreach (var g in resp.Guilds)
                {
                    sb.AppendLine($" - {g.Name} (id={g.Id}) members={g.MemberCount}");
                }
                clientApi.World.Logger.Notification(sb.ToString());
            }
            catch { }
        }
    }
}

