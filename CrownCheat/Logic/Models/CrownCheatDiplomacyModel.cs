
using System;
using System.Diagnostics;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;

namespace CrownCheat
{
    public class CrownCheatDiplomacyModel
        : DefaultDiplomacyModel
    {
        public const string SettingKey =
            "Kingdom_InfiniteInfluence";

        // Проверка клана игрока.
        private static bool IsFreeAction(Clan clan)
        {
            return CheatSettings.Get(SettingKey) &&
                   clan != null &&
                   Clan.PlayerClan != null &&
                   clan == Clan.PlayerClan;
        }

        // Проверка контекста для методов,
        // которые не принимают клан или отряд.
        public static bool IsKingdomAction()
        {
            if (!CheatSettings.Get(SettingKey))
                return false;

            if (Campaign.Current == null)
                return false;

            if (Clan.PlayerClan == null ||
                Clan.PlayerClan.Kingdom == null)
                return false;

            StackFrame[] frames =
                new StackTrace(false).GetFrames();

            if (frames == null)
                return false;

            foreach (StackFrame frame in frames)
            {
                Type type =
                    frame.GetMethod()?.DeclaringType;

                string typeNamespace = type?.Namespace;

                if (string.IsNullOrEmpty(typeNamespace))
                    continue;

                if (typeNamespace.StartsWith(
                    "TaleWorlds.CampaignSystem.ViewModelCollection.KingdomManagement",
                    StringComparison.Ordinal))
                {
                    return true;
                }

                if (typeNamespace.StartsWith(
                    "TaleWorlds.CampaignSystem.ViewModelCollection.ArmyManagement",
                    StringComparison.Ordinal))
                {
                    return true;
                }
            }

            return false;
        }

        // Предложение мира.
        public override int GetInfluenceCostOfProposingPeace(
            Clan clan)
        {
            if (IsFreeAction(clan))
                return 0;

            return base.GetInfluenceCostOfProposingPeace(clan);
        }

        // Предложение войны.
        public override int GetInfluenceCostOfProposingWar(
            Clan clan)
        {
            if (IsFreeAction(clan))
                return 0;

            return base.GetInfluenceCostOfProposingWar(clan);
        }

        // Аннексия владений.
        public override int GetInfluenceCostOfAnnexation(
            Clan clan)
        {
            if (IsFreeAction(clan))
                return 0;

            return base.GetInfluenceCostOfAnnexation(clan);
        }

        // Предложение и отмена законов.
        public override int
            GetInfluenceCostOfPolicyProposalAndDisavowal(
                Clan clan)
        {
            if (IsFreeAction(clan))
                return 0;

            return base
                .GetInfluenceCostOfPolicyProposalAndDisavowal(
                    clan);
        }

        // Исключение клана.
        public override int GetInfluenceCostOfExpellingClan(
            Clan clan)
        {
            if (IsFreeAction(clan))
                return 0;

            return base.GetInfluenceCostOfExpellingClan(clan);
        }

        // Поддержка клана.
        public override int GetInfluenceCostOfSupportingClan()
        {
            if (IsKingdomAction())
                return 0;

            return base.GetInfluenceCostOfSupportingClan();
        }

        // Сохраняем ванильную награду
        // влиянием для поддерживаемого клана.
        public override int GetInfluenceValueOfSupportingClan()
        {
            if (IsKingdomAction())
            {
                return base.GetInfluenceCostOfSupportingClan()
                       / 4;
            }

            return base.GetInfluenceValueOfSupportingClan();
        }

        // Смена командующего армией.
        public override int
            GetInfluenceCostOfChangingLeaderOfArmy()
        {
            if (IsKingdomAction())
                return 0;

            return base
                .GetInfluenceCostOfChangingLeaderOfArmy();
        }

        // Роспуск армии.
        public override int GetInfluenceCostOfDisbandingArmy()
        {
            if (IsKingdomAction())
                return 0;

            return base.GetInfluenceCostOfDisbandingArmy();
        }

        // Покидание армии.
        public override int GetInfluenceCostOfAbandoningArmy()
        {
            if (IsKingdomAction())
                return 0;

            return base.GetInfluenceCostOfAbandoningArmy();
        }
    }
}
