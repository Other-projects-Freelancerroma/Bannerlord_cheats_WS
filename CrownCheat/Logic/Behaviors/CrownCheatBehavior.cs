using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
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

        // Заморозка используется только для караванов и отрядов клана (как было)
        private readonly Dictionary<MobileParty, float> _frozenPartyTimers = new Dictionary<MobileParty, float>();
        private List<MobileParty> _frozenParties = new List<MobileParty>();

        public override void RegisterEvents()
        {
            CampaignEvents.OnCollectLootsItemsEvent.AddNonSerializedListener(this, OnCollectLootItems);
            CampaignEvents.TickEvent.AddNonSerializedListener(this, OnTick);
            CampaignEvents.DailyTickEvent.AddNonSerializedListener(this, OnDailyTick);
            CampaignEvents.HeroRelationChanged.AddNonSerializedListener(this, OnHeroRelationChanged);
            CampaignEvents.CrimeRatingChanged.AddNonSerializedListener(this, OnCrimeRatingChanged);
        }

        private void OnHeroRelationChanged(Hero hero, Hero other, int change, bool showNotification, ChangeRelationAction.ChangeRelationDetail detail, Hero originalHero, Hero originalOther)
        {
            if (!CheatSettings.Get("Global_NoRelationLoss") || change >= 0 || hero == null || other == null)
            {
                return;
            }

            if (hero != Hero.MainHero && other != Hero.MainHero)
            {
                return;
            }

            hero.SetPersonalRelation(other, CharacterRelationManager.GetHeroRelation(hero, other) - change);
        }

        private void OnCrimeRatingChanged(IFaction faction, float delta)
        {
            if (!CheatSettings.Get("Global_NoCrime") || delta <= 0f || faction == null)
            {
                return;
            }

            faction.MainHeroCrimeRating = Math.Max(0f, faction.MainHeroCrimeRating - delta);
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
            UpdateFrozenParties(dt);

            // 1. ГГ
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

            // 2. Караваны, отряды клана и деревни (раз в секунду)
            _protectionTimer += dt;
            if (_protectionTimer >= 1.0f || !_initialized)
            {
                _protectionTimer = 0f;
                _initialized = true;
                UpdateCaravansProtection();
                UpdateClanPartiesProtection();
                UpdateVillagesProtection();
            }
        }

        private void UpdateFrozenParties(float dt)
        {
            if (_frozenPartyTimers.Count == 0) return;

            var keys = _frozenPartyTimers.Keys.ToList();
            foreach (MobileParty party in keys)
            {
                _frozenPartyTimers[party] -= dt;
                if (_frozenPartyTimers[party] <= 0f)
                {
                    if (party != null && party.IsActive && party.Ai != null)
                    {
                        party.Ai.SetDoNotMakeNewDecisions(false);
                    }
                    _frozenPartyTimers.Remove(party);
                    _frozenParties.Remove(party);
                }
            }
        }

        private void FreezeChasingParty(MobileParty enemy)
        {
            if (enemy == null || !enemy.IsActive || enemy.Ai == null) return;
            if (enemy.ActualClan == Clan.PlayerClan) return;

            enemy.SetMoveModeHold();
            enemy.Ai.SetDoNotMakeNewDecisions(true);

            _frozenPartyTimers[enemy] = 2.0f;
            if (!_frozenParties.Contains(enemy))
            {
                _frozenParties.Add(enemy);
            }
        }

        private bool IsTargetingProtectedParty(MobileParty party, HashSet<MobileParty> protectedParties)
        {
            if (party == null || protectedParties.Count == 0) return false;

            if (party.TargetParty != null && protectedParties.Contains(party.TargetParty))
                return true;

            if (party.ShortTermTargetParty != null && protectedParties.Contains(party.ShortTermTargetParty))
                return true;

            return false;
        }

        private void UpdateCaravansProtection()
        {
            bool shouldProtect = CheatSettings.Get("Clan_CaravansSafe");
            if (Campaign.Current == null || Hero.MainHero == null) return;

            if (!shouldProtect && !_wasCaravansProtected)
                return;

            var protectedCaravans = new HashSet<MobileParty>();

            foreach (MobileParty caravan in MobileParty.AllCaravanParties)
            {
                if (caravan != null && caravan.Owner == Hero.MainHero)
                {
                    if (shouldProtect)
                    {
                        caravan.IgnoreByOtherPartiesTill(CampaignTime.Never);
                        if (caravan.IsActive)
                        {
                            protectedCaravans.Add(caravan);
                        }
                    }
                    else
                    {
                        caravan.IgnoreByOtherPartiesTill(CampaignTime.Now);
                    }
                }
            }

            if (shouldProtect && protectedCaravans.Count > 0 && Clan.PlayerClan != null)
            {
                foreach (MobileParty party in MobileParty.All)
                {
                    if (party == null || !party.IsActive) continue;
                    if (party.ActualClan == Clan.PlayerClan) continue;

                    if (IsTargetingProtectedParty(party, protectedCaravans))
                    {
                        FreezeChasingParty(party);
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

            var protectedClanParties = new HashSet<MobileParty>();

            foreach (MobileParty party in MobileParty.All)
            {
                if (party == null || party == MobileParty.MainParty) continue;
                if (party.ActualClan != Clan.PlayerClan) continue;
                if (party.IsCaravan || party.IsVillager) continue;

                if (shouldProtect)
                {
                    party.IgnoreByOtherPartiesTill(CampaignTime.Never);
                    if (party.IsActive)
                    {
                        protectedClanParties.Add(party);
                    }
                }
                else
                {
                    party.IgnoreByOtherPartiesTill(CampaignTime.Now);
                }
            }

            if (shouldProtect && protectedClanParties.Count > 0)
            {
                foreach (MobileParty party in MobileParty.All)
                {
                    if (party == null || !party.IsActive) continue;
                    if (party.ActualClan == Clan.PlayerClan) continue;

                    if (IsTargetingProtectedParty(party, protectedClanParties))
                    {
                        FreezeChasingParty(party);
                    }
                }
            }

            _wasClanPartiesProtected = shouldProtect;
        }

        // --- ЛОГИКА ДЕРЕВЕНЬ (отдельная, без заморозки) ---

        private void UpdateVillagesProtection()
        {
            if (!CheatSettings.Get("Clan_VillagesSafe")) return;
            if (Campaign.Current == null || Clan.PlayerClan == null) return;

            var protectedNormalVillages = new HashSet<Settlement>();
            foreach (Settlement settlement in Settlement.All)
            {
                if (settlement == null || !settlement.IsVillage) continue;
                if (settlement.OwnerClan != Clan.PlayerClan) continue;
                if (settlement.Village == null) continue;

                // Уже идущий набег не трогаем
                if (settlement.Village.VillageState == Village.VillageStates.Normal)
                {
                    protectedNormalVillages.Add(settlement);
                }
            }

            if (protectedNormalVillages.Count == 0) return;

            foreach (MobileParty party in MobileParty.All)
            {
                if (party == null || !party.IsActive) continue;
                if (party.ActualClan == Clan.PlayerClan) continue;
                if (IsNavalOrPiratePartyForVillage(party)) continue;
                if (!IsEnemyOrBanditForVillage(party)) continue;

                if (!IsRaidingNormalProtectedVillage(party, protectedNormalVillages)) continue;

                if (party.Army != null)
                {
                    if (party.Army.LeaderParty == party)
                    {
                        party.SetMoveModeHold();
                        ClearArmyAiBehaviorObject(party.Army);
                    }
                    else if (party.ShortTermBehavior == AiBehavior.RaidSettlement)
                    {
                        // Участник армии, временно отделившийся на грабёж
                        party.SetMoveModeHold();
                    }
                }
                else
                {
                    party.SetMoveModeHold();
                }
            }
        }

        private static bool IsRaidingNormalProtectedVillage(MobileParty party, HashSet<Settlement> protectedNormalVillages)
        {
            if (party == null || protectedNormalVillages.Count == 0) return false;

            Settlement shortTarget = party.ShortTermTargetSettlement;
            if (shortTarget != null && protectedNormalVillages.Contains(shortTarget))
            {
                if (party.ShortTermBehavior == AiBehavior.RaidSettlement || party.DefaultBehavior == AiBehavior.RaidSettlement)
                    return true;
            }

            Settlement target = party.TargetSettlement;
            if (target != null && protectedNormalVillages.Contains(target))
            {
                if (party.DefaultBehavior == AiBehavior.RaidSettlement || party.ShortTermBehavior == AiBehavior.RaidSettlement)
                    return true;
            }

            return false;
        }

        private static bool IsEnemyOrBanditForVillage(MobileParty party)
        {
            if (party == null || party.MapFaction == null || Clan.PlayerClan == null)
                return false;

            if (party.MapFaction.IsBanditFaction || (party.ActualClan != null && party.ActualClan.IsBanditFaction))
                return true;

            return FactionManager.IsAtWarAgainstFaction(party.MapFaction, Clan.PlayerClan.MapFaction);
        }

        private static bool IsNavalOrPiratePartyForVillage(MobileParty party)
        {
            if (party == null) return false;

            var type = party.GetType();
            string[] propNames = { "IsCurrentlyAtSea", "IsNaval", "IsInWater", "IsAtSea", "IsOnWater", "IsNavalParty" };
            foreach (string name in propNames)
            {
                var prop = type.GetProperty(name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                if (prop != null && prop.PropertyType == typeof(bool))
                {
                    try
                    {
                        if ((bool)prop.GetValue(party)) return true;
                    }
                    catch { }
                }

                var field = type.GetField(name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                if (field != null && field.FieldType == typeof(bool))
                {
                    try
                    {
                        if ((bool)field.GetValue(party)) return true;
                    }
                    catch { }
                }
            }

            if (party.ActualClan != null && !string.IsNullOrEmpty(party.ActualClan.StringId))
            {
                string id = party.ActualClan.StringId.ToLowerInvariant();
                if (id.Contains("pirate") || id.Contains("sea_raider") || id.Contains("naval"))
                    return true;
            }

            return false;
        }

        private static void ClearArmyAiBehaviorObject(Army army)
        {
            if (army == null) return;
            try
            {
                var prop = typeof(Army).GetProperty("AiBehaviorObject", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                if (prop != null && prop.CanWrite)
                {
                    prop.SetValue(army, null);
                }
            }
            catch { }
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

        public override void SyncData(IDataStore dataStore)
        {
            dataStore.SyncData("_frozenParties", ref _frozenParties);
            if (_frozenParties == null)
                _frozenParties = new List<MobileParty>();

            if (dataStore.IsLoading)
            {
                _frozenPartyTimers.Clear();
                foreach (MobileParty party in _frozenParties)
                {
                    if (party != null && party.IsActive && party.Ai != null)
                    {
                        _frozenPartyTimers[party] = 2.0f;
                    }
                }
            }
        }
    }
}