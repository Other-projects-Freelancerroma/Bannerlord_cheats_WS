using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Conversation.Persuasion;
using TaleWorlds.CampaignSystem.GameComponents;

namespace CrownCheat
{
    public class CrownCheatPersuasionModel : DefaultPersuasionModel
    {
        public override void GetChances(PersuasionOptionArgs optionArgs, out float successChance, out float critSuccessChance, out float critFailChance, out float failChance, float difficultyMultiplier)
        {
            base.GetChances(optionArgs, out successChance, out critSuccessChance, out critFailChance, out failChance, difficultyMultiplier);

            if (!CheatSettings.Get("Global_AlwaysPersuade"))
                return;

            bool givesCritical = optionArgs != null && optionArgs.GivesCriticalSuccess;
            critSuccessChance = givesCritical ? 1f : 0f;
            successChance = givesCritical ? 0f : 1f;
            critFailChance = 0f;
            failChance = 0f;
        }
    }
}