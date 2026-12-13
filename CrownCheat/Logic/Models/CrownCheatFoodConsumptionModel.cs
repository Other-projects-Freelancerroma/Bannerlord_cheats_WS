using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Party;

namespace CrownCheat
{
    public class CrownCheatFoodConsumptionModel : DefaultMobilePartyFoodConsumptionModel
    {
        public override bool DoesPartyConsumeFood(MobileParty mobileParty)
        {
            // Точная копия логики Kandro:
            // Если чит ВКЛЮЧЕН и это отряд ИГРОКА -> возвращаем false (еда не тратится).
            // Во всех остальных случаях -> отдаем решение базовой игре.
            if (CheatSettings.Get("Party_NoFoodConsumption") && mobileParty == MobileParty.MainParty)
            {
                return false;
            }

            return base.DoesPartyConsumeFood(mobileParty);
        }
    }
}