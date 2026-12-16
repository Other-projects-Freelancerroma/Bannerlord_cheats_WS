using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;

namespace CrownCheat
{
    public class CrownCheatAllianceModel
        : DefaultAllianceModel
    {
        private const string SettingKey =
            "Kingdom_InfiniteInfluence";

        private static bool IsFreeAction(Clan clan)
        {
            return CheatSettings.Get(SettingKey) &&
                   clan != null &&
                   Clan.PlayerClan != null &&
                   clan == Clan.PlayerClan;
        }

        // Бесплатное предложение союза.
        public override int GetInfluenceCostOfProposingStartingAlliance(
            Clan clan)
        {
            if (IsFreeAction(clan))
                return 0;

            return base.GetInfluenceCostOfProposingStartingAlliance(
                clan);
        }

        // Бесплатный призыв союзника к войне.
        public override int GetInfluenceCostOfCallingToWar(
            Clan clan)
        {
            if (IsFreeAction(clan))
                return 0;

            return base.GetInfluenceCostOfCallingToWar(clan);
        }
    }
}