using System.Collections.Generic;
using Newtonsoft.Json;
using PeterHan.PLib.Options;
using UnityEngine;

namespace RichOreMining
{
    [JsonObject(MemberSerialization.OptIn)]
    [ConfigFile(IndentOutput: true, SharedConfigLocation: true)]
    [ModInfo("https://github.com/zheng-fc/ONI-RichOreMining")]
    public sealed class RichOreOptions : SingletonOptions<RichOreOptions>, IOptions
    {
        private static RichOreOptions current;

        public static RichOreOptions Current => current ?? Instance;

        [Option(
            "RichOreMining.STRINGS.RICHOREMINING.OPTIONS.DROP_MULTIPLIER.NAME",
            "RichOreMining.STRINGS.RICHOREMINING.OPTIONS.DROP_MULTIPLIER.TOOLTIP",
            "RichOreMining.STRINGS.RICHOREMINING.OPTIONS.CATEGORY_MULTIPLIER")]
        [Limit(1, 50)]
        [JsonProperty]
        public int DropMultiplier { get; set; } = 10;

        [Option(
            "RichOreMining.STRINGS.RICHOREMINING.OPTIONS.INCLUDE_METAL_ORES.NAME",
            "RichOreMining.STRINGS.RICHOREMINING.OPTIONS.INCLUDE_METAL_ORES.TOOLTIP",
            "RichOreMining.STRINGS.RICHOREMINING.OPTIONS.CATEGORY_WHITELIST")]
        [JsonProperty]
        public bool IncludeMetalOres { get; set; } = true;

        [Option(
            "RichOreMining.STRINGS.RICHOREMINING.OPTIONS.INCLUDE_REFINED_METALS.NAME",
            "RichOreMining.STRINGS.RICHOREMINING.OPTIONS.INCLUDE_REFINED_METALS.TOOLTIP",
            "RichOreMining.STRINGS.RICHOREMINING.OPTIONS.CATEGORY_WHITELIST")]
        [JsonProperty]
        public bool IncludeRefinedMetals { get; set; } = true;

        [Option(
            "RichOreMining.STRINGS.RICHOREMINING.OPTIONS.INCLUDE_COAL.NAME",
            "RichOreMining.STRINGS.RICHOREMINING.OPTIONS.INCLUDE_COAL.TOOLTIP",
            "RichOreMining.STRINGS.RICHOREMINING.OPTIONS.CATEGORY_WHITELIST")]
        [JsonProperty]
        public bool IncludeCoal { get; set; } = true;

        [Option(
            "RichOreMining.STRINGS.RICHOREMINING.OPTIONS.INCLUDE_RARE_AND_RADIOACTIVE.NAME",
            "RichOreMining.STRINGS.RICHOREMINING.OPTIONS.INCLUDE_RARE_AND_RADIOACTIVE.TOOLTIP",
            "RichOreMining.STRINGS.RICHOREMINING.OPTIONS.CATEGORY_WHITELIST")]
        [JsonProperty]
        public bool IncludeRareAndRadioactive { get; set; } = false;

        [Option(
            "RichOreMining.STRINGS.RICHOREMINING.OPTIONS.CUSTOM_ELEMENT_IDS.NAME",
            "RichOreMining.STRINGS.RICHOREMINING.OPTIONS.CUSTOM_ELEMENT_IDS.TOOLTIP",
            "RichOreMining.STRINGS.RICHOREMINING.OPTIONS.CATEGORY_CUSTOM")]
        [JsonProperty]
        public string CustomElementIds { get; set; } = string.Empty;

        public int GetClampedDropMultiplier() => Mathf.Clamp(DropMultiplier, 1, 50);

        public IEnumerable<IOptionsEntry> CreateOptions()
        {
            return null;
        }

        public void OnOptionsChanged()
        {
            current = this;
            RichOreWhitelist.MarkDirty();
        }
    }
}
