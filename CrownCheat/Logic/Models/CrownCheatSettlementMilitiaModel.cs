using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace CrownCheat
{
    public class CrownCheatSettlementMilitiaModel : DefaultSettlementMilitiaModel
    {
        public const string SettingKey = "Clan_ExtraTownMilitia";

        private static bool IsPlayerSettlement(Settlement settlement)
        {
            return settlement != null
                && Clan.PlayerClan != null
                && settlement.OwnerClan == Clan.PlayerClan;
        }

        public override ExplainedNumber CalculateMilitiaChange(Settlement settlement, bool includeDescriptions = false)
        {
            ExplainedNumber result = base.CalculateMilitiaChange(settlement, includeDescriptions);

            int extra = CheatSettings.GetInt(SettingKey, 0);
            extra = Math.Max(0, Math.Min(50, extra));

            if (extra != 0 && IsPlayerSettlement(settlement))
            {
                result.Add((float)extra, new TextObject("{=crown_cheat_militia}Чит ополчения"));
            }

            return result;
        }

        public override void CalculateMilitiaSpawnRate(Settlement settlement, out float meleeTroopRate, out float rangedTroopRate)
        {
            base.CalculateMilitiaSpawnRate(settlement, out meleeTroopRate, out rangedTroopRate);
        }

        public override ExplainedNumber CalculateVeteranMilitiaSpawnChance(Settlement settlement)
        {
            return base.CalculateVeteranMilitiaSpawnChance(settlement);
        }

        public override int MilitiaToSpawnAfterSiege(Town town)
        {
            return base.MilitiaToSpawnAfterSiege(town);
        }
    }
}