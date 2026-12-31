using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;

namespace RichOreMining
{
    public static class STRINGS
    {
        public static class RICHOREMINING
        {
            public static class OPTIONS
            {
                public static LocString CATEGORY_MULTIPLIER = "Drop Multiplier (1x-50x)";
                public static LocString CATEGORY_WHITELIST = "Resource Whitelist";
                public static LocString CATEGORY_CUSTOM = "Custom Whitelist";

                public static class DROP_MULTIPLIER
                {
                    public static LocString NAME = "Mining Drop Multiplier";
                    public static LocString TOOLTIP =
                        "Multiplier applied to whitelisted tiles when dug by Duplicants or Auto-Miners (1x-50x, default 10x).\nCalculated relative to the vanilla 50% dig yield: Drop = TileMass * 0.5 * Multiplier (1x = vanilla; 10x = 10x vanilla drop = 5x original tile mass).";
                }

                public static class INCLUDE_METAL_ORES
                {
                    public static LocString NAME = "Metal Ores";
                    public static LocString TOOLTIP =
                        "Multiply drops when digging standard Metal Ores (12 types): Copper Ore, Iron Ore, Gold Amalgam, Aluminum Ore, Wolframite, Cobaltite, Pyrite, Electrum, Cinnabar Ore, Nickel Ore, Zinc Ore, and Galena.";
                }

                public static class INCLUDE_REFINED_METALS
                {
                    public static LocString NAME = "Natural Refined Metals (incl. Lead)";
                    public static LocString TOOLTIP =
                        "Multiply drops when digging natural Refined Metal tiles (10 types): Lead, Copper, Iron, Gold, Aluminum, Cobalt, Tungsten, Solid Mercury, Nickel, and Zinc.\nDeconstructing player-built Metal Tiles or Buildings is never multiplied.";
                }

                public static class INCLUDE_COAL
                {
                    public static LocString NAME = "Coal";
                    public static LocString TOOLTIP =
                        "Multiply drops when digging Coal (Carbon) tiles. Other consumable ores (Salt, Rust, Peat, Phosphorus, etc.) remain unchanged unless added below.";
                }

                public static class INCLUDE_RARE_AND_RADIOACTIVE
                {
                    public static LocString NAME = "Rare & Radioactive Metals";
                    public static LocString TOOLTIP =
                        "When enabled, also multiplies Uranium Ore, Depleted Uranium, Niobium, and Iridium (disabled by default to preserve late-game nuclear and space progression).";
                }

                public static class CUSTOM_ELEMENT_IDS
                {
                    public static LocString NAME = "Extra Custom Element IDs";
                    public static LocString TOOLTIP =
                        "Optional comma-separated SimHashes element IDs to add to the whitelist (case-insensitive, e.g. Peat, Rust, Fossil, Diamond, Graphite). Takes effect immediately without restarting.";
                }
            }
        }

        private static bool keysRegistered;

        public static void RegisterAndLoadTranslations(string modDir)
        {
            if (!keysRegistered)
            {
                Localization.RegisterForTranslation(typeof(STRINGS));
                keysRegistered = true;
            }

            RewriteStrings(typeof(STRINGS));

            if (string.IsNullOrEmpty(modDir))
            {
                return;
            }

            Localization.Locale locale = Localization.GetLocale();
            if (locale == null)
            {
                return;
            }

            string translationsDir = Path.Combine(modDir, "translations");
            string poPath = null;

            if (!string.IsNullOrEmpty(locale.Code))
            {
                string exactPath = Path.Combine(translationsDir, locale.Code + ".po");
                if (File.Exists(exactPath))
                {
                    poPath = exactPath;
                }
            }

            if (poPath == null &&
                (locale.Lang == Localization.Language.Chinese ||
                 (!string.IsNullOrEmpty(locale.Code) &&
                  locale.Code.StartsWith("zh", StringComparison.OrdinalIgnoreCase))))
            {
                string zhPath = Path.Combine(translationsDir, "zh.po");
                if (File.Exists(zhPath))
                {
                    poPath = zhPath;
                }
            }

            if (poPath != null)
            {
                Dictionary<string, string> loadedStrings = Localization.LoadStringsFile(poPath, false);
                if (loadedStrings != null && loadedStrings.Count > 0)
                {
                    Localization.OverloadStrings(loadedStrings);
                    RewriteStrings(typeof(STRINGS));
                    Debug.Log($"[RichOreMining] Loaded {loadedStrings.Count} translations from {poPath}");
                }
            }
        }

        private static void RewriteStrings(Type rootType)
        {
            FieldInfo[] fields = rootType.GetFields(BindingFlags.Public | BindingFlags.Static);
            for (int i = 0; i < fields.Length; i++)
            {
                FieldInfo field = fields[i];
                if (field.FieldType == typeof(LocString) &&
                    field.GetValue(null) is LocString loc &&
                    !string.IsNullOrEmpty(loc.key.String))
                {
                    Strings.Add(loc.key.String, loc.text);
                }
            }

            Type[] nestedTypes = rootType.GetNestedTypes(BindingFlags.Public);
            for (int i = 0; i < nestedTypes.Length; i++)
            {
                RewriteStrings(nestedTypes[i]);
            }
        }
    }
}
