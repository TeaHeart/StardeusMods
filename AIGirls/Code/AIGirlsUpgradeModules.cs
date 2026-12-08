using System;
using System.Collections.Generic;
using Game.Data;
using Game.Systems.BodyParts;
using Game.Systems.Creatures;
using Game.Systems.Electricity;
using Game.Systems.Mental;
using Game.Systems.Stats;
using Game.Utils;
using HarmonyLib;
using KL.Utils;

namespace Game.Mods.AIGirls
{
    internal static class AIGirlsUpgradeModules
    {
        internal const string SlotId = "AIGirlsModule";
        private static readonly Dictionary<string, string[]> ModuleJobs = new(StringComparer.Ordinal)
        {
            [SlotId + "/AIGirlsCombatModule"] = new[] { "Shooting", "Melee" },
            [SlotId + "/AIGirlsConstructionModule"] = new[] { "Construction", "Demolition", "Repairs" },
            [SlotId + "/AIGirlsLogisticsModule"] = new[] { "Cleaning", "Firefighting", "Cooking", "Plants" },
            [SlotId + "/AIGirlsFieldworkModule"] = new[] { "Mining", "Expedition", "Social", "Piloting" },
            [SlotId + "/AIGirlsDevelopmentModule"] = new[] { "Crafting", "Research" },
            [SlotId + "/AIGirlsMedicalEngineeringModule"] = new[] { "Medical", "Robotics" },
        };

        private static class GameIds
        {
            internal static readonly int SlotHash = Hashes.S(SlotId);
        }

        private static int LevelForGpu(int gpu)
        {
            int level = 0;
            int step = 2;
            while (level < 20 && gpu >= step)
            {
                gpu -= step;
                if (++level >= 10) { step += 2; }
            }
            return level;
        }

        private static string[] WorkingModuleJobs(BeingData data)
        {
            if (!AIGirlsBodyNames.IsAIGirls(data) || data.Body?.Slots == null
                || !data.Body.TryGetSlot(GameIds.SlotHash, out var slot) || slot.InstalledDef == null
                || slot.IsPartRemoved || slot.IsDestroyed || !slot.IsUsableWithParent) { return null; }
            return ModuleJobs.TryGetValue(slot.InstalledDef.Id, out var jobs) ? jobs : null;
        }

        private static bool TryGetEffectiveLevel(JobSlot slot, out int level)
        {
            level = 0;
            var mind = slot.Owner;
            var data = mind?.Owner;
            if (data == null || data.Mind != mind) { return false; }
            var jobs = WorkingModuleJobs(data);
            if (jobs == null || Array.IndexOf(jobs, slot.Job.Id) < 0 || !data.IsPlayer) { return false; }
            level = LevelForGpu(A.S?.Sys?.Electricity?.TotalGPU ?? 0);
            return true;
        }

        // Substitute only selected gameplay and display reads; the real level and XP stay on the mind.
        internal static byte EffectiveLevel(JobSlot slot) =>
            TryGetEffectiveLevel(slot, out int level) ? (byte)level : slot.Level;

        // The loaded snapshot can be nonzero even when the first real grid pass returns zero.
        [HarmonyPatch(typeof(ElectricitySys), "RestoreData")]
        private static class RestoreGpuPatch
        {
            private static void Postfix(ElectricitySys __instance, ref int ___prevGPU)
            {
                ___prevGPU = __instance.TotalGPU;
                RefreshGpuLevel(A.S, 0, __instance.TotalGPU);
            }
        }

        [HarmonyPatch(typeof(ElectricitySys), "UpdateSituation")]
        private static class UpdateGpuPatch
        {
            private static void Prefix(ElectricitySys __instance, out int __state) => __state = __instance.TotalGPU;

            private static void Postfix(ElectricitySys __instance, int __state) =>
                RefreshGpuLevel(A.S, __state, __instance.TotalGPU);
        }

        private static void RefreshGpuLevel(GameState state, int previousGpu, int gpu)
        {
            if (state == null || LevelForGpu(previousGpu) == LevelForGpu(gpu)) { return; }
            var beings = state.Query.AllBeingData.Ask();
            if (beings == null) { return; }
            foreach (var data in beings.Values)
            {
                RefreshJobs(data, WorkingModuleJobs(data));
            }
        }

        private static void RefreshJobs(BeingData data, string[] jobIds)
        {
            var jobs = data.Mind?.Jobs;
            if (jobIds == null || jobs == null) { return; }
            foreach (string id in jobIds)
            {
                if (!jobs.TryJob(Hashes.S(id), out var slot)) { continue; }
                SkillStatSource.Refresh(data, slot.Job);
                slot.ChangedB.Invoke();
            }
        }

        private static void RefreshModuleJobs(BodyPartSlot slot, BodyPartDef part)
        {
            if (slot.Id == SlotId && part != null && ModuleJobs.TryGetValue(part.Id, out var jobs))
            {
                RefreshJobs(slot.Body.Owner, jobs);
            }
        }

        [HarmonyPatch(typeof(BodyPartSlot), nameof(BodyPartSlot.InstallPart),
            typeof(GameState), typeof(BodyPartDef), typeof(BodyPartState))]
        private static class InstallModulePatch
        {
            private static void Postfix(BodyPartSlot __instance, BodyPartDef def, bool __result)
            {
                if (__result) { RefreshModuleJobs(__instance, def); }
            }
        }

        [HarmonyPatch(typeof(BodyPartSlot), nameof(BodyPartSlot.TryRemovePart),
            new[] { typeof(BodyPartDef), typeof(BodyPartState), typeof(bool) },
            new[] { ArgumentType.Out, ArgumentType.Out, ArgumentType.Normal })]
        private static class RemoveModulePatch
        {
            private static void Postfix(BodyPartSlot __instance, BodyPartDef partDef, bool __result)
            {
                if (__result) { RefreshModuleJobs(__instance, partDef); }
            }
        }

        [HarmonyPatch(typeof(BeingData), "OnFactionChanged")]
        private static class ModuleFactionPatch
        {
            private static void Postfix(BeingData __instance)
            {
                if (__instance.Being != null)
                {
                    RefreshJobs(__instance, WorkingModuleJobs(__instance));
                }
            }
        }

        [HarmonyPatch(typeof(BodyPartSlot), nameof(BodyPartSlot.UpdateCondition))]
        private static class ModuleConditionPatch
        {
            private static void Postfix(BodyPartSlot __instance, bool __result)
            {
                if (__result && __instance.IsLoaded) { RefreshModuleJobs(__instance, __instance.InstalledDef); }
            }
        }

        // Keep vanilla ability gates, XP writes, and work-speed multipliers.
        private static void ApplyEfficiency(JobSlot slot, ref float result)
        {
            if (slot.IsInternal || slot.Incapable || slot.Job.Unskilled
                || !TryGetEffectiveLevel(slot, out var level)) { return; }
            result = slot.Job.SkillSpeed.Evaluate(level);
        }

        [HarmonyPatch(typeof(JobSlot), nameof(JobSlot.UseSkill))]
        private static class UseSkillPatch
        {
            private static void Postfix(JobSlot __instance, ref float __result) =>
                ApplyEfficiency(__instance, ref __result);
        }

        [HarmonyPatch(typeof(JobSlot), nameof(JobSlot.SkillEfficiency))]
        private static class SkillEfficiencyPatch
        {
            private static void Postfix(JobSlot __instance, ref float __result) =>
                ApplyEfficiency(__instance, ref __result);
        }

        [HarmonyPatch(typeof(JobSlot), nameof(JobSlot.GetNameAndLevelText))]
        private static class SkillLevelTextPatch
        {
            private static void Postfix(JobSlot __instance, ref string lvlText, ref string tip)
            {
                if (__instance.Incapable || !TryGetEffectiveLevel(__instance, out int level)) { return; }
                lvlText = level.ToString();
                string moduleTip = string.Format("aigirls.module.skill_levels".T(), level, __instance.Level);
                tip = string.IsNullOrEmpty(tip) ? moduleTip : $"{tip}\n{moduleTip}";
            }
        }
    }
}
