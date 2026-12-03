using System;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace MagazineAmmoInfo
{
    [BepInPlugin(PluginGuid, PluginName, PluginVersion)]
    public sealed class Plugin : BaseUnityPlugin
    {
        public const string PluginGuid = "com.spt.magazineammoinfo";
        public const string PluginName = "Magazine Ammo Info";
        public const string PluginVersion = "0.2.0";

        internal static ManualLogSource Log;
        internal static ConfigEntry<bool> Enabled;
        internal static ConfigEntry<string> Language;
        internal static ConfigEntry<bool> ShowEmptyMagazine;
        internal static ConfigEntry<bool> ShowDamageAndPenetration;
        internal static ConfigEntry<int> MaxRows;
        internal static ConfigEntry<bool> ShowTotal;
        internal static ConfigEntry<bool> DebugLog;

        internal static ConfigEntry<Color> Color0To9;
        internal static ConfigEntry<Color> Color10To19;
        internal static ConfigEntry<Color> Color20To29;
        internal static ConfigEntry<Color> Color30To39;
        internal static ConfigEntry<Color> Color40To49;
        internal static ConfigEntry<Color> Color50To59;
        internal static ConfigEntry<Color> Color60Plus;

        private void Awake()
        {
            Log = Logger;

            Enabled = Config.Bind("General", "Enabled", true,
                "Show the loaded-round table when hovering a magazine in the inventory.");

            Language = Config.Bind("General", "Language", "Auto",
                new ConfigDescription(
                    "Tooltip language: Auto (follow the game language), Chinese or English.",
                    new AcceptableValueList<string>("Auto", "Chinese", "English")));

            ShowEmptyMagazine = Config.Bind("General", "Show empty magazine", true,
                "Also show the tooltip for an empty magazine.");

            ShowTotal = Config.Bind("General", "Show total rounds", true,
                "Append a total-rounds line below the ammo rows.");

            ShowDamageAndPenetration = Config.Bind("General", "Show damage and penetration", true,
                "Display damage and penetration values for each ammo type.");

            MaxRows = Config.Bind("General", "Max ammo type rows", 6,
                new ConfigDescription(
                    "Maximum number of ammo-type rows; further types are summarised in one extra row.",
                    new AcceptableValueRange<int>(1, 12)));

            DebugLog = Config.Bind("General", "Debug logging", false,
                "Log one line each time the tooltip is shown (useful while testing).");

            // Colour pickers in the F1 settings page. The defaults are the muted
            // palette that was originally hard-coded.
            Color0To9 = Config.Bind("Colors", "Penetration 0-9",
                (Color)new Color32(0x8C, 0x8C, 0x8C, 0xFF),
                "Row colour for rounds with 0-9 penetration (default: grey).");

            Color10To19 = Config.Bind("Colors", "Penetration 10-19",
                (Color)new Color32(0xD6, 0xD6, 0xD6, 0xFF),
                "Row colour for rounds with 10-19 penetration (default: soft white).");

            Color20To29 = Config.Bind("Colors", "Penetration 20-29",
                (Color)new Color32(0x87, 0xB3, 0x7E, 0xFF),
                "Row colour for rounds with 20-29 penetration (default: muted green).");

            Color30To39 = Config.Bind("Colors", "Penetration 30-39",
                (Color)new Color32(0x7F, 0xA8, 0xCC, 0xFF),
                "Row colour for rounds with 30-39 penetration (default: muted blue).");

            Color40To49 = Config.Bind("Colors", "Penetration 40-49",
                (Color)new Color32(0xAC, 0x8B, 0xC7, 0xFF),
                "Row colour for rounds with 40-49 penetration (default: muted purple).");

            Color50To59 = Config.Bind("Colors", "Penetration 50-59",
                (Color)new Color32(0xD3, 0xA1, 0x5F, 0xFF),
                "Row colour for rounds with 50-59 penetration (default: muted orange).");

            Color60Plus = Config.Bind("Colors", "Penetration 60+",
                (Color)new Color32(0xCC, 0x73, 0x73, 0xFF),
                "Row colour for rounds with 60 or more penetration (default: muted red).");

            new Harmony(PluginGuid).PatchAll(typeof(ShowTooltipPatch));
            Log.LogInfo($"{PluginName} {PluginVersion} loaded.");
        }

        internal static Color GetTierColor(int penetration)
        {
            if (penetration < 10)
            {
                return Color0To9.Value;
            }

            if (penetration < 20)
            {
                return Color10To19.Value;
            }

            if (penetration < 30)
            {
                return Color20To29.Value;
            }

            if (penetration < 40)
            {
                return Color30To39.Value;
            }

            if (penetration < 50)
            {
                return Color40To49.Value;
            }

            if (penetration < 60)
            {
                return Color50To59.Value;
            }

            return Color60Plus.Value;
        }
    }
}
