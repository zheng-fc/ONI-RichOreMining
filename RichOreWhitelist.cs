using System;
using System.Collections.Generic;

namespace RichOreMining
{
    internal static class RichOreWhitelist
    {
        private static readonly HashSet<SimHashes> RareAndRadioactiveMetals = new HashSet<SimHashes>
        {
            SimHashes.UraniumOre,
            SimHashes.DepletedUranium,
            SimHashes.Niobium,
            SimHashes.Iridium
        };

        private static readonly char[] TokenSeparators = { ',', ';', '|', ' ', '\t', '\r', '\n' };

        private static readonly HashSet<SimHashes> CustomElements = new HashSet<SimHashes>();
        private static readonly Dictionary<SimHashes, bool> DecisionCache = new Dictionary<SimHashes, bool>();

        private static bool dirty = true;

        public static void MarkDirty()
        {
            dirty = true;
        }

        public static bool IsWhitelisted(Element element)
        {
            if (element == null || !element.IsSolid || element.disabled)
            {
                return false;
            }

            RichOreOptions options = RichOreOptions.Current;
            if (options == null)
            {
                return false;
            }

            if (dirty)
            {
                RebuildCache(options);
            }

            SimHashes id = element.id;
            if (DecisionCache.TryGetValue(id, out bool cached))
            {
                return cached;
            }

            bool allowed = EvaluateElement(element, options);
            DecisionCache[id] = allowed;
            return allowed;
        }

        private static void RebuildCache(RichOreOptions options)
        {
            CustomElements.Clear();
            DecisionCache.Clear();

            string raw = options.CustomElementIds;
            if (!string.IsNullOrWhiteSpace(raw))
            {
                string[] tokens = raw.Split(TokenSeparators, StringSplitOptions.RemoveEmptyEntries);
                for (int i = 0; i < tokens.Length; i++)
                {
                    string token = tokens[i].Trim();
                    if (string.IsNullOrEmpty(token))
                    {
                        continue;
                    }

                    // Reject raw numeric strings so accidental numbers cannot resolve to arbitrary enum values.
                    if (int.TryParse(token, out _))
                    {
                        Debug.LogWarning($"[RichOreMining] Ignoring numeric custom element token '{token}'. Use element ID names such as Peat, Rust, or Diamond.");
                        continue;
                    }

                    if (Enum.TryParse(token, true, out SimHashes parsed) &&
                        Enum.IsDefined(typeof(SimHashes), parsed))
                    {
                        CustomElements.Add(parsed);
                    }
                    else
                    {
                        Debug.LogWarning($"[RichOreMining] Unknown custom element ID ignored: '{token}'");
                    }
                }
            }

            dirty = false;
        }

        private static bool EvaluateElement(Element element, RichOreOptions options)
        {
            SimHashes id = element.id;

            // Custom whitelist always takes priority.
            if (CustomElements.Contains(id))
            {
                return true;
            }

            // Rare & radioactive metals are explicitly gated by their dedicated option
            // so they are not inadvertently swept in by Metal / RefinedMetal materialCategory checks.
            if (RareAndRadioactiveMetals.Contains(id))
            {
                return options.IncludeRareAndRadioactive;
            }

            if (options.IncludeCoal && id == SimHashes.Carbon)
            {
                return true;
            }

            if (options.IncludeMetalOres && element.materialCategory == GameTags.Metal)
            {
                return true;
            }

            if (options.IncludeRefinedMetals && element.materialCategory == GameTags.RefinedMetal)
            {
                return true;
            }

            return false;
        }
    }
}
