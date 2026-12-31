using System;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace RichOreMining
{
    [HarmonyPatch(typeof(WorldDamage), nameof(WorldDamage.OnDigComplete))]
    internal static class Patch_WorldDamage_OnDigComplete
    {
        private const float VanillaDigYieldRatio = 0.5f;
        private const float FallbackMaxChunkMass = 100000f;

        private static readonly Action<WorldDamage, Element, Vector3> PlaySoundDelegate = CreatePlaySoundDelegate();

        private static Action<WorldDamage, Element, Vector3> CreatePlaySoundDelegate()
        {
            MethodInfo method = AccessTools.Method(
                typeof(WorldDamage),
                "PlaySoundForSubstance",
                new[] { typeof(Element), typeof(Vector3) });
            if (method == null)
            {
                return null;
            }

            return AccessTools.MethodDelegate<Action<WorldDamage, Element, Vector3>>(method);
        }

        private static bool Prefix(
            WorldDamage __instance,
            int cell,
            ref float mass,
            float temperature,
            ushort element_idx,
            byte disease_idx,
            int disease_count)
        {
            if (mass <= 0f || !Grid.IsValidCell(cell))
            {
                return true;
            }

            // Anti-exploit guard: never multiply player-built foundation tiles even if broken by pressure/meteor damage.
            if (Grid.Foundation[cell] || Grid.Objects[cell, (int)ObjectLayer.FoundationTile] != null)
            {
                return true;
            }

            RichOreOptions options = RichOreOptions.Current;
            if (options == null)
            {
                return true;
            }

            int multiplier = options.GetClampedDropMultiplier();
            if (multiplier <= 1)
            {
                return true;
            }

            if (ElementLoader.elements == null || element_idx >= ElementLoader.elements.Count)
            {
                return true;
            }

            Element element = ElementLoader.elements[element_idx];
            if (!RichOreWhitelist.IsWhitelisted(element) || element.substance == null)
            {
                return true;
            }

            float totalDropMass = mass * VanillaDigYieldRatio * multiplier;
            if (totalDropMass <= 0f)
            {
                return true;
            }

            float maxChunkMass = PrimaryElement.MAX_MASS > 0f
                ? PrimaryElement.MAX_MASS
                : FallbackMaxChunkMass;

            // Fast path: fits cleanly inside a single PrimaryElement stack (<= 100,000 kg).
            // Scaling `mass` lets vanilla OnDigComplete handle sound, Grid.Damage reset, SpawnResource, and PopFX natively.
            if (totalDropMass <= maxChunkMass)
            {
                mass *= multiplier;
                return true;
            }

            // Overflow-safe path: split into chunks <= PrimaryElement.MAX_MASS so PrimaryElement.SetMass never clamps/drops mass.
            Vector3 pos = Grid.CellToPos(cell, CellAlignment.RandomInternal, Grid.SceneLayer.Ore);
            Grid.Damage[cell] = 0f;

            WorldDamage soundHost = WorldDamage.Instance != null ? WorldDamage.Instance : __instance;
            if (soundHost != null && PlaySoundDelegate != null)
            {
                PlaySoundDelegate(soundHost, element, pos);
            }

            float remainingMass = totalDropMass;
            int remainingDisease = disease_count > 0 ? disease_count : 0;
            GameObject firstSpawned = null;

            while (remainingMass > 0.0001f)
            {
                float chunkMass = Mathf.Min(remainingMass, maxChunkMass);
                remainingMass -= chunkMass;

                int chunkDisease = 0;
                if (remainingDisease > 0)
                {
                    chunkDisease = remainingMass <= 0.0001f
                        ? remainingDisease
                        : Mathf.RoundToInt(disease_count * (chunkMass / totalDropMass));
                    chunkDisease = Mathf.Clamp(chunkDisease, 0, remainingDisease);
                    remainingDisease -= chunkDisease;
                }

                byte chunkDiseaseIdx = chunkDisease > 0 ? disease_idx : byte.MaxValue;
                GameObject spawned = element.substance.SpawnResource(
                    pos,
                    chunkMass,
                    temperature,
                    chunkDiseaseIdx,
                    chunkDisease,
                    false,
                    false,
                    false);

                if (firstSpawned == null && spawned != null)
                {
                    firstSpawned = spawned;
                }
            }

            SpawnCombinedPopFX(firstSpawned, element, totalDropMass);
            return false;
        }

        private static void SpawnCombinedPopFX(GameObject targetGo, Element element, float totalDropMass)
        {
            if (targetGo == null || PopFXManager.Instance == null)
            {
                return;
            }

            Pickupable pickupable = targetGo.GetComponent<Pickupable>();
            if (pickupable == null)
            {
                return;
            }

            WorldContainer world = pickupable.GetMyWorld();
            if (world == null || world.worldInventory == null || !world.worldInventory.IsReachable(pickupable))
            {
                return;
            }

            Tuple<Sprite, Color> uiSprite = Def.GetUISprite(element, "ui", false);
            Sprite mainIcon = uiSprite != null ? uiSprite.first : null;
            string label = $"{Mathf.RoundToInt(totalDropMass)} {element.name}";

            PopFXManager.Instance.SpawnFX(
                mainIcon,
                PopFXManager.Instance.sprite_Plus,
                label,
                targetGo.transform,
                Vector3.zero,
                1.5f,
                true,
                false,
                false);
        }
    }
}
