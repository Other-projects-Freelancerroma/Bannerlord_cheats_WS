using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace CrownCheat
{
    public class CrownCheatBehavior : CampaignBehaviorBase
    {
        private bool _wasEnemiesIgnored = false;
        private float _caravanProtectionTimer = 0f; // Таймер для проверки караванов

        public override void RegisterEvents()
        {
            CampaignEvents.OnCollectLootsItemsEvent.AddNonSerializedListener(this, OnCollectLootItems);
            CampaignEvents.TickEvent.AddNonSerializedListener(this, OnTick);
            CampaignEvents.DailyTickEvent.AddNonSerializedListener(this, OnDailyTick);
        }

        private void OnDailyTick()
        {
            // Логика возраста главного героя
            if (CheatSettings.Get("Player_NoAging") && Hero.MainHero != null)
            {
                int targetAge = CheatSettings.GetInt("Player_TargetAge", 20);
                if ((int)Hero.MainHero.Age != targetAge)
                {
                    Hero.MainHero.SetBirthDay(CampaignTime.Now - CampaignTime.Years(targetAge));
                }
            }
        }

        private void OnTick(float dt)
        {
            // 1. Логика игнорирования врагов для отряда ГГ
            bool shouldIgnore = CheatSettings.Get("Party_EnemiesIgnore");
            if (shouldIgnore != _wasEnemiesIgnored)
            {
                _wasEnemiesIgnored = shouldIgnore;
                if (MobileParty.MainParty != null)
                {
                    if (shouldIgnore)
                    {
                        MobileParty.MainParty.IgnoreByOtherPartiesTill(CampaignTime.Never);
                        InformationManager.DisplayMessage(new InformationMessage("Враги больше не обращают на вас внимания!", Colors.Green));
                    }
                    else
                    {
                        MobileParty.MainParty.IgnoreByOtherPartiesTill(CampaignTime.Now);
                        InformationManager.DisplayMessage(new InformationMessage("Враги снова видят ваш отряд.", Colors.Red));
                    }
                }
            }

            // 2. Логика защиты караванов (проверяем раз в секунду)
            _caravanProtectionTimer += dt;
            if (_caravanProtectionTimer >= 1.0f)
            {
                _caravanProtectionTimer = 0f;
                UpdateCaravansProtection();
            }
        }

        private void UpdateCaravansProtection()
        {
            bool shouldProtect = CheatSettings.Get("Clan_CaravansSafe");

            // Проверка, что мы находимся в кампании
            if (Campaign.Current == null || Hero.MainHero == null) return;

            // Перебираем все караваны в мире
            foreach (MobileParty caravan in MobileParty.AllCaravanParties)
            {
                // Если караван не null и его владелец - наш ГГ
                if (caravan != null && caravan.Owner == Hero.MainHero)
                {
                    if (shouldProtect)
                    {
                        // Включаем игнорирование для каравана
                        caravan.IgnoreByOtherPartiesTill(CampaignTime.Never);
                    }
                    else
                    {
                        // Снимаем игнорирование с каравана
                        caravan.IgnoreByOtherPartiesTill(CampaignTime.Now);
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