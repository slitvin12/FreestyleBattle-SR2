using System;
using Il2Cpp;
using MelonLoader;
using UnityEngine;

[assembly: MelonInfo(typeof(FreestyleBattle.FreestyleBattleMod), "FreestyleBattle", "1.0.0", "VKM / SR2 Port")]
[assembly: MelonGame("MonomiPark", "SlimeRancher2")]

namespace FreestyleBattle
{
    public sealed class FreestyleBattleMod : MelonMod
    {
        public new static HarmonyLib.Harmony Harmony { get; private set; }
        private static string _loadedSaveKey = "";
        private static string _lastActiveLang = "";
        private static float _nextLangCheckAt;
        private static float _nextErrLogAt;

        public override void OnInitializeMelon()
        {
            Cfg.Load();
            if (!Cfg.Enabled)
            {
                MelonLogger.Msg("[FreestyleBattle] Disabled in config.");
                return;
            }

            BeatCatalog.EnsureLoaded();
            Harmony = new HarmonyLib.Harmony("com.freestyle.sr2");
            Hooks.ApplyAll(Harmony);

            AudioEngine.PreloadStaticSounds();
            _lastActiveLang = Cfg.Lang;
            VoskEngine.PreloadAsync(_lastActiveLang);
            MelonLogger.Msg($"[FreestyleBattle] v1.0.0 initialized (lang={Cfg.LanguageSetting}->{_lastActiveLang}).");
        }

        public override void OnSceneWasLoaded(int buildIndex, string sceneName)
        {
            if (!Cfg.Enabled) return;
            string s = sceneName ?? "";

            // Only tear down active state on Main Menu / LoadScene, NOT on additive zone streaming (zoneFields, zoneStrand, etc.)
            bool isMenuOrLoad = s.IndexOf("MainMenu", StringComparison.OrdinalIgnoreCase) >= 0
                             || s.IndexOf("StandaloneStart", StringComparison.OrdinalIgnoreCase) >= 0
                             || s.IndexOf("LoadScene", StringComparison.OrdinalIgnoreCase) >= 0;

            if (isMenuOrLoad)
            {
                _loadedSaveKey = "";
                try { MenuScreens.CloseAll(); } catch { }
                try { TabletScreen.Close(); } catch { }
                try { ShowHud.StopCalibration(); } catch { }
                BattleManager.ResetOnSceneLoad();
                return;
            }

            EnsureSaveStateSynced();
        }

        private static void EnsureSaveStateSynced()
        {
            bool inGameplay = SceneContext.Instance != null && SceneContext.Instance.Player != null;
            if (!inGameplay) return;

            string key = SaveState.ResolveSaveKey();
            if (string.IsNullOrEmpty(key)) key = "default";
            if (!string.Equals(_loadedSaveKey, key, StringComparison.Ordinal))
            {
                _loadedSaveKey = key;
                SaveState.LoadForCurrentSave();
                BattleManager.OnEnteredGameplaySave(key);
            }
        }

        public override void OnUpdate()
        {
            if (!Cfg.Enabled) return;
            SafeTick("SaveSync", EnsureSaveStateSynced);
            SafeTick("LangSync", SyncLanguageIfChanged);
            SafeTick("AudioEngine", AudioEngine.Tick);
            SafeTick("BattleManager", BattleManager.Tick);
            SafeTick("ShowHud", ShowHud.Tick);
            SafeTick("SlimeBubbles", SlimeBubbles.Tick);
            SafeTick("BattleFx", BattleFx.Tick);
            SafeTick("MenuScreens", MenuScreens.Tick);
            SafeTick("DevCmd", DevCmd.Tick);
        }

        private static void SyncLanguageIfChanged()
        {
            float now = Time.unscaledTime;
            if (now < _nextLangCheckAt) return;
            _nextLangCheckAt = now + 0.5f;

            string cur = Cfg.Lang;
            if (!string.Equals(cur, _lastActiveLang, StringComparison.OrdinalIgnoreCase))
            {
                _lastActiveLang = cur;
                VoskEngine.PreloadAsync(cur);
                MelonLogger.Msg($"[FreestyleBattle] Language changed to '{cur}' (setting={Cfg.LanguageSetting}, detected='{Cfg.DetectedLocaleCode}'). Preloading Vosk model.");
            }
        }

        private static void SafeTick(string name, Action fn)
        {
            try { fn(); }
            catch (Exception e)
            {
                float now = Time.unscaledTime;
                if (now >= _nextErrLogAt)
                {
                    _nextErrLogAt = now + 3.0f;
                    MelonLogger.Warning($"[FreestyleBattle] {name}.Tick error: {e.Message}");
                }
            }
        }

        public override void OnApplicationQuit()
        {
            try { MicCapture.Close(); } catch { }
            try { VoskEngine.Shutdown(); } catch { }
        }
    }
}
