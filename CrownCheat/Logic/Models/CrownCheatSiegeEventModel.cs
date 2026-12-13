using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Siege;
using TaleWorlds.Core;

namespace CrownCheat
{
    public class CrownCheatSiegeEventModel : DefaultSiegeEventModel
    {
        public override float GetConstructionProgressPerHour(SiegeEngineType type, SiegeEvent siegeEvent, ISiegeEventSide side)
        {
            // Получаем базовую скорость постройки от ванильной игры
            float baseProgress = base.GetConstructionProgressPerHour(type, siegeEvent, side);

            // Если чит включен и мы участвуем в осаде на этой стороне
            if (CheatSettings.Get("Party_InstantSiegeEngines") && side != null && side.HasInvolvedPartyForEventType(PartyBase.MainParty, MapEvent.BattleTypes.Siege))
            {
                // Возвращаем минимум 100 очков прогресса в час (мгновенная постройка)
                // Если хочешь, чтобы строилось чуть медленнее (как у Kandro), замени 100f на 10f
                return Math.Max(baseProgress, 10f);
            }

            return baseProgress;
        }
    }
}