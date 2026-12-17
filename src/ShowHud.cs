using System;
using System.Collections.Generic;
using Il2CppTMPro;
using UnityEngine;
using UnityEngine.UI;
using static FreestyleBattle.Stage;
using static FreestyleBattle.Loc;
using Object = UnityEngine.Object;

namespace FreestyleBattle
{
    public static class ShowHud
    {
        private sealed class SnowParticle
        {
            public RectTransform Rt;
            public Image Img;
            public float X;
            public float Y;
            public float Speed;
            public float SwayAmp;
            public float SwayFreq;
            public float Phase;
            public float Spin;
        }

        private sealed class TableRowUi
        {
            public RectTransform RowRt;
            public Image ActiveFrame;
            public readonly Image[] CellBgs = new Image[4];
            public readonly Image[] CellUnderlines = new Image[4];
            public readonly Image[] BeatDots = new Image[3];
            public readonly TextMeshProUGUI[] CellTexts = new TextMeshProUGUI[4];
        }

        private const int VisibleRows = 5;
        private static readonly Color ColIce = new Color(0.74f, 0.96f, 1.00f, 1f);
        private static readonly Color ColMobPlate = new Color(1.00f, 0.69f, 0.48f, 1f);
        private static readonly Color ColMobPlateDim = new Color(0.62f, 0.44f, 0.34f, 0.92f);
        private static readonly Color ColPlayerPlate = new Color(0.96f, 0.49f, 0.47f, 1f);
        private static readonly Color ColThermoWarm = new Color(0.96f, 0.52f, 0.44f, 1f);
        private static readonly Color ColThermoCold = new Color(0.46f, 0.78f, 0.98f, 1f);
        private static readonly Color ColThreshOrange = new Color(1.00f, 0.60f, 0.24f, 1f);
        private static readonly Color ColSplitLeft = new Color(0.067f, 0.094f, 0.204f, 0.97f);
        private static readonly Color ColSplitRight = new Color(0.165f, 0.071f, 0.157f, 0.97f);

        private static GameObject _canvasGo;
        private static RectTransform _canvasRt;

        // --- 0. Frost & Cold VFX Layer ---
        private static readonly Image[] _frostCorners = new Image[4];
        private static RawImage _iciclesTop;
        private static RectTransform _iciclesTopRt;
        private static Image _freezeTint;
        private static RawImage _screenCracks;
        private static Image _shatterFlash;
        private static readonly List<SnowParticle> _snowflakes = new List<SnowParticle>();
        private static bool _wasAbsoluteZero;
        private static float _zeroShatterAt = -100f;

        // --- 1. Fullscreen Split-Screen VS Intro ---
        private static GameObject _introGo;
        private static RectTransform _introLeftCardRt;
        private static RectTransform _introRightCardRt;
        private static RectTransform _introVsRt;
        private static Image _introMobPortraitImg;
        private static TextMeshProUGUI _introPlayerName;
        private static TextMeshProUGUI _introMobName;
        private static TextMeshProUGUI _introMobSub;
        private static Image _introTierBg;
        private static TextMeshProUGUI _introTierText;
        private static readonly Image[] _introDots = new Image[4];
        private static float _introEnteredAt;
        private static BattlePhase _lastPhase = BattlePhase.Idle;

        // --- 2. Compact Top VS Pill + Turn Banner + 3-2-1 Countdown ---
        private static GameObject _topHudGo;
        private static TextMeshProUGUI _topPlayerText;
        private static TextMeshProUGUI _topVsText;
        private static TextMeshProUGUI _topMobTierText;
        private static GameObject _turnBannerGo;
        private static RectTransform _turnBannerRt;
        private static Image _turnBannerBorder;
        private static TextMeshProUGUI _turnBannerShadow;
        private static TextMeshProUGUI _turnBannerText;

        private static GameObject _countdownGo;
        private static RectTransform _countdownRt;
        private static Image _countdownBorder;
        private static Image _countdownGlow;
        private static TextMeshProUGUI _countdownShadow;
        private static TextMeshProUGUI _countdownText;

        // --- 3. 5-Row Scrolling Karaoke Table ---
        private static GameObject _tableGo;
        private static RectTransform _tableInnerRt;
        private static Image _tableBorder;
        private static Image _tableTabBg;
        private static TextMeshProUGUI _tableTabText;
        private static Image _micActiveDot;
        private static TextMeshProUGUI _heardText;
        private static RectTransform _micBarFillRt;
        private static Image _micBarFillImg;
        private static float _micBarShown;

        private static readonly TableRowUi[] _rows = new TableRowUi[VisibleRows];
        private static RectTransform _ballRt;
        private static Image _ballImg;
        private static Image _ballGlowImg;
        private static readonly RectTransform[] _ballTrailRts = new RectTransform[4];
        private static readonly Image[] _ballTrailImgs = new Image[4];
        private static readonly Vector2[] _ballHistory = new Vector2[4];
        private static bool _ballHistoryInit;

        private static GameObject _gradePopupGo;
        private static RectTransform _gradePopupRt;
        private static Image _gradePopupBg;
        private static TextMeshProUGUI _gradePopup;
        private static TextMeshProUGUI _gradeDeltaText;

        private static GameObject _comboGo;
        private static RectTransform _comboRt;
        private static Image _comboBg;
        private static TextMeshProUGUI _comboText;
        private static int _lastComboShown;
        private static float _comboPulseAt;

        // --- 4. Right-Side Labeled Thermometer ---
        private static GameObject _thermoGo;
        private static RectTransform _thermoRt;
        private static Image _thermoCardBorder;
        private static RectTransform _thermoFillRt;
        private static Image _thermoFillImg;
        private static Image _thermoBulbImg;
        private static RectTransform _thermoThreshRt;
        private static RawImage _thermoTopIcicles;
        private static Image _thermoColdIcon;
        private static Image _thermoHotIcon;
        private static TextMeshProUGUI _thermoHotLabel;
        private static TextMeshProUGUI _thermoDegText;
        private static RawImage _thermoCracks;
        private static double _shownAcc = 0.333;
        private static float _thermoShakeUntil;

        // --- 5. Judging Card ---
        private static GameObject _judgingGo;
        private static RectTransform _judgingRt;
        private static TextMeshProUGUI _judgingTitle;
        private static TextMeshProUGUI _judgingSub;
        private static RectTransform _judgingBarFillRt;
        private static TextMeshProUGUI _judgingMeta;

        // --- 6. Result Screen (Top Verdict + Loyalty + Bottom Judge Card + VS Bar) ---
        private static GameObject _resultGo;
        private static RectTransform _resultTopRt;
        private static TextMeshProUGUI _resHeadlineShadow;
        private static TextMeshProUGUI _resHeadline;
        private static TextMeshProUGUI _resTempShadow;
        private static TextMeshProUGUI _resTemp;

        private static GameObject _resLoyaltyGo;
        private static Image _resLoyaltyBorder;
        private static Image _resLoyaltyBg;
        private static TextMeshProUGUI _resLoyaltyText;

        private static RectTransform _resCardRt;
        private static Image _resCardBorder;
        private static Image _resTabBg;
        private static TextMeshProUGUI _resTabText;
        private static Image _resMobBoxBorder;
        private static Image _resMobBoxBg;
        private static TextMeshProUGUI _resMobLabel;
        private static TextMeshProUGUI _resMobTemp;
        private static TextMeshProUGUI _resChevron;
        private static Image _resPlayerBoxBorder;
        private static Image _resPlayerBoxBg;
        private static TextMeshProUGUI _resPlayerLabel;
        private static TextMeshProUGUI _resPlayerTemp;
        private static TextMeshProUGUI _resQuoteText;
        private static TextMeshProUGUI _resFooterText;
        private static float _resultEnteredAt;

        // --- 7. Calibration Panel ---
        private static GameObject _calGo;
        private static Image _calBorder;
        private static Image _calPulseRing;
        private static RectTransform _calPulseRingRt;
        private static TextMeshProUGUI _calTitle;
        private static TextMeshProUGUI _calProgress;
        private static readonly Image[] _calDots = new Image[8];
        private static bool _calibrating;
        private static double _calStartBeat;
        private static int _calLastBeat = -1;
        private static float _calBeatPulseAt;
        private static readonly List<double> _calOffsetsMs = new List<double>();
        private static bool _calBeatHitRecorded;

        // --- 8. Toast ---
        private static GameObject _toastGo;
        private static RectTransform _toastRt;
        private static CanvasGroup _toastGroup;
        private static TextMeshProUGUI _toastText;
        private static Image _toastBg;
        private static Image _toastAccent;
        private static float _toastUntil;

        public static bool IsCalibrating => _calibrating;

        public static void ShowToast(string msg, bool positive = false)
        {
            if (string.IsNullOrWhiteSpace(msg)) return;
            EnsureBuilt();
            var font = UiKit.GetFont(_canvasGo);
            if (font != null) _toastText.font = font;
            _toastText.text = UiKit.Sanitize(font, msg);
            _toastBg.color = Base;
            _toastAccent.color = positive ? Mint : Gold;
            _toastUntil = Time.unscaledTime + (BattleManager.IsActive ? 2.6f : 3.4f);
            _toastGroup.alpha = 1f;
            if (_toastRt != null)
            {
                var cur = BattleManager.Active;
                _toastRt.anchoredPosition = new Vector2(0f, (cur != null && cur.Phase == BattlePhase.Result) ? 228f : 326f);
            }
            _toastGo.SetActive(true);
        }

        public static void StartCalibration()
        {
            EnsureBuilt();
            if (!MicCapture.IsOpen && !MicCapture.Open(Cfg.Current.MicDevice))
            {
                ShowToast(T("Микрофон не открылся: ", "Microphone failed to open: ") + MicCapture.LastError, false);
                return;
            }
            _calibrating = true;
            _calOffsetsMs.Clear();
            _calLastBeat = -1;
            _calBeatHitRecorded = false;
            _calBeatPulseAt = Time.unscaledTime;
            MicCapture.ConsumeOnset();
            AudioEngine.PlayMetronome(90);
            _calStartBeat = AudioEngine.CurrentBeatPosition;
            _calGo.SetActive(true);
            ShowToast(T("Два такта отсчёта, потом говори «та» на каждый щелчок!", "Two bars of count-in, then say \"ta\" on every click!"), true);
        }

        public static void StopCalibration()
        {
            if (!_calibrating) return;
            _calibrating = false;
            if (_calGo != null) _calGo.SetActive(false);
            AudioEngine.StopBeatImmediate();
            if (!BattleManager.IsActive)
                MicCapture.Close();
        }

        public static void Tick()
        {
            TabletScreen.RefreshIfLocaleChanged();

            if (_toastGo != null && _toastGo.activeSelf)
            {
                float rem = _toastUntil - Time.unscaledTime;
                if (rem <= 0f) _toastGo.SetActive(false);
                else
                {
                    _toastGroup.alpha = rem < 0.35f ? Mathf.Clamp01(rem / 0.35f) : 1f;
                    var cur = BattleManager.Active;
                    float ty = (cur != null && cur.Phase == BattlePhase.Result) ? 228f : 326f;
                    if (_toastRt != null) _toastRt.anchoredPosition = new Vector2(0f, ty);
                }
            }

            if (_calibrating)
            {
                TickCalibration();
                return;
            }

            var s = BattleManager.Active;
            if (s == null || s.Phase == BattlePhase.Finished || s.Phase == BattlePhase.LoadingBeat)
            {
                HideBattlePanels();
                _wasAbsoluteZero = false;
                _lastPhase = BattlePhase.Idle;
                _shownAcc = 0.333;
                _ballHistoryInit = false;
                return;
            }

            EnsureBuilt();
            UpdateBattleHud(s);
        }

        private static void TickCalibration()
        {
            if (!AudioEngine.IsBeatPlaying) return;
            double rel = AudioEngine.CurrentBeatPosition - _calStartBeat;
            int beatIdx = (int)Math.Floor(rel);
            var font = UiKit.GetFont(_canvasGo);
            if (font != null)
            {
                _calTitle.font = font;
                _calProgress.font = font;
            }

            if (beatIdx != _calLastBeat)
            {
                _calLastBeat = beatIdx;
                _calBeatHitRecorded = false;
                _calBeatPulseAt = Time.unscaledTime;
            }

            float age = Time.unscaledTime - _calBeatPulseAt;
            float p = Mathf.Clamp01(1f - age / 0.32f);
            float scale = Mathf.Lerp(1.0f, 1.38f, 1f - p);
            _calPulseRingRt.localScale = new Vector3(scale, scale, 1f);
            _calPulseRing.color = new Color(Mint.r, Mint.g, Mint.b, p * 0.85f);
            _calBorder.color = Color.Lerp(Mint, Paper, p * 0.55f);

            if (beatIdx < 8)
            {
                int rem = Math.Max(1, 8 - beatIdx);
                _calTitle.text = UiKit.Sanitize(font, T("КАЛИБРОВКА МИКРОФОНА", "MIC CALIBRATION"));
                _calProgress.text = UiKit.Sanitize(font, T($"Слушай метроном... начинаем через {rem}", $"Listen to the beat... starting in {rem}"));
                for (int i = 0; i < 8; i++)
                    _calDots[i].color = i <= beatIdx ? Gold : Raised;
                MicCapture.ConsumeOnset();
                return;
            }

            int measureBeat = beatIdx - 8;
            if (measureBeat >= 8)
            {
                FinishCalibration();
                return;
            }

            _calTitle.text = UiKit.Sanitize(font, T("ГОВОРИ «ТА!» НА КАЖДЫЙ ЩЕЛЧОК", "SAY \"TA!\" ON EVERY CLICK"));
            _calProgress.text = UiKit.Sanitize(font, T(
                $"та! та! та!   осталось {8 - measureBeat} · поймано {_calOffsetsMs.Count}",
                $"ta! ta! ta!   {8 - measureBeat} left · {_calOffsetsMs.Count} hit"));

            if (!_calBeatHitRecorded && MicCapture.ConsumeOnset())
            {
                _calBeatHitRecorded = true;
                double nearest = Math.Round(rel);
                double beatSec = AudioEngine.ActiveBeat != null ? AudioEngine.ActiveBeat.BeatSeconds : (60.0 / 90.0);
                double offsetMs = (rel - nearest) * beatSec * 1000.0;
                if (Math.Abs(offsetMs) <= 350.0)
                    _calOffsetsMs.Add(offsetMs);
            }

            for (int i = 0; i < 8; i++)
                _calDots[i].color = i < _calOffsetsMs.Count ? Mint : (i == measureBeat ? Gold : Raised);
        }

        private static void FinishCalibration()
        {
            StopCalibration();
            if (_calOffsetsMs.Count < 4)
            {
                ShowToast(T(
                    $"Калибровка не вышла ({_calOffsetsMs.Count}/8 ударов). Говори «та» громче!",
                    $"Calibration failed ({_calOffsetsMs.Count}/8 beats). Say \"ta\" louder!"), false);
                return;
            }

            double sum = 0;
            foreach (var v in _calOffsetsMs) sum += v;
            double mean = sum / _calOffsetsMs.Count;

            double varSum = 0;
            foreach (var v in _calOffsetsMs) varSum += (v - mean) * (v - mean);
            double spread = Math.Sqrt(varSum / _calOffsetsMs.Count);

            Cfg.Current.LatencyMs = Math.Clamp((int)Math.Round(mean), -350, 500);
            Cfg.Save();

            ShowToast(T(
                $"Калибровка готова! Ударов: {_calOffsetsMs.Count}/8, задержка: {Cfg.Current.LatencyMs} мс (разброс {spread:0} мс)",
                $"Calibration done! Hits: {_calOffsetsMs.Count}/8, delay: {Cfg.Current.LatencyMs} ms (spread {spread:0} ms)"), true);
        }

        private static void HideBattlePanels()
        {
            if (_introGo != null && _introGo.activeSelf) _introGo.SetActive(false);
            if (_topHudGo != null && _topHudGo.activeSelf) _topHudGo.SetActive(false);
            if (_countdownGo != null && _countdownGo.activeSelf) _countdownGo.SetActive(false);
            if (_tableGo != null && _tableGo.activeSelf) _tableGo.SetActive(false);
            if (_thermoGo != null && _thermoGo.activeSelf) _thermoGo.SetActive(false);
            if (_judgingGo != null && _judgingGo.activeSelf) _judgingGo.SetActive(false);
            if (_resultGo != null && _resultGo.activeSelf) _resultGo.SetActive(false);
            SetFrostAmount(0f, false);
        }

        private static void UpdateBattleHud(BattleSession s)
        {
            if (_lastPhase != s.Phase)
            {
                _lastPhase = s.Phase;
                if (s.Phase == BattlePhase.Intro) _introEnteredAt = Time.unscaledTime;
                if (s.Phase == BattlePhase.Result || s.Phase == BattlePhase.Judging) _resultEnteredAt = Time.unscaledTime;
                if (s.Phase == BattlePhase.MobTurn || s.Phase == BattlePhase.PlayerTurn) _ballHistoryInit = false;
            }

            // 1. Fullscreen Split-Screen VS Intro
            if (s.Phase == BattlePhase.Intro)
            {
                _introGo.SetActive(true);
                _topHudGo.SetActive(false);
                _countdownGo.SetActive(false);
                _tableGo.SetActive(false);
                _thermoGo.SetActive(false);
                _judgingGo.SetActive(false);
                _resultGo.SetActive(false);
                SetFrostAmount(0f, false);
                UpdateIntroScreen(s);
                return;
            }
            _introGo.SetActive(false);

            // 2. Thermometer (visible in CountIn, MobTurn, PlayerTurn, Judging, Result when FancyHud enabled)
            if (Cfg.Current.FancyHud)
            {
                _thermoGo.SetActive(true);
                UpdateThermometer(s);
            }
            else
            {
                _thermoGo.SetActive(false);
                SetFrostAmount(0f, false);
            }

            // 3. Top VS Pill + Countdown / Turn Banner + 5-Row Karaoke Table
            bool inShow = s.Phase == BattlePhase.CountIn || s.Phase == BattlePhase.MobTurn || s.Phase == BattlePhase.PlayerTurn;
            _topHudGo.SetActive(inShow);
            _tableGo.SetActive(inShow);
            _countdownGo.SetActive(s.Phase == BattlePhase.CountIn);
            if (inShow)
            {
                UpdateTopHeaderAndCountdown(s);
                UpdateKaraokeTable(s);
            }

            // 4. Judging Card
            bool isJudging = s.Phase == BattlePhase.Judging;
            _judgingGo.SetActive(isJudging);
            if (isJudging) UpdateJudgingCard(s);

            // 5. Result Screen
            bool isResult = s.Phase == BattlePhase.Result;
            _resultGo.SetActive(isResult);
            if (isResult) UpdateResultScreen(s);
        }

        private static void UpdateIntroScreen(BattleSession s)
        {
            var font = UiKit.GetFont(_canvasGo);
            if (font != null)
            {
                _introPlayerName.font = font;
                _introMobName.font = font;
                _introMobSub.font = font;
                _introTierText.font = font;
            }

            float age = Time.unscaledTime - _introEnteredAt;
            float slide = 1f - Mathf.Pow(1f - Mathf.Clamp01(age / 0.28f), 3f);
            _introLeftCardRt.anchoredPosition = new Vector2(Mathf.Lerp(-560f, -455f, slide), 26f);
            _introRightCardRt.anchoredPosition = new Vector2(Mathf.Lerp(560f, 455f, slide), 26f);

            float vsPop = age < 0.24f ? Mathf.Lerp(0.45f, 1.0f, 1f - Mathf.Pow(1f - age / 0.24f, 3f)) : (1f + 0.03f * Mathf.Sin(age * 6f));
            _introVsRt.localScale = new Vector3(vsPop, vsPop, 1f);

            _introPlayerName.text = UiKit.Sanitize(font, SaveState.EffectiveAlias());
            _introMobName.text = UiKit.Sanitize(font, s.Plan.MobAlias);

            int wins = SaveState.GetWins(s.Plan.MobSpecies);
            int maxW = Math.Max(1, s.Plan.ChallengeMax);
            _introMobSub.text = UiKit.Sanitize(font, $"({s.Plan.MobName} {wins}/{maxW})");

            string tierTitle = TierSpec.TierTitle(s.Plan.TierLevel, Cfg.Lang).ToUpperInvariant();
            _introTierText.text = UiKit.Sanitize(font, tierTitle);
            _introTierBg.color = s.Plan.TierLevel switch
            {
                1 => Gold,
                2 => ColMobPlate,
                3 => Lilac,
                4 => Pink,
                _ => Red
            };

            // Opponent portrait (SR2 IdentifiableType.Icon or fallback Art.dj)
            if (s.MobIcon != null)
            {
                _introMobPortraitImg.sprite = s.MobIcon;
                _introMobPortraitImg.color = Color.white;
                _introMobPortraitImg.preserveAspect = true;
            }
            else
            {
                var dj = UiKit.LoadGuiSprite("Art.dj.png", FilterMode.Bilinear);
                _introMobPortraitImg.sprite = dj != null ? dj : UiKit.CircleSprite;
                _introMobPortraitImg.color = Color.white;
                _introMobPortraitImg.preserveAspect = true;
            }

            // 4 progress dots lighting up across the 1.8s VS intro
            int litIdx = Math.Clamp((int)(age / 0.42f), 0, 3);
            for (int i = 0; i < 4; i++)
            {
                bool active = i == litIdx;
                bool passed = i <= litIdx;
                _introDots[i].color = passed ? Gold : Raised;
                float ds = active ? 1.38f : 1.0f;
                _introDots[i].rectTransform.localScale = new Vector3(ds, ds, 1f);
            }
        }

        private static void UpdateTopHeaderAndCountdown(BattleSession s)
        {
            var font = UiKit.GetFont(_canvasGo);
            if (font != null)
            {
                _topPlayerText.font = font;
                _topVsText.font = font;
                _topMobTierText.font = font;
                _turnBannerText.font = font;
                _turnBannerShadow.font = font;
            }

            string tierName = TierSpec.TierTitle(s.Plan.TierLevel, Cfg.Lang).ToUpperInvariant();
            _topPlayerText.text = UiKit.Sanitize(font, SaveState.EffectiveAlias());
            _topVsText.text = "VS";
            _topMobTierText.text = UiKit.Sanitize(font, $"{s.Plan.MobAlias}  ·  {tierName}");

            if (s.Phase == BattlePhase.CountIn)
            {
                _turnBannerGo.SetActive(false);
                if (font != null)
                {
                    _countdownText.font = font;
                    _countdownShadow.font = font;
                }

                int step = s.CountdownStep;
                string txt = step <= 0 ? Loc.CountdownGo(Cfg.Lang) : step.ToString();
                Color col = step <= 0 ? Mint : (step == 1 ? Gold : Paper);
                float f = Mathf.Clamp01(s.CountdownBeatFrac);
                float pop = f < 0.22f
                    ? Mathf.Lerp(1.48f, 1.0f, 1f - Mathf.Pow(1f - f / 0.22f, 3f))
                    : Mathf.Lerp(1.0f, 0.94f, (f - 0.22f) / 0.78f);

                string clean = UiKit.Sanitize(font, txt);
                _countdownText.text = clean;
                _countdownShadow.text = clean;
                _countdownText.color = col;
                _countdownBorder.color = col;
                _countdownRt.sizeDelta = new Vector2(step <= 0 ? 430f : 156f, 108f);
                _countdownGlow.color = new Color(col.r, col.g, col.b, (1f - f) * 0.34f);
                _countdownRt.localScale = new Vector3(pop, pop, 1f);
            }
            else
            {
                _turnBannerGo.SetActive(true);
                bool playerTurn = s.Phase == BattlePhase.PlayerTurn;
                string banner = playerTurn
                    ? T("ТВОЙ ХОД", "YOUR TURN")
                    : T("ХОД: ", "TURN: ") + s.Plan.MobAlias.ToUpperInvariant();
                string clean = UiKit.Sanitize(font, banner);
                _turnBannerText.text = clean;
                _turnBannerShadow.text = clean;
                Color bCol = playerTurn ? Mint : ColMobPlate;
                _turnBannerText.color = bCol;
                _turnBannerBorder.color = bCol;

                double beatFrac = s.CurrentBeat - Math.Floor(Math.Max(0.0, s.CurrentBeat));
                float pulse = 1f + 0.04f * Mathf.Pow(Mathf.Clamp01(1f - (float)beatFrac * 2.4f), 2f);
                _turnBannerRt.localScale = new Vector3(pulse, pulse, 1f);
            }
        }

        private static void UpdateKaraokeTable(BattleSession s)
        {
            var font = UiKit.GetFont(_canvasGo);
            bool playerTurn = s.Phase == BattlePhase.PlayerTurn;
            bool mobTurn = s.Phase == BattlePhase.MobTurn;
            bool countIn = s.Phase == BattlePhase.CountIn;
            int bpl = Math.Clamp(s.Plan.Beat.BeatsPerLine, 4, 8);

            _tableBorder.color = playerTurn ? Mint : (mobTurn ? ColMobPlate : Line);

            // Top-left protruding tab
            if (font != null) _tableTabText.font = font;
            int roundOffset = s.CurrentRound * s.Plan.LinesPerRound;
            int roundEnd = Math.Min(s.Tracker.Lines.Count, roundOffset + s.Plan.LinesPerRound);

            if (playerTurn)
            {
                int curLineNum = Math.Clamp(s.CurrentPlayerLineIdx - roundOffset + 1, 1, Math.Max(1, s.Plan.LinesPerRound));
                _tableTabBg.color = Mint;
                _tableTabText.color = Ink;
                _tableTabText.text = UiKit.Sanitize(font, Loc.LineTab(curLineNum, s.Plan.LinesPerRound, Cfg.Lang));
            }
            else
            {
                string mobLang = !string.IsNullOrWhiteSpace(s.Plan.MobLang)
                    ? s.Plan.MobLang
                    : SlimeVerses.SlimeLanguageLabel(s.Plan.MobSpecies, s.Plan.IsLargo, s.Plan.IsFeral, s.Plan.IsTarr, s.Plan.IsGordo, Cfg.Lang);
                _tableTabBg.color = ColMobPlate;
                _tableTabText.color = Ink;
                _tableTabText.text = UiKit.Sanitize(font, mobLang);
            }

            // Compute beat progress mapped cleanly onto the 4 visual columns (0, 1, 2, 3)
            double beat = s.CurrentBeat;
            double start = playerTurn ? s.Plan.PlayerStartBeat(s.CurrentRound)
                : (mobTurn ? s.Plan.MobStartBeat(s.CurrentRound) : 0.0);
            double local = Math.Max(0.0, beat - start);
            double beatInBar = local % bpl;
            // Map [0..bpl) onto 4 visual columns so final beat (bpl-1 .. bpl) always lands cleanly on Col 3 (rhyme plate!)
            double colPos;
            if (beatInBar >= bpl - 1.0)
                colPos = 3.0 + (beatInBar - (bpl - 1.0));
            else
                colPos = (beatInBar / Math.Max(1.0, bpl - 1.0)) * 3.0;
            int activeCol = Math.Clamp((int)Math.Floor(colPos), 0, 3);
            float colFrac = Mathf.Clamp01((float)(colPos - Math.Floor(colPos)));

            int activeVisualRow = -1;

            if (playerTurn)
            {
                // Scroll completed lines upward so the active player line stays at row 0 (just like Image 5!)
                int curIdx = Math.Clamp(s.CurrentPlayerLineIdx, roundOffset, Math.Max(roundOffset, roundEnd - 1));
                int maxScroll = Math.Max(roundOffset, roundEnd - VisibleRows);
                int windowStart = Math.Clamp(curIdx, roundOffset, maxScroll);
                if (roundEnd - roundOffset <= VisibleRows) windowStart = roundOffset;

                for (int r = 0; r < VisibleRows; r++)
                {
                    int gi = windowStart + r;
                    var row = _rows[r];
                    if (gi >= roundEnd)
                    {
                        SetEmptyRow(row);
                        continue;
                    }

                    var line = s.Tracker.Lines[gi];
                    bool isCur = gi == curIdx;
                    if (isCur) activeVisualRow = r;
                    RenderPlayerRow(row, line, isCur, activeCol, font);
                }
            }
            else
            {
                // CountIn / MobTurn: Rows 0..3 = Mob verse lines (scrolling if > 4), Row 4 = peek of Player's first rhyme!
                var verse = s.Plan.Verses != null && s.CurrentRound < s.Plan.Verses.Count
                    ? s.Plan.Verses[s.CurrentRound]
                    : null;
                int vCount = verse != null ? verse.Count : 0;
                int curMob = mobTurn ? Math.Clamp(s.CurrentMobLineIdx, 0, Math.Max(0, vCount - 1)) : -1;
                int mobSlots = 4;
                int mobStart = vCount <= mobSlots ? 0 : Math.Clamp(curMob - 1, 0, Math.Max(0, vCount - mobSlots));

                for (int r = 0; r < mobSlots; r++)
                {
                    int mi = mobStart + r;
                    var row = _rows[r];
                    if (verse == null || mi >= vCount)
                    {
                        SetEmptyRow(row);
                        continue;
                    }
                    bool isCur = mobTurn && mi == curMob;
                    bool sung = mobTurn && mi < curMob;
                    if (isCur) activeVisualRow = r;
                    RenderMobRow(row, verse[mi], isCur, sung, activeCol, font);
                }

                // Row 4 peeks the Player's first target rhyme line for this round (just like Images 3 & 4!)
                if (roundOffset < s.Tracker.Lines.Count)
                    RenderPlayerRow(_rows[4], s.Tracker.Lines[roundOffset], false, -1, font);
                else
                    SetEmptyRow(_rows[4]);
            }

            // Golden Parabolic Bouncing Ball + Trail across active row
            bool showBall = (mobTurn || playerTurn) && activeVisualRow >= 0 && activeVisualRow < VisibleRows;
            _ballRt.gameObject.SetActive(showBall);
            for (int t = 0; t < _ballTrailRts.Length; t++)
                _ballTrailRts[t].gameObject.SetActive(showBall);

            if (showBall)
            {
                float rowY = _rows[activeVisualRow].RowRt.anchoredPosition.y;
                float[] colXs = { -414f, -202f, 10f, 318f };
                int nextCol = (activeCol + 1) % 4;
                float x0 = colXs[activeCol];
                float x1 = nextCol == 0 ? colXs[0] : colXs[nextCol];
                float bx = Mathf.Lerp(x0, x1, colFrac);
                float arc = Mathf.Sin(colFrac * Mathf.PI) * (nextCol == 0 ? 34f : 24f);
                Vector2 ballPos = new Vector2(bx, rowY + 22f + arc);
                _ballRt.anchoredPosition = ballPos;
                _ballGlowImg.color = playerTurn ? new Color(Mint.r, Mint.g, Mint.b, 0.45f) : new Color(Gold.r, Gold.g, Gold.b, 0.45f);

                if (!_ballHistoryInit)
                {
                    for (int t = 0; t < _ballHistory.Length; t++) _ballHistory[t] = ballPos;
                    _ballHistoryInit = true;
                }
                else
                {
                    for (int t = _ballHistory.Length - 1; t >= 1; t--)
                        _ballHistory[t] = Vector2.Lerp(_ballHistory[t], _ballHistory[t - 1], 0.48f);
                    _ballHistory[0] = Vector2.Lerp(_ballHistory[0], ballPos, 0.65f);
                }

                for (int t = 0; t < _ballTrailRts.Length; t++)
                {
                    _ballTrailRts[t].anchoredPosition = _ballHistory[t];
                    float a = (1f - (t + 1f) / (_ballTrailRts.Length + 1.4f)) * 0.55f;
                    _ballTrailImgs[t].color = playerTurn
                        ? new Color(Mint.r, Mint.g, Mint.b, a)
                        : new Color(Gold.r, Gold.g, Gold.b, a);
                }
            }

            // Left vertical voice-level meter bar
            float dt = Mathf.Clamp(Time.unscaledDeltaTime, 0.001f, 0.08f);
            float targetMic;
            if (Cfg.Current.SimMode)
                targetMic = playerTurn ? (0.35f + 0.50f * Mathf.Abs(Mathf.Sin((float)(beat * Math.PI)))) : 0.12f;
            else
                targetMic = MicCapture.IsOpen ? Mathf.Clamp01(MicCapture.Level) : 0f;

            _micBarShown = targetMic > _micBarShown
                ? Mathf.Lerp(_micBarShown, targetMic, 1f - Mathf.Exp(-24f * dt))
                : Mathf.Lerp(_micBarShown, targetMic, 1f - Mathf.Exp(-9f * dt));
            const float barMaxH = 192f;
            float mh = Mathf.Max(4f, barMaxH * _micBarShown);
            _micBarFillRt.sizeDelta = new Vector2(8f, mh);
            _micBarFillRt.anchoredPosition = new Vector2(0f, -barMaxH * 0.5f + mh * 0.5f);
            _micBarFillImg.color = _micBarShown > 0.72f ? Gold : Mint;

            // Top-right compact heard/status strip
            if (font != null) _heardText.font = font;
            bool sim = Cfg.Current.SimMode;
            bool micErr = playerTurn && !sim && !MicCapture.IsOpen;
            _micActiveDot.color = micErr ? Red : (!playerTurn ? Gold : (sim || MicCapture.IsVoiced ? Mint : Muted));
            _heardText.color = micErr ? Red : Paper;
            string heardStr;
            if (!playerTurn)
            {
                heardStr = countIn
                    ? T("Приготовься ловить ритм", "Get ready for the beat")
                    : T("Слушай куплет и готовь рифму", "Listen & prep your rhyme");
            }
            else if (sim)
            {
                heardStr = T($"[СИМ {Mathf.RoundToInt(Cfg.Current.SimAccuracy * 100)}%]  ·  ритм ок", $"[SIM {Mathf.RoundToInt(Cfg.Current.SimAccuracy * 100)}%]  ·  rhythm locked");
            }
            else if (micErr)
            {
                heardStr = T("Микрофон недоступен (F8)", "Mic unavailable (F8)");
            }
            else
            {
                string words = VoskEngine.LastHeard ?? "";
                if (words.Length > 34) words = "..." + words.Substring(words.Length - 34);
                heardStr = string.IsNullOrWhiteSpace(words)
                    ? T("слышу: ...", "heard: ...")
                    : T("слышу: ", "heard: ") + words;
            }
            _heardText.text = UiKit.Sanitize(font, heardStr);

            // Floating Grade Popup + Combo Pill above the table
            if (Time.unscaledTime <= s.LastPopupUntil && s.LastPopupGrade != Grade.None)
            {
                float age = Mathf.Clamp(1.25f - (s.LastPopupUntil - Time.unscaledTime), 0f, 1.25f);
                float pop = age < 0.14f ? Mathf.Lerp(0.55f, 1.14f, age / 0.14f) : (age < 0.24f ? Mathf.Lerp(1.14f, 1.0f, (age - 0.14f) / 0.10f) : 1.0f);
                float lift = Mathf.Lerp(0f, 14f, Mathf.Clamp01(age / 0.9f));

                string gTxt = Loc.GradeLabel(s.LastPopupGrade, Cfg.Lang);
                Color gBg = s.LastPopupGrade switch
                {
                    Grade.Perfect => ColIce,
                    Grade.Good => Mint,
                    Grade.Ok => Gold,
                    _ => Red
                };

                string deltaHint = T("Держи ритм", "Keep the beat");
                if (s.LastPopupGrade != Grade.Miss)
                {
                    int ms = (int)Math.Round(s.LastPopupDeltaMs);
                    if (Math.Abs(ms) <= 45) deltaHint = T("ТОЧНО В БИТ!", "ON BEAT!");
                    else if (ms < 0) deltaHint = T($"РАНО {ms} мс", $"EARLY {ms} ms");
                    else deltaHint = T($"ПОЗДНО +{ms} мс", $"LATE +{ms} ms");
                }

                if (font != null)
                {
                    _gradePopup.font = font;
                    _gradeDeltaText.font = font;
                }
                _gradePopup.text = UiKit.Sanitize(font, gTxt);
                _gradeDeltaText.text = UiKit.Sanitize(font, deltaHint);
                _gradePopupBg.color = gBg;
                _gradePopup.color = Ink;
                _gradeDeltaText.color = Ink;
                _gradePopupRt.anchoredPosition = new Vector2(-120f, 198f + lift);
                _gradePopupRt.localScale = new Vector3(pop, pop, 1f);
                _gradePopupGo.SetActive(true);
            }
            else
            {
                _gradePopupGo.SetActive(false);
            }

            int combo = s.Tracker.CurrentCombo;
            if (playerTurn && combo >= 2)
            {
                if (combo != _lastComboShown)
                {
                    _lastComboShown = combo;
                    _comboPulseAt = Time.unscaledTime;
                }
                float cAge = Time.unscaledTime - _comboPulseAt;
                float cScale = cAge < 0.22f ? Mathf.Lerp(1.26f, 1.0f, cAge / 0.22f) : (1f + 0.04f * Mathf.Sin(Time.unscaledTime * 7f));
                if (font != null) _comboText.font = font;
                _comboText.text = UiKit.Sanitize(font, T($"x{combo} КОМБО", $"x{combo} COMBO"));
                _comboBg.color = Base;
                _comboText.color = combo >= 4 ? ColIce : Gold;
                _comboRt.localScale = new Vector3(cScale, cScale, 1f);
                _comboGo.SetActive(true);
            }
            else
            {
                _lastComboShown = 0;
                _comboGo.SetActive(false);
            }
        }

        private static void SetEmptyRow(TableRowUi row)
        {
            row.ActiveFrame.gameObject.SetActive(false);
            for (int c = 0; c < 4; c++)
            {
                row.CellBgs[c].color = Well;
                row.CellUnderlines[c].gameObject.SetActive(false);
                row.CellTexts[c].gameObject.SetActive(false);
                if (c < 3) row.BeatDots[c].gameObject.SetActive(false);
            }
        }

        private static void RenderMobRow(TableRowUi row, string lineText, bool isActive, bool sung, int activeCol, TMP_FontAsset font)
        {
            SplitMobLine(lineText, out string c0, out string c1, out string c2, out string rhyme);
            string[] chunks = { c0, c1, c2, rhyme };

            row.ActiveFrame.gameObject.SetActive(isActive);
            row.ActiveFrame.color = ColMobPlate;

            for (int c = 0; c < 4; c++)
            {
                if (c < 3) row.BeatDots[c].gameObject.SetActive(false);
                row.CellTexts[c].gameObject.SetActive(true);
                if (font != null) row.CellTexts[c].font = font;
                row.CellTexts[c].text = UiKit.Sanitize(font, chunks[c]);

                bool isCurCell = isActive && c == activeCol;
                bool isPastCell = sung || (isActive && c < activeCol);

                if (c == 3)
                {
                    // Wide right peach/gold rhyme plate
                    row.CellBgs[c].color = isCurCell ? Gold : (sung ? ColMobPlateDim : ColMobPlate);
                    row.CellTexts[c].color = Ink;
                    row.CellUnderlines[c].gameObject.SetActive(isCurCell);
                    row.CellUnderlines[c].color = Paper;
                }
                else
                {
                    row.CellBgs[c].color = isCurCell ? Raised : Tile;
                    row.CellTexts[c].color = isCurCell ? Paper : (isPastCell ? Muted : Paper);
                    row.CellUnderlines[c].gameObject.SetActive(isCurCell);
                    row.CellUnderlines[c].color = ColMobPlate;
                }
            }
        }

        private static void RenderPlayerRow(TableRowUi row, RoundLine line, bool isActive, int activeCol, TMP_FontAsset font)
        {
            row.ActiveFrame.gameObject.SetActive(isActive);
            row.ActiveFrame.color = Paper;

            for (int c = 0; c < 3; c++)
            {
                row.CellTexts[c].gameObject.SetActive(false);
                row.BeatDots[c].gameObject.SetActive(true);

                bool isCurCell = isActive && c == activeCol;
                bool isPassed = isActive && c < activeCol;
                row.CellBgs[c].color = isCurCell ? Raised : Tile;
                row.BeatDots[c].color = isCurCell ? Gold : (isPassed ? Mint : Line);
                float ds = isCurCell ? 1.45f : 1.0f;
                row.BeatDots[c].rectTransform.localScale = new Vector3(ds, ds, 1f);
                row.CellUnderlines[c].gameObject.SetActive(isCurCell);
                row.CellUnderlines[c].color = Gold;
            }

            // Column 3: Coral-pink target rhyme plate (or grade-colored once hit)
            bool curRhyme = isActive && activeCol == 3;
            Color plateBg = line.Grade switch
            {
                Grade.Perfect => ColIce,
                Grade.Good => Mint,
                Grade.Ok => Gold,
                Grade.Miss => new Color(0.55f, 0.22f, 0.26f, 0.96f),
                _ => curRhyme ? new Color(1.0f, 0.62f, 0.58f, 1f) : ColPlayerPlate
            };
            row.CellBgs[3].color = plateBg;
            row.CellUnderlines[3].gameObject.SetActive(curRhyme);
            row.CellUnderlines[3].color = Paper;

            row.CellTexts[3].gameObject.SetActive(true);
            if (font != null) row.CellTexts[3].font = font;
            row.CellTexts[3].text = UiKit.Sanitize(font, line.Word);
            row.CellTexts[3].color = line.Grade == Grade.Miss ? Paper : Ink;
        }

        private static void SplitMobLine(string line, out string c0, out string c1, out string c2, out string rhyme)
        {
            c0 = ""; c1 = ""; c2 = ""; rhyme = "";
            if (string.IsNullOrWhiteSpace(line)) return;
            var words = line.Trim().Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            if (words.Length == 0) return;
            if (words.Length == 1)
            {
                rhyme = words[0];
                return;
            }

            rhyme = words[words.Length - 1];
            int n = words.Length - 1;
            if (n == 1) { c2 = words[0]; return; }
            if (n == 2) { c0 = words[0]; c2 = words[1]; return; }
            if (n == 3) { c0 = words[0]; c1 = words[1]; c2 = words[2]; return; }

            // Distribute prefix words cleanly across 3 buckets by word count/length
            int totalChars = 0;
            for (int i = 0; i < n; i++) totalChars += words[i].Length + 1;
            int target = Math.Max(1, totalChars / 3);

            int idx = 0;
            c0 = TakeChunk(words, ref idx, n - 2, target);
            c1 = TakeChunk(words, ref idx, n - 1, target);
            c2 = string.Join(" ", words, idx, n - idx);
        }

        private static string TakeChunk(string[] words, ref int idx, int maxExclusive, int targetChars)
        {
            if (idx >= maxExclusive) return "";
            int start = idx;
            int len = words[idx].Length;
            idx++;
            while (idx < maxExclusive && len + 1 + words[idx].Length <= targetChars + 3)
            {
                len += 1 + words[idx].Length;
                idx++;
            }
            return string.Join(" ", words, start, idx - start);
        }

        private static void UpdateThermometer(BattleSession s)
        {
            double targetAcc;
            if (s.Phase == BattlePhase.Result)
                targetAcc = s.FinalPlayerPct / 100.0;
            else if (!HasAnyGraded(s.Tracker))
                targetAcc = 0.333; // 0° neutral start
            else
                targetAcc = s.LiveAccuracy;

            float dt = Mathf.Clamp(Time.unscaledDeltaTime, 0.001f, 0.1f);
            _shownAcc = Mathf.Lerp((float)_shownAcc, (float)targetAcc, 1f - Mathf.Exp(-6.5f * dt));

            int deg = s.Phase == BattlePhase.Result ? s.FinalPlayerDegrees : RoundTracker.Degrees(_shownAcc);
            float chill = RoundTracker.Chill(_shownAcc);
            bool zero = (s.Phase == BattlePhase.Result && s.IsAbsoluteZero) || deg <= -273;
            if (zero)
            {
                deg = -273;
                chill = 1f;
            }

            if (zero && !_wasAbsoluteZero)
            {
                _wasAbsoluteZero = true;
                _zeroShatterAt = Time.unscaledTime;
                _thermoShakeUntil = Time.unscaledTime + 0.75f;
                BattleFx.TriggerShake(0.55f, 0.30f);
            }
            else if (!zero)
            {
                _wasAbsoluteZero = false;
            }

            Vector2 baseThermoPos = new Vector2(852f, 20f);
            if (Time.unscaledTime < _thermoShakeUntil)
            {
                float k = (_thermoShakeUntil - Time.unscaledTime) / 0.75f;
                float amp = 8f * k;
                _thermoRt.anchoredPosition = baseThermoPos + new Vector2(
                    Mathf.Sin(Time.unscaledTime * 85f) * amp,
                    Mathf.Cos(Time.unscaledTime * 71f) * amp);
            }
            else
            {
                _thermoRt.anchoredPosition = baseThermoPos;
            }

            // Tube interior inside thermo.png (24x128 @ 2.5x = 60x320 at (+26, +12)):
            // Bottom (+30°) = -110.5, Top (-60° / -273°) = +162.0 => maxH = 272.5
            float fillFrac = zero ? 1.0f : Mathf.Clamp01((30f - deg) / 90f);
            Color col = zero
                ? ColIce
                : Color.Lerp(ColThermoWarm, ColThermoCold, Mathf.Clamp01((15f - deg) / 60f));

            const float maxH = 270f;
            float h = Mathf.Max(14f, maxH * fillFrac);
            _thermoFillRt.sizeDelta = new Vector2(15f, h);
            _thermoFillRt.anchoredPosition = new Vector2(26f, -110.5f + h * 0.5f);
            _thermoFillImg.color = col;
            _thermoBulbImg.color = col;
            _thermoCardBorder.color = zero ? ColIce : (chill > 0.25f ? ColThermoCold : Line);

            // Orange/Gold threshold marker bar across the tube showing target temp to beat the slime
            int threshDeg = s.Phase == BattlePhase.Result ? s.FinalMobDegrees : RoundTracker.MobDegrees(s.Plan.Threshold);
            float threshFrac = Mathf.Clamp01((30f - threshDeg) / 90f);
            _thermoThreshRt.anchoredPosition = new Vector2(26f, -110.5f + maxH * threshFrac);

            // Mini icicles on top of glass tube when freezing
            if (_thermoTopIcicles != null)
            {
                bool showIce = chill > 0.20f || zero;
                _thermoTopIcicles.gameObject.SetActive(showIce);
                if (showIce)
                    _thermoTopIcicles.color = new Color(0.88f, 0.98f, 1.0f, zero ? 0.98f : Mathf.Clamp01(chill * 1.1f));
            }

            float pulse = 1f + 0.08f * Mathf.Sin(Time.unscaledTime * 6.5f);
            if (_thermoHotIcon != null)
            {
                bool hotActive = deg >= 10;
                _thermoHotIcon.rectTransform.localScale = hotActive ? new Vector3(pulse, pulse, 1f) : new Vector3(0.92f, 0.92f, 1f);
            }
            if (_thermoColdIcon != null)
            {
                bool coldActive = deg <= -20 || zero;
                _thermoColdIcon.rectTransform.localScale = coldActive ? new Vector3(pulse, pulse, 1f) : new Vector3(0.92f, 0.92f, 1f);
            }

            if (_thermoCracks != null)
            {
                _thermoCracks.gameObject.SetActive(zero);
                if (zero)
                {
                    float crackAge = Time.unscaledTime - _zeroShatterAt;
                    _thermoCracks.color = new Color(0.85f, 0.98f, 1.0f, Mathf.Clamp01(crackAge / 0.18f) * 0.95f);
                }
            }

            var font = UiKit.GetFont(_canvasGo);
            if (font != null)
            {
                _thermoDegText.font = font;
                _thermoHotLabel.font = font;
            }
            _thermoHotLabel.text = UiKit.Sanitize(font, Loc.ThermoHeat(Cfg.Lang));
            _thermoDegText.text = UiKit.Sanitize(font, RoundTracker.FormatTemp(deg));
            _thermoDegText.color = zero ? ColIce : (deg <= -25 ? ColThermoCold : Paper);

            if (Cfg.Current.ColdFx)
                SetFrostAmount(zero ? 1f : chill, zero);
            else
                SetFrostAmount(0f, false);
        }

        private static void SetFrostAmount(float chill, bool absoluteZero)
        {
            float a = Mathf.Clamp01(chill);
            float dt = Mathf.Clamp(Time.unscaledDeltaTime, 0.001f, 0.08f);

            for (int i = 0; i < 4; i++)
            {
                if (_frostCorners[i] != null)
                {
                    _frostCorners[i].gameObject.SetActive(a > 0.02f);
                    _frostCorners[i].color = new Color(0.82f, 0.96f, 1.0f, absoluteZero ? 0.94f : a * 0.84f);
                }
            }

            if (_iciclesTop != null && _iciclesTopRt != null)
            {
                float icT = Mathf.Clamp01((a - 0.12f) * 1.25f);
                _iciclesTop.gameObject.SetActive(icT > 0.01f);
                _iciclesTop.color = new Color(0.88f, 0.98f, 1.0f, icT * (absoluteZero ? 0.96f : 0.86f));
                _iciclesTopRt.anchoredPosition = new Vector2(0f, Mathf.Lerp(568f, 508f, icT));
            }

            if (_freezeTint != null)
            {
                float tintA = absoluteZero ? 0.16f : (a > 0.35f ? (a - 0.35f) * 0.11f : 0f);
                _freezeTint.gameObject.SetActive(tintA > 0.005f);
                _freezeTint.color = new Color(0.45f, 0.88f, 1.0f, tintA);
            }

            if (_screenCracks != null)
            {
                _screenCracks.gameObject.SetActive(absoluteZero);
                if (absoluteZero)
                {
                    float age = Time.unscaledTime - _zeroShatterAt;
                    _screenCracks.color = new Color(0.82f, 0.97f, 1.0f, Mathf.Clamp01(age / 0.22f) * 0.88f);
                }
            }

            if (_shatterFlash != null)
            {
                float age = Time.unscaledTime - _zeroShatterAt;
                bool showFlash = absoluteZero && age >= 0f && age < 0.45f;
                _shatterFlash.gameObject.SetActive(showFlash);
                if (showFlash)
                {
                    float fa = 1f - age / 0.45f;
                    _shatterFlash.color = new Color(0.75f, 0.98f, 1.0f, fa * fa * 0.46f);
                }
            }

            bool snowOn = a > 0.12f || absoluteZero;
            int activeCount = snowOn ? Math.Clamp(Mathf.RoundToInt((absoluteZero ? 1.0f : a) * _snowflakes.Count), 4, _snowflakes.Count) : 0;
            for (int i = 0; i < _snowflakes.Count; i++)
            {
                var sp = _snowflakes[i];
                if (sp.Img == null || sp.Rt == null) continue;
                if (i >= activeCount)
                {
                    if (sp.Img.gameObject.activeSelf) sp.Img.gameObject.SetActive(false);
                    continue;
                }

                if (!sp.Img.gameObject.activeSelf) sp.Img.gameObject.SetActive(true);
                sp.Y -= sp.Speed * (absoluteZero ? 1.55f : 1.0f) * dt;
                if (sp.Y < -570f)
                {
                    sp.Y = 570f + (i * 17f) % 80f;
                    sp.X = -910f + ((i * 193f + Time.unscaledTime * 37f) % 1820f);
                }
                float sway = Mathf.Sin(Time.unscaledTime * sp.SwayFreq + sp.Phase) * sp.SwayAmp;
                sp.Rt.anchoredPosition = new Vector2(sp.X + sway, sp.Y);
                sp.Rt.localEulerAngles = new Vector3(0f, 0f, (Time.unscaledTime * sp.Spin + sp.Phase * 40f) % 360f);
                float sa = (absoluteZero ? 0.88f : Mathf.Clamp01(a * 0.85f)) * (0.55f + 0.45f * Mathf.Sin(Time.unscaledTime * 2.2f + sp.Phase));
                sp.Img.color = new Color(0.86f, 0.97f, 1.0f, sa);
            }
        }

        private static void UpdateJudgingCard(BattleSession s)
        {
            var font = UiKit.GetFont(_canvasGo);
            if (font != null)
            {
                _judgingTitle.font = font;
                _judgingSub.font = font;
                _judgingMeta.font = font;
            }

            float age = Time.unscaledTime - _resultEnteredAt;
            float pop = age < 0.22f ? Mathf.Lerp(0.86f, 1.0f, 1f - Mathf.Pow(1f - age / 0.22f, 3f)) : 1.0f;
            _judgingRt.localScale = new Vector3(pop, pop, 1f);

            int dots = 1 + ((int)(Time.unscaledTime * 3f) % 3);
            _judgingTitle.text = UiKit.Sanitize(font, T("ТОЛПА РЕШАЕТ", "THE CROWD DECIDES") + new string('.', dots));
            _judgingSub.text = UiKit.Sanitize(font, s.Plan.JudgeMode == "rhythm"
                ? T("Подводим итог по ритму...", "Scoring by rhythm accuracy...")
                : T("Нейросудья оценивает твой флоу и панчи...", "AI Judge is scoring your flow and punchlines..."));

            float sweep = 0.5f + 0.42f * Mathf.Sin(Time.unscaledTime * 4.5f);
            float fw = Math.Max(40f, 640f * sweep);
            _judgingBarFillRt.sizeDelta = new Vector2(fw, 18f);
            _judgingBarFillRt.anchoredPosition = new Vector2(-320f + fw * 0.5f, 0f);
            _judgingMeta.text = UiKit.Sanitize(font, T($"Ритм: {s.FinalRhythmPct}%  ·  нужно {s.FinalThresholdPct}%", $"Rhythm: {s.FinalRhythmPct}%  ·  need {s.FinalThresholdPct}%"));
        }

        private static void UpdateResultScreen(BattleSession s)
        {
            var font = UiKit.GetFont(_canvasGo);
            if (font != null)
            {
                _resHeadline.font = font;
                _resHeadlineShadow.font = font;
                _resTemp.font = font;
                _resTempShadow.font = font;
                _resLoyaltyText.font = font;
                _resTabText.font = font;
                _resMobLabel.font = font;
                _resMobTemp.font = font;
                _resChevron.font = font;
                _resPlayerLabel.font = font;
                _resPlayerTemp.font = font;
                _resQuoteText.font = font;
                _resFooterText.font = font;
            }

            float age = Time.unscaledTime - _resultEnteredAt;
            float pop = age < 0.24f ? Mathf.Lerp(0.84f, 1.0f, 1f - Mathf.Pow(1f - age / 0.24f, 3f)) : 1.0f;
            _resCardRt.localScale = new Vector3(pop, pop, 1f);
            float topPop = age < 0.26f ? Mathf.Lerp(1.25f, 1.0f, 1f - Mathf.Pow(1f - age / 0.26f, 3f)) : 1.0f;
            _resultTopRt.localScale = new Vector3(topPop, topPop, 1f);

            bool win = s.FinalOutcome == "WIN";
            bool lose = s.FinalOutcome == "LOSE";
            bool noContest = s.FinalOutcome == "NOCONTEST";
            bool cold = s.IsColdFinale;
            bool zero = s.IsAbsoluteZero;

            Color mainCol = zero ? ColIce : (win ? (cold ? Gold : Mint) : (lose ? Red : Gold));

            string headline;
            if (noContest) headline = T("СУДЬЯ МОЛЧИТ — НИЧЬЯ", "JUDGE SILENT — DRAW");
            else if (win)
            {
                if (zero) headline = T("АБСОЛЮТНЫЙ НОЛЬ −273°!", "ABSOLUTE ZERO −273°!");
                else if (cold) headline = Cfg.Current.MatMode ? T("РАЗЪЕБАЛ!", "FUCKING DESTROYED!") : T("УНИЧТОЖИЛ!", "DESTROYED!");
                else headline = T("ПОБЕДА!", "VICTORY!");
            }
            else if (lose)
            {
                headline = Cfg.Current.MatMode ? T("ТЕБЯ РАЗЪЕБАЛИ", "YOU GOT DESTROYED") : T("ПОРАЖЕНИЕ", "DEFEAT");
            }
            else
            {
                headline = T("НИЧЬЯ", "DRAW");
            }

            string cleanHead = UiKit.Sanitize(font, headline);
            _resHeadline.text = cleanHead;
            _resHeadlineShadow.text = cleanHead;
            _resHeadline.color = mainCol;

            string tempStr = UiKit.Sanitize(font, RoundTracker.FormatTemp(s.FinalPlayerDegrees));
            _resTemp.text = tempStr;
            _resTempShadow.text = tempStr;
            _resTemp.color = zero ? ColIce : (s.FinalPlayerDegrees <= -25 ? ColThermoCold : Paper);

            // Top-left Loyalty badge
            if (Cfg.Current.LoyaltyEnabled && s.LoyaltyDelta != 0)
            {
                _resLoyaltyGo.SetActive(true);
                bool pos = s.LoyaltyDelta > 0;
                _resLoyaltyBorder.color = pos ? Mint : Red;
                _resLoyaltyBg.color = pos ? new Color(0.14f, 0.54f, 0.36f, 0.96f) : new Color(0.54f, 0.16f, 0.20f, 0.96f);
                _resLoyaltyText.color = Paper;
                string sign = pos ? "+" : "";
                _resLoyaltyText.text = UiKit.Sanitize(font, $"{Loc.LoyaltyLabel(Cfg.Lang)} {sign}{s.LoyaltyDelta}");
            }
            else
            {
                _resLoyaltyGo.SetActive(false);
            }

            // Bottom Judge Card
            _resCardBorder.color = mainCol;
            _resTabBg.color = mainCol;
            _resTabText.color = Ink;
            _resTabText.text = UiKit.Sanitize(font, NormalizeJudgeKind(s.FinalJudgeKind));

            // Left (Mob) vs Right (Player) comparison boxes
            _resMobLabel.text = UiKit.Sanitize(font, s.Plan.MobName.ToUpperInvariant());
            _resMobTemp.text = UiKit.Sanitize(font, RoundTracker.FormatTemp(s.FinalMobDegrees));

            _resPlayerLabel.text = UiKit.Sanitize(font, SaveState.EffectiveAlias());
            _resPlayerTemp.text = tempStr;

            _resChevron.text = win ? ">" : (lose ? "<" : "=");
            _resChevron.color = mainCol;

            _resPlayerBoxBorder.color = win ? mainCol : Line;
            _resPlayerBoxBg.color = win ? Raised : Tile;
            _resMobBoxBorder.color = lose ? Red : Line;
            _resMobBoxBg.color = lose ? Raised : Tile;

            // Judge punchline / fallback quote
            string quote;
            if (noContest)
                quote = T($"Причина: {s.FailReason}", $"Reason: {s.FailReason}");
            else if (s.Verdict != null && !string.IsNullOrWhiteSpace(s.Verdict.Comment))
                quote = s.Verdict.Comment.Trim();
            else if (!win && !lose)
                quote = T("Силы равны — толпа требует ещё один раунд!", "Dead even — the crowd demands another round!");
            else if (lose)
                quote = T("Соперник забрал баттл. Возвращайся за реваншем!", "Your opponent took the round. Come back for a rematch!");
            else if (s.Plan.IsGordo)
                quote = T("Гордо лопнул от твоих панчей! Проверь, что осталось на его месте.", "The Gordo burst from your bars! Check what it left behind.");
            else if (s.Plan.IsTarr)
                quote = T("Тарр растаял от такого флоу — путь свободен!", "The Tarr dissolved under that flow — coast is clear!");
            else if (zero)
                quote = T("Минус двести семьдесят три! Слайм заледенел на месте — забирай вакпаком!", "Minus two seventy-three! The slime froze solid — grab it with your vacpack!");
            else
                quote = T("Слайм заморожен твоим флоу — теперь можно ловить вакпаком!", "Opponent frozen by your flow — ready for the vacpack!");

            if (s.Verdict != null && !string.IsNullOrWhiteSpace(s.Verdict.BestLine))
                quote += T($"\nЛучшая строка: «{s.Verdict.BestLine.Trim()}»", $"\nBest line: \"{s.Verdict.BestLine.Trim()}\"");

            _resQuoteText.text = UiKit.Sanitize(font, T($"«{quote}»", $"\"{quote}\""));

            _resFooterText.text = UiKit.Sanitize(font,
                $"{SaveState.EffectiveAlias()}  VS  {s.Plan.MobAlias}   ·   {T("[J] Разбор баттла", "[J] Battle Breakdown")}");
        }

        private static string NormalizeJudgeKind(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return Loc.JudgeKindLabel(false);
            string u = raw.Trim().ToUpperInvariant();
            if (u == "СУДЬЯ" || u == "JUDGE" || u == "AI") return Loc.JudgeKindLabel(true);
            if (u == "РИТМ" || u == "RHYTHM") return Loc.JudgeKindLabel(false);
            return raw;
        }

        private static bool HasAnyGraded(RoundTracker tracker)
        {
            if (tracker == null) return false;
            for (int i = 0; i < tracker.Lines.Count; i++)
                if (tracker.Lines[i].Grade != Grade.None) return true;
            return false;
        }

        private static void EnsureBuilt()
        {
            if (_canvasGo != null) return;
            _canvasGo = UiKit.CreateCanvas("FreestyleBattle_ShowHud", 45, false);
            _canvasRt = _canvasGo.GetComponent<RectTransform>();

            BuildFrostLayer();
            BuildIntroScreen();
            BuildTopHeaderAndCountdown();
            BuildKaraokeTable();
            BuildThermometer();
            BuildJudgingCard();
            BuildResultScreen();
            BuildCalibrationAndToast();

            HideBattlePanels();
        }

        private static void BuildFrostLayer()
        {
            _freezeTint = UiKit.MakePanel("FreezeTint", _canvasRt, new Color(0.45f, 0.88f, 1f, 0f), Vector2.zero, new Vector2(1920f, 1080f), false).GetComponent<Image>();
            _freezeTint.raycastTarget = false;
            _freezeTint.gameObject.SetActive(false);

            var cornerSprite = UiKit.LoadGuiSprite("frost_corner.png", FilterMode.Point);
            Vector2[] cPos = { new Vector2(-800f, 380f), new Vector2(800f, 380f), new Vector2(-800f, -380f), new Vector2(800f, -380f) };
            Vector3[] cScale = { new Vector3(1, 1, 1), new Vector3(-1, 1, 1), new Vector3(1, -1, 1), new Vector3(-1, -1, 1) };
            for (int i = 0; i < 4; i++)
            {
                var img = UiKit.MakeImage("FrostCorner_" + i, _canvasRt, cornerSprite != null ? cornerSprite : UiKit.WhiteSprite, Color.white, cPos[i], new Vector2(320f, 320f));
                img.rectTransform.localScale = cScale[i];
                img.gameObject.SetActive(false);
                _frostCorners[i] = img;
            }

            var icicleTex = UiKit.LoadGuiTexture("icicles.png", FilterMode.Point, TextureWrapMode.Repeat);
            _iciclesTop = UiKit.MakeRawImage("IciclesTop", _canvasRt, icicleTex, Color.white, new Vector2(0f, 508f), new Vector2(1920f, 64f), new Rect(0f, 0f, 7.5f, 1f));
            _iciclesTopRt = _iciclesTop.rectTransform;
            _iciclesTop.gameObject.SetActive(false);

            var snowSpr = UiKit.LoadGuiSprite("snowflake.png", FilterMode.Point);
            var rng = new System.Random(1337);
            _snowflakes.Clear();
            for (int i = 0; i < 24; i++)
            {
                float sz = 18f + (float)rng.NextDouble() * 20f;
                float x = -900f + (float)rng.NextDouble() * 1800f;
                float y = -520f + (float)rng.NextDouble() * 1080f;
                var img = UiKit.MakeImage("Snow_" + i, _canvasRt, snowSpr != null ? snowSpr : UiKit.CircleSprite, Color.white, new Vector2(x, y), new Vector2(sz, sz));
                img.gameObject.SetActive(false);
                _snowflakes.Add(new SnowParticle
                {
                    Rt = img.rectTransform,
                    Img = img,
                    X = x,
                    Y = y,
                    Speed = 65f + (float)rng.NextDouble() * 95f,
                    SwayAmp = 18f + (float)rng.NextDouble() * 34f,
                    SwayFreq = 1.1f + (float)rng.NextDouble() * 1.4f,
                    Phase = (float)(rng.NextDouble() * Math.PI * 2.0),
                    Spin = ((rng.NextDouble() < 0.5) ? -1f : 1f) * (25f + (float)rng.NextDouble() * 55f)
                });
            }

            _screenCracks = UiKit.MakeRawImage("ScreenCracks", _canvasRt, UiKit.GetScreenCracksTexture(), Color.white, Vector2.zero, new Vector2(1920f, 1080f), new Rect(0, 0, 1, 1));
            _screenCracks.gameObject.SetActive(false);

            _shatterFlash = UiKit.MakePanel("ShatterFlash", _canvasRt, new Color(0.8f, 0.98f, 1f, 0f), Vector2.zero, new Vector2(1920f, 1080f), false).GetComponent<Image>();
            _shatterFlash.raycastTarget = false;
            _shatterFlash.gameObject.SetActive(false);
        }

        private static void BuildIntroScreen()
        {
            var root = UiKit.MakePanel("SplitIntro", _canvasRt, Color.clear, Vector2.zero, new Vector2(1920f, 1080f), false);
            _introGo = root.gameObject;

            UiKit.MakePanel("LeftHalf", root, ColSplitLeft, new Vector2(-480f, 0f), new Vector2(960f, 1080f), false);
            UiKit.MakePanel("RightHalf", root, ColSplitRight, new Vector2(480f, 0f), new Vector2(960f, 1080f), false);

            // Vertical dual-neon center split beam
            UiKit.MakeImage("SplitGlow", root, UiKit.SoftGlowSprite, new Color(Mint.r, Mint.g, Mint.b, 0.16f), Vector2.zero, new Vector2(180f, 1080f));
            UiKit.MakePanel("SplitMint", root, Mint, new Vector2(-3f, 0f), new Vector2(6f, 1080f), false);
            UiKit.MakePanel("SplitPink", root, Pink, new Vector2(3f, 0f), new Vector2(6f, 1080f), false);

            // Center VS emblem + 4 animated dots
            var vsGo = new GameObject("VsEmblem");
            _introVsRt = vsGo.AddComponent<RectTransform>();
            _introVsRt.SetParent(root, false);
            _introVsRt.anchoredPosition = new Vector2(0f, 44f);
            _introVsRt.sizeDelta = new Vector2(200f, 130f);
            var vsSpr = UiKit.LoadGuiSprite("Art.vs.png", FilterMode.Bilinear);
            if (vsSpr != null)
            {
                var vsImg = UiKit.MakeImage("VsArt", _introVsRt, vsSpr, Gold, Vector2.zero, new Vector2(180f, 120f));
                vsImg.preserveAspect = true;
            }
            else
            {
                UiKit.MakeText("VsTxt", _introVsRt, "VS", 74f, Gold, Vector2.zero, new Vector2(190f, 110f), TextAlignmentOptions.Center, FontStyles.Bold);
            }

            for (int i = 0; i < 4; i++)
            {
                float dx = -48f + i * 32f;
                _introDots[i] = UiKit.MakePanel("Dot_" + i, root, Raised, new Vector2(dx, -66f), new Vector2(16f, 16f), true).GetComponent<Image>();
            }

            // Left Player Card
            _introLeftCardRt = UiKit.MakePanel("PlayerCard", root, Color.clear, new Vector2(-455f, 26f), new Vector2(640f, 460f), false);
            var pFrame = UiKit.MakeBorderedPanel("PlayerFrame", _introLeftCardRt, Mint, Base, new Vector2(0f, 52f), new Vector2(224f, 224f), 4f, out _, out _);
            var micSpr = UiKit.LoadGuiSprite("Art.mic.png", FilterMode.Bilinear);
            var pImg = UiKit.MakeImage("PlayerArt", pFrame, micSpr != null ? micSpr : UiKit.CircleSprite, Mint, Vector2.zero, new Vector2(148f, 148f));
            pImg.preserveAspect = true;
            _introPlayerName = UiKit.MakeText("PlayerName", _introLeftCardRt, "MC Beatrix", 40f, Mint, new Vector2(0f, -104f), new Vector2(620f, 68f), TextAlignmentOptions.Center, FontStyles.Bold);
            Art(_introLeftCardRt, "wave", 0f, -166f, 150f, 42f, new Color(Lilac.r, Lilac.g, Lilac.b, 0.72f));

            // Right Slime Card
            _introRightCardRt = UiKit.MakePanel("MobCard", root, Color.clear, new Vector2(455f, 26f), new Vector2(680f, 480f), false);
            var mFrame = UiKit.MakeBorderedPanel("MobFrame", _introRightCardRt, Pink, Base, new Vector2(0f, 52f), new Vector2(224f, 224f), 4f, out _, out _);
            _introMobPortraitImg = UiKit.MakeImage("MobArt", mFrame, UiKit.CircleSprite, Color.white, Vector2.zero, new Vector2(174f, 174f));
            _introMobPortraitImg.preserveAspect = true;
            _introMobName = UiKit.MakeText("MobName", _introRightCardRt, "Slime", 40f, Gold, new Vector2(0f, -96f), new Vector2(660f, 68f), TextAlignmentOptions.Center, FontStyles.Bold);
            _introMobSub = UiKit.MakeText("MobSub", _introRightCardRt, "(Pink 0/5)", 22f, Paper, new Vector2(0f, -146f), new Vector2(560f, 40f), TextAlignmentOptions.Center, FontStyles.Bold);
            var tierPill = UiKit.MakePill("TierPill", _introRightCardRt, Gold, new Vector2(0f, -198f), new Vector2(224f, 42f));
            _introTierBg = tierPill.GetComponent<Image>();
            _introTierText = UiKit.MakeText("TierTxt", tierPill, "TIER", 20f, Ink, Vector2.zero, new Vector2(204f, 36f), TextAlignmentOptions.Center, FontStyles.Bold);

            _introGo.SetActive(false);
        }

        private static void BuildTopHeaderAndCountdown()
        {
            var topRoot = UiKit.MakePanel("TopHud", _canvasRt, Color.clear, Vector2.zero, new Vector2(1920f, 1080f), false);
            _topHudGo = topRoot.gameObject;

            // Compact top VS pill (like Image 3, 4, 5)
            var vsPill = UiKit.MakeBorderedPanel("TopVsPill", topRoot, Line, new Color(Base.r, Base.g, Base.b, 0.92f), new Vector2(0f, 492f), new Vector2(720f, 44f), 2f, out _, out _, true);
            _topPlayerText = UiKit.MakeText("TopP", vsPill, "", 20f, Mint, new Vector2(-190f, 0f), new Vector2(300f, 36f), TextAlignmentOptions.Right, FontStyles.Bold);
            _topVsText = UiKit.MakeText("TopVS", vsPill, "VS", 20f, Paper, new Vector2(0f, 0f), new Vector2(58f, 36f), TextAlignmentOptions.Center, FontStyles.Bold);
            _topMobTierText = UiKit.MakeText("TopM", vsPill, "", 20f, Gold, new Vector2(190f, 0f), new Vector2(300f, 36f), TextAlignmentOptions.Left, FontStyles.Bold);

            // Bold Turn Banner right beneath top VS pill (with sleek dark Stage.Base pill backdrop for crisp legibility over SR2 target text)
            var tbInner = UiKit.MakeBorderedPanel("TurnBanner", topRoot, Mint, new Color(Base.r, Base.g, Base.b, 0.94f), new Vector2(0f, 424f), new Vector2(560f, 58f), 2.5f, out _turnBannerBorder, out _, true);
            _turnBannerGo = _turnBannerBorder.gameObject;
            _turnBannerRt = _turnBannerBorder.rectTransform;
            _turnBannerShadow = UiKit.MakeText("TBShadow", tbInner, "", 34f, new Color(Ink.r, Ink.g, Ink.b, 0.90f), new Vector2(2f, -2f), new Vector2(520f, 58f), TextAlignmentOptions.Center, FontStyles.Bold);
            _turnBannerText = UiKit.MakeText("TBText", tbInner, "", 34f, Mint, Vector2.zero, new Vector2(520f, 58f), TextAlignmentOptions.Center, FontStyles.Bold);

            // Big 3-2-1 Countdown (with dark Stage.Base pill backdrop so SR2 target HUD never bleeds behind it)
            var cdInner = UiKit.MakeBorderedPanel("Countdown", _canvasRt, Gold, new Color(Base.r, Base.g, Base.b, 0.94f), new Vector2(0f, 384f), new Vector2(156f, 108f), 3f, out _countdownBorder, out _, true);
            cdInner.anchorMin = Vector2.zero;
            cdInner.anchorMax = Vector2.one;
            cdInner.offsetMin = new Vector2(3f, 3f);
            cdInner.offsetMax = new Vector2(-3f, -3f);
            _countdownGo = _countdownBorder.gameObject;
            _countdownRt = _countdownBorder.rectTransform;
            _countdownGlow = UiKit.MakeImage("CdGlow", _countdownRt, UiKit.SoftGlowSprite, new Color(Gold.r, Gold.g, Gold.b, 0.30f), Vector2.zero, new Vector2(260f, 170f));
            _countdownGlow.transform.SetAsFirstSibling();
            _countdownShadow = UiKit.MakeText("CdShadow", cdInner, "3", 70f, new Color(Ink.r, Ink.g, Ink.b, 0.94f), new Vector2(3f, -3f), new Vector2(396f, 120f), TextAlignmentOptions.Center, FontStyles.Bold);
            _countdownText = UiKit.MakeText("CdText", cdInner, "3", 70f, Paper, Vector2.zero, new Vector2(396f, 120f), TextAlignmentOptions.Center, FontStyles.Bold);
            _countdownGo.SetActive(false);
        }

        private static void BuildKaraokeTable()
        {
            // Raised +40px so bottom sits at -357 (183px above 1080p bottom -> generous breathing room above SR2's 6 hotbar icons!)
            var inner = UiKit.MakeBorderedPanel("KaraokeTable", _canvasRt, Line, new Color(Base.r, Base.g, Base.b, 0.95f), new Vector2(-24f, -228f), new Vector2(1072f, 258f), 2.5f, out _tableBorder, out _);
            _tableGo = _tableBorder.gameObject;
            _tableInnerRt = inner;

            // Top-left protruding tab ("перевод с розового" / "СТРОКА 1/4")
            var tabRt = UiKit.MakeBorderedPanel("TableTab", inner, Ink, ColMobPlate, new Vector2(-382f, 146f), new Vector2(304f, 38f), 2f, out _, out _tableTabBg, true);
            _tableTabText = UiKit.MakeText("TabTxt", tabRt, "", 17f, Ink, Vector2.zero, new Vector2(284f, 32f), TextAlignmentOptions.Center, FontStyles.Bold);

            // Top-right compact heard/mic pill
            var heardRt = UiKit.MakeBorderedPanel("HeardTab", inner, Line, new Color(Base.r, Base.g, Base.b, 0.94f), new Vector2(336f, 146f), new Vector2(396f, 34f), 2f, out _, out _, true);
            _micActiveDot = UiKit.MakeImage("MicDot", heardRt, UiKit.CircleSprite, Muted, new Vector2(-176f, 0f), new Vector2(12f, 12f));
            _heardText = UiKit.MakeText("HeardTxt", heardRt, "", 15f, Paper, new Vector2(10f, 0f), new Vector2(354f, 28f), TextAlignmentOptions.Left);

            // Left vertical voice-level meter bar right outside the table
            var micTrack = UiKit.MakePanel("MicBarTrack", inner, Well, new Vector2(-552f, -18f), new Vector2(12f, 198f), true);
            _micBarFillRt = UiKit.MakePanel("MicBarFill", micTrack, Mint, Vector2.zero, new Vector2(8f, 12f), true);
            _micBarFillImg = _micBarFillRt.GetComponent<Image>();

            // Build 5 scrolling rows
            float[] rowYs = { 96f, 48f, 0f, -48f, -96f };
            float[] colXs = { -414f, -202f, 10f, 318f };
            float[] colWs = { 204f, 204f, 204f, 396f };

            for (int r = 0; r < VisibleRows; r++)
            {
                var rowRt = UiKit.MakePanel("Row_" + r, inner, Color.clear, new Vector2(0f, rowYs[r]), new Vector2(1048f, 44f), false);
                var ui = new TableRowUi { RowRt = rowRt };

                for (int c = 0; c < 4; c++)
                {
                    var cellRt = UiKit.MakePanel("C_" + c, rowRt, Tile, new Vector2(colXs[c], 0f), new Vector2(colWs[c], 41f), true);
                    ui.CellBgs[c] = cellRt.GetComponent<Image>();
                    ui.CellBgs[c].raycastTarget = false;

                    var under = UiKit.MakePanel("Under", cellRt, Gold, new Vector2(0f, -18f), new Vector2(colWs[c] - 12f, 4f), true).GetComponent<Image>();
                    under.raycastTarget = false;
                    under.gameObject.SetActive(false);
                    ui.CellUnderlines[c] = under;

                    if (c < 3)
                    {
                        var dot = UiKit.MakePanel("Dot", cellRt, Line, Vector2.zero, new Vector2(10f, 10f), true).GetComponent<Image>();
                        dot.raycastTarget = false;
                        dot.gameObject.SetActive(false);
                        ui.BeatDots[c] = dot;
                    }

                    var txt = UiKit.MakeText("Txt", cellRt, "", c == 3 ? 22f : 19f, Paper, Vector2.zero, new Vector2(colWs[c] - 16f, 38f), TextAlignmentOptions.Center, FontStyles.Bold);
                    ui.CellTexts[c] = txt;
                }

                ui.ActiveFrame = UiKit.MakeImage("ActiveFrame", rowRt, UiKit.BorderOutlineSprite, Paper, Vector2.zero, new Vector2(1050f, 45f), Image.Type.Sliced);
                ui.ActiveFrame.gameObject.SetActive(false);
                _rows[r] = ui;
            }

            // Bouncing golden karaoke ball + 4-dot glow trail (on top of rows)
            for (int t = 0; t < _ballTrailRts.Length; t++)
            {
                float sz = Mathf.Lerp(16f, 7f, t / 3f);
                var trImg = UiKit.MakeImage("BallTrail_" + t, inner, UiKit.CircleSprite, new Color(Gold.r, Gold.g, Gold.b, 0.45f), Vector2.zero, new Vector2(sz, sz));
                _ballTrailRts[t] = trImg.rectTransform;
                _ballTrailImgs[t] = trImg;
            }
            var ballGo = new GameObject("Ball");
            _ballRt = ballGo.AddComponent<RectTransform>();
            _ballRt.SetParent(inner, false);
            _ballRt.sizeDelta = new Vector2(30f, 30f);
            _ballGlowImg = UiKit.MakeImage("BallGlow", _ballRt, UiKit.SoftGlowSprite, new Color(Gold.r, Gold.g, Gold.b, 0.45f), Vector2.zero, new Vector2(56f, 56f));
            _ballImg = ballGo.AddComponent<Image>();
            var ballSpr = UiKit.LoadGuiSprite("ball.png", FilterMode.Point);
            _ballImg.sprite = ballSpr != null ? ballSpr : UiKit.CircleSprite;
            _ballImg.color = Color.white;
            _ballImg.raycastTarget = false;

            // Floating Grade Popup + Combo Pill above the table
            var gpInner = UiKit.MakeBorderedPanel("GradePopup", inner, Ink, ColIce, new Vector2(-120f, 198f), new Vector2(280f, 66f), 2f, out _, out _gradePopupBg, true);
            _gradePopupGo = gpInner.parent.gameObject;
            _gradePopupRt = gpInner.parent.GetComponent<RectTransform>();
            _gradePopup = UiKit.MakeText("Grade", gpInner, "COLD!", 24f, Ink, new Vector2(0f, 11f), new Vector2(256f, 42f), TextAlignmentOptions.Center, FontStyles.Bold);
            _gradeDeltaText = UiKit.MakeText("Delta", gpInner, "ON BEAT!", 13f, Ink, new Vector2(0f, -16f), new Vector2(256f, 24f), TextAlignmentOptions.Center, FontStyles.Bold);
            _gradePopupGo.SetActive(false);

            var cInner = UiKit.MakeBorderedPanel("ComboPill", inner, Gold, Base, new Vector2(180f, 196f), new Vector2(204f, 42f), 2f, out _, out _comboBg, true);
            _comboGo = cInner.parent.gameObject;
            _comboRt = cInner.parent.GetComponent<RectTransform>();
            _comboText = UiKit.MakeText("Combo", cInner, "x2 COMBO", 20f, Gold, Vector2.zero, new Vector2(186f, 36f), TextAlignmentOptions.Center, FontStyles.Bold);
            _comboGo.SetActive(false);
        }

        private static void BuildThermometer()
        {
            var tInner = UiKit.MakeBorderedPanel("Thermometer", _canvasRt, Line, new Color(Base.r, Base.g, Base.b, 0.94f), new Vector2(852f, 20f), new Vector2(176f, 504f), 2.5f, out _thermoCardBorder, out _);
            _thermoGo = _thermoCardBorder.gameObject;
            _thermoRt = _thermoCardBorder.rectTransform;

            // Top: cold.png + COLD
            var coldSpr = UiKit.LoadGuiSprite("cold.png", FilterMode.Point);
            if (coldSpr != null)
                _thermoColdIcon = UiKit.MakeImage("Cold", tInner, coldSpr, Color.white, new Vector2(-46f, 218f), new Vector2(36f, 36f));
            UiKit.MakeText("ColdLbl", tInner, "COLD", 20f, ColIce, new Vector2(22f, 218f), new Vector2(90f, 36f), TextAlignmentOptions.Left, FontStyles.Bold);

            // Crisp scale labels along the left of the glass tube (-60, -30, 0, +30)
            UiKit.MakeText("ScM60", tInner, "-60", 19f, ColIce, new Vector2(-46f, 146f), new Vector2(56f, 34f), TextAlignmentOptions.Right, FontStyles.Bold);
            UiKit.MakeText("ScM30", tInner, "-30", 19f, new Color(0.66f, 0.86f, 1f, 1f), new Vector2(-46f, 64f), new Vector2(56f, 34f), TextAlignmentOptions.Right, FontStyles.Bold);
            UiKit.MakeText("Sc0", tInner, "0", 19f, Paper, new Vector2(-46f, -18f), new Vector2(56f, 34f), TextAlignmentOptions.Right, FontStyles.Bold);
            UiKit.MakeText("ScP30", tInner, "+30", 19f, ColThermoWarm, new Vector2(-46f, -100f), new Vector2(56f, 34f), TextAlignmentOptions.Right, FontStyles.Bold);

            // Dark backing behind transparent interior of thermo.png
            UiKit.MakePanel("TubeDarkBg", tInner, Well, new Vector2(26f, 25f), new Vector2(18f, 276f), true);
            UiKit.MakeImage("BulbDarkBg", tInner, UiKit.CircleSprite, Well, new Vector2(26f, -123f), new Vector2(38f, 38f));

            // Animated mercury fill + bulb
            _thermoFillRt = UiKit.MakePanel("TubeFill", tInner, ColThermoWarm, new Vector2(26f, -20f), new Vector2(15f, 80f), false);
            _thermoFillImg = _thermoFillRt.GetComponent<Image>();
            _thermoFillImg.raycastTarget = false;
            _thermoBulbImg = UiKit.MakeImage("BulbFill", tInner, UiKit.CircleSprite, ColThermoWarm, new Vector2(26f, -123f), new Vector2(35f, 35f));

            // Pixel-art glass thermo.png (24x128 @ 2.5x = 60x320)
            var thermoSpr = UiKit.LoadGuiSprite("thermo.png", FilterMode.Point);
            if (thermoSpr != null)
                UiKit.MakeImage("ThermoGlass", tInner, thermoSpr, Color.white, new Vector2(26f, 12f), new Vector2(60f, 320f));

            // Threshold marker bar across the tube
            _thermoThreshRt = UiKit.MakePanel("ThreshBar", tInner, ColThreshOrange, new Vector2(26f, -18f), new Vector2(44f, 6f), true);
            UiKit.MakePanel("ThreshCapL", _thermoThreshRt, ColThreshOrange, new Vector2(-21f, 0f), new Vector2(5f, 14f), false);
            UiKit.MakePanel("ThreshCapR", _thermoThreshRt, ColThreshOrange, new Vector2(21f, 0f), new Vector2(5f, 14f), false);

            // Mini icicles on top of thermometer when freezing
            var icTex = UiKit.LoadGuiTexture("icicles.png", FilterMode.Point, TextureWrapMode.Repeat);
            _thermoTopIcicles = UiKit.MakeRawImage("ThermoIce", tInner, icTex, Color.white, new Vector2(26f, 168f), new Vector2(68f, 20f), new Rect(0, 0, 1, 1));
            _thermoTopIcicles.gameObject.SetActive(false);

            // Bottom: hot.png + HEAT/ЖАРА + Big temperature readout
            var hotSpr = UiKit.LoadGuiSprite("hot.png", FilterMode.Point);
            if (hotSpr != null)
                _thermoHotIcon = UiKit.MakeImage("Hot", tInner, hotSpr, Color.white, new Vector2(-46f, -176f), new Vector2(36f, 36f));
            _thermoHotLabel = UiKit.MakeText("HotLbl", tInner, "ЖАРА", 18f, ColThermoWarm, new Vector2(22f, -176f), new Vector2(96f, 34f), TextAlignmentOptions.Left, FontStyles.Bold);
            _thermoDegText = UiKit.MakeText("Deg", tInner, "0°", 34f, Paper, new Vector2(0f, -220f), new Vector2(156f, 56f), TextAlignmentOptions.Center, FontStyles.Bold);

            // Procedural cracks over thermometer on -273°
            _thermoCracks = UiKit.MakeRawImage("ThermoCracks", tInner, UiKit.GetThermoCracksTexture(), Color.white, Vector2.zero, new Vector2(186f, 514f), new Rect(0, 0, 1, 1));
            _thermoCracks.gameObject.SetActive(false);
        }

        private static void BuildJudgingCard()
        {
            var jInner = UiKit.MakeBorderedPanel("JudgingCard", _canvasRt, Mint, new Color(Base.r, Base.g, Base.b, 0.96f), new Vector2(-24f, 10f), new Vector2(760f, 210f), 3f, out var jBorder, out _);
            _judgingGo = jBorder.gameObject;
            _judgingRt = jBorder.rectTransform;
            Art(jInner, "wave", -295f, 58f, 110f, 34f, Lilac);
            Art(jInner, "wave", 295f, 58f, 110f, 34f, Lilac);
            _judgingTitle = UiKit.MakeText("JTitle", jInner, "THE CROWD DECIDES...", 34f, Paper, new Vector2(0f, 56f), new Vector2(540f, 58f), TextAlignmentOptions.Center, FontStyles.Bold);
            _judgingSub = UiKit.MakeText("JSub", jInner, "", 18f, Muted, new Vector2(0f, 8f), new Vector2(680f, 34f), TextAlignmentOptions.Center);
            var track = UiKit.MakePanel("JTrack", jInner, Well, new Vector2(0f, -34f), new Vector2(640f, 22f), true);
            _judgingBarFillRt = UiKit.MakePanel("JFill", track, Mint, Vector2.zero, new Vector2(100f, 18f), true);
            _judgingMeta = UiKit.MakeText("JMeta", jInner, "", 16f, Gold, new Vector2(0f, -72f), new Vector2(640f, 30f), TextAlignmentOptions.Center, FontStyles.Bold);
            _judgingGo.SetActive(false);
        }

        private static void BuildResultScreen()
        {
            var root = UiKit.MakePanel("ResultScreen", _canvasRt, Color.clear, Vector2.zero, new Vector2(1920f, 1080f), false);
            _resultGo = root.gameObject;

            // Giant top verdict headline + temp readout
            _resultTopRt = UiKit.MakePanel("ResTop", root, Color.clear, new Vector2(0f, 358f), new Vector2(1240f, 190f), false);
            _resHeadlineShadow = UiKit.MakeText("HeadSh", _resultTopRt, "", 64f, new Color(Ink.r, Ink.g, Ink.b, 0.94f), new Vector2(4f, 26f), new Vector2(1180f, 108f), TextAlignmentOptions.Center, FontStyles.Bold);
            _resHeadline = UiKit.MakeText("Head", _resultTopRt, "", 64f, Gold, new Vector2(0f, 30f), new Vector2(1180f, 108f), TextAlignmentOptions.Center, FontStyles.Bold);
            _resTempShadow = UiKit.MakeText("TempSh", _resultTopRt, "", 44f, new Color(Ink.r, Ink.g, Ink.b, 0.94f), new Vector2(3f, -53f), new Vector2(360f, 76f), TextAlignmentOptions.Center, FontStyles.Bold);
            _resTemp = UiKit.MakeText("Temp", _resultTopRt, "", 44f, Paper, new Vector2(0f, -50f), new Vector2(360f, 76f), TextAlignmentOptions.Center, FontStyles.Bold);

            // Top-left LOYALTY +N badge
            var loyInner = UiKit.MakeBorderedPanel("LoyaltyBadge", root, Mint, new Color(0.14f, 0.54f, 0.36f, 0.96f), new Vector2(-760f, 382f), new Vector2(264f, 52f), 2.5f, out _resLoyaltyBorder, out _resLoyaltyBg, true);
            _resLoyaltyGo = _resLoyaltyBorder.gameObject;
            _resLoyaltyText = UiKit.MakeText("LoyTxt", loyInner, "LOYALTY +14", 20f, Paper, Vector2.zero, new Vector2(242f, 38f), TextAlignmentOptions.Center, FontStyles.Bold);

            // Bottom-center Stage.Base Judge Card (raised +46px for clean clearance above SR2's hotbar!)
            var cInner = UiKit.MakeBorderedPanel("ResultCard", root, Gold, new Color(Base.r, Base.g, Base.b, 0.96f), new Vector2(-24f, -156f), new Vector2(980f, 274f), 3f, out _resCardBorder, out _);
            _resCardRt = _resCardBorder.rectTransform;

            var tabInner = UiKit.MakeBorderedPanel("JudgeTab", cInner, Ink, Gold, new Vector2(-416f, 154f), new Vector2(150f, 36f), 2f, out _, out _resTabBg, true);
            _resTabText = UiKit.MakeText("TabTxt", tabInner, "РИТМ", 18f, Ink, Vector2.zero, new Vector2(134f, 32f), TextAlignmentOptions.Center, FontStyles.Bold);

            // Left (Mob) vs Right (Player) comparison boxes + center chevron
            var mobInner = UiKit.MakeBorderedPanel("MobBox", cInner, Line, Tile, new Vector2(-240f, 64f), new Vector2(416f, 96f), 2.5f, out _resMobBoxBorder, out _resMobBoxBg);
            _resMobLabel = UiKit.MakeText("MobLbl", mobInner, "SLIME", 18f, ColMobPlate, new Vector2(0f, 24f), new Vector2(390f, 32f), TextAlignmentOptions.Center, FontStyles.Bold);
            _resMobTemp = UiKit.MakeText("MobTmp", mobInner, "+8°", 38f, Paper, new Vector2(0f, -14f), new Vector2(380f, 64f), TextAlignmentOptions.Center, FontStyles.Bold);

            _resChevron = UiKit.MakeText("Chevron", cInner, ">", 48f, Gold, new Vector2(0f, 64f), new Vector2(56f, 80f), TextAlignmentOptions.Center, FontStyles.Bold);

            var plrInner = UiKit.MakeBorderedPanel("PlayerBox", cInner, Gold, Raised, new Vector2(240f, 64f), new Vector2(416f, 96f), 2.5f, out _resPlayerBoxBorder, out _resPlayerBoxBg);
            _resPlayerLabel = UiKit.MakeText("PlrLbl", plrInner, "PLAYER", 18f, Mint, new Vector2(0f, 24f), new Vector2(390f, 32f), TextAlignmentOptions.Center, FontStyles.Bold);
            _resPlayerTemp = UiKit.MakeText("PlrTmp", plrInner, "-46°", 38f, Paper, new Vector2(0f, -14f), new Vector2(380f, 64f), TextAlignmentOptions.Center, FontStyles.Bold);

            // Punchline quote box
            var qBox = UiKit.MakePanel("QuoteBox", cInner, Tile, new Vector2(0f, -58f), new Vector2(916f, 108f), true);
            Art(qBox, "wave", -412f, 0f, 66f, 28f, new Color(Lilac.r, Lilac.g, Lilac.b, 0.32f));
            Art(qBox, "wave", 412f, 0f, 66f, 28f, new Color(Lilac.r, Lilac.g, Lilac.b, 0.32f));
            _resQuoteText = UiKit.MakeText("QuoteTxt", qBox, "", 20f, Paper, Vector2.zero, new Vector2(760f, 92f), TextAlignmentOptions.Center);

            // Bottom slim VS + [J] bar (raised +46px -> bottom at -345, 195px above 1080p bottom -> clean clearance above SR2 hotbar!)
            var footPill = UiKit.MakeBorderedPanel("ResFooter", root, Line, new Color(Base.r, Base.g, Base.b, 0.94f), new Vector2(-24f, -326f), new Vector2(720f, 38f), 2f, out _, out _, true);
            _resFooterText = UiKit.MakeText("FootTxt", footPill, "", 17f, Gold, Vector2.zero, new Vector2(688f, 32f), TextAlignmentOptions.Center, FontStyles.Bold);

            _resultGo.SetActive(false);
        }

        private static void BuildCalibrationAndToast()
        {
            var calInner = UiKit.MakeBorderedPanel("CalPanel", _canvasRt, Mint, new Color(Base.r, Base.g, Base.b, 0.96f), Vector2.zero, new Vector2(680f, 230f), 3f, out _calBorder, out _);
            _calGo = _calBorder.gameObject;
            _calPulseRing = UiKit.MakeImage("PulseRing", calInner, UiKit.CircleSprite, new Color(Mint.r, Mint.g, Mint.b, 0f), new Vector2(-272f, 34f), new Vector2(46f, 46f));
            _calPulseRingRt = _calPulseRing.rectTransform;
            _calTitle = UiKit.MakeText("CalTitle", calInner, "CALIBRATION", 26f, Mint, new Vector2(18f, 44f), new Vector2(560f, 44f), TextAlignmentOptions.Center, FontStyles.Bold);
            _calProgress = UiKit.MakeText("CalProg", calInner, "...", 21f, Paper, new Vector2(0f, -6f), new Vector2(620f, 40f), TextAlignmentOptions.Center);
            for (int i = 0; i < 8; i++)
            {
                float dx = -140f + i * 40f;
                _calDots[i] = UiKit.MakeImage("CalDot_" + i, calInner, UiKit.CircleSprite, Raised, new Vector2(dx, -64f), new Vector2(20f, 20f));
            }
            _calGo.SetActive(false);

            var tPanel = UiKit.MakePanel("Toast", _canvasRt, Base, new Vector2(0f, 326f), new Vector2(760f, 52f), true);
            _toastGo = tPanel.gameObject;
            _toastRt = tPanel;
            _toastGroup = _toastGo.AddComponent<CanvasGroup>();
            _toastBg = tPanel.GetComponent<Image>();
            _toastBg.raycastTarget = false;
            _toastAccent = UiKit.MakePanel("Accent", tPanel, Gold, new Vector2(-372f, 0f), new Vector2(6f, 36f), true).GetComponent<Image>();
            _toastAccent.raycastTarget = false;
            _toastText = UiKit.MakeText("ToastTxt", tPanel, "", 19f, Paper, new Vector2(6f, 0f), new Vector2(716f, 40f), TextAlignmentOptions.Center, FontStyles.Bold);
            _toastGo.SetActive(false);
        }
    }
}
