using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using Game.Systems.AI;
using Game.Systems.Crafting;
using Game.Systems.Creatures.Surgeries;
using Game.Systems.Mental;
using Game.Systems.Ships;
using Game.Systems.Stats;
using HarmonyLib;

namespace Game.Mods.AIGirls
{
    // Only replace reads at gameplay call sites. The vanilla getter still serves training,
    // serialization, machine learning, and story/valuation checks.
    [HarmonyPatch]
    internal static class AIGirlsModuleSkillReads
    {
        private static IEnumerable<MethodBase> TargetMethods()
        {
            yield return AccessTools.DeclaredMethod(typeof(SkillStatSource), nameof(SkillStatSource.GetEffectFor));
            yield return AccessTools.DeclaredMethod(typeof(BattleStationComp), nameof(BattleStationComp.UpdateAccuracyBonus));
            yield return AccessTools.DeclaredMethod(typeof(ShipCombatState), nameof(ShipCombatState.TryGetBestPilotingBonus));
            yield return AccessTools.DeclaredMethod(typeof(AIActionDeconstruct), nameof(AIActionDeconstruct.Execute));
            yield return AccessTools.DeclaredMethod(typeof(SurgeryUtils), "SurgeonLevel");
            yield return AccessTools.DeclaredMethod(typeof(SurgeryUtils), nameof(SurgeryUtils.BestSurgeonFor));
            yield return AccessTools.DeclaredMethod(typeof(SurgeryUtils), nameof(SurgeryUtils.AppendChanceOfSuccess));
            yield return AccessTools.DeclaredMethod(typeof(JobSlot), nameof(JobSlot.ActionCost));
            yield return AccessTools.DeclaredMethod(typeof(CraftingSys), "CraftingQualityFor");
        }

        private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions,
            MethodBase __originalMethod)
        {
            var getter = AccessTools.PropertyGetter(typeof(JobSlot), nameof(JobSlot.Level));
            var levelOf = AccessTools.Method(typeof(Jobs), nameof(Jobs.LevelOf));
            var effective = AccessTools.DeclaredMethod(typeof(AIGirlsUpgradeModules), nameof(AIGirlsUpgradeModules.EffectiveLevel));
            var effectiveForJob = AccessTools.DeclaredMethod(typeof(AIGirlsModuleSkillReads), nameof(EffectiveLevelOf));
            var quality = AccessTools.DeclaredMethod(typeof(AIGirlsModuleSkillReads), nameof(QualityLevel));
            foreach (var instruction in instructions)
            {
                if (instruction.Calls(getter))
                {
                    instruction.opcode = OpCodes.Call;
                    instruction.operand = __originalMethod.DeclaringType == typeof(CraftingSys) ? quality : effective;
                }
                else if (instruction.Calls(levelOf))
                {
                    instruction.opcode = OpCodes.Call;
                    instruction.operand = effectiveForJob;
                }
                yield return instruction;
            }
        }

        private static int EffectiveLevelOf(Jobs jobs, int id) =>
            jobs.TryJob(id, out var slot) ? AIGirlsUpgradeModules.EffectiveLevel(slot) : 0;

        // Keep research product quality on learned skill as in the old core version.
        private static byte QualityLevel(JobSlot slot) =>
            slot.Job.Id == "Research" ? slot.Level : AIGirlsUpgradeModules.EffectiveLevel(slot);
    }
}
