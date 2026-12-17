using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using MelonLoader;
using UnityEngine;

namespace FreestyleBattle
{
    public enum BattlePhase
    {
        Idle,
        LoadingBeat,
        Intro,
        CountIn,
        MobTurn,
        PlayerTurn,
        Judging,
        Result,
        Finished
    }

    public sealed class BattleSession
    {
        public BattlePlan Plan { get; }
        public GameObject MobGo { get; }
        public Sprite MobIcon { get; }
        public RoundTracker Tracker { get; }
        public BattlePhase Phase { get; private set; } = BattlePhase.LoadingBeat;

        public int CurrentRound { get; private set; }
        public int CurrentMobLineIdx { get; private set; } = -1;
        public int CurrentPlayerLineIdx { get; private set; } = -1;

        public Grade LastPopupGrade { get; private set; } = Grade.None;
        public double LastPopupDeltaMs { get; private set; }
        public float LastPopupUntil { get; private set; }

        public AiJudge.Verdict Verdict { get; private set; }
        public int FinalPlayerPct { get; private set; }
        public int FinalThresholdPct { get; private set; }
        public int FinalRhythmPct { get; private set; }
        public string FinalOutcome { get; private set; } = "WIN"; // WIN | LOSE | DRAW | NOCONTEST
        public string FinalJudgeKind { get; private set; } = Loc.JudgeKindLabel(false);
        public string FailReason { get; private set; } = "";
        public int LoyaltyDelta { get; private set; }

        public bool AbortRequested { get; private set; }
        public string AbortReason { get; private set; } = "";
        public bool DevHoldPhase { get; set; }

        private double _phaseEnteredAt;
        private double _phaseBeatStart;
        private double _battleOriginBeat;
        private double _introSnapTargetBeat = -1.0;
        private double _rhythmJudgeDelaySec = 1.1;
        private double _lastBeatSample = -999;
        private int _lastPulseBeat = -1;
        private float _simNextHitBeat = -1f;
        private int _simLineIdx = -1;
        private readonly System.Random _simRng = new System.Random();

        private bool _micActive;
        private bool _voskActive;
        private readonly StringBuilder _voskFullTranscript = new StringBuilder();
        private readonly List<string> _recognizedScratch = new List<string>(8);
        private Task<AiJudge.Verdict> _judgeTask;
        private double _judgeStartTime;
        private int _lastPlayerLineCleared = -1;
        private bool _resultApplied;

        public double CurrentBeat => Phase == BattlePhase.LoadingBeat || Phase == BattlePhase.Intro
            ? Math.Max(0.0, AudioEngine.CurrentBeatPosition)
            : Math.Max(0.0, AudioEngine.CurrentBeatPosition - _battleOriginBeat);

        public double PhaseElapsed => Time.unscaledTimeAsDouble - _phaseEnteredAt;
        public double LiveAccuracy => Tracker.GradedAccuracy;
        public int LiveDegrees => RoundTracker.Degrees(LiveAccuracy);
        public float LiveChill => RoundTracker.Chill(LiveAccuracy);
        public bool IsColdFinale => (FinalOutcome == "WIN") && (FinalPlayerPct / 100f) >= RoundTracker.ColdFinaleThreshold;
        public bool IsAbsoluteZero => (FinalOutcome == "WIN") && (FinalPlayerPct / 100f) >= RoundTracker.AbsoluteZeroThreshold;
        public int FinalMobDegrees => RoundTracker.MobDegrees(FinalThresholdPct / 100.0);
        public int FinalPlayerDegrees => RoundTracker.TempFromPct(FinalPlayerPct);

        // 3 -> 2 -> 1 -> 0 (GO!) across BattlePlan.CountInBeats
        public int CountdownStep
        {
            get
            {
                if (Phase != BattlePhase.CountIn) return 0;
                double stepBeats = BattlePlan.CountInBeats / 4.0;
                double rel = Math.Max(0.0, CurrentBeat - _phaseBeatStart);
                int slot = Math.Clamp((int)Math.Floor(rel / stepBeats), 0, 3);
                return 3 - slot;
            }
        }

        public float CountdownBeatFrac
        {
            get
            {
                if (Phase != BattlePhase.CountIn) return 0f;
                double stepBeats = BattlePlan.CountInBeats / 4.0;
                double rel = Math.Max(0.0, CurrentBeat - _phaseBeatStart);
                double frac = (rel % stepBeats) / stepBeats;
                return Mathf.Clamp01((float)frac);
            }
        }

        public BattleSession(BattlePlan plan, GameObject mobGo, Sprite mobIcon = null)
        {
            Plan = plan;
            MobGo = mobGo;
            MobIcon = mobIcon;
            Tracker = new RoundTracker(plan.Beat, plan.WindowBeats);

            for (int r = 0; r < plan.Rounds; r++)
            {
                double pStart = plan.PlayerStartBeat(r);
                var words = plan.Words[r];
                for (int i = 0; i < words.Count; i++)
                {
                    Tracker.Add(words[i], pStart + i * plan.Beat.BeatsPerLine);
                }
            }

            StartLoadingBeat();
        }

        private void StartLoadingBeat()
        {
            Phase = BattlePhase.LoadingBeat;
            _phaseEnteredAt = Time.unscaledTimeAsDouble;

            string path = Path.Combine(Cfg.BeatsDir, Plan.Beat.File);
            AudioEngine.LoadClipAsync("beat_" + Plan.Beat.Id, path, clip =>
            {
                if (AbortRequested || Phase == BattlePhase.Finished) return;
                if (clip == null)
                {
                    Abort(Loc.T(Plan.Lang, "Нет файла бита " + Plan.Beat.File, "Missing beat file " + Plan.Beat.File));
                    return;
                }
                AudioEngine.PlayBeat(Plan.Beat, clip);
                if (Phase == BattlePhase.LoadingBeat)
                    EnterIntro();
            });
        }

        private void EnterIntro()
        {
            Phase = BattlePhase.Intro;
            _phaseEnteredAt = Time.unscaledTimeAsDouble;
            _introSnapTargetBeat = -1.0;
            SlimeRap.PrepareOpponent(MobGo);
            SlimeBubbles.Clear();
        }

        private void EnterCountIn(double originBeat, double now)
        {
            _battleOriginBeat = originBeat;
            _phaseBeatStart = 0.0;
            _phaseEnteredAt = now;
            _lastPulseBeat = -1;
            Phase = BattlePhase.CountIn;

            if (MobGo != null)
            {
                string line = !string.IsNullOrWhiteSpace(Plan.Intro)
                    ? Plan.Intro
                    : SlimeVerses.PickQuip(Plan.MobSpecies, Plan.IsFeral, Plan.IsTarr, Plan.IsGordo, SaveState.EffectiveAlias(), Plan.Lang);
                if (!string.IsNullOrWhiteSpace(line))
                {
                    BubbleStyle style = Plan.IsTarr || Plan.IsFeral ? BubbleStyle.Hostile : BubbleStyle.Intro;
                    SlimeBubbles.SayWithHeader(MobGo.transform, Plan.MobAlias, line, style, 3.8f);
                }
            }
        }

        public void Abort(string reason)
        {
            if (AbortRequested) return;
            AbortRequested = true;
            AbortReason = reason ?? Loc.T(Plan != null ? Plan.Lang : Cfg.Lang, "Баттл отменён.", "Battle cancelled.");
            CleanupAudioAndMic();
            Phase = BattlePhase.Finished;
        }

        public void ForceFinishForDev(bool win, float acc = 0.99f, bool immediateResult = false)
        {
            if (Phase == BattlePhase.Finished) return;

            StopTurnInputs();
            ApplyDevGrades(win, acc);

            if (immediateResult)
            {
                SlimeRap.Stop();
                AudioEngine.FadeOutBeat(0.9);
                FinalRhythmPct = (int)Math.Round(Tracker.Accuracy * 100.0);
                FinalThresholdPct = (int)Math.Round(Plan.Threshold * 100.0);
                FinalJudgeKind = Loc.JudgeKindLabel(false, Plan.Lang);
                Verdict = null;
                _judgeTask = null;
                FinalizeRhythmVerdict();
                EnterResult();
            }
            else
            {
                EnterJudging(forceRhythm: true, rhythmDelaySec: 0.35);
            }
        }

        public bool JumpToPhase(string target, float acc = 0.99f)
        {
            if (Phase == BattlePhase.Finished || string.IsNullOrWhiteSpace(target)) return false;
            string t = target.Trim().ToLowerInvariant();
            double now = Time.unscaledTimeAsDouble;

            switch (t)
            {
                case "intro":
                    StopTurnInputs();
                    EnterIntro();
                    return true;

                case "countin":
                {
                    StopTurnInputs();
                    // Optional acc arg can select countdown step 3/2/1/0 (default 3 = beat 0)
                    double offsetBeats = 0.0;
                    if (acc >= 0f && acc <= 3.01f && Math.Abs(acc - 0.99f) > 0.02f)
                    {
                        int step = Math.Clamp(Mathf.RoundToInt(acc), 0, 3);
                        offsetBeats = (3 - step) * (BattlePlan.CountInBeats / 4.0) + 0.15;
                    }
                    EnterCountIn(AudioEngine.CurrentBeatPosition - offsetBeats, now);
                    return true;
                }

                case "mob":
                case "mobturn":
                    StopTurnInputs();
                    CurrentRound = 0;
                    _battleOriginBeat = AudioEngine.CurrentBeatPosition - Plan.MobStartBeat(0);
                    _lastPulseBeat = -1;
                    EnterMobTurn();
                    TickMobTurn(CurrentBeat);
                    return true;

                case "player":
                case "playerturn":
                    StopTurnInputs();
                    CurrentRound = 0;
                    _battleOriginBeat = AudioEngine.CurrentBeatPosition - Plan.PlayerStartBeat(0);
                    _lastPulseBeat = -1;
                    EnterPlayerTurn();
                    return true;

                case "judge":
                case "judging":
                    ApplyDevGrades(acc >= Plan.Threshold, acc);
                    EnterJudging(forceRhythm: true, rhythmDelaySec: DevHoldPhase ? 999.0 : 1.1);
                    return true;

                case "result":
                    ForceFinishForDev(acc >= Plan.Threshold, acc, immediateResult: true);
                    return true;

                default:
                    return false;
            }
        }

        public RoundLine ForceGradeCurrentLine(Grade grade)
        {
            int idx = CurrentPlayerLineIdx;
            if (idx < 0 || idx >= Tracker.Lines.Count)
            {
                for (int i = 0; i < Tracker.Lines.Count; i++)
                {
                    if (Tracker.Lines[i].Grade == Grade.None) { idx = i; break; }
                }
            }
            if (idx < 0 || idx >= Tracker.Lines.Count) return null;

            var line = Tracker.Lines[idx];
            line.Grade = grade;
            line.Voiced = grade != Grade.Miss;
            line.DeltaMs = grade switch
            {
                Grade.Perfect => 12.0,
                Grade.Good => -65.0,
                Grade.Ok => 145.0,
                _ => 320.0
            };
            RecordGradePopup(line);
            return line;
        }

        private void ApplyDevGrades(bool win, float rawAcc)
        {
            float acc = Math.Clamp(rawAcc, 0f, 1f);
            int total = Tracker.Lines.Count;
            if (total == 0) return;

            if (win)
            {
                if (acc >= RoundTracker.AbsoluteZeroThreshold)
                {
                    for (int i = 0; i < total; i++)
                    {
                        var l = Tracker.Lines[i];
                        l.Grade = Grade.Perfect;
                        l.Voiced = true;
                        l.DeltaMs = 10.0;
                    }
                }
                else
                {
                    double target = Math.Max(acc, Plan.Threshold + 0.02);
                    double running = 0.0;
                    for (int i = 0; i < total; i++)
                    {
                        var l = Tracker.Lines[i];
                        double needed = target * (i + 1) - running;
                        if (needed >= 0.90) { l.Grade = Grade.Perfect; running += 1.0; l.DeltaMs = 14.0; }
                        else if (needed >= 0.65) { l.Grade = Grade.Good; running += 0.8; l.DeltaMs = -55.0; }
                        else if (needed >= 0.35) { l.Grade = Grade.Ok; running += 0.5; l.DeltaMs = 120.0; }
                        else { l.Grade = Grade.Miss; l.DeltaMs = 310.0; }
                        l.Voiced = l.Grade != Grade.Miss;
                    }
                }
                RecordGradePopup(Tracker.Lines[total - 1]);
            }
            else
            {
                double maxAllowed = Math.Max(0.0, Math.Min(acc, Plan.Threshold - 0.08));
                double running = 0.0;
                for (int i = 0; i < total; i++)
                {
                    var l = Tracker.Lines[i];
                    if (running + 0.5 <= maxAllowed * total)
                    {
                        l.Grade = Grade.Ok;
                        running += 0.5;
                        l.Voiced = true;
                        l.DeltaMs = 160.0;
                    }
                    else
                    {
                        l.Grade = Grade.Miss;
                        l.Voiced = false;
                        l.DeltaMs = 340.0;
                    }
                }
                RecordGradePopup(Tracker.Lines[total - 1]);
            }
        }

        private void StopTurnInputs()
        {
            SlimeRap.Stop();
            if (_voskActive)
            {
                VoskEngine.EndTurnRecognizer();
                _voskActive = false;
            }
            if (_micActive)
            {
                MicCapture.EndTurnRecording();
                _micActive = false;
            }
        }

        public void Tick()
        {
            if (Phase == BattlePhase.Finished) return;

            if (Phase == BattlePhase.LoadingBeat)
            {
                if (PhaseElapsed > 10.0)
                    Abort(Loc.T(Plan.Lang, "Не удалось загрузить бит вовремя.", "Timed out loading beat."));
                return;
            }

            if (MobGo == null && Phase != BattlePhase.Result && Phase != BattlePhase.Judging)
            {
                Abort(Loc.T(Plan.Lang, "Баттл прерван: соперник пропал.", "Battle aborted: opponent vanished."));
                return;
            }

            double now = Time.unscaledTimeAsDouble;
            double beat = CurrentBeat;

            // Beat pulse for camera & slime bounce
            int wholeBeat = (int)Math.Floor(Math.Max(0.0, beat));
            if (wholeBeat != _lastPulseBeat && (Phase == BattlePhase.CountIn || Phase == BattlePhase.MobTurn || Phase == BattlePhase.PlayerTurn))
            {
                _lastPulseBeat = wholeBeat;
                BattleFx.OnBeatPulse(wholeBeat % Plan.Beat.BeatsPerLine == 0);
            }

            switch (Phase)
            {
                case BattlePhase.Intro:
                    if (!DevHoldPhase && now - _phaseEnteredAt >= 1.8)
                    {
                        int bpl = Math.Max(4, Plan.Beat.BeatsPerLine);
                        double rawBeat = Math.Max(0.0, AudioEngine.CurrentBeatPosition);
                        if (_introSnapTargetBeat < 0.0)
                        {
                            double nextBar = Math.Ceiling(rawBeat / bpl) * bpl;
                            _introSnapTargetBeat = (nextBar - rawBeat <= bpl * 0.6) ? nextBar : Math.Ceiling(rawBeat);
                        }
                        if (rawBeat >= _introSnapTargetBeat || now - _phaseEnteredAt >= 2.8)
                        {
                            EnterCountIn(rawBeat, now);
                        }
                    }
                    break;

                case BattlePhase.CountIn:
                    if (!DevHoldPhase && beat - _phaseBeatStart >= BattlePlan.CountInBeats)
                    {
                        CurrentRound = 0;
                        EnterMobTurn();
                    }
                    break;

                case BattlePhase.MobTurn:
                    TickMobTurn(beat);
                    break;

                case BattlePhase.PlayerTurn:
                    TickPlayerTurn(beat);
                    break;

                case BattlePhase.Judging:
                    TickJudging(now);
                    break;

                case BattlePhase.Result:
                    if (!DevHoldPhase && now - _phaseEnteredAt >= 4.6)
                    {
                        Phase = BattlePhase.Finished;
                    }
                    break;
            }
        }

        private void EnterMobTurn()
        {
            Phase = BattlePhase.MobTurn;
            _phaseEnteredAt = Time.unscaledTimeAsDouble;
            _phaseBeatStart = Plan.MobStartBeat(CurrentRound);
            CurrentMobLineIdx = -1;

            PopBattleQuip(4.2f);
        }

        private void PopBattleQuip(float duration)
        {
            if (MobGo == null) return;
            string quip = SlimeVerses.PickQuip(Plan.MobSpecies, Plan.IsFeral, Plan.IsTarr, Plan.IsGordo, SaveState.EffectiveAlias(), Plan.Lang);
            if (!string.IsNullOrWhiteSpace(quip))
            {
                BubbleStyle style = Plan.IsTarr || Plan.IsFeral ? BubbleStyle.Hostile : BubbleStyle.Rap;
                SlimeBubbles.SayWithHeader(MobGo.transform, Plan.MobAlias, quip, style, duration);
            }
        }

        private void TickMobTurn(double beat)
        {
            var verse = Plan.Verses[CurrentRound];
            int bpl = Plan.Beat.BeatsPerLine;
            double rel = Math.Max(0.0, beat - _phaseBeatStart);
            int lineIdx = (int)Math.Floor(rel / bpl);

            if (lineIdx >= verse.Count)
            {
                if (DevHoldPhase)
                {
                    lineIdx = verse.Count - 1;
                }
                else
                {
                    SlimeRap.Stop();
                    EnterPlayerTurn();
                    return;
                }
            }

            if (lineIdx >= 0 && lineIdx != CurrentMobLineIdx)
            {
                CurrentMobLineIdx = lineIdx;
                string line = verse[lineIdx];
                SlimeRap.ScheduleLine(line, bpl);

                // Drop a fresh mid-verse side-quip while full translated lines scroll in the karaoke table
                if (lineIdx > 0 && lineIdx % 3 == 0)
                    PopBattleQuip(3.8f);
            }

            if (CurrentMobLineIdx >= 0 && MobGo != null)
            {
                double intoLine = rel - CurrentMobLineIdx * bpl;
                SlimeRap.Tick(intoLine, MobGo.transform.position);
            }
        }

        private void EnterPlayerTurn()
        {
            Phase = BattlePhase.PlayerTurn;
            _phaseEnteredAt = Time.unscaledTimeAsDouble;
            _phaseBeatStart = Plan.PlayerStartBeat(CurrentRound);
            _lastBeatSample = CurrentBeat;
            _lastPlayerLineCleared = -1;
            _simLineIdx = -1;

            int roundOffset = CurrentRound * Plan.LinesPerRound;
            CurrentPlayerLineIdx = roundOffset;

            if (!Cfg.Current.SimMode)
            {
                if (!MicCapture.IsOpen)
                    MicCapture.Open(Cfg.Current.MicDevice);
                MicCapture.BeginTurnRecording();
                _micActive = MicCapture.IsOpen;

                if (!VoskEngine.IsReady(Plan.Lang) && !VoskEngine.IsLoading(Plan.Lang))
                    VoskEngine.PreloadAsync(Plan.Lang);

                _voskActive = VoskEngine.BeginTurnRecognizer(Plan.Lang, Plan.Words[CurrentRound]);
            }
        }

        private void TickPlayerTurn(double beat)
        {
            int bpl = Plan.Beat.BeatsPerLine;
            int roundOffset = CurrentRound * Plan.LinesPerRound;
            int roundCount = Plan.LinesPerRound;
            double rel = Math.Max(0.0, beat - _phaseBeatStart);
            int localLine = (int)Math.Floor(rel / bpl);

            if (localLine >= 0 && localLine < roundCount)
            {
                CurrentPlayerLineIdx = roundOffset + localLine;
                if (CurrentPlayerLineIdx != _lastPlayerLineCleared)
                {
                    _lastPlayerLineCleared = CurrentPlayerLineIdx;
                    VoskEngine.ResetLineWords();
                }
            }

            if (Cfg.Current.SimMode)
            {
                TickSimulatedInput(beat, roundOffset, roundCount, localLine);
            }
            else
            {
                TickMicAndVosk(beat);
            }

            if (!DevHoldPhase)
            {
                Tracker.Expire(beat, out var missed);
                if (missed != null) RecordGradePopup(missed);
            }

            bool isFinalRound = CurrentRound + 1 >= Plan.Rounds;
            double turnEndRel = isFinalRound
                ? (roundCount * bpl + RoundTracker.RecognitionGraceBeats)
                : (roundCount * bpl);

            if (!DevHoldPhase && rel >= turnEndRel)
            {
                FinishPlayerTurn(roundOffset, roundCount);
                if (!isFinalRound)
                {
                    CurrentRound++;
                    EnterMobTurn();
                }
                else
                {
                    EnterJudging(forceRhythm: false, rhythmDelaySec: 1.1);
                }
            }
        }

        private void TickSimulatedInput(double beat, int roundOffset, int roundCount, int localLine)
        {
            // Mark voiced smoothly in simulation
            if (beat - _lastBeatSample >= 0.1)
            {
                _lastBeatSample = beat;
                Tracker.OnVoiceSample(beat, true);
            }

            if (localLine < 0 || localLine >= roundCount) return;
            int globalIdx = roundOffset + localLine;
            var line = Tracker.Lines[globalIdx];
            if (line.Grade != Grade.None) return;

            if (_simLineIdx != globalIdx)
            {
                _simLineIdx = globalIdx;
                float acc = Math.Clamp(Cfg.Current.SimAccuracy, 0f, 1f);
                bool willHit = acc >= 0.98f || _simRng.NextDouble() <= acc + 0.08;
                if (!willHit)
                {
                    _simNextHitBeat = -1f;
                }
                else
                {
                    double jitter = acc >= 0.95f ? 0.03 : (acc >= 0.80f ? 0.14 : 0.35);
                    _simNextHitBeat = (float)(line.TargetBeat + (_simRng.NextDouble() * 2 - 1) * jitter);
                }
            }

            if (_simNextHitBeat > 0 && beat >= _simNextHitBeat)
            {
                _simNextHitBeat = -1f;
                var hit = Tracker.OnWord(line.Word, beat);
                if (hit != null) RecordGradePopup(hit);
            }
        }

        private void TickMicAndVosk(double beat)
        {
            if (beat - _lastBeatSample >= 0.05)
            {
                _lastBeatSample = beat;
                Tracker.OnVoiceSample(beat, MicCapture.IsVoiced);
            }

            double latencyBeats = (Cfg.Current.LatencyMs / 1000.0) / Plan.Beat.BeatSeconds;
            double adjustedBeat = beat - latencyBeats;

            while (true)
            {
                byte[] pcm = MicCapture.DequeueChunk();
                if (pcm == null) break;
                if (_voskActive)
                {
                    _recognizedScratch.Clear();
                    VoskEngine.FeedPcm(pcm, _recognizedScratch);
                    for (int i = 0; i < _recognizedScratch.Count; i++)
                    {
                        var hit = Tracker.OnWord(_recognizedScratch[i], adjustedBeat);
                        if (hit != null) RecordGradePopup(hit);
                    }
                }
            }
        }

        private void FinishPlayerTurn(int roundOffset, int roundCount)
        {
            if (!Cfg.Current.SimMode)
            {
                if (_voskActive)
                {
                    _recognizedScratch.Clear();
                    VoskEngine.FlushFinal(_recognizedScratch);
                    double latencyBeats = (Cfg.Current.LatencyMs / 1000.0) / Plan.Beat.BeatSeconds;
                    double adjustedBeat = CurrentBeat - latencyBeats;
                    for (int i = 0; i < _recognizedScratch.Count; i++)
                    {
                        var hit = Tracker.OnWord(_recognizedScratch[i], adjustedBeat);
                        if (hit != null) RecordGradePopup(hit);
                    }
                    string turnTx = VoskEngine.TurnTranscript;
                    if (!string.IsNullOrWhiteSpace(turnTx))
                    {
                        if (_voskFullTranscript.Length > 0) _voskFullTranscript.Append(" / ");
                        _voskFullTranscript.Append(turnTx);
                    }
                    VoskEngine.EndTurnRecognizer();
                    _voskActive = false;
                }
                MicCapture.EndTurnRecording();
                _micActive = false;
            }

            for (int i = 0; i < roundCount; i++)
            {
                var l = Tracker.Lines[roundOffset + i];
                if (l.Grade == Grade.None) l.Grade = Grade.Miss;
            }
        }

        private void RecordGradePopup(RoundLine hit)
        {
            LastPopupGrade = hit.Grade;
            LastPopupDeltaMs = hit.DeltaMs;
            LastPopupUntil = Time.unscaledTime + 1.25f;
        }

        private void EnterJudging(bool forceRhythm, double rhythmDelaySec)
        {
            Phase = BattlePhase.Judging;
            _phaseEnteredAt = Time.unscaledTimeAsDouble;
            _judgeStartTime = _phaseEnteredAt;
            _rhythmJudgeDelaySec = Math.Max(0.15, rhythmDelaySec);
            SlimeRap.Stop();
            AudioEngine.FadeOutBeat(0.9);
            AudioEngine.PlayDrumroll(true);

            FinalRhythmPct = (int)Math.Round(Tracker.Accuracy * 100.0);
            FinalThresholdPct = (int)Math.Round(Plan.Threshold * 100.0);

            string mode = Cfg.NormalizeJudge(Plan.JudgeMode);
            if (forceRhythm || mode == "rhythm" || Cfg.Current.SimMode || !AiJudge.HasAnyKeyForMode(mode))
            {
                FinalJudgeKind = Loc.JudgeKindLabel(false, Plan.Lang);
                _judgeTask = null;
            }
            else
            {
                FinalJudgeKind = Loc.JudgeKindLabel(true, Plan.Lang);
                byte[] wav = MicCapture.BuildWavBytes();
                float voiced = MicCapture.VoicedSeconds;
                string tx = _voskFullTranscript.ToString();
                _judgeTask = AiJudge.JudgeAsync(Plan, Tracker, wav, tx, voiced);
            }
        }

        private void TickJudging(double now)
        {
            if (_judgeTask == null)
            {
                if (!DevHoldPhase && now - _phaseEnteredAt >= _rhythmJudgeDelaySec)
                {
                    FinalizeRhythmVerdict();
                    EnterResult();
                }
                return;
            }

            if (_judgeTask.IsCompleted)
            {
                var v = _judgeTask.Status == TaskStatus.RanToCompletion ? _judgeTask.Result : null;
                if (v == null || v.NoContest || !v.Ok)
                {
                    FinalOutcome = "NOCONTEST";
                    FailReason = v != null ? v.FailReason : Loc.T(Plan.Lang, "ошибка судьи", "judge error");
                    FinalPlayerPct = FinalRhythmPct;
                    Verdict = v;
                }
                else
                {
                    Verdict = v;
                    float w = Cfg.Current.AiWeight;
                    FinalPlayerPct = Math.Clamp((int)Math.Round(v.PlayerScore * w + FinalRhythmPct * (1f - w)), 0, 100);
                    int mobBench = Math.Clamp((int)Math.Round(v.MobScore * w + FinalThresholdPct * (1f - w)), 10, 98);
                    FinalThresholdPct = mobBench;

                    if (FinalPlayerPct > FinalThresholdPct) FinalOutcome = "WIN";
                    else if (FinalPlayerPct < FinalThresholdPct) FinalOutcome = "LOSE";
                    else FinalOutcome = v.Winner == "player" ? "WIN" : (v.Winner == "mob" ? "LOSE" : "DRAW");
                }
                EnterResult();
            }
            else if (now - _judgeStartTime > Cfg.Current.AiTimeoutSec + 10.0)
            {
                FinalOutcome = "NOCONTEST";
                FailReason = Loc.T(Plan.Lang, "не ответил вовремя (таймаут)", "timed out waiting for judge");
                FinalPlayerPct = FinalRhythmPct;
                Verdict = null;
                _judgeTask = null;
                EnterResult();
            }
        }

        private void FinalizeRhythmVerdict()
        {
            FinalPlayerPct = FinalRhythmPct;
            if (FinalPlayerPct >= FinalThresholdPct) FinalOutcome = "WIN";
            else FinalOutcome = "LOSE";
        }

        private void EnterResult()
        {
            Phase = BattlePhase.Result;
            _phaseEnteredAt = Time.unscaledTimeAsDouble;
            AudioEngine.PlayDrumroll(false);
            AudioEngine.PlayBoom(1.0f);

            if (!_resultApplied)
            {
                _resultApplied = true;
                if (MobGo != null)
                {
                    if (FinalOutcome == "WIN" && !string.IsNullOrWhiteSpace(Plan.LoseLine))
                        SlimeBubbles.SayWithHeader(MobGo.transform, Plan.MobAlias, Plan.LoseLine, BubbleStyle.Fear, 4.2f);
                    else if (FinalOutcome == "LOSE" && !string.IsNullOrWhiteSpace(Plan.WinLine))
                        SlimeBubbles.SayWithHeader(MobGo.transform, Plan.MobAlias, Plan.WinLine, BubbleStyle.Hostile, 4.2f);
                }
                ApplyLoyaltyAndSaveRecord();
                BattleManager.ApplyOutcome(this);
                BattleFx.TriggerResultFx(this);
            }
        }

        private void ApplyLoyaltyAndSaveRecord()
        {
            if (FinalOutcome == "WIN" || FinalOutcome == "LOSE")
            {
                LoyaltyDelta = LoyaltyMath.ForMargin(FinalPlayerPct, FinalThresholdPct);
                SaveState.AddLoyalty(LoyaltyDelta);
            }

            var targetWords = new List<string>(Tracker.Lines.Count);
            foreach (var l in Tracker.Lines) targetWords.Add(l.Word);
            SaveState.PushRecentRhymes(targetWords);

            var mobVerseFlat = new List<string>();
            foreach (var roundLines in Plan.Verses) mobVerseFlat.AddRange(roundLines);

            var playerLines = new List<string>();
            if (Verdict != null && Verdict.Lines.Count > 0)
                playerLines.AddRange(Verdict.Lines);
            else if (_voskFullTranscript.Length > 0)
                playerLines.Add(_voskFullTranscript.ToString());
            else
            {
                for (int i = 0; i < Tracker.Lines.Count; i++)
                {
                    var l = Tracker.Lines[i];
                    string g = Loc.GradeLabel(l.Grade, Plan.Lang);
                    if (string.IsNullOrEmpty(g)) g = Loc.GradeLabel(Grade.Miss, Plan.Lang);
                    playerLines.Add($"… {l.Word} [{g}]");
                }
            }

            SaveState.RecordBattle(new SaveState.BattleRecord
            {
                TimestampUnix = DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
                MobSpecies = Plan.MobSpecies,
                MobName = Plan.MobName,
                MobAlias = Plan.MobAlias,
                Tier = Plan.TierLevel,
                BeatTitle = Plan.Beat.Title,
                PlayerPct = FinalPlayerPct,
                ThresholdPct = FinalThresholdPct,
                RhythmPct = FinalRhythmPct,
                Outcome = FinalOutcome,
                JudgeKind = FinalJudgeKind,
                JudgeComment = Verdict != null ? Verdict.Comment : "",
                BestLine = Verdict != null ? Verdict.BestLine : "",
                Coherence = Verdict != null ? Verdict.Coherence : 0,
                MobRoast = Verdict != null ? Verdict.MobRoast : 0,
                MobScore = Verdict != null ? Verdict.MobScore : FinalThresholdPct,
                PlayerScore = Verdict != null ? Verdict.PlayerScore : FinalRhythmPct,
                PlayerLines = playerLines,
                MobVerse = mobVerseFlat,
                TargetWords = targetWords
            });
        }

        public void CleanupAudioAndMic()
        {
            SlimeRap.Stop();
            AudioEngine.PlayDrumroll(false);
            AudioEngine.StopBeatImmediate();
            if (_voskActive)
            {
                VoskEngine.EndTurnRecognizer();
                _voskActive = false;
            }
            if (_micActive)
            {
                MicCapture.EndTurnRecording();
                _micActive = false;
            }
        }
    }
}
