using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;

namespace CrownCheat
{
    public class CrownCheatPartyHealingModel : DefaultPartyHealingModel
    {
        public override float GetSurvivalChance(PartyBase party, CharacterObject agentCharacter, DamageTypes damageType, bool canDamageKillEvenIfBlunt, PartyBase enemyParty = null)
        {
            if (CheatSettings.Get("Party_NoDeath") && party == PartyBase.MainParty)
                return 1f;

            return base.GetSurvivalChance(party, agentCharacter, damageType, canDamageKillEvenIfBlunt, enemyParty);
        }

        // НОВОЕ: Шанс выживания при попадании снаряда осадного орудия
        public override float GetSiegeBombardmentHitSurgeryChance(PartyBase party)
        {
            // Если чит включен и это наш отряд — 100% шанс, что боец будет ранен, а не убит
            if (CheatSettings.Get("Party_NoDeath") && party == PartyBase.MainParty)
                return 1f;

            return base.GetSiegeBombardmentHitSurgeryChance(party);
        }
    }
}