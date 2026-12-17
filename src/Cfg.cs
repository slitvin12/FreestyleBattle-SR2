using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.Json;
using Il2Cpp;
using MelonLoader;
using UnityEngine;
using UnityEngine.Localization.Settings;

namespace FreestyleBattle
{
    public static class Cfg
    {
        public static readonly string UserDataDir = Path.Combine("UserData", "FreestyleBattle");
        public static readonly string ConfigPath = Path.Combine(UserDataDir, "config.json");
        public static readonly string SavesDir = Path.Combine(UserDataDir, "saves");
        public static readonly string BeatsDir = Path.Combine(UserDataDir, "beats");
        public static readonly string SoundsDir = Path.Combine(UserDataDir, "sounds");
        public static readonly string RhymesDir = Path.Combine(UserDataDir, "rhymes");
        public static readonly string GuiDir = Path.Combine(UserDataDir, "gui");
        public static readonly string VoskNativesDir = Path.Combine(UserDataDir, "vosk", "natives");
        public static readonly string VoskModelsDir = Path.Combine(UserDataDir, "vosk", "models");
        public static readonly string CmdPath = Path.Combine(UserDataDir, "cmd.txt");
        public static readonly string OutPath = Path.Combine(UserDataDir, "out.txt");

        public sealed class Data
        {
            public bool Enabled { get; set; } = true;
            public string Language { get; set; } = "auto"; // "auto" | "ru" | "en"
            public string Alias { get; set; } = "";
            public string JudgeMode { get; set; } = "rhythm"; // "rhythm" | "fast" | "accurate"
            public bool WordsEasy { get; set; } = false;
            public bool MatMode { get; set; } = false;

            // AI Judge settings
            public string GeminiKey { get; set; } = "";
            public string GeminiModelFast { get; set; } = "gemini-2.5-flash";
            public string GeminiModelAccurate { get; set; } = "gemini-2.5-pro";
            public string GroqKey { get; set; } = "";
            public string GroqModel { get; set; } = "llama-3.3-70b-versatile";
            public string GroqWhisper { get; set; } = "whisper-large-v3";
            public string CustomUrl { get; set; } = "";
            public string CustomKey { get; set; } = "";
            public string CustomModel { get; set; } = "";
            public string CustomAudio { get; set; } = "input_audio"; // "input_audio" | "chat" | "none"
            public string Proxy { get; set; } = "";
            public float AiWeight { get; set; } = 0.6f;
            public int AiTimeoutFastSec { get; set; } = 15;
            public int AiTimeoutSec { get; set; } = 35;

            // Mic & Audio
            public string MicDevice { get; set; } = "";
            public int LatencyMs { get; set; } = 0;
            public float BeatVolume { get; set; } = 0.72f;
            public float SlimeRapVolume { get; set; } = 0.85f;
            public float SfxVolume { get; set; } = 0.85f;

            // Gameplay & Visuals
            public bool FancyHud { get; set; } = true;
            public bool ColdFx { get; set; } = true;
            public bool AutoChallengeOnVac { get; set; } = true;
            public bool AutoChallengeOnHostile { get; set; } = true;
            public bool AllowGordoBattle { get; set; } = true;
            public bool LoyaltyEnabled { get; set; } = true;
            public float LoyaltyLineChance { get; set; } = 0.35f;

            // Simulation & Dev
            public bool SimMode { get; set; } = false;
            public float SimAccuracy { get; set; } = 0.85f;
            public bool Diagnostics { get; set; } = true;
        }

        public static Data Current { get; private set; } = new Data();

        private static string _cachedGameLang = "";
        private static string _cachedLocaleCode = "";
        private static float _cacheUntil = -1f;

        public static bool Enabled => Current.Enabled;
        public static string LanguageSetting => NormalizeLangSetting(Current.Language);
        public static string Lang => LanguageSetting == "auto" ? DetectGameLang() : LanguageSetting;
        public static bool IsRussian => Lang == "ru";
        public static string DetectedLocaleCode
        {
            get
            {
                DetectGameLang();
                return _cachedLocaleCode;
            }
        }

        private static readonly JsonSerializerOptions JsonOpts = new JsonSerializerOptions
        {
            WriteIndented = true,
            ReadCommentHandling = JsonCommentHandling.Skip,
            AllowTrailingCommas = true
        };

        public static void Load()
        {
            try
            {
                Directory.CreateDirectory(UserDataDir);
                Directory.CreateDirectory(SavesDir);

                if (File.Exists(ConfigPath))
                {
                    string json = File.ReadAllText(ConfigPath, Encoding.UTF8);
                    var loaded = JsonSerializer.Deserialize<Data>(json, JsonOpts);
                    if (loaded != null)
                        Current = loaded;
                }
                else
                {
                    Current = new Data();
                }

                Sanitize();
                Save();
            }
            catch (Exception e)
            {
                MelonLogger.Warning("[FreestyleBattle] Cfg.Load failed: " + e.Message);
                Current = new Data();
            }
        }

        public static void Save()
        {
            try
            {
                Sanitize();
                Directory.CreateDirectory(UserDataDir);
                string json = JsonSerializer.Serialize(Current, JsonOpts);
                File.WriteAllText(ConfigPath, json, new UTF8Encoding(false));
            }
            catch (Exception e)
            {
                MelonLogger.Warning("[FreestyleBattle] Cfg.Save failed: " + e.Message);
            }
        }

        public static void InvalidateLocaleCache()
        {
            _cacheUntil = -1f;
        }

        public static string CycleLanguage()
        {
            Current.Language = LanguageSetting switch
            {
                "auto" => "ru",
                "ru" => "en",
                _ => "auto"
            };
            InvalidateLocaleCache();
            Save();
            return Current.Language;
        }

        public static string DetectGameLang()
        {
            float now = 0f;
            bool hasClock = false;
            try
            {
                now = Time.unscaledTime;
                hasClock = true;
            }
            catch { }

            if (hasClock && !string.IsNullOrEmpty(_cachedGameLang) && now < _cacheUntil)
                return _cachedGameLang;

            string code = ReadGameLocaleCode();
            string resolved;
            float ttl;
            if (!string.IsNullOrEmpty(code))
            {
                _cachedLocaleCode = code;
                resolved = code.Trim().StartsWith("ru", StringComparison.OrdinalIgnoreCase) ? "ru" : "en";
                ttl = 0.5f;
            }
            else
            {
                _cachedLocaleCode = "";
                string ui = "";
                try { ui = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName ?? ""; } catch { }
                resolved = ui.Equals("ru", StringComparison.OrdinalIgnoreCase) ? "ru" : "en";
                ttl = 0.25f;
            }

            _cachedGameLang = resolved;
            if (hasClock) _cacheUntil = now + ttl;
            return resolved;
        }

        private static string ReadGameLocaleCode()
        {
            try
            {
                var sys = SystemContext.Instance;
                if (sys != null)
                {
                    var dir = sys.LocalizationDirector;
                    if (dir != null)
                    {
                        string code = dir.GetCurrentLocaleCode();
                        if (!string.IsNullOrWhiteSpace(code)) return code.Trim();
                    }
                }
            }
            catch { }

            try
            {
                var loc = LocalizationSettings.SelectedLocale;
                if (loc != null)
                {
                    string code = loc.Identifier.Code;
                    if (!string.IsNullOrWhiteSpace(code)) return code.Trim();
                }
            }
            catch { }

            return "";
        }

        public static string NormalizeLangSetting(string setting)
        {
            if (string.IsNullOrWhiteSpace(setting)) return "auto";
            string s = setting.Trim().ToLowerInvariant();
            if (s == "auto") return "auto";
            if (s.StartsWith("ru", StringComparison.Ordinal)) return "ru";
            if (s.StartsWith("en", StringComparison.Ordinal)) return "en";
            return "auto";
        }

        public static string NormalizeLang(string lang)
        {
            if (string.IsNullOrWhiteSpace(lang)) return DetectGameLang();
            string s = lang.Trim().ToLowerInvariant();
            if (s == "auto") return DetectGameLang();
            if (s.StartsWith("ru", StringComparison.Ordinal)) return "ru";
            if (s.StartsWith("en", StringComparison.Ordinal)) return "en";
            return DetectGameLang();
        }

        public static string NormalizeJudge(string mode)
        {
            if (string.IsNullOrWhiteSpace(mode)) return "rhythm";
            string m = mode.Trim().ToLowerInvariant();
            if (m == "fast" || m == "accurate") return m;
            return "rhythm";
        }

        private static void Sanitize()
        {
            if (Current == null) Current = new Data();
            Current.Language = NormalizeLangSetting(Current.Language);
            Current.JudgeMode = NormalizeJudge(Current.JudgeMode);
            Current.Alias ??= "";
            Current.GeminiKey ??= "";
            Current.GeminiModelFast = string.IsNullOrWhiteSpace(Current.GeminiModelFast) ? "gemini-2.5-flash" : Current.GeminiModelFast.Trim();
            Current.GeminiModelAccurate = string.IsNullOrWhiteSpace(Current.GeminiModelAccurate) ? "gemini-2.5-pro" : Current.GeminiModelAccurate.Trim();
            Current.GroqKey ??= "";
            Current.GroqModel = string.IsNullOrWhiteSpace(Current.GroqModel) ? "llama-3.3-70b-versatile" : Current.GroqModel.Trim();
            Current.GroqWhisper = string.IsNullOrWhiteSpace(Current.GroqWhisper) ? "whisper-large-v3" : Current.GroqWhisper.Trim();
            Current.CustomUrl ??= "";
            Current.CustomKey ??= "";
            Current.CustomModel ??= "";
            string ca = (Current.CustomAudio ?? "input_audio").Trim().ToLowerInvariant();
            Current.CustomAudio = (ca == "chat" || ca == "none") ? ca : "input_audio";
            Current.Proxy ??= "";
            Current.AiWeight = Math.Clamp(Current.AiWeight, 0f, 1f);
            Current.AiTimeoutFastSec = Math.Clamp(Current.AiTimeoutFastSec, 4, 60);
            Current.AiTimeoutSec = Math.Clamp(Current.AiTimeoutSec, 6, 90);
            Current.MicDevice ??= "";
            Current.LatencyMs = Math.Clamp(Current.LatencyMs, -400, 600);
            Current.BeatVolume = Math.Clamp(Current.BeatVolume, 0f, 1f);
            Current.SlimeRapVolume = Math.Clamp(Current.SlimeRapVolume, 0f, 1f);
            Current.SfxVolume = Math.Clamp(Current.SfxVolume, 0f, 1f);
            Current.LoyaltyLineChance = Math.Clamp(Current.LoyaltyLineChance, 0f, 1f);
            Current.SimAccuracy = Math.Clamp(Current.SimAccuracy, 0f, 1f);
        }
    }
}
