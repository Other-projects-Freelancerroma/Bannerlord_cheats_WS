using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Election;
using TaleWorlds.CampaignSystem.GameComponents;

namespace CrownCheat
{
    public class CrownCheatClanPoliticsModel : DefaultClanPoliticsModel
    {
        public override int GetInfluenceRequiredToOverrideKingdomDecision(
            DecisionOutcome popularOption,
            DecisionOutcome overridingOption,
            KingdomDecision decision)
        {
            if (CheatSettings.Get("Kingdom_InfiniteInfluence"))
            {
                Clan playerClan = Clan.PlayerClan;

                if (playerClan != null &&
                    playerClan.Kingdom != null &&
                    decision != null &&
                    decision.Kingdom == playerClan.Kingdom &&
                    decision.DetermineChooser() == playerClan)
                {
                    return 0;
                }
            }

            return base.GetInfluenceRequiredToOverrideKingdomDecision(
                popularOption,
                overridingOption,
                decision);
        }
    }
}