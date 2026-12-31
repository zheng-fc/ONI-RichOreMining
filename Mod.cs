using System.IO;
using System.Reflection;
using HarmonyLib;
using KMod;
using PeterHan.PLib.Core;
using PeterHan.PLib.Options;

namespace RichOreMining
{
    public sealed class Mod : UserMod2
    {
        internal static string ModDir { get; private set; }

        public override void OnLoad(Harmony harmony)
        {
            base.OnLoad(harmony);

            ModDir = !string.IsNullOrEmpty(path)
                ? path
                : Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);

            PUtil.InitLibrary(false);
            new POptions().RegisterOptions(this, typeof(RichOreOptions));

            STRINGS.RegisterAndLoadTranslations(ModDir);
            RichOreWhitelist.MarkDirty();
        }
    }

    [HarmonyPatch(typeof(Localization), nameof(Localization.Initialize))]
    internal static class Patch_Localization_Initialize
    {
        private static void Postfix()
        {
            STRINGS.RegisterAndLoadTranslations(Mod.ModDir);
        }
    }
}
