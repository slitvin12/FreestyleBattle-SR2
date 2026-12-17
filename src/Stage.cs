using System;
using System.IO;
using Il2CppTMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FreestyleBattle
{
    // Shared stage palette and layout primitives. All sizes are canvas units.
    internal static class Stage
    {
        private static Color Rgb(int rgb, float alpha = 1) =>
            new Color((rgb >> 16) / 255f, ((rgb >> 8) & 255) / 255f, (rgb & 255) / 255f, alpha);

        internal static readonly Color Ink = Rgb(0x19142f), Well = Rgb(0x141329), Base = Rgb(0x211e3d),
            Tile = Rgb(0x302c50), Raised = Rgb(0x433d69), Line = Rgb(0x5c5684),
            Paper = Rgb(0xfffbf2), Muted = Rgb(0xc0bddb), Mint = Rgb(0x62f4d7),
            Gold = Rgb(0xffdf70), Pink = Rgb(0xff8bbd), Red = Rgb(0xff8889), Lilac = Rgb(0xc4acff);

        internal static RectTransform Box(Transform parent, string id, float x, float y, float w, float h, Color color) =>
            UiKit.MakePanel(id, parent, color, new Vector2(x, y), new Vector2(w, h));

        internal static TextMeshProUGUI Label(Transform parent, string id, string value, float x, float y, float w,
            float size, Color color, TextAlignmentOptions align = TextAlignmentOptions.Left, bool bold = true) =>
            UiKit.MakeText(id, parent, value, size, color, new Vector2(x, y), new Vector2(w, size * 1.8f),
                align, bold ? FontStyles.Bold : FontStyles.Normal);

        internal static Image Art(Transform parent, string id, float x, float y, float w, float h, Color? tint = null) =>
            UiKit.MakeImage(id, parent, UiKit.LoadGuiSprite("Art." + id + ".png", FilterMode.Bilinear),
                tint ?? Color.white, new Vector2(x, y), new Vector2(w, h));

        internal static Button Key(Transform parent, string id, string label, float x, float y, float w, float h,
            Action action, bool primary = false) =>
            UiKit.MakeButton(id, parent, label, new Vector2(x, y), new Vector2(w, h),
                primary ? Mint : Raised, primary ? Ink : Paper, 20, action);

        internal static void ButtonFeedback(Button btn)
        {
            btn.targetGraphic = btn.GetComponent<Image>();
            var colors = btn.colors;
            colors.colorMultiplier = 1.24f;
            colors.normalColor = new Color(0.806f, 0.806f, 0.806f);
            colors.highlightedColor = Color.white;
            colors.pressedColor = new Color(0.63f, 0.63f, 0.69f);
            colors.selectedColor = new Color(0.91f, 0.91f, 0.98f);
            colors.disabledColor = new Color(0.65f, 0.65f, 0.65f, 0.45f);
            colors.fadeDuration = 0.1f;
            btn.colors = colors;
        }

        internal static void Stretch(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = rt.offsetMax = Vector2.zero;
        }

        internal static RectTransform Window(Transform canvas, Action close)
        {
            var dim = UiKit.MakePanel("Dim", canvas, Rgb(0x0c0825, 0.72f), Vector2.zero, Vector2.zero, false);
            Stretch(dim);
            var holder = Box(dim, "Window", 0, 0, 1304, 824, Color.clear);
            Box(holder, "Shadow", 0, -10, 1308, 824, Rgb(0x0b0920, 0.5f));
            var frame = Box(holder, "Frame", 0, 0, 1304, 824, Line);
            var panel = Box(frame, "Panel", 0, 0, 1298, 818, Base);
            var exit = Key(panel, "Close", "", 588, 351, 52, 52, close);
            Art(exit.transform, "close", 0, 0, 30, 30, Paper);
            return panel;
        }

        // Creator Toolkit draws its minimap above Unity canvases. Only reserve
        // space for the large overlay, and leave ultrawide layouts centred.
        internal static void PositionWindow(RectTransform panel)
        {
            float extraWidth = 1080f * Screen.width / Math.Max(1, Screen.height) - 1920;
            float shift = Mathf.Clamp(96 - extraWidth / 2, 0, 96);
            var frame = panel.parent.parent.GetComponent<RectTransform>();
            frame.anchoredPosition = Vector2.zero;
            if (shift <= 0) return;
            string path = Path.Combine("UserData", "CreatorToolkit", "navigation.cfg");
            if (!File.Exists(path) || !File.Exists(Path.Combine("Mods", "CreatorToolkit.dll"))) return;
            try
            {
                bool enabled = false, large = false, left = false;
                foreach (string setting in File.ReadLines(path))
                {
                    string line = setting.Trim();
                    if (line.StartsWith("minimap=")) enabled = line != "minimap=off";
                    if (line.StartsWith("minimap.size=")) large = line == "minimap.size=large";
                    if (line.StartsWith("minimap.corner=")) left = line.EndsWith("-left");
                }
                if (enabled && large) frame.anchoredPosition = new Vector2(left ? shift : -shift, 0);
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }

        internal static void Rule(Transform parent, float x, float y, float width) =>
            UiKit.MakeImage("Rule", parent, UiKit.WhiteSprite, Raised, new Vector2(x, y), new Vector2(width, 2));
    }
}
