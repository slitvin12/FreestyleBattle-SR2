using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Il2Cpp;
using Il2CppMonomiPark.SlimeRancher;
using Il2CppTMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace FreestyleBattle
{
    public static class UiKit
    {
        private static readonly Dictionary<string, Sprite> GuiSprites = new Dictionary<string, Sprite>(StringComparer.OrdinalIgnoreCase);
        private static readonly Dictionary<string, Texture2D> GuiTextures = new Dictionary<string, Texture2D>(StringComparer.OrdinalIgnoreCase);
        private static readonly List<Texture2D> TexturesToKeep = new List<Texture2D>();
        private static readonly List<Sprite> SpritesToKeep = new List<Sprite>();
        private static TMP_FontAsset _cachedFont;
        private static string _cachedFontLang;
        private static Sprite _whiteSprite;
        private static Sprite _roundedSprite;
        private static Sprite _pillSprite;
        private static Sprite _circleSprite;
        private static Sprite _softGlowSprite;
        private static Sprite _triangleDownSprite;
        private static Sprite _borderOutlineSprite;
        private static Texture2D _thermoCracksTex;
        private static Texture2D _screenCracksTex;

        public static Sprite WhiteSprite
        {
            get
            {
                if (_whiteSprite != null) return _whiteSprite;
                var tex = new Texture2D(4, 4, TextureFormat.RGBA32, false);
                tex.hideFlags = HideFlags.HideAndDontSave;
                var cols = new Color32[16];
                for (int i = 0; i < 16; i++) cols[i] = new Color32(255, 255, 255, 255);
                tex.SetPixels32(cols);
                tex.Apply();
                TexturesToKeep.Add(tex);
                _whiteSprite = Sprite.Create(tex, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f));
                _whiteSprite.hideFlags = HideFlags.HideAndDontSave;
                SpritesToKeep.Add(_whiteSprite);
                return _whiteSprite;
            }
        }

        public static Sprite RoundedSprite
        {
            get
            {
                if (_roundedSprite != null) return _roundedSprite;
                const int size = 64;
                const float r = 14f;
                var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
                tex.hideFlags = HideFlags.HideAndDontSave;
                tex.filterMode = FilterMode.Bilinear;
                tex.wrapMode = TextureWrapMode.Clamp;
                var cols = new Color32[size * size];
                for (int y = 0; y < size; y++)
                {
                    for (int x = 0; x < size; x++)
                    {
                        float dx = Math.Max(0f, Math.Abs(x + 0.5f - size * 0.5f) - (size * 0.5f - r));
                        float dy = Math.Max(0f, Math.Abs(y + 0.5f - size * 0.5f) - (size * 0.5f - r));
                        float d = Mathf.Sqrt(dx * dx + dy * dy);
                        byte a = (byte)Mathf.Clamp((r - d + 0.5f) * 255f, 0f, 255f);
                        cols[y * size + x] = new Color32(255, 255, 255, a);
                    }
                }
                tex.SetPixels32(cols);
                tex.Apply();
                TexturesToKeep.Add(tex);
                _roundedSprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, new Vector4(16, 16, 16, 16));
                _roundedSprite.hideFlags = HideFlags.HideAndDontSave;
                SpritesToKeep.Add(_roundedSprite);
                return _roundedSprite;
            }
        }

        public static Sprite PillSprite
        {
            get
            {
                if (_pillSprite != null) return _pillSprite;
                const int size = 64;
                const float r = 30f;
                var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
                tex.hideFlags = HideFlags.HideAndDontSave;
                tex.filterMode = FilterMode.Bilinear;
                tex.wrapMode = TextureWrapMode.Clamp;
                var cols = new Color32[size * size];
                for (int y = 0; y < size; y++)
                {
                    for (int x = 0; x < size; x++)
                    {
                        float dx = Math.Max(0f, Math.Abs(x + 0.5f - size * 0.5f) - (size * 0.5f - r));
                        float dy = Math.Max(0f, Math.Abs(y + 0.5f - size * 0.5f) - (size * 0.5f - r));
                        float d = Mathf.Sqrt(dx * dx + dy * dy);
                        byte a = (byte)Mathf.Clamp((r - d + 0.5f) * 255f, 0f, 255f);
                        cols[y * size + x] = new Color32(255, 255, 255, a);
                    }
                }
                tex.SetPixels32(cols);
                tex.Apply();
                TexturesToKeep.Add(tex);
                _pillSprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, new Vector4(31, 31, 31, 31));
                _pillSprite.hideFlags = HideFlags.HideAndDontSave;
                SpritesToKeep.Add(_pillSprite);
                return _pillSprite;
            }
        }

        public static Sprite CircleSprite
        {
            get
            {
                if (_circleSprite != null) return _circleSprite;
                const int size = 64;
                const float r = 30.5f;
                var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
                tex.hideFlags = HideFlags.HideAndDontSave;
                tex.filterMode = FilterMode.Bilinear;
                tex.wrapMode = TextureWrapMode.Clamp;
                var cols = new Color32[size * size];
                for (int y = 0; y < size; y++)
                {
                    for (int x = 0; x < size; x++)
                    {
                        float dx = x + 0.5f - size * 0.5f;
                        float dy = y + 0.5f - size * 0.5f;
                        float d = Mathf.Sqrt(dx * dx + dy * dy);
                        byte a = (byte)Mathf.Clamp((r - d + 0.5f) * 255f, 0f, 255f);
                        cols[y * size + x] = new Color32(255, 255, 255, a);
                    }
                }
                tex.SetPixels32(cols);
                tex.Apply();
                TexturesToKeep.Add(tex);
                _circleSprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
                _circleSprite.hideFlags = HideFlags.HideAndDontSave;
                SpritesToKeep.Add(_circleSprite);
                return _circleSprite;
            }
        }

        public static Sprite SoftGlowSprite
        {
            get
            {
                if (_softGlowSprite != null) return _softGlowSprite;
                const int size = 64;
                var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
                tex.hideFlags = HideFlags.HideAndDontSave;
                tex.filterMode = FilterMode.Bilinear;
                tex.wrapMode = TextureWrapMode.Clamp;
                var cols = new Color32[size * size];
                float half = size * 0.5f;
                for (int y = 0; y < size; y++)
                {
                    for (int x = 0; x < size; x++)
                    {
                        float dx = (x + 0.5f - half) / half;
                        float dy = (y + 0.5f - half) / half;
                        float d = Mathf.Clamp01(1f - Mathf.Sqrt(dx * dx + dy * dy));
                        float g = d * d * (3f - 2f * d);
                        byte a = (byte)Mathf.Clamp(g * 255f, 0f, 255f);
                        cols[y * size + x] = new Color32(255, 255, 255, a);
                    }
                }
                tex.SetPixels32(cols);
                tex.Apply();
                TexturesToKeep.Add(tex);
                _softGlowSprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
                _softGlowSprite.hideFlags = HideFlags.HideAndDontSave;
                SpritesToKeep.Add(_softGlowSprite);
                return _softGlowSprite;
            }
        }

        public static Sprite TriangleDownSprite
        {
            get
            {
                if (_triangleDownSprite != null) return _triangleDownSprite;
                const int w = 32;
                const int h = 24;
                var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
                tex.hideFlags = HideFlags.HideAndDontSave;
                tex.filterMode = FilterMode.Bilinear;
                tex.wrapMode = TextureWrapMode.Clamp;
                var cols = new Color32[w * h];
                for (int y = 0; y < h; y++)
                {
                    float t = (y + 0.5f) / h; // 0 = bottom apex, 1 = top wide edge
                    float halfW = t * (w * 0.48f);
                    for (int x = 0; x < w; x++)
                    {
                        float dist = Math.Abs((x + 0.5f) - w * 0.5f);
                        byte a = (byte)Mathf.Clamp((halfW - dist + 0.75f) * 255f, 0f, 255f);
                        cols[y * w + x] = new Color32(255, 255, 255, a);
                    }
                }
                tex.SetPixels32(cols);
                tex.Apply();
                TexturesToKeep.Add(tex);
                _triangleDownSprite = Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f));
                _triangleDownSprite.hideFlags = HideFlags.HideAndDontSave;
                SpritesToKeep.Add(_triangleDownSprite);
                return _triangleDownSprite;
            }
        }

        public static Sprite BorderOutlineSprite
        {
            get
            {
                if (_borderOutlineSprite != null) return _borderOutlineSprite;
                const int size = 64;
                const float r = 14f;
                const float thick = 3f;
                var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
                tex.hideFlags = HideFlags.HideAndDontSave;
                tex.filterMode = FilterMode.Bilinear;
                tex.wrapMode = TextureWrapMode.Clamp;
                var cols = new Color32[size * size];
                for (int y = 0; y < size; y++)
                {
                    for (int x = 0; x < size; x++)
                    {
                        float dx = Math.Max(0f, Math.Abs(x + 0.5f - size * 0.5f) - (size * 0.5f - r));
                        float dy = Math.Max(0f, Math.Abs(y + 0.5f - size * 0.5f) - (size * 0.5f - r));
                        float d = Mathf.Sqrt(dx * dx + dy * dy);
                        float outer = Mathf.Clamp01(r - d + 0.5f);
                        float inner = Mathf.Clamp01((r - thick) - d + 0.5f);
                        byte a = (byte)Mathf.Clamp((outer - inner) * 255f, 0f, 255f);
                        cols[y * size + x] = new Color32(255, 255, 255, a);
                    }
                }
                tex.SetPixels32(cols);
                tex.Apply();
                TexturesToKeep.Add(tex);
                _borderOutlineSprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, new Vector4(16, 16, 16, 16));
                _borderOutlineSprite.hideFlags = HideFlags.HideAndDontSave;
                SpritesToKeep.Add(_borderOutlineSprite);
                return _borderOutlineSprite;
            }
        }

        public static Texture2D GetThermoCracksTexture()
        {
            if (_thermoCracksTex != null) return _thermoCracksTex;
            _thermoCracksTex = GenerateIceCracksTexture(160, 440, 2731, false);
            return _thermoCracksTex;
        }

        public static Texture2D GetScreenCracksTexture()
        {
            if (_screenCracksTex != null) return _screenCracksTex;
            _screenCracksTex = GenerateIceCracksTexture(640, 360, 2739, true);
            return _screenCracksTex;
        }

        private static Texture2D GenerateIceCracksTexture(int w, int h, int seed, bool borderOnly)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.hideFlags = HideFlags.HideAndDontSave;
            tex.filterMode = FilterMode.Bilinear;
            tex.wrapMode = TextureWrapMode.Clamp;

            var buf = new Color[w * h];
            var rng = new System.Random(seed);

            if (borderOnly)
            {
                // Jagged cracks radiating inward from all 4 screen borders & corners
                for (int i = 0; i < 22; i++)
                {
                    int side = i % 4;
                    float sx, sy, ang;
                    if (side == 0) { sx = (float)(rng.NextDouble() * w); sy = h - 1; ang = (float)(-Math.PI * 0.5 + (rng.NextDouble() - 0.5) * 0.9); }
                    else if (side == 1) { sx = (float)(rng.NextDouble() * w); sy = 0; ang = (float)(Math.PI * 0.5 + (rng.NextDouble() - 0.5) * 0.9); }
                    else if (side == 2) { sx = 0; sy = (float)(rng.NextDouble() * h); ang = (float)((rng.NextDouble() - 0.5) * 0.9); }
                    else { sx = w - 1; sy = (float)(rng.NextDouble() * h); ang = (float)(Math.PI + (rng.NextDouble() - 0.5) * 0.9); }

                    float len = (float)(Math.Min(w, h) * (0.20 + rng.NextDouble() * 0.28));
                    TraceCrack(buf, w, h, rng, sx, sy, ang, len, 2.2f, 2);
                }
                // Extra dense corner shatter webs
                TraceCrack(buf, w, h, rng, 0, h - 1, -0.75f, h * 0.55f, 2.6f, 3);
                TraceCrack(buf, w, h, rng, w - 1, h - 1, -2.38f, h * 0.55f, 2.6f, 3);
                TraceCrack(buf, w, h, rng, 0, 0, 0.75f, h * 0.55f, 2.6f, 3);
                TraceCrack(buf, w, h, rng, w - 1, 0, 2.38f, h * 0.55f, 2.6f, 3);
            }
            else
            {
                // Thermometer shatter: radiating from bulb & tube midpoint
                float cx = w * 0.5f;
                float bulbY = h * 0.25f;
                for (int i = 0; i < 12; i++)
                {
                    float ang = (float)(i * (Math.PI * 2.0 / 12.0) + (rng.NextDouble() - 0.5) * 0.28);
                    float len = (float)(w * (0.45 + rng.NextDouble() * 0.55));
                    TraceCrack(buf, w, h, rng, cx, bulbY, ang, len, 2.0f, 2);
                }
                for (int k = 0; k < 5; k++)
                {
                    float ty = h * (0.38f + k * 0.12f);
                    float ang = (k % 2 == 0) ? (float)(-0.35 + rng.NextDouble() * 0.7) : (float)(Math.PI - 0.35 + rng.NextDouble() * 0.7);
                    TraceCrack(buf, w, h, rng, cx, ty, ang, w * 0.48f, 1.7f, 2);
                }
            }

            var cols = new Color32[w * h];
            for (int i = 0; i < buf.Length; i++)
            {
                Color c = buf[i];
                cols[i] = new Color32(
                    (byte)Mathf.Clamp(c.r * 255f, 0f, 255f),
                    (byte)Mathf.Clamp(c.g * 255f, 0f, 255f),
                    (byte)Mathf.Clamp(c.b * 255f, 0f, 255f),
                    (byte)Mathf.Clamp(c.a * 255f, 0f, 255f));
            }
            tex.SetPixels32(cols);
            tex.Apply();
            TexturesToKeep.Add(tex);
            return tex;
        }

        private static void TraceCrack(Color[] buf, int w, int h, System.Random rng, float x, float y, float angle, float length, float width, int depth)
        {
            if (length < 8f || depth < 0) return;
            int segs = Math.Clamp((int)(length / 10f), 3, 14);
            float step = length / segs;
            float cx = x;
            float cy = y;
            float curAng = angle;

            for (int s = 0; s < segs; s++)
            {
                curAng += (float)((rng.NextDouble() - 0.5) * 0.65);
                float nx = cx + Mathf.Cos(curAng) * step;
                float ny = cy + Mathf.Sin(curAng) * step;
                float t = 1f - (float)s / segs;
                DrawCrackSegment(buf, w, h, cx, cy, nx, ny, Mathf.Max(0.8f, width * (0.45f + 0.55f * t)), 0.35f + 0.65f * t);

                if (depth > 0 && s > 0 && rng.NextDouble() < 0.42)
                {
                    float side = rng.NextDouble() < 0.5 ? 1f : -1f;
                    float branchAng = curAng + side * (float)(0.45 + rng.NextDouble() * 0.65);
                    TraceCrack(buf, w, h, rng, nx, ny, branchAng, length * (0.35f + (float)rng.NextDouble() * 0.25f), width * 0.65f, depth - 1);
                }

                cx = nx;
                cy = ny;
                if (cx < -4 || cx > w + 4 || cy < -4 || cy > h + 4) break;
            }
        }

        private static void DrawCrackSegment(Color[] buf, int w, int h, float x0, float y0, float x1, float y1, float thick, float intensity)
        {
            float dx = x1 - x0;
            float dy = y1 - y0;
            int steps = Math.Max(1, (int)Mathf.Ceil(Mathf.Sqrt(dx * dx + dy * dy) * 1.5f));
            int rad = Mathf.CeilToInt(thick + 2.2f);

            for (int i = 0; i <= steps; i++)
            {
                float f = (float)i / steps;
                float px = x0 + dx * f;
                float py = y0 + dy * f;
                int ix0 = Math.Max(0, (int)px - rad);
                int ix1 = Math.Min(w - 1, (int)px + rad);
                int iy0 = Math.Max(0, (int)py - rad);
                int iy1 = Math.Min(h - 1, (int)py + rad);

                for (int y = iy0; y <= iy1; y++)
                {
                    for (int x = ix0; x <= ix1; x++)
                    {
                        float d = Mathf.Sqrt((x - px) * (x - px) + (y - py) * (y - py));
                        if (d > thick + 2.2f) continue;

                        float core = Mathf.Clamp01(1f - d / Math.Max(0.6f, thick * 0.75f));
                        float glow = Mathf.Clamp01(1f - d / (thick + 2.2f));
                        float a = Mathf.Clamp01((core * 0.98f + glow * 0.42f) * intensity);

                        Color add = new Color(
                            Mathf.Lerp(0.42f, 0.98f, core),
                            Mathf.Lerp(0.88f, 1.00f, core),
                            1.00f,
                            a);

                        int idx = y * w + x;
                        Color prev = buf[idx];
                        if (add.a > prev.a)
                        {
                            buf[idx] = new Color(
                                Mathf.Max(prev.r, add.r),
                                Mathf.Max(prev.g, add.g),
                                Mathf.Max(prev.b, add.b),
                                Mathf.Clamp01(prev.a + add.a * (1f - prev.a)));
                        }
                    }
                }
            }
        }

        public static Texture2D LoadGuiTexture(string fileName, FilterMode filterMode = FilterMode.Point, TextureWrapMode wrapMode = TextureWrapMode.Clamp)
        {
            if (string.IsNullOrWhiteSpace(fileName)) return null;
            string key = fileName + "|" + (int)filterMode + "|" + (int)wrapMode;
            if (GuiTextures.TryGetValue(key, out var cached) && cached != null) return cached;

            string path = Path.Combine(Cfg.GuiDir, fileName);
            try
            {
                byte[] bytes;
                if (fileName.StartsWith("Art.", StringComparison.Ordinal))
                {
                    using var stream = typeof(UiKit).Assembly.GetManifestResourceStream(fileName);
                    if (stream == null) return null;
                    using var reader = new BinaryReader(stream);
                    bytes = reader.ReadBytes((int)stream.Length);
                }
                else
                {
                    if (!File.Exists(path)) return null;
                    bytes = File.ReadAllBytes(path);
                }
                var tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
                tex.hideFlags = HideFlags.HideAndDontSave;
                if (!Il2CppImageConversionManager.LoadImage(tex, bytes))
                {
                    Object.Destroy(tex);
                    return null;
                }
                tex.filterMode = filterMode;
                tex.wrapMode = wrapMode;
                TexturesToKeep.Add(tex);
                GuiTextures[key] = tex;
                return tex;
            }
            catch
            {
                return null;
            }
        }

        public static Sprite LoadGuiSprite(string fileName)
        {
            return LoadGuiSprite(fileName, FilterMode.Point);
        }

        public static Sprite LoadGuiSprite(string fileName, FilterMode filterMode)
        {
            if (string.IsNullOrWhiteSpace(fileName)) return null;
            string key = fileName + "|" + (int)filterMode;
            if (GuiSprites.TryGetValue(key, out var s) && s != null) return s;

            var tex = LoadGuiTexture(fileName, filterMode, TextureWrapMode.Clamp);
            if (tex == null) return null;
            try
            {
                var sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f));
                sprite.hideFlags = HideFlags.HideAndDontSave;
                SpritesToKeep.Add(sprite);
                GuiSprites[key] = sprite;
                return sprite;
            }
            catch
            {
                return null;
            }
        }

        public static TMP_FontAsset GetFont(GameObject excludeCanvas = null)
        {
            string lang = Cfg.Lang;
            if (_cachedFont != null && string.Equals(_cachedFontLang, lang, StringComparison.Ordinal))
                return _cachedFont;

            string probe = lang == "ru" ? "ПриветБаттлРэпЁёЙйЩщЪъЫыЭэЮюЯя0123456789" : "Az09";
            TMP_FontAsset best = null;
            int bestScore = int.MinValue;
            var seen = new HashSet<IntPtr>();

            try
            {
                foreach (var tmp in Object.FindObjectsOfType<TextMeshProUGUI>())
                {
                    if (tmp == null) continue;
                    if (excludeCanvas != null && tmp.transform.IsChildOf(excludeCanvas.transform)) continue;
                    var f = tmp.font;
                    if (f == null || !seen.Add(f.Pointer)) continue;
                    int sc = ScoreFont(f, probe, true);
                    if (sc > bestScore) { bestScore = sc; best = f; }
                }
            }
            catch { }

            try
            {
                foreach (var f in Resources.FindObjectsOfTypeAll<TMP_FontAsset>())
                {
                    if (f == null || !seen.Add(f.Pointer)) continue;
                    int sc = ScoreFont(f, probe, false);
                    if (sc > bestScore) { bestScore = sc; best = f; }
                }
            }
            catch { }

            _cachedFontLang = lang;
            if (best != null) _cachedFont = best;
            return _cachedFont;
        }

        private static int ScoreFont(TMP_FontAsset f, string probe, bool fromLiveHud)
        {
            if (f == null) return int.MinValue;
            string n = f.name ?? "";
            int score = fromLiveHud ? 35 : 0;
            if (FontHasAll(f, probe, true)) score += 140;
            else if (FontHasAll(f, "ПриветБаттл", true)) score += 90;
            if (FontHasAll(f, probe, false)) score += 35;
            if (FontHasAll(f, "Az09", true)) score += 20;
            if (n.IndexOf("Lexend", StringComparison.OrdinalIgnoreCase) >= 0) score += 28;
            else if (n.IndexOf("Mikado", StringComparison.OrdinalIgnoreCase) >= 0
                  || n.IndexOf("Nunito", StringComparison.OrdinalIgnoreCase) >= 0
                  || n.IndexOf("Noto", StringComparison.OrdinalIgnoreCase) >= 0) score += 18;
            if (n.IndexOf("Icon", StringComparison.OrdinalIgnoreCase) >= 0
                || n.IndexOf("Emoji", StringComparison.OrdinalIgnoreCase) >= 0
                || n.IndexOf("Sprite", StringComparison.OrdinalIgnoreCase) >= 0
                || n.IndexOf("Symbol", StringComparison.OrdinalIgnoreCase) >= 0)
                score -= 90;
            return score;
        }

        private static bool FontHasAll(TMP_FontAsset f, string chars, bool searchFallbacks)
        {
            if (f == null || string.IsNullOrEmpty(chars)) return false;
            for (int i = 0; i < chars.Length; i++)
            {
                bool ok = false;
                try { ok = f.HasCharacter(chars[i], searchFallbacks, false); } catch { }
                if (!ok) return false;
            }
            return true;
        }

        public static string Sanitize(TMP_FontAsset font, string text)
        {
            if (string.IsNullOrEmpty(text)) return "";
            if (font == null) return text;
            StringBuilder sb = null;
            for (int i = 0; i < text.Length; i++)
            {
                char ch = text[i];
                if (ch < 128)
                {
                    if (sb != null) sb.Append(ch);
                    continue;
                }
                bool has = false;
                try { has = font.HasCharacter(ch, true, false); } catch { has = true; }
                if (has)
                {
                    if (sb != null) sb.Append(ch);
                }
                else
                {
                    sb ??= new StringBuilder(text, 0, i, text.Length + 8);
                    switch (ch)
                    {
                        case '\u2212': // minus sign
                        case '\u2014': // em dash
                        case '\u2013': // en dash
                        case '\u2022': // bullet
                            sb.Append('-');
                            break;
                        case '\u00B7': // middle dot
                            sb.Append('|');
                            break;
                        case '\u00AB': // «
                        case '\u00BB': // »
                            sb.Append('"');
                            break;
                        case '\u2026': // …
                            sb.Append("...");
                            break;
                        case '\u2715': // ✕
                            sb.Append('X');
                            break;
                        case '\u00D7': // ×
                            sb.Append('x');
                            break;
                        case '\u2265': // ≥
                            sb.Append(">=");
                            break;
                        case '\u2264': // ≤
                            sb.Append("<=");
                            break;
                        case '\u2713': // ✓
                            sb.Append('+');
                            break;
                        case '\u25C0': // ◀
                            sb.Append('<');
                            break;
                        case '\u25B6': // ▶
                            sb.Append('>');
                            break;
                        case '\u00B0': // °
                            sb.Append('o');
                            break;
                        default:
                            sb.Append(' ');
                            break;
                    }
                }
            }
            return sb != null ? sb.ToString() : text;
        }

        public static GameObject CreateCanvas(string name, int sortOrder, bool withRaycaster)
        {
            var old = GameObject.Find(name);
            if (old != null) Object.Destroy(old);

            var go = new GameObject(name);
            Object.DontDestroyOnLoad(go);
            go.hideFlags = HideFlags.HideAndDontSave;

            var canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = sortOrder;

            var scaler = go.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;

            if (withRaycaster)
                go.AddComponent<GraphicRaycaster>();

            return go;
        }

        public static void EnsureEventSystem()
        {
            if (EventSystem.current != null) return;
            var go = new GameObject("FreestyleBattle_EventSystem");
            Object.DontDestroyOnLoad(go);
            go.hideFlags = HideFlags.HideAndDontSave;
            go.AddComponent<EventSystem>();
            go.AddComponent<StandaloneInputModule>();
        }

        public static RectTransform MakePanel(string name, Transform parent, Color color, Vector2 pos, Vector2 size, bool rounded = true)
        {
            var go = new GameObject(name);
            var rt = go.AddComponent<RectTransform>();
            rt.SetParent(parent, false);
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;

            var img = go.AddComponent<Image>();
            img.sprite = rounded ? RoundedSprite : WhiteSprite;
            img.type = rounded ? Image.Type.Sliced : Image.Type.Simple;
            img.color = color;
            return rt;
        }

        public static RectTransform MakePill(string name, Transform parent, Color color, Vector2 pos, Vector2 size)
        {
            var go = new GameObject(name);
            var rt = go.AddComponent<RectTransform>();
            rt.SetParent(parent, false);
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;

            var img = go.AddComponent<Image>();
            img.sprite = PillSprite;
            img.type = Image.Type.Sliced;
            img.color = color;
            img.raycastTarget = false;
            return rt;
        }

        public static RectTransform MakeBorderedPanel(string name, Transform parent, Color borderColor, Color fillColor, Vector2 pos, Vector2 size, float borderPx, out Image borderImg, out Image fillImg, bool pill = false)
        {
            var outerRt = pill
                ? MakePill(name, parent, borderColor, pos, size)
                : MakePanel(name, parent, borderColor, pos, size, true);
            borderImg = outerRt.GetComponent<Image>();
            borderImg.raycastTarget = false;

            var innerSize = new Vector2(Mathf.Max(4f, size.x - borderPx * 2f), Mathf.Max(4f, size.y - borderPx * 2f));
            var innerRt = pill
                ? MakePill("Inner", outerRt, fillColor, Vector2.zero, innerSize)
                : MakePanel("Inner", outerRt, fillColor, Vector2.zero, innerSize, true);
            fillImg = innerRt.GetComponent<Image>();
            fillImg.raycastTarget = false;
            return innerRt;
        }

        public static Image MakeImage(string name, Transform parent, Sprite sprite, Color color, Vector2 pos, Vector2 size, Image.Type imgType = Image.Type.Simple)
        {
            var go = new GameObject(name);
            var rt = go.AddComponent<RectTransform>();
            rt.SetParent(parent, false);
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;

            var img = go.AddComponent<Image>();
            img.sprite = sprite != null ? sprite : WhiteSprite;
            img.type = imgType;
            img.color = color;
            img.raycastTarget = false;
            return img;
        }

        public static RawImage MakeRawImage(string name, Transform parent, Texture2D tex, Color color, Vector2 pos, Vector2 size, Rect uvRect)
        {
            var go = new GameObject(name);
            var rt = go.AddComponent<RectTransform>();
            rt.SetParent(parent, false);
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;

            var raw = go.AddComponent<RawImage>();
            if (tex != null) raw.texture = tex;
            raw.color = color;
            raw.uvRect = uvRect;
            raw.raycastTarget = false;
            return raw;
        }

        public static TextMeshProUGUI MakeText(string name, Transform parent, string text, float size, Color color, Vector2 pos, Vector2 box, TextAlignmentOptions align = TextAlignmentOptions.Center, FontStyles style = FontStyles.Normal)
        {
            var go = new GameObject(name);
            var rt = go.AddComponent<RectTransform>();
            rt.SetParent(parent, false);
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;

            // SR2's TMP font line-height is ~1.45x fontSize; ensure single-line boxes never clip vertically to 0 glyphs
            bool singleLine = box.y < size * 2.15f;
            rt.sizeDelta = singleLine ? new Vector2(box.x, Mathf.Max(box.y, size * 1.75f)) : box;

            var tmp = go.AddComponent<TextMeshProUGUI>();
            var font = GetFont();
            if (font != null) tmp.font = font;
            tmp.richText = false;
            tmp.fontSize = size;
            tmp.color = color;
            tmp.alignment = align;
            tmp.fontStyle = style;
            if (singleLine)
            {
                tmp.enableWordWrapping = false;
                tmp.overflowMode = TextOverflowModes.Ellipsis;
                tmp.enableAutoSizing = true;
                tmp.fontSizeMax = size;
                tmp.fontSizeMin = Mathf.Max(14f, size * 0.72f);
            }
            else
            {
                tmp.enableWordWrapping = true;
                tmp.overflowMode = TextOverflowModes.Ellipsis;
            }
            tmp.raycastTarget = false;
            tmp.text = Sanitize(font, text);
            return tmp;
        }

        public static Button MakeButton(string name, Transform parent, string label, Vector2 pos, Vector2 size, Color bg, Color fg, float fontSize, Action onClick)
        {
            var rt = MakePanel(name, parent, bg, pos, size, true);
            var btn = rt.gameObject.AddComponent<Button>();
            Stage.ButtonFeedback(btn);
            if (!string.IsNullOrEmpty(label))
                MakeText("Label", rt, label, fontSize, fg, Vector2.zero, new Vector2(size.x - 24f, fontSize * 1.8f), TextAlignmentOptions.Center, FontStyles.Bold);
            if (onClick != null)
                btn.onClick.AddListener(onClick);
            return btn;
        }

        public static TMP_InputField MakeInput(string name, Transform parent, string initialText, string placeholder, Vector2 pos, Vector2 size, bool password = false)
        {
            var rt = MakePanel(name, parent, Stage.Well, pos, size, true);
            var border = MakeImage("Border", rt, BorderOutlineSprite, Color.white, Vector2.zero, size, Image.Type.Sliced);

            var vpGo = new GameObject("Viewport");
            var vpRt = vpGo.AddComponent<RectTransform>();
            vpRt.SetParent(rt, false);
            vpRt.anchorMin = Vector2.zero;
            vpRt.anchorMax = Vector2.one;
            vpRt.offsetMin = new Vector2(11f, 3f);
            vpRt.offsetMax = new Vector2(-11f, -3f);
            vpGo.AddComponent<RectMask2D>();

            var textGo = new GameObject("Text");
            var textRt = textGo.AddComponent<RectTransform>();
            textRt.SetParent(vpRt, false);
            textRt.anchorMin = Vector2.zero;
            textRt.anchorMax = Vector2.one;
            textRt.offsetMin = Vector2.zero;
            textRt.offsetMax = Vector2.zero;

            var tmp = textGo.AddComponent<TextMeshProUGUI>();
            var font = GetFont();
            if (font != null) tmp.font = font;
            tmp.richText = false;
            tmp.fontSize = 20f;
            tmp.color = Color.white;
            tmp.alignment = TextAlignmentOptions.MidlineLeft;
            tmp.enableWordWrapping = false;

            var phGo = new GameObject("Placeholder");
            var phRt = phGo.AddComponent<RectTransform>();
            phRt.SetParent(vpRt, false);
            phRt.anchorMin = Vector2.zero;
            phRt.anchorMax = Vector2.one;
            phRt.offsetMin = Vector2.zero;
            phRt.offsetMax = Vector2.zero;

            var phTmp = phGo.AddComponent<TextMeshProUGUI>();
            if (font != null) phTmp.font = font;
            phTmp.fontSize = 18f;
            phTmp.color = Stage.Muted;
            phTmp.alignment = TextAlignmentOptions.MidlineLeft;
            phTmp.enableWordWrapping = false;
            phTmp.text = Sanitize(font, placeholder ?? "");

            var field = rt.gameObject.AddComponent<TMP_InputField>();
            field.targetGraphic = border;
            var colors = field.colors;
            colors.normalColor = Stage.Line;
            colors.selectedColor = Stage.Mint;
            colors.highlightedColor = Stage.Muted;
            colors.fadeDuration = 0.12f;
            field.colors = colors;
            field.richText = false;
            field.textViewport = vpRt;
            field.textComponent = tmp;
            field.placeholder = phTmp;
            if (font != null) field.fontAsset = font;
            field.contentType = password ? TMP_InputField.ContentType.Password : TMP_InputField.ContentType.Standard;
            field.text = initialText ?? "";
            return field;
        }

        public static void SetInputPassword(TMP_InputField field, bool password)
        {
            if (field == null) return;
            field.contentType = password ? TMP_InputField.ContentType.Password : TMP_InputField.ContentType.Standard;
            try { field.ForceLabelUpdate(); } catch { }
        }

        public static void SetPlaceholder(TMP_InputField field, string text, GameObject excludeCanvas = null)
        {
            if (field == null || field.placeholder == null) return;
            var tmp = field.placeholder.TryCast<TextMeshProUGUI>();
            if (tmp == null) return;
            var font = GetFont(excludeCanvas);
            if (font != null) tmp.font = font;
            tmp.text = Sanitize(font, text ?? "");
        }

        public static void SetModalCursor(bool open)
        {
            try
            {
                Cursor.lockState = open ? CursorLockMode.None : CursorLockMode.Locked;
                Cursor.visible = open;
                var gc = GameContext.Instance;
                var idir = gc != null ? gc.InputDirector : null;
                if (idir != null)
                    idir.UpdateInputMaps(open);
            }
            catch { }
            BattleManager.SetPlayerFrozen(open || BattleManager.IsActive);
        }
    }
}
