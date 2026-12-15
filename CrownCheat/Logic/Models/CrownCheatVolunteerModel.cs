using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;

namespace CrownCheat
{
    public class CrownCheatVolunteerModel : DefaultVolunteerModel
    {
        public override int MaximumIndexHeroCanRecruitFromHero(Hero buyerHero, Hero sellerHero, int useValueAsRelation = -101)
        {
            if (CheatSettings.Get("Party_AllRecruitSlots") && buyerHero == Hero.MainHero && sellerHero?.VolunteerTypes != null)
            {
                return sellerHero.VolunteerTypes.Length;
            }

            return base.MaximumIndexHeroCanRecruitFromHero(buyerHero, sellerHero, useValueAsRelation);
        }
    }
}