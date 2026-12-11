using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace CrownCheat
{
    public class CrownCheatBehavior : CampaignBehaviorBase
    {
        public override void RegisterEvents()
        {
            CampaignEvents.OnCollectLootsItemsEvent.AddNonSerializedListener(this, OnCollectLootItems);
        }

        private void OnCollectLootItems(PartyBase winnerParty, ItemRoster gainedLoots)
        {
            if (winnerParty != PartyBase.MainParty || CrownCheatMissionBehavior.KeptGear.Count == 0)
                return;

            MapEvent mapEvent = MobileParty.MainParty?.MapEvent;
            if (mapEvent == null) return;

            int itemsAdded = 0;
            foreach (var pair in CrownCheatMissionBehavior.KeptGear)
            {
                if (pair.Key == mapEvent)
                {
                    gainedLoots.AddToCounts(pair.Value, 1);
                    itemsAdded++;
                }
            }

            CrownCheatMissionBehavior.KeptGear.Clear();

            if (itemsAdded > 0)
            {
                InformationManager.DisplayMessage(new InformationMessage($"Добавлено трофеев в добычу: {itemsAdded}", Colors.Green));
            }
        }

        public override void SyncData(IDataStore dataStore) { }
    }
}