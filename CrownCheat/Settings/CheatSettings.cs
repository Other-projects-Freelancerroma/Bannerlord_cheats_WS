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
                    "Party_Invulnerable=false\n" +
                    "Party_OneHitKill=false\n" +
                    "Party_NoDeath=false\n" +
                    "Party_InfiniteAmmo=false\n" +
                    "Party_AutoResolveWin=false\n" +
                    "Party_InfiniteShipAmmo=false\n" +
                    "Party_NoFoodConsumption=false\n" +
                    "Party_EnemiesIgnore=false\n" +
                    "Party_InstantSiegeEngines=false\n" +
                    "Clan_CaravansSafe=false\n" +
                    "Clan_VillagesSafe=false\n"
                );
            }
            LoadSettings();
        }

        public static void LoadSettings()
        {
            BoolSettings.Clear();
            foreach (var line in File.ReadAllLines(ConfigPath))
            {
                var parts = line.Split('=');
                if (parts.Length == 2)
                {
                    BoolSettings[parts[0].Trim()] = bool.Parse(parts[1].Trim());
                }
            }
        }

        public static void SaveSettings()
        {
            var lines = new List<string>();
            foreach (var kvp in BoolSettings)
            {
                lines.Add($"{kvp.Key}={kvp.Value}");
            }
            File.WriteAllLines(ConfigPath, lines);
        }

        public static bool Get(string key) => BoolSettings.TryGetValue(key, out var value) && value;

        public static void Set(string key, bool value)
        {
            // Автоматически добавляем ключ, если его нет в словаре
            BoolSettings[key] = value;
            SaveSettings();
        }
    }
}