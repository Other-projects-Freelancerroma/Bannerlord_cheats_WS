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
        private bool _wasCaravansProtected = false;
        private bool _wasClanPartiesProtected = false;
        private bool _initialized = false;

        private float _protectionTimer = 0f;

        public override void RegisterEvents()
        {
            CampaignEvents.OnCollectLootsItemsEvent.AddNonSerializedListener(this, OnCollectLootItems);
            CampaignEvents.TickEvent.AddNonSerializedListener(this, OnTick);
            CampaignEvents.DailyTickEvent.AddNonSerializedListener(this, OnDailyTick);
        }

        private void OnDailyTick()
        {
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
            // 1. Логика игнорирования врагов для отряда ГГ (только MainParty)
            bool shouldIgnoreMain = CheatSettings.Get("Party_EnemiesIgnore");
            if (shouldIgnoreMain != _wasEnemiesIgnored)
            {
                _wasEnemiesIgnored = shouldIgnoreMain;
                if (MobileParty.MainParty != null)
                {
                    if (shouldIgnoreMain)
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

            // 2. Логика защиты караванов и отрядов клана (раз в секунду)
            _protectionTimer += dt;
            if (_protectionTimer >= 1.0f || !_initialized)
            {
                _protectionTimer = 0f;
                _initialized = true;
                UpdateCaravansProtection();
                UpdateClanPartiesProtection();
            }
        }

        private void UpdateCaravansProtection()
        {
            bool shouldProtect = CheatSettings.Get("Clan_CaravansSafe");
            if (Campaign.Current == null || Hero.MainHero == null) return;

            if (!shouldProtect && !_wasCaravansProtected)
                return;

            foreach (MobileParty caravan in MobileParty.AllCaravanParties)
            {
                if (caravan != null && caravan.Owner == Hero.MainHero)
                {
                    if (shouldProtect)
                    {
                        caravan.IgnoreByOtherPartiesTill(CampaignTime.Never);
                    }
                    else
                    {
                        caravan.IgnoreByOtherPartiesTill(CampaignTime.Now);
                    }
                }
            }

            _wasCaravansProtected = shouldProtect;
        }

        private void UpdateClanPartiesProtection()
        {
            bool shouldProtect = CheatSettings.Get("Clan_PartiesSafe");
            if (Campaign.Current == null || Hero.MainHero == null || Clan.PlayerClan == null) return;

            if (!shouldProtect && !_wasClanPartiesProtected)
                return;

            foreach (MobileParty party in MobileParty.All)
            {
                if (party == null || party == MobileParty.MainParty) continue;
                if (party.ActualClan != Clan.PlayerClan) continue;
                if (party.IsCaravan || party.IsVillager) continue;

                if (shouldProtect)
                {
                    party.IgnoreByOtherPartiesTill(CampaignTime.Never);
                }
                else
                {
                    party.IgnoreByOtherPartiesTill(CampaignTime.Now);
                }
            }

            _wasClanPartiesProtected = shouldProtect;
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