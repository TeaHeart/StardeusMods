using Game.CodeGen;
using Game.Data;
using Game.Utils;

namespace Game.Components {
    public sealed class StorageUpgradeComp : BaseComponent<StorageUpgradeComp> {
        private const int DefaultCapacity = 100;

        private bool listening;
        // 记录本组件已贡献的额外容量。delta 只调整本组件的贡献，保留原版/其他模组的增量；研究回退时 delta 为负。
        private int appliedBonus;

        [SelfInit]
        private static void Register() {
            AddComponentPrototype(new StorageUpgradeComp());
        }

        public override void OnLateReady(bool wasLoaded) {
            if (!listening && S?.Sig?.ResearchChanged != null) {
                S.Sig.ResearchChanged.AddListener(OnResearchChanged);
                listening = true;
            }
            Apply();
        }

        private void OnResearchChanged(Def def) {
            Apply();
        }

        private void Apply() {
            if (S?.Research == null) { return; }

            int multiplier = StorageUpgradeRules.CurrentMultiplier();
            if (multiplier == 1 && appliedBonus == 0) { return; }

            if (entity.TryGetComponent<MatStorageComp>(out var matStorage)) {
                ApplyMatStorage(matStorage, multiplier);
                return;
            }
            if (entity.TryGetComponent<ObjStorageComp>(out var objStorage)) {
                ApplyObjStorage(objStorage, multiplier);
                return;
            }
            if (entity.TryGetComponent<BeingStorageComp>(out var beingStorage)) {
                ApplyBeingStorage(beingStorage, multiplier);
            }
        }

        private static int BonusFor(ComponentConfig config, int multiplier) {
            int baseCapacity = config.GetInt(PropertyIdH.MaxCapacity, DefaultCapacity);
            return baseCapacity * (multiplier - 1);
        }

        private void ApplyMatStorage(MatStorageComp storage, int multiplier) {
            int bonus = BonusFor(storage.Config, multiplier);
            int delta = bonus - appliedBonus;
            if (delta == 0) { return; }
            // 使用 += 而非直接赋值，避免覆盖原版/其他模组的贡献。
            storage.ExtraCapacity += delta;
            appliedBonus = bonus;
            storage.OnChange.Invoke();
        }

        private void ApplyObjStorage(ObjStorageComp storage, int multiplier) {
            int bonus = BonusFor(storage.Config, multiplier);
            int delta = bonus - appliedBonus;
            if (delta == 0) { return; }
            storage.MaxCapacity += delta;
            appliedBonus = bonus;
            // 通过公开的 UsedCapacity setter 刷新私有 UpdateStats()（IsFull、进度条、UI）。
            int used = storage.UsedCapacity;
            storage.UsedCapacity = used;
        }

        private void ApplyBeingStorage(BeingStorageComp storage, int multiplier) {
            int bonus = BonusFor(storage.Config, multiplier);
            int delta = bonus - appliedBonus;
            if (delta == 0) { return; }
            storage.MaxCapacity += delta;
            appliedBonus = bonus;
            // 通过公开的 UsedCapacity setter 刷新私有 UpdateStats()（IsFull、进度条、UI）。
            int used = storage.UsedCapacity;
            storage.UsedCapacity = used;
        }

        public override void OnRemove() {
            if (listening) {
                S?.Sig?.ResearchChanged?.RemoveListener(OnResearchChanged);
                listening = false;
            }
        }

        public override string ToString() {
            return $" * StorageUpgrade [AppliedBonus: {appliedBonus}]";
        }
    }
}
