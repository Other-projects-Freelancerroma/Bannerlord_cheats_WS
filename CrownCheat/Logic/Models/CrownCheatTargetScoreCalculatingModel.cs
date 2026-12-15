using System.Reflection;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;

namespace CrownCheat
{
    public class CrownCheatTargetScoreCalculatingModel : DefaultTargetScoreCalculatingModel
    {
        public override float GetTargetScoreForFaction(Settlement targetSettlement, Army.ArmyTypes missionType, MobileParty mobileParty, float ourStrength)
        {
            float baseScore = base.GetTargetScoreForFaction(targetSettlement, missionType, mobileParty, ourStrength);

            if (!CheatSettings.Get("Clan_VillagesSafe"))
                return baseScore;

            if (targetSettlement == null || !targetSettlement.IsVillage || targetSettlement.OwnerClan != Clan.PlayerClan)
                return baseScore;

            // Уже начатый набег не перебиваем
            if (targetSettlement.Village == null || targetSettlement.Village.VillageState != Village.VillageStates.Normal)
                return baseScore;

            // Своих и союзников не штрафуем
            if (mobileParty == null || mobileParty.ActualClan == Clan.PlayerClan)
                return baseScore;

            // Морских налетчиков/пиратов не трогаем
            if (IsNavalOrPirateParty(mobileParty))
                return baseScore;

            // Только враги и бандиты
            if (!IsEnemyOrBanditForVillage(mobileParty))
                return baseScore;

            // Цель для набега на нашу деревню — плохая идея
            return 0f;
        }

        private static bool IsEnemyOrBanditForVillage(MobileParty party)
        {
            if (party == null || party.MapFaction == null || Clan.PlayerClan == null)
                return false;

            if (party.MapFaction.IsBanditFaction || (party.ActualClan != null && party.ActualClan.IsBanditFaction))
                return true;

            return FactionManager.IsAtWarAgainstFaction(party.MapFaction, Clan.PlayerClan.MapFaction);
        }

        private static bool IsNavalOrPirateParty(MobileParty party)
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
    }
}