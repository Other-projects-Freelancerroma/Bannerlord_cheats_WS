
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Party;

namespace CrownCheat
{
    public class CrownCheatArmyManagementModel
        : DefaultArmyManagementCalculationModel
    {
        private const string SettingKey =
            "Kingdom_InfiniteInfluence";

        // Проверка принадлежности отряда игроку.
        private static bool IsPlayerParty(MobileParty party)
        {
            return party != null &&
                   MobileParty.MainParty != null &&
                   party == MobileParty.MainParty;
        }

        // Проверка принадлежности армии игроку.
        private static bool IsPlayerArmy(Army army)
        {
            return army != null &&
                   IsPlayerParty(army.LeaderParty);
        }

        // Бесплатное создание армии
        // и призыв дополнительных отрядов.
        public override int CalculatePartyInfluenceCost(
            MobileParty armyLeaderParty,
            MobileParty party)
        {
            if (CheatSettings.Get(SettingKey) &&
                IsPlayerParty(armyLeaderParty))
            {
                return 0;
            }

            return base.CalculatePartyInfluenceCost(
                armyLeaderParty,
                party);
        }

        // Бесплатное восстановление сплочённости.
        public override int GetCohesionBoostInfluenceCost(
            Army army,
            int percentage)
        {
            if (CheatSettings.Get(SettingKey) &&
                IsPlayerArmy(army))
            {
                return 0;
            }

            return base.GetCohesionBoostInfluenceCost(
                army,
                percentage);
        }
    }
}
