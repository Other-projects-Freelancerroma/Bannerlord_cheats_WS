using SandBox.GameComponents;
using System;
using TaleWorlds.MountAndBlade;
using TaleWorlds.Core;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;

namespace CrownCheat
{
    public class CrownCheatAgentApplyDamageModel : SandboxAgentApplyDamageModel
    {
        private static bool IsPlayerPartyMember(Agent agent)
        {
            if (agent == null) return false;
            Agent person = agent.IsMount && agent.RiderAgent != null ? agent.RiderAgent : agent;
            if (person == null || person.Origin == null) return false;
            return person.Origin.BattleCombatant == PartyBase.MainParty;
        }

        private static bool IsInvulnerable(Agent agent)
        {
            if (agent == null) return false;

            bool isPlayer = agent == Agent.Main;
            bool isPlayerMount = agent.IsMount && agent.RiderAgent == Agent.Main;

            if (isPlayer) return CheatSettings.Get("Player_Invulnerable");
            if (isPlayerMount) return CheatSettings.Get("Player_MountInvulnerable");
            if (IsPlayerPartyMember(agent)) return CheatSettings.Get("Party_Invulnerable");

            return false;
        }

        public override float ApplyGeneralDamageModifiers(in AttackInformation attackInformation, in AttackCollisionData collisionData, float baseDamage)
        {
            float num = base.ApplyGeneralDamageModifiers(attackInformation, collisionData, baseDamage);

            var attacker = attackInformation.AttackerAgent;
            var victim = attackInformation.VictimAgent;

            if (num > 0f && attacker != null && victim != null)
            {
                if (victim.CurrentMortalityState != Agent.MortalityState.Mortal)
                {
                    return num;
                }

                Agent attackerPerson = attacker.IsMount && attacker.RiderAgent != null ? attacker.RiderAgent : attacker;
                Agent victimPerson = victim.IsMount && victim.RiderAgent != null ? victim.RiderAgent : victim;

                bool isBlocked = collisionData.AttackBlockedWithShield || collisionData.MissileBlockedWithWeapon;
                bool hasCrushThrough = CheatSettings.Get("Player_CrushThrough") && attackerPerson == Agent.Main;

                // Ваншот ГГ
                if (attackerPerson == Agent.Main && CheatSettings.Get("Player_OneHitKill"))
                {
                    if (victimPerson.Team != attackerPerson.Team)
                    {
                        if (!collisionData.IsFallDamage && (!isBlocked || hasCrushThrough))
                        {
                            num = Math.Max(num, Math.Max(victim.Health, victim.HealthLimit) * 4f + 50f);
                        }
                    }
                }

                // Ваншот Отряда
                if (attackerPerson != Agent.Main && IsPlayerPartyMember(attackerPerson) && CheatSettings.Get("Party_OneHitKill"))
                {
                    if (victimPerson.Team != attackerPerson.Team)
                    {
                        if (!collisionData.IsFallDamage && !isBlocked)
                        {
                            num = Math.Max(num, Math.Max(victim.Health, victim.HealthLimit) * 4f + 50f);
                        }
                    }
                }
            }

            if (victim != null && IsInvulnerable(victim))
            {
                return 0f;
            }

            return Math.Min(num, 1000000f);
        }

        public override bool IsDamageIgnored(in AttackInformation attackInformation, in AttackCollisionData collisionData)
        {
            var victim = attackInformation.VictimAgent;
            if (victim != null && IsInvulnerable(victim))
            {
                return true;
            }
            return base.IsDamageIgnored(attackInformation, collisionData);
        }

        public override float CalculateStaggerThresholdDamage(Agent defenderAgent, in Blow blow)
        {
            if (IsInvulnerable(defenderAgent))
            {
                return float.MaxValue;
            }
            return base.CalculateStaggerThresholdDamage(defenderAgent, in blow);
        }

        public override bool DecideAgentShrugOffBlow(Agent victimAgent, in AttackCollisionData collisionData, in Blow blow)
        {
            if (IsInvulnerable(victimAgent))
            {
                return true;
            }
            return base.DecideAgentShrugOffBlow(victimAgent, collisionData, blow);
        }

        public override float CalculateRemainingMomentum(float originalMomentum, in Blow b, in AttackCollisionData collisionData, Agent attacker, Agent victim, in MissionWeapon attackerWeapon, bool isCrushThrough)
        {
            // 1. ЗАЩИТА ОТ ЗАСТРЕВАНИЯ (Бессмертные)
            if (victim != null && IsInvulnerable(victim))
            {
                return originalMomentum;
            }

            // 2. РАССЕЧЕНИЕ (CLEAVE) - ТОЛЬКО ДЛЯ БЛИЖНЕГО БОЯ (Никакого рельсотрона)
            if (attacker == Agent.Main && CheatSettings.Get("Player_Cleave"))
            {
                bool isMelee = attackerWeapon.CurrentUsageItem != null && attackerWeapon.CurrentUsageItem.IsMeleeWeapon;

                if (isMelee)
                {
                    bool isBlocked = collisionData.AttackBlockedWithShield || collisionData.MissileBlockedWithWeapon;
                    bool hasCrushThrough = CheatSettings.Get("Player_CrushThrough");

                    if (!isBlocked || hasCrushThrough)
                    {
                        return originalMomentum;
                    }
                }
            }

            return base.CalculateRemainingMomentum(originalMomentum, in b, in collisionData, attacker, victim, in attackerWeapon, isCrushThrough);
        }

        public override bool DecideCrushedThrough(Agent attackerAgent, Agent defenderAgent, float totalAttackEnergy, Agent.UsageDirection attackDirection, StrikeType strikeType, WeaponComponentData defendItem, bool isPassiveUsage)
        {
            // Пробитие блоков в ближнем бою
            if (attackerAgent == Agent.Main && CheatSettings.Get("Player_CrushThrough"))
            {
                return true;
            }
            return base.DecideCrushedThrough(attackerAgent, defenderAgent, totalAttackEnergy, attackDirection, strikeType, defendItem, isPassiveUsage);
        }
    }
}