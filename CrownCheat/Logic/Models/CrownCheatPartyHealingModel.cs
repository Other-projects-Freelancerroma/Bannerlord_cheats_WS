using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents; // Правильное пространство имен
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;

namespace CrownCheat
{
    // Наследуемся от DefaultPartyHealingModel, который является GameModel
    public class CrownCheatPartyHealingModel : DefaultPartyHealingModel
    {
        public override float GetSurvivalChance(PartyBase party, CharacterObject agentCharacter, DamageTypes damageType, bool canDamageKillEvenIfBlunt, PartyBase enemyParty = null)
        {
            // Если чит "Только оглушение" включен и это отряд игрока
            if (CheatSettings.Get("Party_NoDeath") && party == PartyBase.MainParty)
            {
                return 1f; // 100% шанс выживания (становится раненым, а не убитым)
            }

            // Во всех остальных случаях — стандартное поведение игры
            return base.GetSurvivalChance(party, agentCharacter, damageType, canDamageKillEvenIfBlunt, enemyParty);
        }
    }
}