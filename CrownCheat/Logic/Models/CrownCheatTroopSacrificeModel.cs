using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Siege;
using TaleWorlds.Core;

namespace CrownCheat
{
    public class CrownCheatTroopSacrificeModel : DefaultTroopSacrificeModel
    {
        public override ExplainedNumber GetLostTroopCountForBreakingInBesiegedSettlement(MobileParty party, SiegeEvent siegeEvent)
        {
            if (CheatSettings.Get("Party_NoEscapeLosses") && party == MobileParty.MainParty)
                return new ExplainedNumber(0f, false, null);

            return base.GetLostTroopCountForBreakingInBesiegedSettlement(party, siegeEvent);
        }

        public override ExplainedNumber GetLostTroopCountForBreakingOutOfBesiegedSettlement(MobileParty party, SiegeEvent siegeEvent, bool isBreakingOutFromPort)
        {
            if (CheatSettings.Get("Party_NoEscapeLosses") && party == MobileParty.MainParty)
                return new ExplainedNumber(0f, false, null);

            return base.GetLostTroopCountForBreakingOutOfBesiegedSettlement(party, siegeEvent, isBreakingOutFromPort);
        }

        public override int GetNumberOfTroopsSacrificedForTryingToGetAway(BattleSideEnum playerBattleSide, MapEvent mapEvent)
        {
            if (CheatSettings.Get("Party_NoEscapeLosses") && mapEvent != null && mapEvent.PlayerSide == playerBattleSide)
                return 0;

            return base.GetNumberOfTroopsSacrificedForTryingToGetAway(playerBattleSide, mapEvent);
        }
    }
}