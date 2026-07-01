using System;
using System.Text;
using Vintagestory.API.Client;

namespace VSParty.Client.UI
{
    public class GuildsGui
    {
        private readonly ICoreClientAPI api;
        private VsPartyGuildsDialog? dialog;

        public GuildsGui(ICoreClientAPI api)
        {
            this.api = api;
        }

        public void Toggle()
        {
            if (dialog != null && dialog.IsOpened())
            {
                dialog.TryClose();
                return;
            }

            Open();
        }

        public void Open()
        {
            string body = BuildBody();

            if (dialog == null)
            {
                dialog = new VsPartyGuildsDialog(api, "VS Party", body);
            }
            else
            {
                dialog.UpdateBody(body);
            }

            dialog.TryOpen();
        }

        public void Close()
        {
            dialog?.TryClose();
        }

        private string BuildBody()
        {
            var sb = new StringBuilder();
            sb.AppendLine("--- VS Party ---");
            sb.AppendLine("P: закрыть/открыть окно");
            sb.AppendLine();

            var guilds = ModState.Guilds?.GetAllGuilds();
            if (guilds == null)
            {
                sb.AppendLine("Гильдии: нет данных, запрашиваю у сервера...");
                try { ModState.Network?.RequestGuildList(api); } catch { }
            }
            else
            {
                sb.AppendLine("Гильдии:");
                foreach (var g in guilds)
                {
                    sb.AppendLine($" - {g.Name} (id={g.Id}) members={g.Members.Count}");
                }
            }

            return sb.ToString();
        }

        // API-совместимый вызов (используется из хендлера горячей клавиши)
        public void ShowGuildList()
        {
            Toggle();
        }
    }
}
