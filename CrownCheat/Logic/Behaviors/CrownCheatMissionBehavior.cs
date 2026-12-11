using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace CrownCheat
{
    public class CrownCheatMissionBehavior : MissionBehavior
    {
        public override MissionBehaviorType BehaviorType => MissionBehaviorType.Other;

        public static readonly List<KeyValuePair<MapEvent, EquipmentElement>> KeptGear = new List<KeyValuePair<MapEvent, EquipmentElement>>();

        private readonly Dictionary<Agent, object> _alarmGroups = new Dictionary<Agent, object>();
        private float _alarmScanTimer = 1f;
        private static bool _alarmLookedUp = false;

        private static MethodInfo _getCampaignComponent;
        private static PropertyInfo _agentNavigator;
        private static MethodInfo _getAlarmedGroup;
        private static MethodInfo _resetAlarmFactor;

        // Хелпер для проверки принадлежности к отряду
        private bool IsPlayerPartyMember(Agent agent)
        {
            if (agent == null) return false;
            Agent person = agent.IsMount && agent.RiderAgent != null ? agent.RiderAgent : agent;
            if (person == null || person.Origin == null) return false;
            return person.Origin.BattleCombatant == PartyBase.MainParty;
        }

        public override void OnMissionTick(float dt)
        {
            base.OnMissionTick(dt);

            var mainAgent = Agent.Main;
            if (mainAgent == null || !mainAgent.IsActive()) return;

            // --- БЕССМЕРТИЕ ГГ ---
            if (CheatSettings.Get("Player_Invulnerable"))
            {
                if (mainAgent.Health < mainAgent.HealthLimit) mainAgent.Health = mainAgent.HealthLimit;
                var equipment = mainAgent.Equipment;
                if (equipment != null)
                {
                    for (EquipmentIndex i = EquipmentIndex.Weapon0; i <= EquipmentIndex.ExtraWeaponSlot; i++)
                    {
                        MissionWeapon weapon = equipment[i];
                        if (weapon.IsShield() && weapon.HitPoints < weapon.ModifiedMaxHitPoints)
                            equipment.SetHitPointsOfSlot(i, weapon.ModifiedMaxHitPoints, true);
                    }
                }
                if (mainAgent.CurrentMortalityState != Agent.MortalityState.Invulnerable)
                    mainAgent.SetMortalityState(Agent.MortalityState.Invulnerable);
            }
            else
            {
                if (mainAgent.CurrentMortalityState != Agent.MortalityState.Mortal)
                    mainAgent.SetMortalityState(Agent.MortalityState.Mortal);
            }

            // --- НЕУЯЗВИМЫЙ КОНЬ ГГ ---
            if (CheatSettings.Get("Player_MountInvulnerable") && mainAgent.MountAgent != null)
            {
                if (mainAgent.MountAgent.Health < mainAgent.MountAgent.HealthLimit)
                    mainAgent.MountAgent.Health = mainAgent.MountAgent.HealthLimit;
                if (mainAgent.MountAgent.CurrentMortalityState != Agent.MortalityState.Invulnerable)
                    mainAgent.MountAgent.SetMortalityState(Agent.MortalityState.Invulnerable);
            }
            else if (mainAgent.MountAgent != null)
            {
                if (mainAgent.MountAgent.CurrentMortalityState != Agent.MortalityState.Mortal)
                    mainAgent.MountAgent.SetMortalityState(Agent.MortalityState.Mortal);
            }

            // --- НЕУЯЗВИМЫЙ ОТРЯД ---
            if (CheatSettings.Get("Party_Invulnerable"))
            {
                foreach (Agent agent in base.Mission.Agents)
                {
                    if (agent != null && agent.IsActive() && IsPlayerPartyMember(agent))
                    {
                        // Лечим
                        if (agent.Health < agent.HealthLimit)
                            agent.Health = agent.HealthLimit;

                        // Восстанавливаем щиты у бойцов (если есть)
                        if (agent.IsHuman && agent.Equipment != null)
                        {
                            for (EquipmentIndex i = EquipmentIndex.Weapon0; i <= EquipmentIndex.ExtraWeaponSlot; i++)
                            {
                                MissionWeapon weapon = agent.Equipment[i];
                                if (weapon.IsShield() && weapon.HitPoints < weapon.ModifiedMaxHitPoints)
                                    agent.Equipment.SetHitPointsOfSlot(i, weapon.ModifiedMaxHitPoints, true);
                            }
                        }

                        // Ставим неуязвимость
                        if (agent.CurrentMortalityState != Agent.MortalityState.Invulnerable)
                            agent.SetMortalityState(Agent.MortalityState.Invulnerable);
                    }
                }
            }
            else
            {
                // Возвращаем смертность, если чит выключен
                foreach (Agent agent in base.Mission.Agents)
                {
                    if (agent != null && agent.IsActive() && IsPlayerPartyMember(agent))
                    {
                        if (agent.CurrentMortalityState != Agent.MortalityState.Mortal)
                            agent.SetMortalityState(Agent.MortalityState.Mortal);
                    }
                }
            }

            // --- ПАТРОНЫ ---
            if (CheatSettings.Get("Player_InfiniteAmmo"))
            {
                RefillAmmo(mainAgent);
            }

            // --- СТЕЛС ---
            if (CheatSettings.Get("Player_StealthMode") && Campaign.Current != null)
            {
                try
                {
                    CalmGuards(dt);
                }
                catch (Exception ex)
                {
                    InformationManager.DisplayMessage(new InformationMessage("Stealth Error: " + ex.Message, Colors.Red));
                    CheatSettings.Set("Player_StealthMode", false);
                }
            }
        }

        // ... (Методы CalmGuards, AlarmGroupOf, FindAlarmCode, OnAgentRemoved, RefillAmmo остаются без изменений из предыдущего кода) ...

        private void CalmGuards(float dt)
        {
            if (!FindAlarmCode()) return;
            _alarmScanTimer += dt;
            if (_alarmScanTimer >= 1f)
            {
                _alarmScanTimer = 0f;
                foreach (Agent agent in base.Mission.Agents)
                {
                    if (agent.IsHuman && agent.IsAIControlled && !_alarmGroups.ContainsKey(agent))
                    {
                        object obj = AlarmGroupOf(agent);
                        if (obj != null) _alarmGroups[agent] = obj;
                    }
                }
            }
            foreach (var keyValuePair in _alarmGroups)
            {
                if (keyValuePair.Key.IsActive() && !keyValuePair.Key.IsAlarmed())
                    _resetAlarmFactor.Invoke(keyValuePair.Value, null);
            }
        }

        private static object AlarmGroupOf(Agent agent)
        {
            if (!FindAlarmCode()) return null;
            try
            {
                object component = _getCampaignComponent.Invoke(agent, null);
                object navigator = component == null ? null : _agentNavigator.GetValue(component);
                if (navigator != null) return _getAlarmedGroup.Invoke(navigator, null);
            }
            catch { }
            return null;
        }

        private static bool FindAlarmCode()
        {
            if (_alarmLookedUp) return _resetAlarmFactor != null;
            _alarmLookedUp = true;
            try
            {
                Assembly assembly = AppDomain.CurrentDomain.GetAssemblies().FirstOrDefault(a => a.GetName().Name == "SandBox");
                Type type = (assembly != null) ? assembly.GetType("SandBox.CampaignAgentComponent") : null;
                Type type2 = (assembly != null) ? assembly.GetType("SandBox.Missions.AgentBehaviors.AlarmedBehaviorGroup") : null;
                _agentNavigator = (type != null) ? type.GetProperty("AgentNavigator") : null;
                MethodInfo methodInfo = _agentNavigator?.PropertyType.GetMethods().FirstOrDefault(m => m.Name == "GetBehaviorGroup" && m.IsGenericMethodDefinition && m.GetParameters().Length == 0);
                MethodInfo methodInfo2 = typeof(Agent).GetMethods().FirstOrDefault(m => m.Name == "GetComponent" && m.IsGenericMethodDefinition && m.GetParameters().Length == 0);
                if (methodInfo != null && methodInfo2 != null)
                {
                    _getAlarmedGroup = methodInfo.MakeGenericMethod(new Type[] { type2 });
                    _getCampaignComponent = methodInfo2.MakeGenericMethod(new Type[] { type });
                    _resetAlarmFactor = type2.GetMethod("ResetAlarmFactor", Type.EmptyTypes);
                }
            }
            catch (Exception) { }
            return _resetAlarmFactor != null;
        }

        public override void OnAgentRemoved(Agent affectedAgent, Agent affectorAgent, AgentState agentState, KillingBlow blow)
        {
            base.OnAgentRemoved(affectedAgent, affectorAgent, agentState, blow);
            if (!CheatSettings.Get("Player_LootKilledEnemies") || affectedAgent == null || affectorAgent == null || !affectedAgent.IsHuman) return;
            if (agentState != AgentState.Killed && agentState != AgentState.Unconscious) return;
            var mainAgent = Agent.Main;
            if (mainAgent == null || (affectorAgent != mainAgent && affectorAgent != mainAgent.MountAgent) || !affectedAgent.IsEnemyOf(mainAgent)) return;
            MapEvent mapEvent = MobileParty.MainParty?.MapEvent;
            if (mapEvent == null || affectedAgent.SpawnEquipment == null) return;
            for (EquipmentIndex equipmentIndex = 0; equipmentIndex < (EquipmentIndex)12; equipmentIndex++)
            {
                EquipmentElement value = affectedAgent.SpawnEquipment[equipmentIndex];
                if (!value.IsEmpty && !value.IsQuestItem && !value.Item.NotMerchandise && !value.Item.IsBannerItem)
                {
                    KeptGear.Add(new KeyValuePair<MapEvent, EquipmentElement>(mapEvent, value));
                }
            }
        }

        private void RefillAmmo(Agent agent)
        {
            if (agent.Equipment == null) return;
            for (int i = 0; i < 5; i++)
            {
                EquipmentIndex equipmentIndex = (EquipmentIndex)i;
                MissionWeapon missionWeapon = agent.Equipment[equipmentIndex];
                if (!missionWeapon.IsEmpty && missionWeapon.IsAnyConsumable() && missionWeapon.Amount < missionWeapon.ModifiedMaxAmount)
                {
                    agent.SetWeaponAmountInSlot(equipmentIndex, missionWeapon.ModifiedMaxAmount, false);
                }
            }
        }
    }
}