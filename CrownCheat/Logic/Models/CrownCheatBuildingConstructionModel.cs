using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace CrownCheat
{
    public class CrownCheatBuildingConstructionModel : DefaultBuildingConstructionModel
    {
        public const string SettingKey = "Clan_ConstructionMultiplierX100";

        private static bool IsPlayerTown(Town town)
        {
            return town != null && Clan.PlayerClan != null && town.OwnerClan == Clan.PlayerClan;
        }

        private static float GetMultiplier()
        {
            int stored = CheatSettings.GetInt(SettingKey, 100);
            float multiplier = stored / 100f;
            if (multiplier < 0f) multiplier = 0f;
            if (multiplier > 100000f) multiplier = 100000f;
            return multiplier;
        }

        public override ExplainedNumber CalculateDailyConstructionPower(Town town, bool includeDescriptions = false)
        {
            ExplainedNumber result = base.CalculateDailyConstructionPower(town, includeDescriptions);
            float multiplier = GetMultiplier();

            if (Math.Abs(multiplier - 1f) > 0.001f && IsPlayerTown(town))
            {
                // AddFactor принимает долю: 0.5f = +50%, -1f = 0 (полная остановка)
                result.AddFactor(multiplier - 1f, new TextObject("{=crown_cheat_constr}Чит скорости строительства"));
            }

            return result;
        }

        public override int CalculateDailyConstructionPowerWithoutBoost(Town town)
        {
            int num = base.CalculateDailyConstructionPowerWithoutBoost(town);
            float multiplier = GetMultiplier();

            if (Math.Abs(multiplier - 1f) > 0.001f && IsPlayerTown(town))
            {
                num = Math.Max(0, (int)Math.Round(num * (double)multiplier));
            }

            return num;
        }
    }
}