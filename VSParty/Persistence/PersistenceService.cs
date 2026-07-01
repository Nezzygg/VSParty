using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using VSParty.Server;

namespace VSParty.Persistence
{
    public class PersistenceService
    {
        private readonly string dataFileName = "vsparty_data.json";

        public PersistenceService()
        {
        }

        // NOTE: Implement integration with Vintage Story world save API when wiring up.
        public Task SaveAllAsync(GuildManager guildManager, PartyManager partyManager)
        {
            // Minimal placeholder: write an empty marker file to indicate save was called.
            try
            {
                File.WriteAllText(dataFileName, "{ \"savedAt\": \"" + DateTime.UtcNow.ToString("o") + "\" }");
            }
            catch
            {
                // swallow IO exceptions for now; real implementation should log
            }

            return Task.CompletedTask;
        }

        public Task LoadAllAsync(GuildManager guildManager, PartyManager partyManager)
        {
            // Real implementation should read persisted content and populate managers.
            if (!File.Exists(dataFileName)) return Task.CompletedTask;

            try
            {
                var text = File.ReadAllText(dataFileName, Encoding.UTF8);
                // placeholder: no parsing yet
            }
            catch
            {
            }

            return Task.CompletedTask;
        }
    }
}
