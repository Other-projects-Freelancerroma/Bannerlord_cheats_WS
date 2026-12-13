using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace CrownCheat
{
    public class CrownCheatBehavior : CampaignBehaviorBase
    {
        // Запоминаем, было ли включено игнорирование в прошлом кадре, чтобы не вызывать метод зря
        private bool _wasEnemiesIgnored = false;

        public override void RegisterEvents()
        {
            CampaignEvents.OnCollectLootsItemsEvent.AddNonSerializedListener(this, OnCollectLootItems);
            // Добавляем слушатель тиков на карте
            CampaignEvents.TickEvent.AddNonSerializedListener(this, OnTick);
        }

        private void OnTick(float dt)
        {
            // Проверяем, изменилось ли состояние галочки "Враги игнорируют"
            bool shouldIgnore = CheatSettings.Get("Party_EnemiesIgnore");

            if (shouldIgnore != _wasEnemiesIgnored)
            {
                _wasEnemiesIgnored = shouldIgnore;

                if (MobileParty.MainParty != null)
                {
                    if (shouldIgnore)
                    {
                        // Включаем чит: враги игнорируют нас ВЕЧНО
                        // (В API Bannerlord CampaignTime.Never означает бесконечность)
                        MobileParty.MainParty.IgnoreByOtherPartiesTill(CampaignTime.Never);
                        InformationManager.DisplayMessage(new InformationMessage("Враги больше не обращают на вас внимания!", Colors.Green));
                    }
                    else
                    {
                        // Выключаем чит: сбрасываем таймер на текущее время, враги снова видят нас
                        MobileParty.MainParty.IgnoreByOtherPartiesTill(CampaignTime.Now);
                        InformationManager.DisplayMessage(new InformationMessage("Враги снова видят ваш отряд.", Colors.Red));
                    }
                }
            }
        }

        private void OnCollectLootItems(PartyBase winnerParty, ItemRoster gainedLoots)
        {
            if (winnerParty != PartyBase.MainParty || CrownCheatMissionBehavior.KeptGear.Count == 0)
                return;

            MapEvent mapEvent = MobileParty.MainParty?.MapEvent;
            if (mapEvent == null) return;

            int itemsAdded = 0;
            foreach (var pair in CrownCheatMissionBehavior.KeptGear)
            {
                if (pair.Key == mapEvent)
                {
                    gainedLoots.AddToCounts(pair.Value, 1);
                    itemsAdded++;
                }
            }

            CrownCheatMissionBehavior.KeptGear.Clear();

            if (itemsAdded > 0)
            {
                InformationManager.DisplayMessage(new InformationMessage($"Добавлено трофеев в добычу: {itemsAdded}", Colors.Green));
            }
        }

        public override void SyncData(IDataStore dataStore) { }
    }
}