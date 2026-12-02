using System.Collections.Generic;
using Game;
using Game.CodeGen;
using Game.Data;
using KL.Utils;

namespace Game.Components {
    internal static class StorageUpgradeRules {
        public const string ResearchId2 = "Research/StorageUpgrade/Capacity2";
        public const string ResearchId4 = "Research/StorageUpgrade/Capacity4";
        public const string ResearchId8 = "Research/StorageUpgrade/Capacity8";

        public static readonly int ResearchId2H = Hashes.S(ResearchId2);
        public static readonly int ResearchId4H = Hashes.S(ResearchId4);
        public static readonly int ResearchId8H = Hashes.S(ResearchId8);

        private static readonly HashSet<string> targetIds = new() {
            "Objects/Devices/Storage",
            "Objects/Devices/StorageMini",
            "Objects/Devices/Fridge",
            "Objects/Devices/Freezer",
            "Objects/Furniture/Cabinet",
            "Objects/Furniture/Pantry",
            "Objects/Furniture/LargePantry",
            "Objects/Furniture/WardrobeSteel",
            "Objects/Furniture/WeaponsLocker",
            "Objects/Devices/BeverageCooler",
            "Objects/Devices/OrganStorage",
            "Objects/Devices/PartStorage",
            "Objects/Devices/Morgue",
            "Objects/Devices/Mechuary",
        };

        private static readonly HashSet<string> nameTargetIds = new() {
            "Objects/Devices/Storage",
            "Objects/Devices/StorageMini",
        };

        public static bool IsTarget(Def def) {
            return def != null && targetIds.Contains(def.Id);
        }

        public static bool HasCapacityName(Def def) {
            return def != null && nameTargetIds.Contains(def.Id);
        }

        public static int CurrentMultiplier() {
            var s = A.S;
            if (s?.Research == null) { return 1; }
            if (s.Research.IsUnlocked(ResearchId8H)) { return 8; }
            if (s.Research.IsUnlocked(ResearchId4H)) { return 4; }
            if (s.Research.IsUnlocked(ResearchId2H)) { return 2; }
            return 1;
        }

        public static int BaseCapacity(Def def) {
            var config = def.ComponentConfigFor(ComponentIdH.MatStorage, false)
                ?? def.ComponentConfigFor(ComponentIdH.ObjStorage, false)
                ?? def.ComponentConfigFor(ComponentIdH.BeingStorage, false);
            return config?.GetInt(PropertyIdH.MaxCapacity, 0) ?? 0;
        }

        public static string ScaleName(Def def, string name) {
            if (!HasCapacityName(def) || string.IsNullOrEmpty(name)) { return name; }
            int baseCapacity = BaseCapacity(def);
            if (baseCapacity <= 0) { return name; }
            int target = baseCapacity * CurrentMultiplier();
            if (target == baseCapacity) { return name; }
            return name.Replace(baseCapacity.ToString(), target.ToString());
        }

        public static void ScalePower(Def def, ref DefPower power) {
            if (!IsTarget(def) || !power.HasConsumption) { return; }
            if (float.IsPositiveInfinity(power.ConsumeMax)) { return; }
            var powered = def.ComponentConfigFor(ComponentIdH.PoweredStorage, false);
            if (powered == null) { return; }
            float perItem = powered.GetFloat(PropertyIdH.EnergyCostPerItem, 0f);
            if (perItem <= 0f) { return; }
            int baseCapacity = BaseCapacity(def);
            int multiplier = CurrentMultiplier();
            if (baseCapacity <= 0 || multiplier <= 1) { return; }
            power.ConsumeMax += baseCapacity * (multiplier - 1) * perItem;
        }
    }
}
