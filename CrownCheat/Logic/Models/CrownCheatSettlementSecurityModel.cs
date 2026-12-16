using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace CrownCheat
{
    public class CrownCheatSettlementSecurityModel : DefaultSettlementSecurityModel
    {
        public const string SettingKey = "Clan_ExtraTownSecurity";

        private static bool IsPlayerTown(Town town)
        {
            return town != null && Clan.PlayerClan != null && town.OwnerClan == Clan.PlayerClan;
        }

        public override ExplainedNumber CalculateSecurityChange(Town town, bool includeDescriptions = false)
        {
            ExplainedNumber result = base.CalculateSecurityChange(town, includeDescriptions);
            int extra = CheatSettings.GetInt(SettingKey, 0);
            extra = Math.Max(0, Math.Min(50, extra));

            if (extra != 0 && IsPlayerTown(town))
            {
                result.Add((float)extra, new TextObject("{=crown_cheat_security}Чит безопасности"));
            }

            return result;
        }
    }
}