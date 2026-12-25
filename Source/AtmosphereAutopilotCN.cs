using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using HarmonyLib;
using UnityEngine;

namespace AtmosphereAutopilot_CN
{
    public sealed class WindowScaleState
    {
        public float BaseWidth;
        public float LastAppliedScale = -1f;
    }

    public static class AACNState
    {
        public static float UiScale = 2.0f;
        public static bool EnableChinese = true;
        public static bool InAAGui = false;

        public static readonly ConditionalWeakTable<object, WindowScaleState> ScaledWindows = new ConditionalWeakTable<object, WindowScaleState>();

        private static string SettingsPath => Path.Combine(KSPUtil.ApplicationRootPath, "GameData", "AtmosphereAutopilot_CN", "Settings.cfg");

        private static readonly Dictionary<string, string> ExactMap = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            // Windows & Modules
            { "Autopilot module manager", "大气飞控总控 (AA)" },
            { "Craft settings", "载具飞控设置" },
            { "Standard Fly-By-Wire", "标准电传飞控 (FBW)" },
            { "Cruise Flight controller", "巡航自动驾驶" },
            { "Mouse Director", "鼠标指向飞行" },
            { "AoA-hold controller", "迎角保持控制" },
            { "Gravity turn Fly-By-Wire", "重力转弯电传" },
            { "Hotkeys manager", "快捷键管理" },
            { "Flight model", "气动模型" },
            { "Director controller", "航向指引控制器" },
            { "Prograde thrust controller", "速度/推力控制器" },
            { "Pitch ang vel controller", "俯仰角速度控制" },
            { "Roll ang vel controller", "滚转角速度控制" },
            { "Yaw ang vel controller", "偏航角速度控制" },
            { "Pitch ang acc controller", "俯仰角加速度控制" },
            { "Roll ang acc controller", "滚转角加速度控制" },
            { "Yaw ang acc controller", "偏航角加速度控制" },
            { "AoA controller", "迎角控制器" },
            { "Sideslip controller", "侧滑控制器" },

            // Main manager & Craft settings
            { "MASTER SWITCH", "总开关 (快捷键 P)" },
            { "GUI", "界面" },
            { "Moderate AoA", "限制最大迎角" },
            { "Moderate G", "限制最大过载 (G)" },
            { "Moderate G-force", "限制最大过载 (G)" },
            { "Moderate Sideslip", "限制最大侧滑角" },
            { "Moderate side-G", "限制横向过载" },
            { "pitch rate limit", "俯仰速率限制" },
            { "roll rate limit", "滚转速率限制" },
            { "yaw rate limit", "偏航速率限制" },
            { "director strength", "指引响应强度" },
            { "Snap wings to level", "自动改平机翼" },
            { "profiles", "配置预设" },
            { "save", "保存" },
            { "del", "删除" },

            // Standard FBW & AoA-hold
            { "Rocket mode", "火箭模式" },
            { "Moderation", "包线保护 (过载/迎角)" },
            { "Coordinated turn", "协调转弯 (自动防侧滑)" },
            { "Pitch moderation", "俯仰包线保护" },
            { "use keys", "启用键盘微调" },
            { "hotkey sensitivity", "快捷键灵敏度" },

            // Cruise Flight & Speed control
            { "Level", "水平定直" },
            { "Heading", "航向保持" },
            { "desired course", "目标航向 (°)" },
            { "Waypoint", "航点导航" },
            { "map", "地图" },
            { "map:", "地图:" },
            { "Pick", "点选" },
            { "from", "来源" },
            { "from:", "来源:" },
            { "Tgt", "目标" },
            { "Wpt", "航点" },
            { "Vertical motion", "高度/垂直控制" },
            { "Altitude", "定高 (m)" },
            { "V/S", "爬升率" },
            { "FPA", "航迹角" },
            { "Advanced options", "高级选项" },
            { "Speed control", "自动控速 (油门)" },
            { "OFF", "关" },
            { "Director controller GUI", "航向指引界面" },
            { "Thrust controller GUI", "推力控速界面" },
            { "Use breaks", "超速自动刹车" },
            { "break spd margin %", "刹车触发余量 %" },
            { "Use PID", "使用 PID 控制" },
            { "use_throttle_hotkeys", "允许油门键调速" },
            { "hotkey_speed_factor", "快捷键调速倍率" },
            { "hotkey_course_speed", "航向微调速度" },
            { "hotkey_altitude_speed", "高度微调速度" },
            { "hotkey_vertspeed_speed", "爬升率微调速度" },
            { "hotkey_vertspeed_snap", "爬升率对齐步进" },
            { "pseudo-FLC", "爬升速度优先 (FLC)" },
            { "flc_margin", "FLC 速度余量" },
            { "strength_mult", "响应强度倍率" },
            { "height_relax_time", "高度收敛时间" },
            { "height_relax_Kp", "高度收敛比例 Kp" },
            { "max_climb_angle", "最大爬升角" },

            // Hotkeys manager
            { "Master switch", "总开关" },
            { "FBW moderation", "电传包线保护" },
            { "FBW rocket mode", "电传火箭模式" },
            { "FBW coord turn", "电传协调转弯" },
            { "Speed control toggle", "自动控速开关" },
            { "CF keys input mode", "巡航键盘模式" },
            { "CF vertical control", "巡航垂直控制" },
            { "CF altitude\\vertical speed", "巡航定高/爬升率切换" },
            { "??", "请按键..." },
            { "None", "无" },

            // Common sub-controller labels
            { "Wing leveler", "自动改平机翼" },
            { "Snap angle", "改平触发角" },
            { "max AoA", "最大迎角" },
            { "max G-force", "最大过载" },
            { "ApplyTrim", "应用配平" },
            { "watch precision mode", "响应精细模式" },
            { "precision_mode_factor", "精细模式系数" },
            { "Write telemetry", "记录遥测" },
            { "Input deriv limit", "输入变化率限制" },
            { "Max v construction", "最大角速度上限" },
            { "angular vel", "当前角速度" },
            { "angular acc", "当前角加速度" },
            { "desired acc", "目标角加速度" },
            { "model acc", "模型角加速度" },
            { "Csurf output", "舵面输出" },
            { "authority", "控制权限" },
            { "output", "输出" },
            { "strength", "响应强度" },
            { "max_angular_v", "最大角速度" },
            { "max_roll_v", "最大滚转角速度" },
            { "max_neg_g", "最大负过载" },
            { "allow_spine_down", "允许倒飞" },
            { "desired_aoa", "目标迎角" },
            { "desired_sideslip", "目标侧滑角" },
            { "desired_v", "目标速度" },
            { "current_v", "当前速度" },
            { "v_error", "速度误差" },
            { "desired_acc", "目标加速度" },
            { "acc_error", "加速度误差" },
            { "thrust_error", "推力误差" },
            { "prograde_thrust", "前向推力" },
            { "cubic mode", "三次曲线模式" },
            { "AoA", "迎角 (AoA)" },
            { "Status", "状态" },
            { "Latitude", "纬度" },
            { "Longitude", "经度" },
            { "Dist (km)", "距离 (km)" },
            { "Alt (m)", "高度 (m)" },
            { "lift trainer", "升力模型训练" },
            { "pitch trainer", "俯仰模型训练" },
            { "roll trainer", "滚转模型训练" },
            { "yaw trainer", "偏航模型训练" },
            { "slide trainer", "侧滑模型训练" },
            { "moder_cutoff_ias", "低速保护关闭表速" },
        };

        public static void LoadSettings()
        {
            try
            {
                if (!File.Exists(SettingsPath))
                    return;

                ConfigNode root = ConfigNode.Load(SettingsPath);
                ConfigNode node = root != null ? (root.GetNode("ATMOSPHERE_AUTOPILOT_CN") ?? root) : null;
                if (node == null)
                    return;

                string scaleStr = node.GetValue("uiScale");
                if (!string.IsNullOrEmpty(scaleStr) && float.TryParse(scaleStr, NumberStyles.Float, CultureInfo.InvariantCulture, out float parsedScale))
                {
                    UiScale = Mathf.Clamp(parsedScale, 1.0f, 2.8f);
                }

                string cnStr = node.GetValue("enableChinese");
                if (!string.IsNullOrEmpty(cnStr) && bool.TryParse(cnStr, out bool parsedCn))
                {
                    EnableChinese = parsedCn;
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[AtmosphereAutopilot_CN] Failed to read Settings.cfg: " + ex.Message);
            }
        }

        public static void SaveSettings()
        {
            try
            {
                string dir = Path.GetDirectoryName(SettingsPath);
                if (!Directory.Exists(dir))
                    Directory.CreateDirectory(dir);

                string content =
                    "ATMOSPHERE_AUTOPILOT_CN\r\n" +
                    "{\r\n" +
                    $"\tuiScale = {UiScale.ToString("F1", CultureInfo.InvariantCulture)}\r\n" +
                    $"\tenableChinese = {EnableChinese.ToString().ToLowerInvariant()}\r\n" +
                    "}\r\n";
                File.WriteAllText(SettingsPath, content, System.Text.Encoding.UTF8);
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[AtmosphereAutopilot_CN] Failed to save Settings.cfg: " + ex.Message);
            }
        }

        public static void ApplyScaleToStyles()
        {
            float s = UiScale;
            int labelFont = Mathf.RoundToInt(11f * s);
            int btnFont = Mathf.RoundToInt(12f * s);
            int hoverFont = Mathf.RoundToInt(14f * s);

            ScaleStyle(AtmosphereAutopilot.GUIStyles.labelStyleLeft, labelFont, 3, 2, 3, 2);
            ScaleStyle(AtmosphereAutopilot.GUIStyles.labelStyleRight, labelFont, 3, 2, 3, 2);
            ScaleStyle(AtmosphereAutopilot.GUIStyles.labelStyleCenter, labelFont, 3, 2, 3, 2);
            ScaleStyle(AtmosphereAutopilot.GUIStyles.textBoxStyle, labelFont, 4, 3, 3, 2);
            ScaleStyle(AtmosphereAutopilot.GUIStyles.toggleButtonStyle, btnFont, 6, 3, 4, 1);
            ScaleStyle(AtmosphereAutopilot.GUIStyles.toggleButtonStyleRight, btnFont, 6, 3, 4, 1);
            ScaleStyle(AtmosphereAutopilot.GUIStyles.hoverLabel, hoverFont, 2, 2, 2, 2);
        }

        private static void ScaleStyle(GUIStyle style, int fontSize, int padX, int padY, int marginX, int marginY)
        {
            if (style == null)
                return;
            style.fontSize = fontSize;
            style.padding = new RectOffset(padX, padX, padY, padY);
            style.margin = new RectOffset(marginX, marginX, marginY, marginY);
        }

        public static void SetScale(float newScale)
        {
            float clamped = Mathf.Clamp((float)Math.Round(newScale, 1), 1.0f, 2.8f);
            if (Mathf.Approximately(clamped, UiScale))
                return;
            UiScale = clamped;
            ApplyScaleToStyles();
            SaveSettings();
        }

        public static string Translate(string s)
        {
            if (!EnableChinese || string.IsNullOrEmpty(s))
                return s;

            if (ExactMap.TryGetValue(s, out string mapped))
                return mapped;

            if (s.EndsWith(":", StringComparison.Ordinal))
            {
                string baseStr = s.Substring(0, s.Length - 1);
                if (ExactMap.TryGetValue(baseStr, out string mappedBase))
                    return mappedBase + ":";
            }

            if (s.EndsWith(" GUI", StringComparison.Ordinal))
            {
                string prefix = s.Substring(0, s.Length - 4);
                if (ExactMap.TryGetValue(prefix, out string mappedPrefix))
                    return mappedPrefix + " 界面";
                return prefix + " 界面";
            }

            if (s.StartsWith("WPT ", StringComparison.Ordinal))
                return "航点 " + s.Substring(4);
            if (s.StartsWith("course = ", StringComparison.Ordinal))
                return "目标航向 = " + s.Substring(9);
            if (s.StartsWith("Altitude = ", StringComparison.Ordinal))
                return "目标高度 = " + s.Substring(11);
            if (s.StartsWith("Vert speed = ", StringComparison.Ordinal))
                return "目标爬升率 = " + s.Substring(13);
            if (s.StartsWith("FPA = ", StringComparison.Ordinal))
                return "目标航迹角 = " + s.Substring(6);
            if (s.StartsWith("SPD = ", StringComparison.Ordinal))
                return "目标速度 = " + s.Substring(6);
            if (s.StartsWith("AoA = ", StringComparison.Ordinal))
                return "迎角 = " + s.Substring(6);
            if (s.StartsWith("ang vel = ", StringComparison.Ordinal))
                return "角速度 = " + s.Substring(10);
            if (s.StartsWith("ang acc = ", StringComparison.Ordinal))
                return "角加速度 = " + s.Substring(10);

            return s;
        }
    }

    [KSPAddon(KSPAddon.Startup.MainMenu, true)]
    public class AtmosphereAutopilotCNLoader : MonoBehaviour
    {
        private static bool initialized = false;

        void Awake()
        {
            if (initialized)
                return;
            initialized = true;

            AACNState.LoadSettings();
            try
            {
                Harmony harmony = new Harmony("AtmosphereAutopilot_CN");
                harmony.PatchAll(Assembly.GetExecutingAssembly());
                Debug.Log($"[AtmosphereAutopilot_CN] Loaded (uiScale={AACNState.UiScale:F1}, chinese={AACNState.EnableChinese})");
            }
            catch (Exception ex)
            {
                Debug.LogError("[AtmosphereAutopilot_CN] Harmony patch failed: " + ex);
            }
        }
    }

    // 1. Scale AtmosphereAutopilot GUIStyles after Init()
    [HarmonyPatch(typeof(AtmosphereAutopilot.GUIStyles), "Init")]
    static class Patch_GUIStyles_Init
    {
        static void Postfix()
        {
            AACNState.ApplyScaleToStyles();
        }
    }

    // 2. Scope InAAGui + window title font/padding strictly to AtmosphereAutopilot.OnGUI
    [HarmonyPatch(typeof(AtmosphereAutopilot.AtmosphereAutopilot), "OnGUI")]
    static class Patch_AA_OnGUI
    {
        private static bool saved = false;
        private static int origFontSize;
        private static int origPadTop;
        private static int origPadBottom;
        private static int origPadLeft;
        private static int origPadRight;
        private static Vector2 origContentOffset;

        static void Prefix()
        {
            AACNState.InAAGui = true;
            try
            {
                GUIStyle ws = GUI.skin != null ? GUI.skin.window : null;
                if (ws != null)
                {
                    origFontSize = ws.fontSize;
                    origPadTop = ws.padding.top;
                    origPadBottom = ws.padding.bottom;
                    origPadLeft = ws.padding.left;
                    origPadRight = ws.padding.right;
                    origContentOffset = ws.contentOffset;
                    saved = true;

                    float s = AACNState.UiScale;
                    ws.fontSize = Mathf.RoundToInt(12f * s);
                    int newPadTop = Mathf.Max(origPadTop, Mathf.RoundToInt(22f * s));
                    int deltaTop = newPadTop - origPadTop;
                    ws.padding.top = newPadTop;
                    ws.padding.bottom = Mathf.Max(origPadBottom, Mathf.RoundToInt(6f * s));
                    ws.padding.left = Mathf.Max(origPadLeft, Mathf.RoundToInt(6f * s));
                    ws.padding.right = Mathf.Max(origPadRight, Mathf.RoundToInt(6f * s));
                    ws.contentOffset = new Vector2(origContentOffset.x, origContentOffset.y - Mathf.Round(deltaTop * 0.7f));
                }
            }
            catch
            {
                saved = false;
            }
        }

        static Exception Finalizer(Exception __exception)
        {
            if (saved)
            {
                try
                {
                    GUIStyle ws = GUI.skin != null ? GUI.skin.window : null;
                    if (ws != null)
                    {
                        ws.fontSize = origFontSize;
                        ws.padding.top = origPadTop;
                        ws.padding.bottom = origPadBottom;
                        ws.padding.left = origPadLeft;
                        ws.padding.right = origPadRight;
                        ws.contentOffset = origContentOffset;
                    }
                }
                catch { }
                saved = false;
            }
            AACNState.InAAGui = false;
            return __exception;
        }
    }

    // 3. Scale each GUIWindow instance cleanly whenever UiScale changes
    [HarmonyPatch(typeof(AtmosphereAutopilot.GUIWindow), "OnGUI")]
    static class Patch_GUIWindow_OnGUI
    {
        private static readonly FieldInfo WindowField = AccessTools.Field(typeof(AtmosphereAutopilot.GUIWindow), "window");
        private static readonly FieldInfo WndIdField = AccessTools.Field(typeof(AtmosphereAutopilot.GUIWindow), "wnd_id");

        static void Prefix(object __instance)
        {
            if (WindowField == null || __instance == null)
                return;

            Rect r = (Rect)WindowField.GetValue(__instance);
            if (!AACNState.ScaledWindows.TryGetValue(__instance, out WindowScaleState state))
            {
                state = new WindowScaleState { BaseWidth = Mathf.Max(180f, r.width), LastAppliedScale = -1f };
                AACNState.ScaledWindows.Add(__instance, state);
            }

            float s = AACNState.UiScale;
            if (!Mathf.Approximately(state.LastAppliedScale, s))
            {
                state.LastAppliedScale = s;
                int id = WndIdField != null ? (int)WndIdField.GetValue(__instance) : 0;

                float targetWidth;
                if (id == 3920049) // AppLauncherWindow
                {
                    targetWidth = Mathf.Max(state.BaseWidth * s, 210f * s);
                    r.width = Mathf.Min(targetWidth, Screen.width - 60f);
                    r.x = Mathf.Min(r.x, Screen.width - r.width - 42f);
                }
                else if (id == 24888888) // TopModuleManager
                {
                    targetWidth = Mathf.Max(state.BaseWidth * s, 240f * s);
                    r.width = Mathf.Min(targetWidth, Screen.width - 40f);
                }
                else
                {
                    targetWidth = Mathf.Max(state.BaseWidth * s, 200f * s);
                    r.width = Mathf.Min(targetWidth, Screen.width - 40f);
                }

                if (r.x + r.width > Screen.width - 10f)
                    r.x = Mathf.Max(10f, Screen.width - r.width - 10f);
                if (r.x < 0f)
                    r.x = 10f;

                WindowField.SetValue(__instance, r);
            }
        }
    }

    // 4. Add live in-game zoom bar inside TopModuleManager right BEFORE GUI.DragWindow() so buttons stay clickable
    [HarmonyPatch(typeof(AtmosphereAutopilot.TopModuleManager), "_drawGUI")]
    static class Patch_TopModuleManager_DrawGUI
    {
        public static bool InTopManager = false;
        public static bool BarDrawn = false;

        static void Prefix()
        {
            InTopManager = true;
            BarDrawn = false;
        }

        static Exception Finalizer(Exception __exception)
        {
            InTopManager = false;
            BarDrawn = false;
            return __exception;
        }
    }

    [HarmonyPatch(typeof(GUI), "DragWindow", new Type[0])]
    static class Patch_GUI_DragWindow
    {
        static void Prefix()
        {
            if (!Patch_TopModuleManager_DrawGUI.InTopManager || Patch_TopModuleManager_DrawGUI.BarDrawn)
                return;
            Patch_TopModuleManager_DrawGUI.BarDrawn = true;

            GUILayout.Space(4f);
            GUILayout.BeginHorizontal();
            GUILayout.Label("界面缩放:", AtmosphereAutopilot.GUIStyles.labelStyleLeft);
            if (GUILayout.Button("-", AtmosphereAutopilot.GUIStyles.toggleButtonStyle, GUILayout.Width(26f)))
            {
                AACNState.SetScale(AACNState.UiScale - 0.2f);
            }
            GUILayout.Label(AACNState.UiScale.ToString("F1", CultureInfo.InvariantCulture) + "x", AtmosphereAutopilot.GUIStyles.labelStyleCenter, GUILayout.Width(36f));
            if (GUILayout.Button("+", AtmosphereAutopilot.GUIStyles.toggleButtonStyle, GUILayout.Width(26f)))
            {
                AACNState.SetScale(AACNState.UiScale + 0.2f);
            }
            GUILayout.EndHorizontal();
        }
    }

    // 5. Scale explicit GUILayout widths inside AA windows
    [HarmonyPatch(typeof(GUILayout), "Width")]
    static class Patch_GUILayout_Width
    {
        static void Prefix(ref float width)
        {
            if (AACNState.InAAGui)
                width *= AACNState.UiScale;
        }
    }

    [HarmonyPatch(typeof(GUILayout), "MinWidth")]
    static class Patch_GUILayout_MinWidth
    {
        static void Prefix(ref float minWidth)
        {
            if (AACNState.InAAGui)
                minWidth *= AACNState.UiScale;
        }
    }

    // 6. Render-time Chinese translation patches (strictly gated by InAAGui)
    [HarmonyPatch(typeof(GUILayout), "Window", new[] { typeof(int), typeof(Rect), typeof(GUI.WindowFunction), typeof(string), typeof(GUILayoutOption[]) })]
    static class Patch_GUILayout_Window1
    {
        static void Prefix(ref string text)
        {
            if (AACNState.InAAGui)
                text = AACNState.Translate(text);
        }
    }

    [HarmonyPatch(typeof(GUILayout), "Window", new[] { typeof(int), typeof(Rect), typeof(GUI.WindowFunction), typeof(string), typeof(GUIStyle), typeof(GUILayoutOption[]) })]
    static class Patch_GUILayout_Window2
    {
        static void Prefix(ref string text)
        {
            if (AACNState.InAAGui)
                text = AACNState.Translate(text);
        }
    }

    [HarmonyPatch(typeof(GUILayout), "Label", new[] { typeof(string), typeof(GUILayoutOption[]) })]
    static class Patch_GUILayout_Label1
    {
        static void Prefix(ref string text)
        {
            if (AACNState.InAAGui)
                text = AACNState.Translate(text);
        }
    }

    [HarmonyPatch(typeof(GUILayout), "Label", new[] { typeof(string), typeof(GUIStyle), typeof(GUILayoutOption[]) })]
    static class Patch_GUILayout_Label2
    {
        static void Prefix(ref string text)
        {
            if (AACNState.InAAGui)
                text = AACNState.Translate(text);
        }
    }

    [HarmonyPatch(typeof(GUILayout), "Button", new[] { typeof(string), typeof(GUILayoutOption[]) })]
    static class Patch_GUILayout_Button1
    {
        static void Prefix(ref string text)
        {
            if (AACNState.InAAGui)
                text = AACNState.Translate(text);
        }
    }

    [HarmonyPatch(typeof(GUILayout), "Button", new[] { typeof(string), typeof(GUIStyle), typeof(GUILayoutOption[]) })]
    static class Patch_GUILayout_Button2
    {
        static void Prefix(ref string text)
        {
            if (AACNState.InAAGui)
                text = AACNState.Translate(text);
        }
    }

    [HarmonyPatch(typeof(GUILayout), "Toggle", new[] { typeof(bool), typeof(string), typeof(GUILayoutOption[]) })]
    static class Patch_GUILayout_Toggle1
    {
        static void Prefix(ref string text)
        {
            if (AACNState.InAAGui)
                text = AACNState.Translate(text);
        }
    }

    [HarmonyPatch(typeof(GUILayout), "Toggle", new[] { typeof(bool), typeof(string), typeof(GUIStyle), typeof(GUILayoutOption[]) })]
    static class Patch_GUILayout_Toggle2
    {
        static void Prefix(ref string text)
        {
            if (AACNState.InAAGui)
                text = AACNState.Translate(text);
        }
    }

    [HarmonyPatch(typeof(GUI), "Button", new[] { typeof(Rect), typeof(string), typeof(GUIStyle) })]
    static class Patch_GUI_Button
    {
        static void Prefix(ref Rect position, ref string text)
        {
            if (!AACNState.InAAGui)
                return;

            if (text == "x" && position.width <= 22f)
            {
                float s = AACNState.UiScale;
                float btnW = Mathf.Round(16f * s);
                float btnH = Mathf.Round(16f * s);
                float rightEdge = position.x + position.width;
                position = new Rect(rightEdge - btnW - 2f, 2f, btnW, btnH);
                text = "×";
                return;
            }

            text = AACNState.Translate(text);
        }
    }

    [HarmonyPatch(typeof(GUI), "Label", new[] { typeof(Rect), typeof(string), typeof(GUIStyle) })]
    static class Patch_GUI_Label
    {
        static void Prefix(ref Rect position, ref string text, GUIStyle style)
        {
            if (!AACNState.InAAGui)
                return;

            text = AACNState.Translate(text);

            if (style != null && style == AtmosphereAutopilot.GUIStyles.hoverLabel)
            {
                float s = AACNState.UiScale;
                float w = Mathf.Max(420f, position.width * s);
                float h = Mathf.Round(24f * s);
                position = new Rect(Screen.width / 2f - w / 2f, position.y, w, h);
            }
        }
    }
}
