using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.Core;

namespace CrownCheat
{
    public class CrownCheatSmithingModel : DefaultSmithingModel
    {
        // 1. Бесплатные материалы для крафта
        public override int[] GetSmithingCostsForWeaponDesign(WeaponDesign weaponDesign)
        {
            if (CheatSettings.Get("Smithing_NoMaterialCost"))
            {
                int[] baseCosts = base.GetSmithingCostsForWeaponDesign(weaponDesign);
                return new int[baseCosts.Length]; // Массив из нулей
            }
            return base.GetSmithingCostsForWeaponDesign(weaponDesign);
        }

        // 2. Нулевой расход стамины для ковки
        public override int GetEnergyCostForSmithing(ItemObject item, Hero hero)
        {
            if (CheatSettings.Get("Smithing_InfiniteStamina"))
            {
                return 0;
            }
            return base.GetEnergyCostForSmithing(item, hero);
        }

        // 3. Нулевой расход стамины для переплавки
        public override int GetEnergyCostForSmelting(ItemObject item, Hero hero)
        {
            if (CheatSettings.Get("Smithing_InfiniteStamina"))
            {
                return 0;
            }
            return base.GetEnergyCostForSmelting(item, hero);
        }

        // 4. Нулевой расход стамины для очистки (refining)
        public override int GetEnergyCostForRefining(ref Crafting.RefiningFormula refineFormula, Hero hero)
        {
            if (CheatSettings.Get("Smithing_InfiniteStamina"))
            {
                return 0;
            }
            return base.GetEnergyCostForRefining(ref refineFormula, hero);
        }
    }
}