using System;
using System.Collections.Generic;
using VSParty.Domain;

namespace VSParty.Server
{
    public class PartyManager
    {
        private readonly Dictionary<string, Party> parties = new Dictionary<string, Party>();

        public event Action<Party>? OnPartyCreated;
        public event Action<Party>? OnPartyUpdated;

        public Party CreateParty(string name)
        {
            var p = new Party { Name = name };
            parties[p.Id] = p;
            OnPartyCreated?.Invoke(p);
            return p;
        }

        public bool TryGetParty(string id, out Party? party)
        {
            return parties.TryGetValue(id, out party);
        }

        public IEnumerable<Party> GetAllParties() => parties.Values;

        public bool AddMember(string partyId, Member member)
        {
            if (!parties.TryGetValue(partyId, out var p)) return false;
            if (p.Members.Exists(m => m.PlayerUid == member.PlayerUid)) return false;
            p.Members.Add(member);
            OnPartyUpdated?.Invoke(p);
            return true;
        }

        public bool RemoveParty(string id)
        {
            return parties.Remove(id);
        }
    }
}
