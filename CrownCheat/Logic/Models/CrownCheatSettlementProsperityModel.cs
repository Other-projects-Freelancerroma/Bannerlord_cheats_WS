using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace CrownCheat
{
    public class CrownCheatSettlementProsperityModel : DefaultSettlementProsperityModel
    {
        public const string SettingKey = "Clan_ExtraTownProsperity";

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

        public override ExplainedNumber CalculateProsperityChange(Town fortification, bool includeDescriptions = false)
        {
            ExplainedNumber result = base.CalculateProsperityChange(fortification, includeDescriptions);

            int extra = CheatSettings.GetInt(SettingKey, 0);
            extra = Math.Max(0, Math.Min(50, extra));

            if (extra != 0 && IsPlayerTown(fortification))
            {
                result.Add((float)extra, new TextObject("{=crown_cheat_prosperity}Чит благополучия"));
            }

            return result;
        }

        public override ExplainedNumber CalculateHearthChange(Village village, bool includeDescriptions = false)
        {
            ExplainedNumber result = base.CalculateHearthChange(village, includeDescriptions);

            int extra = CheatSettings.GetInt(SettingKey, 0);
            extra = Math.Max(0, Math.Min(50, extra));

            if (extra != 0 && IsPlayerVillage(village))
            {
                // 1/5 от значения ползунка уходит в очаг деревень (как у Kandro)
                result.Add((float)extra * 0.2f, new TextObject("{=crown_cheat_hearth}Чит благополучия (деревня)"));
            }

            return result;
        }
    }
}