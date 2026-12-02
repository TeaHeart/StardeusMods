using Game.Data;
using HarmonyLib;

namespace Game.Components {
    [HarmonyPatch(typeof(Def), nameof(Def.NameT), MethodType.Getter)]
    internal static class StorageUpgradeDefNamePatch {
        private static void Postfix(Def __instance, ref string __result) {
            __result = StorageUpgradeRules.ScaleName(__instance, __result);
        }
    }

    [HarmonyPatch(typeof(DefPowerInfo), nameof(DefPowerInfo.Collect))]
    internal static class StorageUpgradeDefPowerPatch {
        private static void Postfix(Def def, ref DefPower __result) {
            StorageUpgradeRules.ScalePower(def, ref __result);
        }
    }
}
