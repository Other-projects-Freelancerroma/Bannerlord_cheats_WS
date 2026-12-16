using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace CrownCheat
{
    public class CrownCheatSettlementTaxModel : DefaultSettlementTaxModel
    {
        public const string SettingKey = "Clan_SettlementTaxMultiplier";

        private static float GetMultiplier()
        {
            int stored = CheatSettings.GetInt(SettingKey, 0);
            if (stored <= 0) return 1f;
            if (stored > 50) stored = 50;
            return stored;
        }

        private static bool IsPlayerTown(Town town)
        {
            return town != null && Clan.PlayerClan != null && town.OwnerClan == Clan.PlayerClan;
        }

        private static bool IsPlayerVillage(Village village)
        {
            return village != null
                && village.Settlement != null
                && Clan.PlayerClan != null
                && village.Settlement.OwnerClan == Clan.PlayerClan;
        }

        public override ExplainedNumber CalculateTownTax(Town town, bool includeDescriptions = false)
        {
            ExplainedNumber result = base.CalculateTownTax(town, includeDescriptions);
            float multiplier = GetMultiplier();

            if (Math.Abs(multiplier - 1f) > 0.001f && IsPlayerTown(town))
            {
                result.AddFactor(multiplier - 1f, new TextObject("{=crown_cheat_tax}Чит налогов"));
            }

            return result;
        }

        public override int CalculateVillageTaxFromIncome(Village village, int marketIncome)
        {
            int num = base.CalculateVillageTaxFromIncome(village, marketIncome);
            float multiplier = GetMultiplier();

            if (Math.Abs(multiplier - 1f) > 0.001f && IsPlayerVillage(village))
            {
                num = Math.Max(0, (int)Math.Round((double)num * multiplier));
            }

            return num;
        }
    }
}