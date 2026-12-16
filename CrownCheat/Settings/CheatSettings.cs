using System;
using System.IO;
using System.Collections.Generic;
using TaleWorlds.Library;

namespace CrownCheat
{
    public static class CheatSettings
    {
        private static readonly string ConfigPath = Path.Combine(BasePath.Name, "Modules", "CrownCheat", "CrownCheat_Settings.txt");
        public static Dictionary<string, bool> BoolSettings = new Dictionary<string, bool>();
        public static Dictionary<string, int> IntSettings = new Dictionary<string, int>();

        public static void Initialize()
        {
            if (!File.Exists(ConfigPath))
            {
                File.WriteAllText(ConfigPath,
                    "Player_Invulnerable=false\n" +
                    "Player_MountInvulnerable=false\n" +
                    "Player_OneHitKill=false\n" +
                    "Player_CrushThrough=false\n" +
                    "Player_Cleave=false\n" +
                    "Player_InfiniteAmmo=false\n" +
                    "Player_LootKilledEnemies=false\n" +
                    "Player_StealthMode=false\n" +
                    "Player_NoAging=false\n" +
                    "Player_TargetAge=20\n" +
                    "Smithing_InfiniteStamina=false\n" +
                    "Smithing_NoMaterialCost=false\n" +
                    "Party_Invulnerable=false\n" +
                    "Party_OneHitKill=false\n" +
                    "Party_NoDeath=false\n" +
                    "Party_InfiniteAmmo=false\n" +
                    "Party_InfiniteShipAmmo=false\n" +
                    "Party_NoFoodConsumption=false\n" +
                    "Party_EnemiesIgnore=false\n" +
                    "Party_InstantSiegeEngines=false\n" +
                    "Party_NoEscapeLosses=false\n" +
                    "Party_AllRecruitSlots=false\n" +
                    "Clan_CaravansSafe=false\n" +
                    "Clan_PartiesSafe=false\n" +
                    "Clan_VillagesSafe=false\n" +
                    "Global_AlwaysPersuade=false\n" +
                    "Global_NoRelationLoss=false\n" +
                    "Global_NoCrime=false\n"
                );
            }
            LoadSettings();
        }

        public static void LoadSettings()
        {
            BoolSettings.Clear();
            IntSettings.Clear();
            if (!File.Exists(ConfigPath)) return;

            foreach (var line in File.ReadAllLines(ConfigPath))
            {
                var parts = line.Split('=');
                if (parts.Length == 2)
                {
                    string key = parts[0].Trim();
                    string val = parts[1].Trim();
                    if (bool.TryParse(val, out bool bVal)) BoolSettings[key] = bVal;
                    else if (int.TryParse(val, out int iVal)) IntSettings[key] = iVal;
                }
            }
        }

        public static void SaveSettings()
        {
            var lines = new List<string>();
            foreach (var kvp in BoolSettings) lines.Add($"{kvp.Key}={kvp.Value}");
            foreach (var kvp in IntSettings) lines.Add($"{kvp.Key}={kvp.Value}");
            File.WriteAllLines(ConfigPath, lines);
        }

        public static bool Get(string key) => BoolSettings.TryGetValue(key, out var value) && value;

        public static void Set(string key, bool value)
        {
            BoolSettings[key] = value;
            SaveSettings();
        }

        public static int GetInt(string key, int defaultValue = 0) => IntSettings.TryGetValue(key, out var value) ? value : defaultValue;

        public static void SetInt(string key, int value)
        {
            IntSettings[key] = value;
            SaveSettings();
        }
    }
}