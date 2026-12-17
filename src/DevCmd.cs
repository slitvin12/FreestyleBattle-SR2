using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Il2Cpp;
using Il2CppMonomiPark.SlimeRancher;
using MelonLoader;
using UnityEngine;
using Object = UnityEngine.Object;

namespace FreestyleBattle
{
    public static class DevCmd
    {
        private static float _nextPoll;
        private static Task<AiJudge.TestResult> _aiTask;
        private static readonly List<GameObject> DevSpawned = new List<GameObject>();

        public static void Tick()
        {
            if (_aiTask != null && _aiTask.IsCompleted)
            {
                var r = _aiTask.Status == TaskStatus.RanToCompletion && _aiTask.Result != null
                    ? _aiTask.Result
                    : new AiJudge.TestResult { Ok = false, Msg = "error" };
                _aiTask = null;
                Out("[testai] " + r.Msg);
            }

            if (!Cfg.Current.Diagnostics) return;
            float now = Time.unscaledTime;
            if (now < _nextPoll) return;
            _nextPoll = now + 0.25f;

            if (!File.Exists(Cfg.CmdPath)) return;

            string raw;
            try
            {
                raw = File.ReadAllText(Cfg.CmdPath, Encoding.UTF8);
                File.Delete(Cfg.CmdPath);
            }
            catch { return; }

            BattleManager.NotifyDevCmdUsed();

            var sb = new StringBuilder();
            foreach (var line in raw.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries))
            {
                string trimmed = line.Trim();
                if (string.IsNullOrEmpty(trimmed) || trimmed.StartsWith("#")) continue;
                foreach (var sub in trimmed.Split(';'))
                {
                    string cmd = sub.Trim();
                    if (!string.IsNullOrEmpty(cmd))
                        RunOne(cmd, sb);
                }
            }

            if (sb.Length > 0) Out(sb.ToString().TrimEnd());
        }

        private static void RunOne(string cmd, StringBuilder sb)
        {
            var parts = cmd.Split((char[])null, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 0) return;
            string op = parts[0].ToLowerInvariant();

            switch (op)
            {
                case "status":
                {
                    var act = BattleManager.Active;
                    string bInfo = act != null
                        ? $"phase={act.Phase} round={act.CurrentRound + 1}/{act.Plan.Rounds} beat={act.CurrentBeat:0.00} deg={act.LiveDegrees} hold={act.DevHoldPhase} mob='{act.Plan.MobAlias}'"
                        : "phase=None";
                    sb.AppendLine($"active={BattleManager.IsActive} {bInfo} lang={Cfg.LanguageSetting}({Cfg.Lang}) detected='{Cfg.DetectedLocaleCode}' sim={Cfg.Current.SimMode}({Cfg.Current.SimAccuracy:0.00}) vosk_ru={VoskEngine.IsReady("ru")} vosk_en={VoskEngine.IsReady("en")} mic={MicCapture.IsOpen} beats={BeatCatalog.All.Count} loyalty={SaveState.Current.Loyalty} history={SaveState.Current.History.Count} setup={SaveState.Current.SetupDone}");
                    break;
                }

                case "lang":
                    if (parts.Length >= 2)
                    {
                        Cfg.Current.Language = Cfg.NormalizeLangSetting(parts[1]);
                        Cfg.InvalidateLocaleCache();
                        Cfg.Save();
                        VoskEngine.PreloadAsync(Cfg.Lang);
                    }
                    else
                    {
                        Cfg.InvalidateLocaleCache();
                    }
                    sb.AppendLine($"lang={Cfg.LanguageSetting} effective={Cfg.Lang} detected='{Cfg.DetectedLocaleCode}' display='{Loc.LangName()}'");
                    break;

                case "vosk":
                    sb.AppendLine($"ru: ready={VoskEngine.IsReady("ru")} loading={VoskEngine.IsLoading("ru")} err='{VoskEngine.GetError("ru")}'");
                    sb.AppendLine($"en: ready={VoskEngine.IsReady("en")} loading={VoskEngine.IsLoading("en")} err='{VoskEngine.GetError("en")}'");
                    break;

                case "mic":
                    var devs = MicCapture.ListDevices();
                    sb.AppendLine($"mic open={MicCapture.IsOpen} level={MicCapture.Level:0.000} err='{MicCapture.LastError}' count={devs.Count}");
                    for (int i = 0; i < devs.Count; i++) sb.AppendLine($"  [{i}] {devs[i]}");
                    break;

                case "sim":
                    if (parts.Length >= 2 && parts[1].Equals("off", StringComparison.OrdinalIgnoreCase))
                    {
                        Cfg.Current.SimMode = false;
                        Cfg.Save();
                        sb.AppendLine("sim=false");
                    }
                    else
                    {
                        Cfg.Current.SimMode = true;
                        if (parts.Length >= 2 && float.TryParse(parts[1], NumberStyles.Float, CultureInfo.InvariantCulture, out float acc))
                            Cfg.Current.SimAccuracy = Math.Clamp(acc, 0f, 1f);
                        else if (parts.Length >= 3 && float.TryParse(parts[2], NumberStyles.Float, CultureInfo.InvariantCulture, out float acc2))
                            Cfg.Current.SimAccuracy = Math.Clamp(acc2, 0f, 1f);
                        Cfg.Save();
                        sb.AppendLine($"sim=true acc={Cfg.Current.SimAccuracy:0.00}");
                    }
                    break;

                case "start":
                {
                    string filter = parts.Length >= 2 && !parts[1].Equals("nearest", StringComparison.OrdinalIgnoreCase) ? parts[1] : null;
                    bool ok = BattleManager.TryChallengeAimedOrNearest(filter);
                    sb.AppendLine($"start({filter ?? "nearest"})={ok}");
                    break;
                }

                case "stop":
                    if (BattleManager.Active != null) BattleManager.Active.Abort("dev stop");
                    ShowHud.StopCalibration();
                    MenuScreens.CloseAll();
                    TabletScreen.Close();
                    sb.AppendLine("stopped");
                    break;

                case "win":
                {
                    if (!BattleManager.IsActive || BattleManager.Active == null)
                    {
                        sb.AppendLine("win: no active battle");
                        break;
                    }
                    float acc = 0.99f;
                    if (parts.Length >= 2 && float.TryParse(parts[1], NumberStyles.Float, CultureInfo.InvariantCulture, out float parsed))
                        acc = Math.Clamp(parsed, 0f, 1f);
                    bool immediate = parts.Length >= 3 && parts[2].Equals("now", StringComparison.OrdinalIgnoreCase);
                    BattleManager.ForceEndBattleWithResult(true, acc, immediate);
                    sb.AppendLine($"win acc={acc:0.00} phase={BattleManager.Active?.Phase} deg={BattleManager.Active?.LiveDegrees}");
                    break;
                }

                case "lose":
                {
                    if (!BattleManager.IsActive || BattleManager.Active == null)
                    {
                        sb.AppendLine("lose: no active battle");
                        break;
                    }
                    float acc = 0.15f;
                    if (parts.Length >= 2 && float.TryParse(parts[1], NumberStyles.Float, CultureInfo.InvariantCulture, out float parsed))
                        acc = Math.Clamp(parsed, 0f, 1f);
                    bool immediate = parts.Length >= 3 && parts[2].Equals("now", StringComparison.OrdinalIgnoreCase);
                    BattleManager.ForceEndBattleWithResult(false, acc, immediate);
                    sb.AppendLine($"lose acc={acc:0.00} phase={BattleManager.Active?.Phase}");
                    break;
                }

                case "phase":
                case "jump":
                {
                    var act = BattleManager.Active;
                    if (act == null || !BattleManager.IsActive)
                    {
                        sb.AppendLine($"{op}: no active battle");
                        break;
                    }
                    if (parts.Length < 2)
                    {
                        sb.AppendLine($"phase={act.Phase} round={act.CurrentRound + 1}/{act.Plan.Rounds} beat={act.CurrentBeat:0.00} mobLine={act.CurrentMobLineIdx} playerLine={act.CurrentPlayerLineIdx} acc={act.LiveAccuracy:0.00} deg={act.LiveDegrees} hold={act.DevHoldPhase}");
                        break;
                    }
                    float acc = 0.99f;
                    if (parts.Length >= 3 && float.TryParse(parts[2], NumberStyles.Float, CultureInfo.InvariantCulture, out float parsed))
                        acc = Math.Clamp(parsed, 0f, 1f);
                    bool jumped = act.JumpToPhase(parts[1], acc);
                    sb.AppendLine($"{op}({parts[1]})={jumped} phase={act.Phase} beat={act.CurrentBeat:0.00} outcome={act.FinalOutcome} pct={act.FinalPlayerPct}% deg={act.LiveDegrees}");
                    break;
                }

                case "hold":
                {
                    var act = BattleManager.Active;
                    if (act == null || !BattleManager.IsActive)
                    {
                        sb.AppendLine("hold: no active battle");
                        break;
                    }
                    if (parts.Length >= 2)
                        act.DevHoldPhase = parts[1].Equals("on", StringComparison.OrdinalIgnoreCase) || parts[1] == "1" || parts[1].Equals("true", StringComparison.OrdinalIgnoreCase);
                    else
                        act.DevHoldPhase = !act.DevHoldPhase;
                    sb.AppendLine($"hold={act.DevHoldPhase} phase={act.Phase}");
                    break;
                }

                case "grade":
                {
                    var act = BattleManager.Active;
                    if (act == null || !BattleManager.IsActive)
                    {
                        sb.AppendLine("grade: no active battle");
                        break;
                    }
                    string gStr = parts.Length >= 2 ? parts[1].ToLowerInvariant() : "perfect";
                    Grade g = gStr switch
                    {
                        "perfect" or "cold" => Grade.Perfect,
                        "good" => Grade.Good,
                        "ok" => Grade.Ok,
                        _ => Grade.Miss
                    };
                    var rl = act.ForceGradeCurrentLine(g);
                    sb.AppendLine(rl != null
                        ? $"grade {rl.Word}={rl.Grade} combo={act.Tracker.CurrentCombo} acc={act.LiveAccuracy:0.00} deg={act.LiveDegrees}"
                        : "grade: no line");
                    break;
                }

                case "spawn":
                    HandleSpawn(parts, sb);
                    break;

                case "vaccheck":
                    HandleVacCheck(parts, sb);
                    break;

                case "taunt":
                    sb.AppendLine("taunt=" + BattleManager.TriggerAmbientTauntNow(respectCooldown: false));
                    break;

                case "quip":
                    sb.AppendLine("quip=" + BattleManager.TriggerAmbientPhraseNow(respectCooldown: false, maxDist: 16f, forceTaunt: false));
                    break;

                case "beat":
                    if (parts.Length >= 2 && parts[1].Equals("stop", StringComparison.OrdinalIgnoreCase))
                    {
                        AudioEngine.StopBeatImmediate();
                        sb.AppendLine("beat stopped");
                    }
                    else if (parts.Length >= 2)
                    {
                        var b = BeatCatalog.Find(parts[1]);
                        if (b == null) { sb.AppendLine("beat not found: " + parts[1]); break; }
                        AudioEngine.LoadClipAsync("beat_" + b.Id, Path.Combine(Cfg.BeatsDir, b.File), clip =>
                        {
                            if (clip != null) AudioEngine.PlayBeat(b, clip);
                            Out($"beat {b.Id} loaded={clip != null} playing={AudioEngine.IsBeatPlaying} beatPos={AudioEngine.CurrentBeatPosition:0.00}");
                        });
                        sb.AppendLine("loading beat " + b.Id);
                    }
                    break;

                case "hud":
                    string target = parts.Length >= 2 ? parts[1].ToLowerInvariant() : "setup";
                    MenuScreens.CloseAll();
                    TabletScreen.Close();
                    if (target == "setup") MenuScreens.OpenSettings(MenuScreens.Tab.Setup);
                    else if (target == "api") MenuScreens.OpenSettings(MenuScreens.Tab.Api);
                    else if (target == "mic") MenuScreens.OpenSettings(MenuScreens.Tab.Mic);
                    else if (target == "help") MenuScreens.OpenSettings(MenuScreens.Tab.Help);
                    else if (target == "tablet") TabletScreen.Open();
                    else if (target == "close" || target == "off") { /* already closed above */ }
                    sb.AppendLine("hud=" + target);
                    break;

                case "say":
                    string txt = cmd.Length > 4 ? cmd.Substring(4).Trim() : Loc.T("Привет, слайм!", "Hey there, slime!");
                    var cam = Camera.main;
                    if (cam != null)
                        SlimeBubbles.Say(cam.transform, txt, BubbleStyle.Rap, 3f);
                    ShowHud.ShowToast(txt, true);
                    sb.AppendLine("said: " + txt);
                    break;

                case "loyalty":
                    if (parts.Length >= 2 && int.TryParse(parts[1], out int lval))
                    {
                        SaveState.Current.Loyalty = Math.Clamp(lval, -100, 100);
                        SaveState.Save();
                    }
                    sb.AppendLine("loyalty=" + SaveState.Current.Loyalty);
                    break;

                case "progress":
                    if (parts.Length >= 2 && parts[1].Equals("reset", StringComparison.OrdinalIgnoreCase))
                    {
                        SaveState.ResetProgress();
                        sb.AppendLine("progress reset");
                    }
                    else
                    {
                        foreach (var kv in SaveState.Current.SpeciesWins)
                            sb.AppendLine($"  {kv.Key}: {kv.Value}");
                        if (SaveState.Current.SpeciesWins.Count == 0) sb.AppendLine("  empty");
                    }
                    break;

                case "testai":
                    _aiTask = AiJudge.TestConnectionAsync(SaveState.EffectiveJudgeMode());
                    sb.AppendLine("testing ai...");
                    break;

                default:
                    sb.AppendLine("unknown cmd: " + op);
                    break;
            }
        }

        private static void HandleSpawn(string[] parts, StringBuilder sb)
        {
            if (parts.Length < 2)
            {
                sb.AppendLine("usage: spawn <ident> [n] [dist] [feral] | spawn clear");
                return;
            }

            if (parts[1].Equals("clear", StringComparison.OrdinalIgnoreCase))
            {
                int removed = 0;
                for (int i = 0; i < DevSpawned.Count; i++)
                {
                    var g = DevSpawned[i];
                    if (g != null)
                    {
                        try { Destroyer.DestroyActor(g, "FreestyleBattle.DevSpawn", true); removed++; } catch { }
                    }
                }
                DevSpawned.Clear();
                sb.AppendLine($"spawn clear: {removed} removed");
                return;
            }

            var sc = SceneContext.Instance;
            var cam = Camera.main;
            if (sc == null || sc.GameModel == null || sc.RegionRegistry == null || cam == null)
            {
                sb.AppendLine("spawn: gameplay scene not ready");
                return;
            }

            string wanted = parts[1].Trim();
            IdentifiableType identType = null;
            IdentifiableType slimeFallback = null;
            foreach (var x in Resources.FindObjectsOfTypeAll<IdentifiableType>())
            {
                if (x == null) continue;
                if (string.Equals(x.name, wanted, StringComparison.OrdinalIgnoreCase))
                {
                    identType = x;
                    break;
                }
                if (slimeFallback == null && string.Equals(x.name, wanted + "Slime", StringComparison.OrdinalIgnoreCase))
                    slimeFallback = x;
            }
            if (identType == null) identType = slimeFallback;
            if (identType == null)
            {
                sb.AppendLine("spawn: unknown ident " + wanted);
                return;
            }

            int count = 1;
            float dist = 3.5f;
            bool makeFeral = false;
            int numIdx = 0;
            for (int i = 2; i < parts.Length; i++)
            {
                if (parts[i].Equals("feral", StringComparison.OrdinalIgnoreCase)) { makeFeral = true; continue; }
                if (numIdx == 0 && int.TryParse(parts[i], out int n)) { count = Math.Clamp(n, 1, 10); numIdx++; }
                else if (float.TryParse(parts[i], NumberStyles.Float, CultureInfo.InvariantCulture, out float d)) { dist = Math.Clamp(d, 1.5f, 15f); numIdx++; }
            }

            Vector3 fwd = cam.transform.forward;
            fwd.y = 0f;
            fwd = fwd.sqrMagnitude > 1e-6f ? fwd.normalized : Vector3.forward;
            Vector3 right = Vector3.Cross(Vector3.up, fwd);
            var group = sc.RegionRegistry.CurrentSceneGroup;

            int made = 0;
            for (int i = 0; i < count; i++)
            {
                Vector3 pos = cam.transform.position + fwd * dist + right * ((i - (count - 1) * 0.5f) * 1.4f);
                if (Physics.Raycast(pos + Vector3.up * 3f, Vector3.down, out var hit, 20f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
                    pos = hit.point + Vector3.up * 0.55f;

                try
                {
                    var model = sc.GameModel.InstantiateActorModel(identType, group, pos, Quaternion.LookRotation(-fwd, Vector3.up), false);
                    if (model != null)
                    {
                        var go = InstantiationHelpers.InstantiateActorFromModel(model);
                        if (go != null)
                        {
                            if (makeFeral)
                            {
                                var sf = go.GetComponent<SlimeFeral>();
                                if (sf != null) sf.MakeFeral();
                            }
                            DevSpawned.Add(go);
                            made++;
                        }
                    }
                }
                catch (Exception e)
                {
                    sb.AppendLine("spawn err: " + e.Message);
                }
            }
            sb.AppendLine($"spawn {identType.name}{(makeFeral ? " feral" : "")}: {made}/{count} at {dist:0.0}m");
        }

        private static void HandleVacCheck(string[] parts, StringBuilder sb)
        {
            var cam = Camera.main;
            if (cam == null) { sb.AppendLine("vaccheck: no camera"); return; }

            bool triggerNearest = parts.Length >= 2 && parts[1].Equals("trigger", StringComparison.OrdinalIgnoreCase);
            float radius = 15f;
            if (parts.Length >= 2 && !triggerNearest && float.TryParse(parts[1], NumberStyles.Float, CultureInfo.InvariantCulture, out float r))
                radius = Math.Clamp(r, 2f, 50f);

            var found = new List<(float dist, GameObject go, BattleManager.SlimeInfo info)>();
            foreach (var ident in Object.FindObjectsOfType<Identifiable>())
            {
                if (ident == null || ident.gameObject == null) continue;
                float d = Vector3.Distance(cam.transform.position, ident.transform.position);
                if (d > radius) continue;
                if (!BattleManager.TryInspectSlimeTarget(ident.gameObject, out var info)) continue;
                found.Add((d, ident.gameObject, info));
            }
            found.Sort((a, b) => a.dist.CompareTo(b.dist));

            if (found.Count == 0)
            {
                sb.AppendLine($"vaccheck(r={radius:0.0}m): 0 slimes");
                return;
            }

            if (triggerNearest)
            {
                var top = found[0];
                bool blocked = BattleManager.InterceptVac(null, top.go);
                sb.AppendLine($"vaccheck trigger {top.go.name} [{top.info.SpeciesKey}] blocked={blocked} battleActive={BattleManager.IsActive} unlocked={BattleManager.IsVacUnlocked(top.go)}");
                return;
            }

            int show = Math.Min(found.Count, 8);
            sb.AppendLine($"vaccheck(r={radius:0.0}m): {found.Count} slimes (showing {show})");
            for (int i = 0; i < show; i++)
            {
                var it = found[i];
                var vac = it.go.GetComponent<Vacuumable>();
                bool canCap = false;
                if (vac != null)
                {
                    try { canCap = vac.CanCapture(); } catch { }
                }
                bool unlocked = BattleManager.IsVacUnlocked(it.go);
                bool feared = !it.info.IsTarr && !it.info.IsGordo && SaveState.IsFeared(it.info.SpeciesKey, it.info.Tier.Level);
                bool blocked = BattleManager.ShouldBlockCapture(it.go);
                sb.AppendLine($"  {it.dist:0.0}m {it.go.name} [{it.info.SpeciesKey} T{it.info.Tier.Level}] unlocked={unlocked} feared={feared} block={blocked} canCapture={canCap}");
            }
        }

        private static void Out(string text)
        {
            MelonLogger.Msg("[FreestyleBattle] " + text);
            try
            {
                Directory.CreateDirectory(Cfg.UserDataDir);
                File.WriteAllText(Cfg.OutPath, text + Environment.NewLine, new UTF8Encoding(false));
            }
            catch { }
        }
    }
}
