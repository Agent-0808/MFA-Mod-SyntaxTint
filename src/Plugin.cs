using System;
using System.Collections.Generic;
using System.Reflection;
using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;
using UnityEngine;

// ModSettings 通过程序集元数据获取 mod 名称（游戏词 ID）
[assembly: AssemblyMetadata("MessageFromAliens.Name", "wordtype different color")]

namespace SyntaxTint
{
    public enum PaletteMode
    {
        auto,
        dark,
        light,
    }

    [BepInPlugin(Guid, Name, Version)]
    public class Plugin : BaseUnityPlugin
    {
        public const string Guid = "0808.messagefromaliens.syntaxtint";
        public const string Name = "SyntaxTint";
        public const string Version = "0.1.0";

        // ModSettings 约定的 ConfigDescription 标签键
        private const string LabelKey = "MessageFromAliens.Label";
        private const string ValuePrefix = "MessageFromAliens.Value.";
        private const string PageKey = "MessageFromAliens.Page";

        // 参与着色的词性，数组下标与两套默认配色一一对应
        private static readonly string[] Wordtypes = { "noun", "verb", "adj", "linkword", "num", "changeword" };
        // ModSettings 配色行左侧的示例词，拼成「示例词 be 词性」的形式
        private static readonly string[] Examples = { "person", "plus", "big", "and", "42", "de" };
        // 暗底配色（在 #080080 上对比度 5.9~9.5:1）
        private static readonly string[] DarkDefaults = { "#60A5FA", "#FB7185", "#4ADE80", "#C084FC", "#22D3EE", "#FBBF24" };
        // 亮底配色（在米色 #FFE6B2 上对比度均 ≥4.5:1）
        private static readonly string[] LightDefaults = { "#1D4ED8", "#BE123C", "#166534", "#7E22CE", "#155E75", "#92400E" };

        // 总开关所需的元词汇；单个词性还需对应的元词汇已填（逐词性解锁）
        private static readonly string[] MasterWords = { "be", "wordtype" };

        private static readonly Dictionary<string, Color> DarkColors = new Dictionary<string, Color>();
        private static readonly Dictionary<string, Color> LightColors = new Dictionary<string, Color>();
        private static ConfigEntry<bool> _enabled;
        private static ConfigEntry<bool> _alwaysEnabled;
        private static ConfigEntry<PaletteMode> _palette;

        // 颜色配置项到内存颜色表的映射，供 SettingChanged 更新
        private readonly Dictionary<ConfigEntryBase, (Dictionary<string, Color> Target, string DefaultHex)> _colorBindings =
            new Dictionary<ConfigEntryBase, (Dictionary<string, Color> Target, string DefaultHex)>();

        private void Awake()
        {
            BindConfig();
            new Harmony(Guid).PatchAll(typeof(Plugin).Assembly);
            Logger.LogInfo($"{Name} {Version} loaded");
        }

        private void BindConfig()
        {
            _enabled = Config.Bind("general", "enabled", true, new ConfigDescription(
                "Master switch for all wordtype coloring.",
                null,
                new Dictionary<string, string> { [LabelKey] = "wordtype color" }));
            _alwaysEnabled = Config.Bind("general", "always_enabled", false, new ConfigDescription(
                "Ignore the dictionary unlock requirement and always color.",
                null,
                new Dictionary<string, string> { [LabelKey] = "always color" }));
            _palette = Config.Bind("general", "palette", PaletteMode.auto, new ConfigDescription(
                "Palette selection: auto (by background brightness), dark, light.",
                null,
                new Dictionary<string, string>
                {
                    [LabelKey] = "theme",
                    [ValuePrefix + "auto"] = "change",
                    [ValuePrefix + "dark"] = "dark",
                    [ValuePrefix + "light"] = "bright",
                }));
            for (int i = 0; i < Wordtypes.Length; i++)
            {
                string label = $"{Examples[i]} be {Wordtypes[i]}";
                BindColor("colors.dark", "dark color", Wordtypes[i], label, DarkDefaults[i], DarkColors);
                BindColor("colors.light", "bright color", Wordtypes[i], label, LightDefaults[i], LightColors);
            }
            Config.SettingChanged += OnSettingChanged;
        }

        private void BindColor(string section, string page, string wordtype, string label, string defaultHex, Dictionary<string, Color> target)
        {
            ConfigEntry<string> entry = Config.Bind(section, wordtype, defaultHex, new ConfigDescription(
                $"Color for {wordtype} as RRGGBB hex; leave empty to keep the original color.",
                null,
                new Dictionary<string, string>
                {
                    [LabelKey] = label,
                    [PageKey] = page,
                }));
            _colorBindings[entry] = (target, defaultHex);
            ApplyColor(entry, defaultHex, target);
        }

        private void OnSettingChanged(object sender, SettingChangedEventArgs args)
        {
            if (args.ChangedSetting is ConfigEntryBase entry && _colorBindings.TryGetValue(entry, out var binding))
            {
                ApplyColor((ConfigEntry<string>)entry, binding.DefaultHex, binding.Target);
            }
        }

        // 留空表示该词性保持原色；非法颜色回退默认值
        private void ApplyColor(ConfigEntry<string> entry, string defaultHex, Dictionary<string, Color> target)
        {
            string wordtype = entry.Definition.Key;
            string value = entry.Value?.Trim();
            if (string.IsNullOrEmpty(value))
            {
                target.Remove(wordtype);
                return;
            }
            if (TryParseColor(value, out Color color))
            {
                target[wordtype] = color;
                return;
            }
            Logger.LogWarning($"{entry.Definition}: 无法解析颜色 '{value}'，使用默认值 {defaultHex}");
            if (TryParseColor(defaultHex, out color))
            {
                target[wordtype] = color;
            }
        }

        private static bool TryParseColor(string value, out Color color)
        {
            color = default;
            if (string.IsNullOrWhiteSpace(value))
            {
                return false;
            }
            string text = value.Trim();
            if (!text.StartsWith("#"))
            {
                text = "#" + text;
            }
            return ColorUtility.TryParseHtmlString(text, out color);
        }

        // 逐词性解锁：be 和 wordtype 均填过作为总开关，各词性还需对应元词汇已填；always_enabled 可跳过全部检查
        private static bool IsActive()
        {
            if (_enabled == null || _palette == null || !_enabled.Value)
            {
                return false;
            }
            if (_alwaysEnabled.Value)
            {
                return true;
            }
            Dictionary<string, string> dict = Global.savedata?.dict;
            if (dict == null)
            {
                return false;
            }
            foreach (string word in MasterWords)
            {
                if (!IsFilled(dict, word))
                {
                    return false;
                }
            }
            return true;
        }

        private static bool IsFilled(Dictionary<string, string> dict, string word)
        {
            return dict.TryGetValue(word, out string value) && !string.IsNullOrWhiteSpace(value) && value.Trim() != "?";
        }

        private static Dictionary<string, Color> ChoosePalette()
        {
            if (_palette.Value == PaletteMode.dark)
            {
                return DarkColors;
            }
            if (_palette.Value == PaletteMode.light)
            {
                return LightColors;
            }
            Color back = Global.BackColor();
            float luminance = 0.2126f * back.r + 0.7152f * back.g + 0.0722f * back.b;
            return luminance > 0.5f ? LightColors : DarkColors;
        }

        private static bool TryGetWordtype(string word, out string wordtype)
        {
            wordtype = null;
            if (Global.alien_text == null || !Global.alien_text.TryGetValue(word, out AlienInfo info) || info == null)
            {
                return false;
            }
            if (info.wordtype == null || info.wordtype.Count == 0)
            {
                return false;
            }
            wordtype = info.wordtype[0];
            // token、number 以及 redirect 为 token 的变体词保持原色
            if (wordtype == "token" || wordtype == "number" || info.redirect == "token")
            {
                return false;
            }
            return true;
        }

        [HarmonyPatch(typeof(Draw), nameof(Draw.Write), new[]
        {
            typeof(List<string>), typeof(int), typeof(int), typeof(int), typeof(bool), typeof(bool),
            typeof(bool), typeof(float), typeof(string), typeof(float), typeof(bool), typeof(int), typeof(int),
        })]
        private static class WritePatch
        {
            private static void Postfix(Draw __instance, List<AlienCharacter> __result)
            {
                if (!IsActive() || __result == null || __result.Count == 0)
                {
                    return;
                }
                Dictionary<string, Color> palette = ChoosePalette();
                if (palette.Count == 0)
                {
                    return;
                }
                Dictionary<string, string> dict = Global.savedata?.dict;
                // Write 对 (win) 行使用 DefaultColor(3)，普通行使用 DefaultColor(0)，据此识别置灰行
                Color winColor = __instance.DefaultColor(3);
                Color normalColor = __instance.DefaultColor(0);
                bool hasGreyLine = winColor != normalColor;
                Color back = Global.BackColor();

                foreach (AlienCharacter ch in __result)
                {
                    if (ch == null || ch.sp == null || !ch.sp.enabled || string.IsNullOrEmpty(ch.alien_txt))
                    {
                        continue;
                    }
                    if (!TryGetWordtype(ch.alien_txt, out string wordtype))
                    {
                        continue;
                    }
                    if (!palette.TryGetValue(wordtype, out Color color))
                    {
                        continue;
                    }
                    if (!_alwaysEnabled.Value && !IsFilled(dict, wordtype))
                    {
                        continue;
                    }
                    if (hasGreyLine && ch.sp.color == winColor)
                    {
                        // 沿用原版 DefaultColor(3) 的 (Front + Back * 1.5) / 2.5，把词性色当作 Front 混入背景
                        color = Color.Lerp(color, back, 0.6f);
                    }
                    ch.sp.color = color;
                }
            }
        }
    }
}
