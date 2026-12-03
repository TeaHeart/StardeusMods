using Game.Systems;
using Game.Utils;
using HarmonyLib;

namespace Game.Mods {
    public sealed class ChineseSearchFixSys : GameSystem {
        private const string HarmonyId = "Stardeus.ChineseSearchFix";
        private const string SysId = "ChineseSearchFixSys";
        private Harmony harmony;

        public override string Id => SysId;

        [SelfInit]
        private static void Register() {
            GameSystems.Register(SysId, () => new ChineseSearchFixSys());
        }

        protected override void OnInitialize() {
            harmony = new Harmony(HarmonyId);
            harmony.PatchAll(typeof(ChineseSearchFixSys).Assembly);
        }

        public override void Unload() {
            harmony?.UnpatchAll(HarmonyId);
            harmony = null;
        }
    }
}
