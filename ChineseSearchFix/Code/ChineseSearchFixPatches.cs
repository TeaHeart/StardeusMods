using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using System.Text.RegularExpressions;
using Game.Systems.UIUX;
using HarmonyLib;
using KL.Utils;

namespace Game.Mods {

    // 检测字符串是否含有 CJK 汉字
    internal static class CJKUtils {
        internal static bool ContainsCJK(string s) {
            if (string.IsNullOrEmpty(s)) return false;
            foreach (char c in s) {
                if (c >= '一' && c <= '鿿') return true; // CJK 统一表意文字
                if (c >= '㐀' && c <= '䶿') return true; // CJK 扩展 A
                if (c >= '豈' && c <= '﫿') return true; // CJK 兼容表意文字
            }
            return false;
        }
    }

    // Patch 1: 允许单个汉字通过 QuickSearchHandler.OnQuery 中的 q.Length < 2 门槛
    [HarmonyPatch(typeof(QuickSearchHandler), "OnQuery")]
    internal static class OnQueryMinLengthPatch {
        // FieldRefAccess 在类加载时用 IL emit 生成字段访问器，之后速度等同于直接字段访问
        private static readonly AccessTools.FieldRef<object, QuickSearchWidget> GetWidget =
            AccessTools.FieldRefAccess<QuickSearchWidget>(typeof(QuickSearchHandler), "widget");
        private static readonly AccessTools.FieldRef<object, BaseSearchAdapter[]> GetAdapters =
            AccessTools.FieldRefAccess<BaseSearchAdapter[]>(typeof(QuickSearchHandler), "adapters");

        static bool Prefix(QuickSearchHandler __instance, string q) {
            q = q?.Trim();
            if (string.IsNullOrEmpty(q) || !CJKUtils.ContainsCJK(q)) return true;

            var widget = GetWidget(__instance);
            var adapters = GetAdapters(__instance);

            widget.ClearResults();
            if (adapters == null) { widget.ShowNoResults(); return false; }
            BaseSearchAdapter.QueryAll(q, adapters);
            widget.LoadResults(adapters, queryChanged: true);
            return false;
        }
    }

    // Patch 3: 建造面板实时过滤 — 允许单汉字通过 LoadFiltered 中的 text.Length <= 1 门槛
    [HarmonyPatch(typeof(BuildMenuWidget), "LoadFiltered")]
    internal static class BuildMenuLoadFilteredPatch {
        static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions) {
            var codes = new List<CodeInstruction>(instructions);
            var getLength = AccessTools.PropertyGetter(typeof(string), "Length");
            for (int i = 0; i < codes.Count - 2; i++) {
                if (codes[i].Calls(getLength) && codes[i + 1].opcode == OpCodes.Ldc_I4_1) {
                    // text.Length <= 1  →  text.Length <= 0：只拦截空字符串，单汉字可以通过
                    codes[i + 1] = new CodeInstruction(OpCodes.Ldc_I4_0);
                    break;
                }
            }
            return codes;
        }
    }

    // Patch 4: 建造面板 Enter 确认搜索 — 允许单汉字通过 SubmitFilter 中的 text.Length < 2 门槛
    [HarmonyPatch(typeof(BuildMenuWidget), "SubmitFilter")]
    internal static class BuildMenuSubmitFilterPatch {
        static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions) {
            var codes = new List<CodeInstruction>(instructions);
            var getLength = AccessTools.PropertyGetter(typeof(string), "Length");
            for (int i = 0; i < codes.Count - 2; i++) {
                if (codes[i].Calls(getLength) && codes[i + 1].opcode == OpCodes.Ldc_I4_2) {
                    // text.Length < 2  →  text.Length < 1：只拦截空字符串
                    codes[i + 1] = new CodeInstruction(OpCodes.Ldc_I4_1);
                    break;
                }
            }
            return codes;
        }
    }

    // Patch 2: 对中文查询使用 ContainsRegex（IndexOf 语义），不用 \b 单词边界
    [HarmonyPatch(typeof(BaseSearchAdapter), nameof(BaseSearchAdapter.QueryAll))]
    internal static class QueryAllCJKPatch {
        // 缓存每种 adapter 类型的 Query 委托，避免反复反射查找 MethodInfo
        private static readonly Dictionary<Type, Action<BaseSearchAdapter, string, string, Regex>>
            DelegateCache = new();

        // 缓存当前正则，同一查询词复用同一实例，不重复分配
        private static string _lastInput;
        private static Regex _lastRegex;

        private static Action<BaseSearchAdapter, string, string, Regex>
                GetQueryDelegate(BaseSearchAdapter adapter) {
            var type = adapter.GetType();
            if (!DelegateCache.TryGetValue(type, out var del)) {
                var m = AccessTools.Method(type, "Query",
                    new[] { typeof(string), typeof(string), typeof(Regex) });
                del = (a, inp, q2, ws) => m.Invoke(a, new object[] { inp, q2, ws });
                DelegateCache[type] = del;
            }
            return del;
        }

        static bool Prefix(string input, BaseSearchAdapter[] adapters) {
            if (!CJKUtils.ContainsCJK(input)) return true;

            string q = Strings.ToSearchString(input);

            // 同一词复用实例；词变了才重建（每次防抖结束只会命中一次）
            if (_lastInput != input) {
                _lastInput = input;
                // 纯字面量模式，解释执行：无 JIT 编译开销，解析仅微秒级
                _lastRegex = new Regex(Regex.Escape(input), RegexOptions.IgnoreCase);
            }

            var context = BaseSearchAdapter.CurrentContext();
            for (int i = adapters.Length - 1; i >= 0; i--) {
                var adapter = adapters[i];
                bool show = context == QuickSearchContext.Starmap ? adapter.ShowInStarmap
                    : context == QuickSearchContext.Research ? adapter.ShowInResearch
                    : adapter.ShowInMap;
                if (!show) continue;
                GetQueryDelegate(adapter)(adapter, input, q, _lastRegex);
            }
            return false;
        }
    }
}
