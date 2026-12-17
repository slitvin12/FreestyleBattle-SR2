using System;
using System.Collections.Generic;
using Il2Cpp;
using Il2CppMonomiPark.KFC.FirstPerson;
using Il2CppMonomiPark.SlimeRancher;
using Il2CppMonomiPark.SlimeRancher.Damage;
using Il2CppMonomiPark.SlimeRancher.Player.CharacterController;
using Il2CppMonomiPark.SlimeRancher.Player.PlayerItems;
using Il2CppMonomiPark.SlimeRancher.Slime;
using Il2CppMonomiPark.SlimeRancher.UI;
using MelonLoader;
using UnityEngine;
using UnityEngine.InputSystem;
using Object = UnityEngine.Object;

namespace FreestyleBattle
{
    public static class BattleManager
    {
        private static int _nextBattleId = 1;
        private static BattleSession _active;
        private static readonly HashSet<IntPtr> VacUnlockedSlimes = new HashSet<IntPtr>();
        private static readonly Dictionary<IntPtr, float> MobCooldownUntil = new Dictionary<IntPtr, float>();
        private static readonly Dictionary<IntPtr, float> TauntCooldownUntil = new Dictionary<IntPtr, float>();
        private static float _playerCooldownUntil;
        private static float _escConfirmUntil;
        private static float _nextAmbientTauntAt;
        private static float _setupPromptAt = -1f;
        private static bool _setupPromptShownThisSave;
        private static bool _devCmdUsed;
        private static bool _playerFrozen;
        private static bool _savedMobKinematic;
        private static Rigidbody _mobRb;
        private static Vector3 _arenaMobAnchor;

        public static BattleSession Active => _active;
        public static bool IsActive => _active != null && _active.Phase != BattlePhase.Finished;

        public static void NotifyDevCmdUsed()
        {
            _devCmdUsed = true;
            _setupPromptAt = -1f;
        }

        public static void OnEnteredGameplaySave(string saveKey)
        {
            _setupPromptShownThisSave = false;
            _setupPromptAt = !SaveState.Current.SetupDone && !Cfg.Current.SimMode && !_devCmdUsed
                ? Time.unscaledTime + 2.8f
                : -1f;
            _nextAmbientTauntAt = Time.unscaledTime + 9f;
        }

        public static void ResetOnSceneLoad()
        {
            if (_active != null)
            {
                _active.Abort(Loc.T("Смена сцены", "Scene change"));
                _active = null;
            }
            SetPlayerFrozen(false);
            RestoreMobPhysics();
            VacUnlockedSlimes.Clear();
            MobCooldownUntil.Clear();
            TauntCooldownUntil.Clear();
            _playerCooldownUntil = 0f;
            _escConfirmUntil = 0f;
            _setupPromptAt = -1f;
            _setupPromptShownThisSave = false;
            SlimeBubbles.Clear();
            BattleFx.Reset();
        }

        public static void UnlockForVac(GameObject go)
        {
            if (go == null) return;
            var root = ResolveActorRoot(go);
            if (root != null)
                VacUnlockedSlimes.Add(root.Pointer);
        }

        public static bool IsVacUnlocked(GameObject go)
        {
            if (go == null) return false;
            var root = ResolveActorRoot(go);
            return root != null && VacUnlockedSlimes.Contains(root.Pointer);
        }

        public static bool IsPlayerObject(GameObject go)
        {
            if (go == null) return false;
            var sc = SceneContext.Instance;
            if (sc == null) return false;
            var player = sc.Player;
            if (player == null) return false;
            return go == player || go.transform.IsChildOf(player.transform);
        }

        public static bool ShouldBlockCapture(GameObject go)
        {
            if (!Cfg.Enabled || !Cfg.Current.AutoChallengeOnVac) return false;
            if (go == null) return false;
            var root = ResolveActorRoot(go);
            if (root == null) return false;

            if (!TryInspectSlimeTarget(root, out var info)) return false;
            if (info.IsGordo) return false; // Gordos aren't capturable anyway
            if (VacUnlockedSlimes.Contains(root.Pointer)) return false;
            if (!info.IsTarr && !info.IsGordo && SaveState.IsFeared(info.SpeciesKey, info.Tier.Level))
                return false;

            return true;
        }

        public static GameObject FindVacChallengeTarget(VacuumItem vacItem, Il2CppSystem.Collections.Generic.HashSet<GameObject> inVac)
        {
            if (vacItem == null || inVac == null) return null;
            Transform originTf = vacItem.VacOrigin != null ? vacItem.VacOrigin.transform : (Camera.main != null ? Camera.main.transform : null);
            Vector3 origin = originTf != null ? originTf.position : Vector3.zero;
            float maxDist = vacItem.MaxVacDist > 1f ? vacItem.MaxVacDist + 1.5f : 14f;

            GameObject best = null;
            float bestDistSq = float.MaxValue;

            foreach (var go in inVac)
            {
                if (go == null) continue;
                var root = ResolveActorRoot(go);
                if (root == null) continue;
                if (VacUnlockedSlimes.Contains(root.Pointer)) continue;
                if (!TryInspectSlimeTarget(root, out var info)) continue;

                Vector3 delta = root.transform.position - origin;
                float distSq = delta.sqrMagnitude;
                if (originTf != null && distSq > maxDist * maxDist) continue;

                // Quick line-of-sight guard so slimes behind solid walls don't get challenged
                if (originTf != null && distSq > 0.25f)
                {
                    float dist = Mathf.Sqrt(distSq);
                    if (Physics.Raycast(origin, delta / dist, out var hit, dist, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
                    {
                        if (hit.collider != null)
                        {
                            var hitRoot = ResolveActorRoot(hit.collider.gameObject);
                            if (hitRoot != root && !hit.collider.transform.IsChildOf(root.transform))
                                continue;
                        }
                    }
                }

                if (distSq < bestDistSq)
                {
                    bestDistSq = distSq;
                    best = root;
                }
            }
            return best;
        }

        public static bool InterceptVac(VacuumItem vacItem, GameObject targetGo)
        {
            if (!Cfg.Enabled || !Cfg.Current.AutoChallengeOnVac || targetGo == null) return false;
            var root = ResolveActorRoot(targetGo);
            if (root == null) return false;

            if (!TryInspectSlimeTarget(root, out var info)) return false;
            if (VacUnlockedSlimes.Contains(root.Pointer)) return false;

            // Check fear: feared normal/largo/feral species immediately surrender to vacpack (never Tier 5 Tarr/Gordo)
            if (!info.IsTarr && !info.IsGordo && SaveState.IsFeared(info.SpeciesKey, info.Tier.Level))
            {
                VacUnlockedSlimes.Add(root.Pointer);
                if (info.IsFeral)
                {
                    try
                    {
                        var sf = root.GetComponent<SlimeFeral>();
                        if (sf != null) sf.ClearFeral(true);
                    }
                    catch { }
                }
                string fearLine = SlimeVerses.PickFearLine(info.SpeciesKey, info.IsFeral, info.IsTarr, info.IsGordo, SaveState.EffectiveAlias());
                string fearHdr = SlimeVerses.PickAlias(info.SpeciesKey, info.IsLargo, info.IsFeral, info.IsTarr, info.IsGordo, info.DisplayName);
                SlimeBubbles.SayWithHeader(root.transform, fearHdr, fearLine, BubbleStyle.Fear, 2.8f);
                return false;
            }

            // Block capture / suction
            try
            {
                var vac = root.GetComponent<Vacuumable>();
                if (vac != null) vac.PreventCaptureFor(1.2f);
                if (vacItem != null) vacItem.ClearVac();
            }
            catch { }

            if (IsActive) return true;

            float now = Time.unscaledTime;
            if (now < _playerCooldownUntil)
            {
                int rem = Mathf.CeilToInt(_playerCooldownUntil - now);
                ShowHud.ShowToast(Loc.T($"Отдышись перед баттлом: ещё {rem} с", $"Catch your breath before battling: {rem}s left"), false);
                return true;
            }

            StartBattleWithTarget(root, info, "vac");
            return true;
        }

        public static bool InterceptHostileAttack(GameObject attackerGo, GameObject victimGo)
        {
            if (!Cfg.Enabled || !Cfg.Current.AutoChallengeOnHostile) return false;
            if (attackerGo == null || victimGo == null) return false;
            if (!IsPlayerObject(victimGo)) return false;

            var root = ResolveActorRoot(attackerGo);
            if (root == null || !TryInspectSlimeTarget(root, out var info)) return false;
            if (!info.IsTarr && !info.IsFeral) return false;

            if (!info.IsTarr && SaveState.IsFeared(info.SpeciesKey, info.Tier.Level))
            {
                string fearLine = SlimeVerses.PickFearLine(info.SpeciesKey, info.IsFeral, info.IsTarr, info.IsGordo, SaveState.EffectiveAlias());
                string fearHdr = SlimeVerses.PickAlias(info.SpeciesKey, info.IsLargo, info.IsFeral, info.IsTarr, info.IsGordo, info.DisplayName);
                SlimeBubbles.SayWithHeader(root.transform, fearHdr, fearLine, BubbleStyle.Fear, 2.8f);
                if (info.IsFeral)
                {
                    try
                    {
                        var sf = root.GetComponent<SlimeFeral>();
                        if (sf != null) sf.ClearFeral(true);
                    }
                    catch { }
                }
                return true;
            }

            float now = Time.unscaledTime;
            if (now < _playerCooldownUntil) return false;
            if (MobCooldownUntil.TryGetValue(root.Pointer, out float until) && now < until) return false;

            StartBattleWithTarget(root, info, "hostile");
            return true;
        }

        public static void Tick()
        {
            TickFirstTimeSetup();
            CheckGordoVacAim();
            CheckHotkeys();
            TickAmbientSlimePhrase();

            if (_active == null) return;

            if (_active.Phase == BattlePhase.Finished)
            {
                CleanupAfterBattle(_active);
                _active = null;
                return;
            }

            KeepArenaPositions(_active);
            _active.Tick();
        }

        private static void TickFirstTimeSetup()
        {
            if (_setupPromptAt < 0f || _setupPromptShownThisSave) return;
            if (SaveState.Current.SetupDone || Cfg.Current.SimMode || _devCmdUsed)
            {
                _setupPromptAt = -1f;
                return;
            }
            if (Time.unscaledTime < _setupPromptAt) return;
            if (IsActive || MenuScreens.IsAnyModalOpen || HasGameModalOpen()) return;

            var sc = SceneContext.Instance;
            if (sc == null || sc.Player == null) return;

            _setupPromptShownThisSave = true;
            _setupPromptAt = -1f;
            MenuScreens.OpenSettings(MenuScreens.Tab.Setup);
            ShowHud.ShowToast(Loc.T("Добро пожаловать в Freestyle Battle! Настрой псевдоним и судью (или нажми Esc)", "Welcome to Freestyle Battle! Set up your alias & judge (or press Esc)"), true);
        }

        private static void TickAmbientSlimePhrase()
        {
            if (!Cfg.Enabled) return;
            if (IsActive || MenuScreens.IsAnyModalOpen) return;

            float now = Time.unscaledTime;
            if (now < _nextAmbientTauntAt) return;
            _nextAmbientTauntAt = now + UnityEngine.Random.Range(8.5f, 12.5f);

            TriggerAmbientPhraseNow(respectCooldown: true, maxDist: 7.5f, forceTaunt: false);
        }

        public static bool TriggerAmbientTauntNow(bool respectCooldown = false)
        {
            return TriggerAmbientPhraseNow(respectCooldown, 12.0f, forceTaunt: true);
        }

        public static bool TriggerAmbientPhraseNow(bool respectCooldown = false, float maxDist = 11.5f, bool forceTaunt = false)
        {
            var cam = Camera.main;
            if (cam == null) return false;
            var sc = SceneContext.Instance;
            if (sc == null || sc.Player == null) return false;

            float now = Time.unscaledTime;
            GameObject chosen = null;
            SlimeInfo chosenInfo = null;
            float bestDist = maxDist;

            GameObject fallback = null;
            SlimeInfo fallbackInfo = null;
            float bestFallbackDist = maxDist;

            foreach (var ident in Object.FindObjectsOfType<Identifiable>())
            {
                if (ident == null || ident.gameObject == null) continue;
                var go = ident.gameObject;
                if (respectCooldown && TauntCooldownUntil.TryGetValue(go.Pointer, out float cd) && now < cd)
                    continue;
                if (!TryInspectSlimeTarget(go, out var inf)) continue;

                Vector3 toMob = go.transform.position - cam.transform.position;
                float d = toMob.magnitude;
                if (d < 0.5f || d >= maxDist) continue;

                float dot = Vector3.Dot(cam.transform.forward, toMob / d);
                if (dot >= 0.35f)
                {
                    if (d < bestDist)
                    {
                        bestDist = d;
                        chosen = go;
                        chosenInfo = inf;
                    }
                }
                else if (!respectCooldown && d < bestFallbackDist)
                {
                    bestFallbackDist = d;
                    fallback = go;
                    fallbackInfo = inf;
                }
            }

            if (chosen == null && !respectCooldown)
            {
                chosen = fallback;
                chosenInfo = fallbackInfo;
            }

            if (chosen == null || chosenInfo == null) return false;

            bool feared = !chosenInfo.IsTarr && !chosenInfo.IsGordo && SaveState.IsFeared(chosenInfo.SpeciesKey, chosenInfo.Tier.Level);
            string alias = SlimeVerses.PickAlias(chosenInfo.SpeciesKey, chosenInfo.IsLargo, chosenInfo.IsFeral, chosenInfo.IsTarr, chosenInfo.IsGordo, chosenInfo.DisplayName);

            string text;
            BubbleStyle style;
            if (forceTaunt)
            {
                string sk = chosenInfo.IsGordo ? "gordo" : (chosenInfo.IsTarr ? "tarr" : (chosenInfo.IsFeral ? "feral" : chosenInfo.SpeciesKey));
                text = SlimeVerses.PickTaunt(sk, SaveState.Current.Loyalty, SaveState.EffectiveAlias(), Cfg.Lang);
                style = BubbleStyle.Hostile;
            }
            else
            {
                text = SlimeVerses.PickAmbientPhrase(chosenInfo.SpeciesKey, chosenInfo.IsFeral, chosenInfo.IsTarr, chosenInfo.IsGordo, SaveState.EffectiveAlias(), SaveState.Current.Loyalty, feared, Cfg.Lang);
                style = feared
                    ? BubbleStyle.Fear
                    : ((chosenInfo.IsTarr || chosenInfo.IsFeral || SaveState.Current.Loyalty <= -20) ? BubbleStyle.Hostile : BubbleStyle.Intro);
            }

            TauntCooldownUntil[chosen.Pointer] = now + 32f;
            SlimeBubbles.SayWithHeader(chosen.transform, alias, text, style, 3.4f);
            return true;
        }

        private static void CheckGordoVacAim()
        {
            if (!Cfg.Enabled || !Cfg.Current.AllowGordoBattle || IsActive) return;
            if (MenuScreens.IsAnyModalOpen) return;
            if (Time.unscaledTime < _playerCooldownUntil) return;

            var player = SceneContext.Instance != null ? SceneContext.Instance.Player : null;
            if (player == null || Camera.main == null) return;

            VacuumItem vacItem = null;
            try { vacItem = player.GetComponentInChildren<VacuumItem>(); } catch { }
            if (vacItem == null || vacItem._vacMode != VacuumItem.VacMode.VAC) return;

            var cam = Camera.main.transform;
            if (Physics.Raycast(cam.position, cam.forward, out var hit, 9.5f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            {
                var gordo = hit.collider != null ? hit.collider.GetComponentInParent<GordoEat>() : null;
                if (gordo != null && gordo.CanEat())
                {
                    try { vacItem.ClearVac(); } catch { }
                    if (TryInspectSlimeTarget(gordo.gameObject, out var info))
                        StartBattleWithTarget(gordo.gameObject, info, "vac_gordo");
                }
            }
        }

        private static void CheckHotkeys()
        {
            var kb = Keyboard.current;
            if (kb == null) return;

            bool escPressed = kb.escapeKey != null && kb.escapeKey.wasPressedThisFrame;
            if (IsActive)
            {
                // EnterResult already stored the record and applied the outcome.
                if (_active.Phase == BattlePhase.Result && kb.jKey != null && kb.jKey.wasPressedThisFrame)
                {
                    CleanupAfterBattle(_active);
                    _active = null;
                    _escConfirmUntil = 0;
                    TabletScreen.Open();
                    return;
                }
                if (escPressed)
                {
                    float now = Time.unscaledTime;
                    if (now <= _escConfirmUntil)
                    {
                        _escConfirmUntil = 0f;
                        _active.Abort(Loc.T("Сдача по Esc", "Forfeit via Esc"));
                        ShowHud.ShowToast(Loc.T("Ты сдалась! Баттл остановлен.", "You forfeited! Battle stopped."), false);
                    }
                    else
                    {
                        _escConfirmUntil = now + 2.5f;
                        ShowHud.ShowToast(Loc.T("Нажми Esc ещё раз — сдаться", "Press Esc again to forfeit"), false);
                    }
                }
                return;
            }

            if (escPressed && ShowHud.IsCalibrating)
            {
                ShowHud.StopCalibration();
                MenuScreens.OpenSettings(MenuScreens.Tab.Mic);
                return;
            }

            if (kb.f8Key != null && kb.f8Key.wasPressedThisFrame)
            {
                if (MenuScreens.IsSettingsOpen) MenuScreens.CloseAll();
                else MenuScreens.OpenSettings(MenuScreens.Tab.Setup);
                return;
            }

            if (kb.jKey != null && kb.jKey.wasPressedThisFrame)
            {
                if (TabletScreen.IsOpen) TabletScreen.Close();
                else if (!MenuScreens.IsSettingsOpen && !HasGameModalOpen()) TabletScreen.Open();
                return;
            }

            if (escPressed && (MenuScreens.IsSettingsOpen || TabletScreen.IsOpen))
            {
                if (!SaveState.Current.SetupDone && MenuScreens.IsSettingsOpen)
                {
                    SaveState.Current.Alias = SaveState.EffectiveAlias();
                    SaveState.Current.SetupDone = true;
                    SaveState.Save();
                }
                MenuScreens.CloseAll();
                TabletScreen.Close();
                return;
            }

            if (kb.bKey != null && kb.bKey.wasPressedThisFrame && !MenuScreens.IsAnyModalOpen && !HasGameModalOpen())
            {
                TryChallengeAimedOrNearest();
            }
        }

        public static bool TryChallengeAimedOrNearest(string speciesFilter = null)
        {
            if (IsActive) return false;
            var cam = Camera.main;
            if (cam == null) return false;

            GameObject chosen = null;
            if (string.IsNullOrWhiteSpace(speciesFilter))
            {
                if (Physics.Raycast(cam.transform.position, cam.transform.forward, out var hit, 12f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
                {
                    if (hit.collider != null)
                    {
                        var g = hit.collider.GetComponentInParent<GordoEat>();
                        if (g != null && g.CanEat()) chosen = g.gameObject;
                        else
                        {
                            var root = ResolveActorRoot(hit.collider.gameObject);
                            if (root != null && TryInspectSlimeTarget(root, out _))
                                chosen = root;
                        }
                    }
                }
            }

            if (chosen == null)
            {
                float bestDist = 18f;
                foreach (var ident in Object.FindObjectsOfType<Identifiable>())
                {
                    if (ident == null || ident.gameObject == null) continue;
                    if (!TryInspectSlimeTarget(ident.gameObject, out var inf)) continue;
                    if (!string.IsNullOrWhiteSpace(speciesFilter) && !string.Equals(inf.SpeciesKey, speciesFilter, StringComparison.OrdinalIgnoreCase))
                        continue;
                    float d = Vector3.Distance(cam.transform.position, ident.transform.position);
                    if (d < bestDist)
                    {
                        bestDist = d;
                        chosen = ident.gameObject;
                    }
                }
            }

            if (chosen == null || !TryInspectSlimeTarget(chosen, out var targetInfo))
            {
                ShowHud.ShowToast(Loc.T("Рядом нет подходящего слайма для баттла", "No eligible slime nearby to battle"), false);
                return false;
            }

            return StartBattleWithTarget(chosen, targetInfo, "manual");
        }

        public static bool StartBattleWithTarget(GameObject root, SlimeInfo info, string source)
        {
            if (IsActive || root == null) return false;
            if (MenuScreens.IsSettingsOpen) MenuScreens.CloseAll();
            if (TabletScreen.IsOpen) TabletScreen.Close();
            if (ShowHud.IsCalibrating) ShowHud.StopCalibration();

            if (!SaveState.Current.SetupDone)
            {
                // Auto-fill alias and let them battle immediately (F8 always available for fine setup)
                SaveState.Current.Alias = SaveState.EffectiveAlias();
                SaveState.Current.SetupDone = true;
                SaveState.Save();
            }

            string judgeMode = SaveState.EffectiveJudgeMode();
            if (judgeMode != "rhythm" && !Cfg.Current.SimMode && !AiJudge.HasAnyKeyForMode(judgeMode))
            {
                judgeMode = "rhythm";
                ShowHud.ShowToast(Loc.T("Нет API-ключа — баттл судит только ритм (настройка: F8)", "No API key — using Rhythm-only judge (setup: F8)"), false);
            }

            var beat = BeatCatalog.PickForTier(info.Tier.Level);
            if (beat == null)
            {
                ShowHud.ShowToast(Loc.T("Не найдены биты в UserData/FreestyleBattle/beats", "No beats found in UserData/FreestyleBattle/beats"), false);
                return false;
            }

            string lang = Cfg.Lang;
            string playerAlias = SaveState.EffectiveAlias();
            int wins = SaveState.GetWins(info.SpeciesKey);
            int maxWins = info.Tier.MaxWins;

            var verses = SlimeVerses.PickVerses(info.SpeciesKey, info.IsFeral, info.IsTarr, info.IsGordo, info.Tier.Level, info.Tier.Rounds, info.Tier.Lines);
            var words = RhymeBank.ForRounds(lang, info.Tier.Rounds, info.Tier.Lines, info.Tier.Level, SaveState.Current.WordsEasy, Cfg.Current.MatMode, SaveState.Current.RecentRhymes);

            var plan = new BattlePlan
            {
                Id = _nextBattleId++,
                MobSpecies = info.SpeciesKey,
                MobName = info.DisplayName,
                MobAlias = SlimeVerses.PickAlias(info.SpeciesKey, info.IsLargo, info.IsFeral, info.IsTarr, info.IsGordo, info.DisplayName),
                MobLang = SlimeVerses.SlimeLanguageLabel(info.SpeciesKey, info.IsLargo, info.IsFeral, info.IsTarr, info.IsGordo, lang),
                Intro = SlimeVerses.PickIntro(info.SpeciesKey, info.IsFeral, info.IsTarr, info.IsGordo, playerAlias, SaveState.Current.Loyalty, wins, maxWins),
                TierLevel = info.Tier.Level,
                Stage = Math.Min(maxWins, wins + 1),
                ChallengeCount = Math.Min(maxWins, wins + 1),
                ChallengeMax = maxWins,
                IsLargo = info.IsLargo,
                IsFeral = info.IsFeral,
                IsTarr = info.IsTarr,
                IsGordo = info.IsGordo,
                Beat = beat,
                WindowBeats = info.Tier.Window,
                Threshold = info.Tier.Threshold,
                Verses = verses,
                Words = words,
                Loyalty = SaveState.Current.Loyalty,
                Lang = lang,
                JudgeMode = judgeMode,
                WinLine = SlimeVerses.PickWinLine(info.SpeciesKey, info.IsFeral, info.IsTarr, info.IsGordo, playerAlias, SaveState.Current.Loyalty),
                LoseLine = SlimeVerses.PickLoseLine(info.SpeciesKey, info.IsFeral, info.IsTarr, info.IsGordo, playerAlias, SaveState.Current.Loyalty)
            };

            SetupArena(root, info.IsGordo);
            _active = new BattleSession(plan, root, info.Icon);
            MelonLogger.Msg($"[FreestyleBattle] Battle #{plan.Id} started ({source}): {plan.MobAlias} [{plan.MobSpecies}, T{plan.TierLevel}] beat={beat.Id} judge={judgeMode}");
            return true;
        }

        private static void SetupArena(GameObject mobGo, bool isGordo)
        {
            SetPlayerFrozen(true);

            var player = SceneContext.Instance != null ? SceneContext.Instance.Player : null;
            if (player != null && mobGo != null)
            {
                if (isGordo)
                {
                    _arenaMobAnchor = mobGo.transform.position;
                    _mobRb = null;
                }
                else
                {
                    Vector3 pPos = player.transform.position;
                    Vector3 dir = mobGo.transform.position - pPos;
                    dir.y = 0f;
                    if (dir.sqrMagnitude < 0.01f) dir = player.transform.forward;
                    dir.Normalize();

                    float dist = 3.2f;
                    Vector3 spot = pPos + dir * dist;
                    if (Physics.Raycast(spot + Vector3.up * 2.5f, Vector3.down, out var hit, 6f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
                        spot.y = hit.point.y + 0.45f;
                    else
                        spot.y = pPos.y + 0.35f;

                    _arenaMobAnchor = spot;
                    mobGo.transform.position = spot;

                    _mobRb = mobGo.GetComponent<Rigidbody>();
                    if (_mobRb != null)
                    {
                        _savedMobKinematic = _mobRb.isKinematic;
                        _mobRb.isKinematic = true;
                    }
                }
            }
        }

        private static void KeepArenaPositions(BattleSession s)
        {
            var player = SceneContext.Instance != null ? SceneContext.Instance.Player : null;
            if (player == null || s.MobGo == null) return;

            if (!s.Plan.IsGordo)
            {
                Vector3 bounce = BattleFx.CurrentSlimeBounceOffset;
                s.MobGo.transform.position = _arenaMobAnchor + bounce;

                Vector3 lookDir = player.transform.position - s.MobGo.transform.position;
                lookDir.y = 0f;
                if (lookDir.sqrMagnitude > 0.001f)
                    s.MobGo.transform.rotation = Quaternion.LookRotation(lookDir.normalized, Vector3.up);
            }

            // Aim camera cleanly towards opponent face
            Vector3 target = s.MobGo.transform.position + Vector3.up * (s.Plan.IsGordo ? 1.8f : 0.45f);
            Vector3 camPos = Camera.main != null ? Camera.main.transform.position : player.transform.position + Vector3.up * 1.6f;
            Vector3 toTarget = target - camPos;
            if (toTarget.sqrMagnitude > 0.01f)
            {
                Quaternion q = Quaternion.LookRotation(toTarget.normalized, Vector3.up);
                Vector3 euler = q.eulerAngles;
                if (euler.x > 180f) euler.x -= 360f;
                euler.x = Mathf.Clamp(euler.x, -45f, 45f);

                foreach (var fc in Object.FindObjectsOfType<FirstPersonCameraController>())
                {
                    if (fc != null) fc.SetRotation(Quaternion.Euler(euler.x, euler.y, 0f));
                }
            }
        }

        public static void ApplyOutcome(BattleSession s)
        {
            if (s == null) return;
            var mobGo = s.MobGo;
            var plan = s.Plan;

            if (s.FinalOutcome == "WIN")
            {
                int newWins = SaveState.AddWin(plan.MobSpecies, plan.ChallengeMax);
                if (newWins >= plan.ChallengeMax)
                {
                    ShowHud.ShowToast(Loc.T(plan.Lang, $"Тебя боятся все слаймы вида «{plan.MobName}»!", $"All {plan.MobName} slimes now fear you!"), true);
                }

                if (mobGo != null)
                {
                    if (plan.IsGordo)
                    {
                        try
                        {
                            var ge = mobGo.GetComponent<GordoEat>();
                            if (ge == null) ge = mobGo.GetComponentInParent<GordoEat>();
                            if (ge != null && ge.CanEat())
                                ge.ImmediateReachedTarget();
                        }
                        catch (Exception e) { MelonLogger.Warning("[FreestyleBattle] Gordo burst failed: " + e.Message); }
                    }
                    else if (plan.IsTarr)
                    {
                        try { Destroyer.DestroyActor(mobGo, "FreestyleBattle.Roast", false); }
                        catch { try { Object.Destroy(mobGo); } catch { } }
                    }
                    else
                    {
                        UnlockForVac(mobGo);
                        if (plan.IsFeral)
                        {
                            try
                            {
                                var sf = mobGo.GetComponent<SlimeFeral>();
                                if (sf != null) sf.ClearFeral(true);
                            }
                            catch { }
                        }
                        try
                        {
                            var emo = mobGo.GetComponent<SlimeEmotions>();
                            if (emo != null) emo.Adjust(SlimeEmotions.Emotion.FEAR, 0.8f);
                        }
                        catch { }
                    }
                }
            }
            else if (s.FinalOutcome == "LOSE")
            {
                int margin = Math.Max(1, s.FinalThresholdPct - s.FinalPlayerPct);
                int baseDmg = 12 + margin / 2 + plan.TierLevel * 4;
                int dmgAmount = Math.Clamp(Mathf.RoundToInt(baseDmg * LoyaltyMath.DamageFactor(SaveState.Current.Loyalty)), 10, 120);
                DamagePlayer(dmgAmount, mobGo);
            }
        }

        private static void CleanupAfterBattle(BattleSession s)
        {
            s.CleanupAudioAndMic();
            SetPlayerFrozen(false);
            RestoreMobPhysics();

            float now = Time.unscaledTime;
            _playerCooldownUntil = now + 4.0f;
            if (s.MobGo != null)
                MobCooldownUntil[s.MobGo.Pointer] = now + 22.0f;
        }

        public static void SetPlayerFrozen(bool freeze)
        {
            if (_playerFrozen == freeze) return;
            _playerFrozen = freeze;
            try
            {
                var player = SceneContext.Instance != null ? SceneContext.Instance.Player : null;
                if (player != null)
                {
                    var cc = player.GetComponent<SRCharacterController>();
                    if (cc != null) cc.SetFreeze(freeze);
                }
            }
            catch { }
        }

        private static void RestoreMobPhysics()
        {
            if (_mobRb != null)
            {
                try { _mobRb.isKinematic = _savedMobKinematic; } catch { }
                _mobRb = null;
            }
        }

        private static void DamagePlayer(int amount, GameObject fromGo)
        {
            var sc = SceneContext.Instance;
            var player = sc != null ? sc.Player : null;
            if (player == null || amount <= 0) return;
            var pd = player.GetComponent<PlayerDamageable>();
            if (pd == null) pd = player.GetComponentInChildren<PlayerDamageable>();
            if (pd == null) return;
            try
            {
                DamageSourceDefinition src = null;
                if (fromGo != null)
                {
                    var ap = fromGo.GetComponent<AttackPlayer>();
                    if (ap != null && ap._damageSource != null) src = ap._damageSource;
                    if (src == null)
                    {
                        var dm = fromGo.GetComponent<Damager>();
                        if (dm != null && dm.DamageSource != null) src = dm.DamageSource;
                    }
                }
                if (src == null)
                {
                    foreach (var d in Resources.FindObjectsOfTypeAll<DamageSourceDefinition>())
                    {
                        if (d != null) { src = d; break; }
                    }
                }
                var dmg = new Damage { Amount = amount, DamageSource = src, SourceObject = fromGo };
                pd.Damage(dmg);
            }
            catch { }
        }

        public static void ForceEndBattleWithResult(bool win, float acc = 0.99f, bool immediateResult = false)
        {
            if (!IsActive || _active == null) return;
            _active.ForceFinishForDev(win, acc, immediateResult);
        }

        private static GameObject ResolveActorRoot(GameObject go)
        {
            if (go == null) return null;
            var ge = go.GetComponentInParent<GordoEat>();
            if (ge != null) return ge.gameObject;
            var id = go.GetComponentInParent<Identifiable>();
            if (id != null) return id.gameObject;
            var rb = go.GetComponentInParent<Rigidbody>();
            return rb != null ? rb.gameObject : go;
        }

        private static bool HasGameModalOpen()
        {
            try
            {
                if (Cursor.lockState != CursorLockMode.Locked && Cursor.visible) return true;
                var gc = GameContext.Instance;
                var uid = gc != null ? gc.UIDirector : null;
                var top = uid != null ? uid.TopStackableUI : null;
                if (top == null || top.WasCollected) return false;
                if (top.TryCast<HudUI>() != null) return false;
                return true;
            }
            catch { return false; }
        }

        public sealed class SlimeInfo
        {
            public string SpeciesKey;
            public string DisplayName;
            public bool IsLargo;
            public bool IsFeral;
            public bool IsTarr;
            public bool IsGordo;
            public TierSpec Tier;
            public Sprite Icon;
        }

        public static bool TryInspectSlimeTarget(GameObject root, out SlimeInfo info)
        {
            info = null;
            if (root == null) return false;

            // 1. Gordo?
            var gordo = root.GetComponent<GordoEat>();
            if (gordo == null) gordo = root.GetComponentInParent<GordoEat>();
            if (gordo != null)
            {
                var def = gordo.SlimeDefinition;
                string gSuffix = Loc.T("Гордо", "Gordo");
                string gName = def != null ? SafeDisplayName(def, def.Name) + " " + gSuffix : gSuffix;
                Sprite gIcon = null;
                if (def != null)
                {
                    try { gIcon = def.Icon != null ? def.Icon : def.icon; } catch { }
                }
                info = new SlimeInfo
                {
                    SpeciesKey = "gordo",
                    DisplayName = gName,
                    IsGordo = true,
                    Tier = TierSpec.Five,
                    Icon = gIcon
                };
                return true;
            }

            // 2. Identifiable slime / largo / tarr?
            IdentifiableType identType = null;
            try { IdentifiableType.TryGetId(root, out identType); } catch { }
            if (identType == null) return false;

            var slimeDef = identType.TryCast<SlimeDefinition>();
            if (slimeDef == null) return false;

            string rawName = !string.IsNullOrWhiteSpace(slimeDef.Name) ? slimeDef.Name : slimeDef.name;
            string refId = slimeDef.ReferenceId ?? rawName;
            bool isTarr = refId.IndexOf("Tarr", StringComparison.OrdinalIgnoreCase) >= 0
                       || rawName.IndexOf("Tarr", StringComparison.OrdinalIgnoreCase) >= 0;
            bool isLargo = slimeDef.IsLargo;
            bool isFeral = false;
            try
            {
                var sf = root.GetComponent<SlimeFeral>();
                if (sf != null && sf.IsFeral()) isFeral = true;
            }
            catch { }

            string speciesKey = NormalizeSpeciesKey(rawName, slimeDef, isTarr);
            string dispName = SafeDisplayName(slimeDef, rawName);
            Sprite sIcon = null;
            try { sIcon = slimeDef.Icon != null ? slimeDef.Icon : slimeDef.icon; } catch { }

            info = new SlimeInfo
            {
                SpeciesKey = speciesKey,
                DisplayName = dispName,
                IsLargo = isLargo,
                IsFeral = isFeral,
                IsTarr = isTarr,
                IsGordo = false,
                Tier = TierSpec.ForSlime(speciesKey, isLargo, isFeral, isTarr, false),
                Icon = sIcon
            };
            return true;
        }

        private static string NormalizeSpeciesKey(string rawName, SlimeDefinition def, bool isTarr)
        {
            if (isTarr) return "tarr";
            if (def != null && def.IsLargo && def.BaseSlimes != null && def.BaseSlimes.Length > 0 && def.BaseSlimes[0] != null)
            {
                string b0 = def.BaseSlimes[0].Name ?? def.BaseSlimes[0].name ?? "";
                if (!string.IsNullOrWhiteSpace(b0)) rawName = b0;
            }

            string s = (rawName ?? "").Trim();
            foreach (var prefix in new[] { "Slime", "slime" })
            {
                if (s.EndsWith(prefix, StringComparison.OrdinalIgnoreCase) && s.Length > prefix.Length)
                    s = s.Substring(0, s.Length - prefix.Length);
            }
            return s.Trim().ToLowerInvariant();
        }

        private static string SafeDisplayName(IdentifiableType t, string fallback)
        {
            try
            {
                if (t != null && t.LocalizedName != null)
                {
                    string s = t.LocalizedName.GetLocalizedString();
                    if (!string.IsNullOrWhiteSpace(s))
                    {
                        // Avoid leaking game-locale Cyrillic when mod language is explicitly forced to EN
                        if (Cfg.IsRussian || !ContainsCyrillic(s))
                            return s;
                    }
                }
            }
            catch { }
            return string.IsNullOrWhiteSpace(fallback) ? Loc.T("Слайм", "Slime") : FormatCamelFallback(fallback);
        }

        private static bool ContainsCyrillic(string s)
        {
            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];
                if (c >= '\u0400' && c <= '\u04FF') return true;
            }
            return false;
        }

        private static string FormatCamelFallback(string raw)
        {
            string s = (raw ?? "").Trim();
            if (s.Length == 0) return Loc.T("Слайм", "Slime");
            var sb = new System.Text.StringBuilder(s.Length + 4);
            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];
                if (i > 0 && char.IsUpper(c) && char.IsLower(s[i - 1]))
                    sb.Append(' ');
                sb.Append(c);
            }
            return sb.ToString();
        }
    }
}
