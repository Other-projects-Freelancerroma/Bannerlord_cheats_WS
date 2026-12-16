using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;

namespace CrownCheat
{
    public class CrownCheatTradeAgreementModel
        : DefaultTradeAgreementModel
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

        // Бесплатное предложение торгового соглашения.
        public override int GetInfluenceCostOfProposingTradeAgreement(
            Clan clan)
        {
            if (IsFreeAction(clan))
                return 0;

            return base.GetInfluenceCostOfProposingTradeAgreement(
                clan);
        }
    }
}