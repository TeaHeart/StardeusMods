using Game.CodeGen;
using Game.Constants;
using Game.Data;
using Game.Systems.UIUX;
using Game.Utils;

namespace Game.Research {
    public sealed class StorageUpgradeUnlockEffect : IResearchUnlockEffect {
        private readonly int multiplier;

        [SelfInit]
        private static void Register() {
            Registries.UnlockEffects.Add("StorageUpgrade2",
                new StorageUpgradeUnlockEffect(2));
            Registries.UnlockEffects.Add("StorageUpgrade4",
                new StorageUpgradeUnlockEffect(4));
            Registries.UnlockEffects.Add("StorageUpgrade8",
                new StorageUpgradeUnlockEffect(8));
        }

        public string Icon => IconId.CUpgrade;
        public string Title =>
            $"research.storageupgrade.capacity{multiplier}.unlock".T();
        public string Tooltip =>
            $"research.storageupgrade.capacity{multiplier}.desc".T();

        public void OnUnlock(GameState s, bool notify) {
            if (notify) {
                WPopup.Create(false, Icon, T.UpgradeUnlocked, Tooltip).Spawn();
            }
        }

        private StorageUpgradeUnlockEffect(int multiplier) {
            this.multiplier = multiplier;
        }
    }
}
