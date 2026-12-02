using Game.Systems;
using Game.Utils;
using HarmonyLib;

namespace Game.Components {
    public sealed class StorageUpgradeSys : GameSystem {
        private const string HarmonyId = "Stardeus.StorageUpgrade";
        private const string SysId = "StorageUpgradeSys";
        private Harmony harmony;

        public override string Id => SysId;

        [SelfInit]
        private static void Register() {
            GameSystems.Register(SysId, () => new StorageUpgradeSys());
        }

        protected override void OnInitialize() {
            harmony = new Harmony(HarmonyId);
            harmony.PatchAll(typeof(StorageUpgradeSys).Assembly);
        }

        public override void Unload() {
            harmony?.UnpatchAll(HarmonyId);
            harmony = null;
        }
    }
}
