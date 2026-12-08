using System;
using System.Collections.Generic;
using Game.Systems.BodyParts;
using Game.Systems.Creatures;
using Game.Systems.Mental;
using Game.Systems.Traits;
using HarmonyLib;
using KL.Randomness;

namespace Game.Mods.AIGirls
{
    internal static class AIGirlsModelTraits
    {
        private const string FirmwareTypeId = "AigirlsFirmware";
        private static readonly string[] FirmwareIds =
        {
            "AigirlsPrecision",
            "AigirlsPathOptimization",
            "AigirlsTaskOptimization",
            "AigirlsBatteryExpansion",
            "AigirlsPowerSaving",
            "AigirlsOpticalCalibration",
        };

        internal static void RollForNewMind(Mind mind, Rng rng)
        {
            if (mind?.Species?.Id != AIGirlsBodyNames.SpeciesId) { return; }

            var traits = mind.Traits ??= BeingTraits.BlankFor(mind);
            // GenBabyMind creates a trait collection without linking it back to the new mind.
            traits.Owner = mind;
            foreach (var slot in traits.Slots)
            {
                if (slot.Trait.TypeId == FirmwareTypeId) { return; }
            }

            var pool = new List<TraitDef>(FirmwareIds.Length);
            foreach (var id in FirmwareIds)
            {
                var trait = TraitDef.Get(id);
                if (trait != null && IsStatFirmware(trait) && trait.IsAvailableForSpecies(mind.Species))
                {
                    pool.Add(trait);
                }
            }

            int count = Math.Min(CountForRoll(rng.Range(0, 100)), pool.Count);
            for (int i = 0; i < count; i++)
            {
                int index = rng.Range(0, pool.Count);
                traits.AddTrait(pool[index]);
                pool.RemoveAt(index);
            }
        }

        // Cumulative thresholds for 95%, 4%, and 1% respectively.
        private static int CountForRoll(int roll) => roll switch
        {
            < 95 => 1,
            < 99 => 2,
            _ => 3,
        };

        // The mind keeps its firmware slots. Only their stat modifiers move between bodies.
        internal static void ApplyToSpawnedBeing(BeingData data)
        {
            var traits = data.Mind?.Traits;
            if (data.Being == null || traits == null) { return; }

            foreach (var slot in traits.Slots)
            {
                if (!IsStatFirmware(slot.Trait)) { continue; }
                // Initialize new slots for normal trait lifecycle handling. Previously initialized
                // slots still need their modifiers attached to the destination body.
                slot.AfterLoad();
                foreach (var (statId, modifier) in slot.Trait.StatModifiers)
                {
                    if (data.StatsBeing.Find(statId, out var stat))
                    {
                        stat.TryAddModifier(modifier);
                        stat.Apply();
                    }
                }
            }
        }

        private static bool IsStatFirmware(TraitDef trait) =>
            trait.TypeId == FirmwareTypeId && trait.StatModifiers != null
            && trait.StatSources == null && trait.AddsAbilities == null && trait.AddsNeeds == null;

        [HarmonyPatch(typeof(BodyPartSlot), nameof(BodyPartSlot.TransferMindAfterPartRemoval))]
        private static class DetachFirmwareFromOldBody
        {
            private static void Prefix(BodyPartSlot __instance)
            {
                if (!__instance.HoldsMind) { return; }
                var data = __instance.Body.Owner;
                var traits = data.Mind?.Traits;
                if (data.Being == null || traits == null) { return; }

                foreach (var slot in traits.Slots)
                {
                    if (!IsStatFirmware(slot.Trait)) { continue; }
                    foreach (var (statId, modifier) in slot.Trait.StatModifiers)
                    {
                        if (data.StatsBeing.Find(statId, out var stat))
                        {
                            stat.RemoveModifier(modifier, warnIfMissing: false);
                        }
                    }
                }
            }
        }
    }
}