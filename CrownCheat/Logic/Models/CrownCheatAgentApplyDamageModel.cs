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
        // Хелпер: проверяет, принадлежит ли агент (или его лошадь) ЛИЧНО твоему отряду
        private static bool IsPlayerPartyMember(Agent agent)
        {
            if (agent == null) return false;

            Agent person = agent.IsMount && agent.RiderAgent != null ? agent.RiderAgent : agent;
            if (person == null || person.Origin == null) return false;

            return person.Origin.BattleCombatant == PartyBase.MainParty;
        }

        public override float ApplyGeneralDamageModifiers(in AttackInformation attackInformation, in AttackCollisionData collisionData, float baseDamage)
        {
            float num = base.ApplyGeneralDamageModifiers(attackInformation, collisionData, baseDamage);

            var attacker = attackInformation.AttackerAgent;
            var victim = attackInformation.VictimAgent;

            if (num > 0f && attacker != null && victim != null)
            {
                // Определяем реальных участников (на случай верховой атаки)
                Agent attackerPerson = attacker.IsMount && attacker.RiderAgent != null ? attacker.RiderAgent : attacker;
                Agent victimPerson = victim.IsMount && victim.RiderAgent != null ? victim.RiderAgent : victim;

                // --- ЛОГИКА ВАНШОТА ГГ ---
                if (attackerPerson == Agent.Main && CheatSettings.Get("Player_OneHitKill"))
                {
                    if (victimPerson.Team != attackerPerson.Team)
                    {
                        bool isBlocked = collisionData.AttackBlockedWithShield || collisionData.MissileBlockedWithWeapon;
                        bool hasCrushThrough = CheatSettings.Get("Player_CrushThrough");

                        if (!collisionData.IsFallDamage && (!isBlocked || hasCrushThrough))
                        {
                            num = Math.Max(num, Math.Max(victim.Health, victim.HealthLimit) * 4f + 50f);
                        }
                    }
                }
                // --- ЛОГИКА ВАНШОТА ОТРЯДА ---
                else if (IsPlayerPartyMember(attackerPerson) && CheatSettings.Get("Party_OneHitKill"))
                {
                    if (victimPerson.Team != attackerPerson.Team)
                    {
                        // Для отряда НЕТ пробития блоков и рассечения. Только чистый удар.
                        bool isBlocked = collisionData.AttackBlockedWithShield || collisionData.MissileBlockedWithWeapon;

                        if (!collisionData.IsFallDamage && !isBlocked)
                        {
                            num = Math.Max(num, Math.Max(victim.Health, victim.HealthLimit) * 4f + 50f);
                        }
                    }
                }
            }

            // ЛОГИКА БЕССМЕРТИЯ (ГГ И ОТРЯД)
            if (victim != null)
            {
                if (victim == Agent.Main && CheatSettings.Get("Player_Invulnerable")) return 0f;
                if (victim.IsMount && victim.RiderAgent == Agent.Main && CheatSettings.Get("Player_MountInvulnerable")) return 0f;

                if (CheatSettings.Get("Party_Invulnerable") && IsPlayerPartyMember(victim)) return 0f;
            }

            return Math.Min(num, 1000000f);
        }

        public override float CalculateShieldDamage(in AttackInformation attackInformation, float baseDamage)
        {
            return base.CalculateShieldDamage(attackInformation, baseDamage);
        }

        public override float CalculateRemainingMomentum(float originalMomentum, in Blow b, in AttackCollisionData collisionData, Agent attacker, Agent victim, in MissionWeapon attackerWeapon, bool isCrushThrough)
        {
            // Рассечение только для ГГ
            if (attacker == Agent.Main && CheatSettings.Get("Player_Cleave"))
            {
                bool isBlocked = collisionData.AttackBlockedWithShield || collisionData.MissileBlockedWithWeapon;
                bool hasCrushThrough = CheatSettings.Get("Player_CrushThrough");

                if (!isBlocked || hasCrushThrough)
                {
                    return originalMomentum;
                }
            }
            return base.CalculateRemainingMomentum(originalMomentum, in b, in collisionData, attacker, victim, in attackerWeapon, isCrushThrough);
        }

        public override bool IsDamageIgnored(in AttackInformation attackInformation, in AttackCollisionData collisionData)
        {
            var victim = attackInformation.VictimAgent;
            if (victim != null)
            {
                if (victim == Agent.Main && CheatSettings.Get("Player_Invulnerable")) return true;
                if (victim.IsMount && victim.RiderAgent == Agent.Main && CheatSettings.Get("Player_MountInvulnerable")) return true;

                if (CheatSettings.Get("Party_Invulnerable") && IsPlayerPartyMember(victim)) return true;
            }
            return base.IsDamageIgnored(attackInformation, collisionData);
        }

        public override float CalculateStaggerThresholdDamage(Agent defenderAgent, in Blow blow)
        {
            if (defenderAgent == Agent.Main && CheatSettings.Get("Player_Invulnerable")) return float.MaxValue;
            if (defenderAgent.IsMount && defenderAgent.RiderAgent == Agent.Main && CheatSettings.Get("Player_MountInvulnerable")) return float.MaxValue;

            if (CheatSettings.Get("Party_Invulnerable") && IsPlayerPartyMember(defenderAgent)) return float.MaxValue;

            return base.CalculateStaggerThresholdDamage(defenderAgent, in blow);
        }

        public override bool DecideAgentShrugOffBlow(Agent victimAgent, in AttackCollisionData collisionData, in Blow blow)
        {
            if (victimAgent == Agent.Main && CheatSettings.Get("Player_Invulnerable")) return true;
            if (victimAgent.IsMount && victimAgent.RiderAgent == Agent.Main && CheatSettings.Get("Player_MountInvulnerable")) return true;

            if (CheatSettings.Get("Party_Invulnerable") && IsPlayerPartyMember(victimAgent)) return true;

            return base.DecideAgentShrugOffBlow(victimAgent, collisionData, blow);
        }

        // Пробитие блоков только для ГГ
        public override bool DecideCrushedThrough(Agent attackerAgent, Agent defenderAgent, float totalAttackEnergy, Agent.UsageDirection attackDirection, StrikeType strikeType, WeaponComponentData defendItem, bool isPassiveUsage)
        {
            if (attackerAgent == Agent.Main && CheatSettings.Get("Player_CrushThrough")) return true;
            return base.DecideCrushedThrough(attackerAgent, defenderAgent, totalAttackEnergy, attackDirection, strikeType, defendItem, isPassiveUsage);
        }

        // Пробитие щитов стрелами только для ГГ
        public override void DecideMissileWeaponFlags(Agent attackerAgent, in MissionWeapon missileWeapon, ref WeaponFlags missileWeaponFlags)
        {
            if (attackerAgent == Agent.Main && CheatSettings.Get("Player_CrushThrough"))
            {
                missileWeaponFlags |= WeaponFlags.CanPenetrateShield;
            }
            base.DecideMissileWeaponFlags(attackerAgent, missileWeapon, ref missileWeaponFlags);
        }
    }
}