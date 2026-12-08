using System;
using System.Collections.Generic;
using Game.Systems;
using Game.Systems.BodyParts;
using Game.Systems.Creatures;
using Game.Systems.Items;
using Game.Utils;
using HarmonyLib;
using KL.Randomness;

namespace Game.Mods.AIGirls
{
    public sealed class AIGirlsBodyNamesSys : GameSystem
    {
        private const string SysId = "AIGirlsBodyNamesSys";
        private const string HarmonyId = "Stardeus.AIGirls.BodyNames";
        private Harmony harmony;

        public override string Id => SysId;

        [SelfInit]
        private static void Register()
        {
            GameSystems.Register(SysId, () => new AIGirlsBodyNamesSys());
        }

        protected override void OnInitialize()
        {
            harmony = new Harmony(HarmonyId);
            harmony.PatchAll(typeof(AIGirlsBodyNamesSys).Assembly);
        }

        public override void Unload()
        {
            harmony?.UnpatchAll(HarmonyId);
            harmony = null;
        }
    }

    internal static class AIGirlsBodyNames
    {
        internal const string SpeciesId = "AIGirls";
        private const string SpriteRoot = "Beings/Bodies/AIGirls/";

        // Keep the sprite IDs in sync with BODY_ORDER in .vscode/Qstyle/split_views.py.
        private static readonly Dictionary<string, string> Names = new(StringComparer.Ordinal)
        {
            ["[N]Body01"] = "Claude",
            ["[N]Body02"] = "DeepSeek",
            ["[N]Body03"] = "Doubao",
            ["[N]Body04"] = "Gemini",
            ["[N]Body05"] = "GLM",
            ["[N]Body06"] = "Grok",
            ["[N]Body07"] = "Kimi",
            ["[N]Body08"] = "Qwen",
        };

        internal static bool IsAIGirls(BeingData data) => data?.Species?.Id == SpeciesId;

        internal static bool AssignName(BeingData data)
        {
            var mind = data.Mind;
            if (mind?.Species?.Id != SpeciesId || mind.Name == null)
            {
                return false;
            }
            var spriteId = data.Looks?.Get(LookPartTypeDef.Body)?.SpriteId;
            if (spriteId == null || !spriteId.StartsWith(SpriteRoot, StringComparison.Ordinal)
                    || !Names.TryGetValue(spriteId.Substring(SpriteRoot.Length), out var nickname))
            {
                return false;
            }

            // Reset also drops the pending NameResult, so the unused random name isn't consumed.
            mind.Name.Reset();
            mind.Name.Nickname = nickname;
            return true;
        }
    }

    [HarmonyPatch(typeof(GenBeingData), nameof(GenBeingData.Generate))]
    internal static class NameGeneratedAIGirls
    {
        private static void Prefix(BeingData data, out bool __state)
        {
            __state = AIGirlsBodyNames.IsAIGirls(data) && data.Mind == null;
        }

        private static void Postfix(BeingData data, GenBeingVars vars, Rng rng, bool __result, bool __state)
        {
            if (!__state || !__result || vars?.BodyWithoutParts == true) { return; }

            AIGirlsModelTraits.RollForNewMind(data.Mind, rng);
            if (AIGirlsBodyNames.AssignName(data))
            {
                data.Mind.Name.UpdateName();
            }
        }
    }

    [HarmonyPatch(typeof(BodyPartSlot), "InsertMind")]
    internal static class NameNewAIGirlsCore
    {
        private static void Prefix(BodyPartSlot __instance, ObjData partData, out bool __state)
        {
            // InsertMind generates a new mind only if the installed core has none.
            __state = AIGirlsBodyNames.IsAIGirls(__instance.Body.Owner) && partData.Mind == null;
        }

        private static void Postfix(BodyPartSlot __instance, bool __state)
        {
            var data = __instance.Body.Owner;
            if (__state)
            {
                AIGirlsModelTraits.RollForNewMind(data.Mind, Rng.Unseeded);
            }
            // A transferred mind brings its existing firmware into the new body without a new roll.
            AIGirlsModelTraits.ApplyToSpawnedBeing(data);
            data.UI?.ResetBio();
            if (__state && AIGirlsBodyNames.AssignName(data))
            {
                data.UI.AfterRename();
            }
        }
    }
}