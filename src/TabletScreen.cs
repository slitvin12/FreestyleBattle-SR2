using System;
using System.Collections.Generic;
using System.Text;
using Il2CppTMPro;
using UnityEngine;
using UnityEngine.UI;
using static FreestyleBattle.Stage;
using static FreestyleBattle.Loc;
using Object = UnityEngine.Object;

namespace FreestyleBattle
{
    public static class TabletScreen
    {
        private static GameObject _canvasGo;
        private static RectTransform _panel;
        private static TextMeshProUGUI _titleText;
        private static TextMeshProUGUI _headerSummary;
        private static string _builtLang = "";

        // Left scrollable list
        private static RectTransform _listContent;
        private static ScrollRect _listScroll;
        private static readonly List<(Image Background, Image Border)> _rows = new();

        // Right detail panel
        private static GameObject _emptyStateGo;
        private static TextMeshProUGUI _emptyStateText;
        private static GameObject _detailRootGo;

        private static Image _verdictAccent;
        private static TextMeshProUGUI _verdictTitle;
        private static TextMeshProUGUI _verdictMeta;
        private static RectTransform _crowdFillRt;
        private static Image _crowdFillImg;
        private static RectTransform _crowdMarkerRt;
        private static TextMeshProUGUI _crowdLabel;

        private static ScrollRect _commentScroll;
        private static RectTransform _commentContent;
        private static TextMeshProUGUI _judgeCommentText;
        private static TextMeshProUGUI _scoresPillText;

        private static TextMeshProUGUI _playerColHdr;
        private static ScrollRect _playerScroll;
        private static RectTransform _playerContentRt;
        private static TextMeshProUGUI _playerLinesText;

        private static TextMeshProUGUI _mobColHdr;
        private static ScrollRect _mobScroll;
        private static RectTransform _mobContentRt;
        private static TextMeshProUGUI _mobLinesText;

        private static int _selectedIdx;
        private static bool _open;

        public static bool IsOpen => _open;

        public static void Open()
        {
            if (MenuScreens.IsSettingsOpen) MenuScreens.CloseAll();
            if (ShowHud.IsCalibrating) ShowHud.StopCalibration();
            UiKit.EnsureEventSystem();
            EnsureBuilt();
            _open = true;
            _selectedIdx = 0;
            _canvasGo.SetActive(true);
            PositionWindow(_panel);
            RefreshChromeLocale(force: true);
            RebuildListAndDetails();
            UiKit.SetModalCursor(true);
        }

        public static void Close()
        {
            if (!_open) return;
            _open = false;
            if (_canvasGo != null) _canvasGo.SetActive(false);
            if (!MenuScreens.IsSettingsOpen)
                UiKit.SetModalCursor(false);
        }

        public static void RefreshIfLocaleChanged()
        {
            if (!_open || _canvasGo == null) return;
            if (string.Equals(_builtLang, Cfg.Lang, StringComparison.Ordinal)) return;
            RefreshChromeLocale(force: true);
            RebuildListAndDetails();
        }

        private static void RefreshChromeLocale(bool force = false)
        {
            if (_canvasGo == null) return;
            string curLang = Cfg.Lang;
            if (!force && string.Equals(_builtLang, curLang, StringComparison.Ordinal)) return;
            _builtLang = curLang;

            var font = UiKit.GetFont(_canvasGo);
            if (_titleText != null)
            {
                if (font != null) _titleText.font = font;
                _titleText.text = UiKit.Sanitize(font, T("Разбор баттлов", "Battle history"));
            }
            if (_playerColHdr != null)
            {
                if (font != null) _playerColHdr.font = font;
                _playerColHdr.text = UiKit.Sanitize(font, Loc.T("ТВОИ СТРОКИ", "YOUR LINES"));
            }
            if (_mobColHdr != null)
            {
                if (font != null) _mobColHdr.font = font;
                _mobColHdr.text = UiKit.Sanitize(font, Loc.T("КУПЛЕТ СЛАЙМА", "SLIME'S VERSE"));
            }
        }

        private static string LocalizeJudgeKind(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return Loc.JudgeKindLabel(false);
            string u = raw.Trim().ToUpperInvariant();
            if (u == "СУДЬЯ" || u == "JUDGE" || u == "AI") return Loc.JudgeKindLabel(true);
            if (u == "РИТМ" || u == "RHYTHM") return Loc.JudgeKindLabel(false);
            return raw;
        }

        private static void RebuildListAndDetails()
        {
            foreach (var row in _rows)
                if (row.Background != null) Object.Destroy(row.Background.gameObject);
            _rows.Clear();

            var hist = SaveState.Current.History;
            var font = UiKit.GetFont(_canvasGo);

            int total = hist != null ? hist.Count : 0;
            int loy = SaveState.Current.Loyalty;
            if (font != null) _headerSummary.font = font;
            int wins = hist?.FindAll(record => record.Outcome == "WIN").Count ?? 0;
            string rep = (loy > 0 ? "+" : "") + loy;
            _headerSummary.text = UiKit.Sanitize(font, T($"Победы   {wins} / {total}      ·      Репутация   {rep}",
                $"Wins   {wins} / {total}      ·      Reputation   {rep}"));

            _emptyStateGo.SetActive(total == 0);
            _detailRootGo.SetActive(total > 0);
            _listScroll.gameObject.SetActive(total > 0);
            if (total == 0)
            {
                _emptyStateText.text = T("Здесь появится разбор первого баттла.\nНажми B рядом со слаймом, чтобы начать.",
                    "Your first battle will appear here.\nPress B near a slime to start.");
                return;
            }

            const float height = 80, gap = 10;
            _listContent.sizeDelta = new Vector2(356, Math.Max(654, total * (height + gap) - gap));
            _listContent.anchoredPosition = Vector2.zero;
            _listScroll.StopMovement();
            if (_selectedIdx >= total) _selectedIdx = 0;
            for (int i = 0; i < hist.Count; i++)
            {
                int index = i;
                var rec = hist[i];
                var button = Key(_listContent, "Battle" + i, "", 0, 0, 350, height, () => SelectRecord(index));
                var row = button.GetComponent<RectTransform>();
                row.anchorMin = row.anchorMax = new Vector2(0.5f, 1);
                row.anchoredPosition = new Vector2(0, -height / 2 - i * (height + gap));
                var border = UiKit.MakeImage("Selected", row, UiKit.BorderOutlineSprite, Mint,
                    Vector2.zero, new Vector2(350, height), Image.Type.Sliced);
                var bg = row.GetComponent<Image>();
                _rows.Add((bg, border));
                Highlight(i, index == _selectedIdx);

                Color color = rec.Outcome == "WIN" ? Mint : rec.Outcome == "LOSE" ? Red : Gold;
                string result = rec.Outcome == "NOCONTEST" ? T("БЕЗ ОЦЕНКИ", "NO SCORE") : Loc.OutcomeLabel(rec.Outcome);
                Label(row, "Rival", rec.MobAlias ?? rec.MobName, -34, 15, 238, 20, Paper);
                Label(row, "Score", rec.PlayerPct + "%", 120, 15, 68, 20, color, TextAlignmentOptions.Right);
                Label(row, "Result", result, -69, -16, 168, 15, color);
                string when = rec.TimestampUnix is > 0 and < 253402300799
                    ? DateTimeOffset.FromUnixTimeSeconds(rec.TimestampUnix).ToLocalTime().ToString("dd.MM   HH:mm") : "";
                Label(row, "Date", when, 82, -16, 144, 16, Muted, TextAlignmentOptions.Right, false);
            }
            ShowRecord(hist[_selectedIdx]);
        }

        private static void Highlight(int index, bool active)
        {
            var row = _rows[index];
            row.Background.color = active ? Raised : Tile;
            row.Border.gameObject.SetActive(active);
        }

        private static void SelectRecord(int index)
        {
            if (_selectedIdx == index || index >= _rows.Count || index >= SaveState.Current.History.Count) return;
            Highlight(_selectedIdx, false);
            _selectedIdx = index;
            Highlight(index, true);
            ShowRecord(SaveState.Current.History[index]);
        }

        private static void ShowRecord(SaveState.BattleRecord r)
        {
            var font = UiKit.GetFont(_canvasGo);
            if (font != null)
            {
                _verdictTitle.font = font;
                _verdictMeta.font = font;
                _crowdLabel.font = font;
                _judgeCommentText.font = font;
                _scoresPillText.font = font;
                _playerLinesText.font = font;
                _mobLinesText.font = font;
            }

            Color col = r.Outcome == "WIN"
                ? (r.PlayerPct >= 98 ? new Color(0.68f, 0.96f, 1.0f, 1f) : Mint)
                : (r.Outcome == "LOSE" ? Red : Gold);

            string verdict = r.Outcome == "WIN" && r.PlayerPct >= 98
                ? Loc.T("АБСОЛЮТНЫЙ НОЛЬ −273°", "ABSOLUTE ZERO −273°")
                : Loc.OutcomeLabel(r.Outcome);

            string jk = LocalizeJudgeKind(r.JudgeKind);
            _verdictAccent.color = col;
            _verdictTitle.text = UiKit.Sanitize(font, Loc.T(
                $"{verdict} — {r.MobAlias} (ур. {r.Tier})",
                $"{verdict} — {r.MobAlias} (lvl {r.Tier})"));
            _verdictTitle.color = col;
            _verdictMeta.text = UiKit.Sanitize(font, Loc.T(
                $"Бит: {r.BeatTitle}  ·  Судья: {jk}  ·  Ритм: {r.RhythmPct}%",
                $"Beat: {r.BeatTitle}  ·  Judge: {jk}  ·  Rhythm: {r.RhythmPct}%"));

            // Crowd meter bar
            const float trackW = 524f;
            float fillFrac = Mathf.Clamp01(r.PlayerPct / 100f);
            float threshFrac = Mathf.Clamp01(r.ThresholdPct / 100f);
            float fw = trackW * fillFrac;
            _crowdFillRt.sizeDelta = new Vector2(fw, 18f);
            _crowdFillRt.anchoredPosition = new Vector2(-trackW * 0.5f + fw * 0.5f, 0f);
            _crowdFillImg.color = col;
            _crowdMarkerRt.anchoredPosition = new Vector2(-trackW * 0.5f + trackW * threshFrac, 0f);
            _crowdLabel.text = UiKit.Sanitize(font, Loc.T(
                $"Толпа: {r.PlayerPct}%  (нужно {r.ThresholdPct}%)",
                $"Crowd: {r.PlayerPct}%  (need {r.ThresholdPct}%)"));

            // Judge comment + Best Line + Coherence/Roast scores
            var commentSb = new StringBuilder();
            if (!string.IsNullOrWhiteSpace(r.JudgeComment))
                commentSb.Append(r.JudgeComment.Trim());
            else if (r.Outcome == "DRAW" || r.Outcome == "NOCONTEST")
                commentSb.Append(T("Победителя нет. Попробуй ещё раз.", "No winner this time. Try again."));
            else
                commentSb.Append(r.Outcome == "WIN"
                    ? Loc.T("Победа по ритму и подаче — слайм заморожен!", "Won on rhythm and flow — slime frozen solid!")
                    : Loc.T("Слайм забрал раунд по очкам толпы.", "The slime took the round on crowd votes."));

            if (!string.IsNullOrWhiteSpace(r.BestLine))
                commentSb.Append(Loc.T($"\nЛучшая строка: «{r.BestLine.Trim()}»", $"\nBest line: \"{r.BestLine.Trim()}\""));

            SetScrollText(_judgeCommentText, _commentContent, _commentScroll, UiKit.Sanitize(font, commentSb.ToString()), 790);

            if (r.Coherence > 0 || r.MobRoast > 0)
            {
                _scoresPillText.text = UiKit.Sanitize(font, Loc.T(
                    $"Связность: {r.Coherence}/100  ·  Жёсткость слайма: {r.MobRoast}/100  ·  Очки: {r.PlayerScore} vs {r.MobScore}",
                    $"Coherence: {r.Coherence}/100  ·  Slime roast: {r.MobRoast}/100  ·  Score: {r.PlayerScore} vs {r.MobScore}"));
            }
            else
            {
                _scoresPillText.text = UiKit.Sanitize(font, Loc.T(
                    $"Точность попаданий в ритм: {r.RhythmPct}%  ·  Вид: {r.MobName}",
                    $"Rhythm accuracy: {r.RhythmPct}%  ·  Species: {r.MobName}"));
            }

            // Left lyrics column: YOUR LINES / ТВОИ СТРОКИ
            var pSb = new StringBuilder();
            if (r.PlayerLines != null && r.PlayerLines.Count > 0)
            {
                for (int i = 0; i < r.PlayerLines.Count; i++)
                    pSb.AppendLine($"{i + 1}. {r.PlayerLines[i]}");
            }
            else
            {
                pSb.AppendLine(Loc.T("— тишина —", "— silence —"));
            }
            SetScrollText(_playerLinesText, _playerContentRt, _playerScroll, UiKit.Sanitize(font, pSb.ToString().TrimEnd()), 370f);

            // Right lyrics column: SLIME'S VERSE / КУПЛЕТ СЛАЙМА
            var mSb = new StringBuilder();
            if (r.MobVerse != null && r.MobVerse.Count > 0)
            {
                for (int i = 0; i < r.MobVerse.Count; i++)
                    mSb.AppendLine($"{i + 1}. {r.MobVerse[i]}");
            }
            else
            {
                mSb.AppendLine(Loc.T("— нет данных —", "— no data —"));
            }
            SetScrollText(_mobLinesText, _mobContentRt, _mobScroll, UiKit.Sanitize(font, mSb.ToString().TrimEnd()), 370f);
        }

        private static void SetScrollText(TextMeshProUGUI tmp, RectTransform contentRt, ScrollRect scroll, string text, float textW)
        {
            tmp.text = text;
            Vector2 pref = tmp.GetPreferredValues(text, textW, 100000f);
            float h = Mathf.Max(scroll.viewport.sizeDelta.y, pref.y + 12);
            contentRt.sizeDelta = new Vector2(textW + 14f, h);
            tmp.rectTransform.sizeDelta = new Vector2(textW, h - 12f);
            tmp.rectTransform.anchoredPosition = new Vector2(0f, -6f);
            scroll.StopMovement();
            contentRt.anchoredPosition = Vector2.zero;
        }

        private static ScrollRect CreateScrollBox(string name, Transform parent, Vector2 pos, Vector2 size, out RectTransform contentRt)
        {
            var vpGo = new GameObject(name);
            var vpRt = vpGo.AddComponent<RectTransform>();
            vpRt.SetParent(parent, false);
            vpRt.anchorMin = new Vector2(0.5f, 0.5f);
            vpRt.anchorMax = new Vector2(0.5f, 0.5f);
            vpRt.pivot = new Vector2(0.5f, 0.5f);
            vpRt.anchoredPosition = pos;
            vpRt.sizeDelta = size;

            // Transparent image so ScrollRect catches mouse wheel drags cleanly
            var vpImg = vpGo.AddComponent<Image>();
            vpImg.sprite = UiKit.WhiteSprite;
            vpImg.color = new Color(0f, 0f, 0f, 0.01f);
            vpGo.AddComponent<RectMask2D>();

            var cGo = new GameObject("Content");
            contentRt = cGo.AddComponent<RectTransform>();
            contentRt.SetParent(vpRt, false);
            contentRt.anchorMin = new Vector2(0.5f, 1f);
            contentRt.anchorMax = new Vector2(0.5f, 1f);
            contentRt.pivot = new Vector2(0.5f, 1f);
            contentRt.anchoredPosition = Vector2.zero;
            contentRt.sizeDelta = new Vector2(size.x, size.y);

            var sr = vpGo.AddComponent<ScrollRect>();
            sr.viewport = vpRt;
            sr.content = contentRt;
            sr.horizontal = false;
            sr.vertical = true;
            sr.movementType = ScrollRect.MovementType.Clamped;
            sr.scrollSensitivity = 32f;
            return sr;
        }

        private static void EnsureBuilt()
        {
            if (_canvasGo != null) return;
            _canvasGo = UiKit.CreateCanvas("FreestyleBattle_TabletCanvas", 499, true);
            var root = _canvasGo.GetComponent<RectTransform>();

            _panel = Window(root, Close);
            Art(_panel, "logo", -529, 351, 176, 88);
            _titleText = Label(_panel, "Title", "", -210, 351, 398, 32, Paper);
            _headerSummary = Label(_panel, "Stats", "", 309, 351, 444, 20, Gold, TextAlignmentOptions.Right);
            Rule(_panel, 0, 293, 1226);
            _listScroll = CreateScrollBox("Battles", _panel, new Vector2(-438, -54), new Vector2(356, 654), out _listContent);

            var empty = Box(_panel, "Empty", 0, -38, 1000, 500, Color.clear);
            _emptyStateGo = empty.gameObject;
            Art(empty, "dj", 0, 88, 238, 234);
            _emptyStateText = UiKit.MakeText("Help", empty, "", 26, Paper, new Vector2(0, -106), new Vector2(850, 140));

            var details = Box(_panel, "Details", 188, -54, 848, 654, Color.clear);
            _detailRootGo = details.gameObject;
            _verdictAccent = Art(details, "disc", -388, 291, 54, 54, Mint);
            _verdictTitle = Label(details, "Verdict", "", 39, 302, 756, 27, Mint);
            _verdictMeta = Label(details, "Meta", "", 39, 265, 756, 18, Muted, TextAlignmentOptions.Left, false);
            var track = Box(details, "Crowd", -154, 210, 524, 20, Well);
            _crowdFillRt = Box(track, "Score", 0, 0, 1, 18, Mint);
            _crowdFillImg = _crowdFillRt.GetComponent<Image>();
            _crowdMarkerRt = Box(track, "Goal", 0, 0, 5, 30, Gold);
            _crowdLabel = Label(details, "Percent", "", 269, 210, 298, 19, Paper, TextAlignmentOptions.Right);

            var judge = Box(details, "Judge", 0, 103, 848, 138, Tile);
            _commentScroll = CreateScrollBox("Comment", judge, new Vector2(0, 18), new Vector2(808, 82), out _commentContent);
            _judgeCommentText = ScrollLabel(_commentContent, 790);
            _scoresPillText = Label(judge, "Breakdown", "", 0, -44, 794, 17, Gold);
            BuildVerse(details, -218, Mint, out _playerColHdr, out _playerScroll, out _playerContentRt, out _playerLinesText);
            BuildVerse(details, 218, Pink, out _mobColHdr, out _mobScroll, out _mobContentRt, out _mobLinesText);
            _canvasGo.SetActive(false);
        }

        private static TextMeshProUGUI ScrollLabel(Transform content, float width)
        {
            var tmp = UiKit.MakeText("Lines", content, "", 18, Paper, Vector2.zero, new Vector2(width, 260), TextAlignmentOptions.TopLeft);
            var rt = tmp.rectTransform;
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 1);
            tmp.overflowMode = TextOverflowModes.Overflow;
            return tmp;
        }

        private static void BuildVerse(Transform parent, float x, Color color, out TextMeshProUGUI title,
            out ScrollRect scroll, out RectTransform content, out TextMeshProUGUI lines)
        {
            var col = Box(parent, "Verse", x, -156, 412, 342, Well);
            Art(col, "sound", -169, 138, 26, 26, color);
            title = Label(col, "Title", "", 23, 138, 322, 19, color);
            scroll = CreateScrollBox("Lyrics", col, new Vector2(0, -24), new Vector2(388, 266), out content);
            lines = ScrollLabel(content, 370);
        }
    }
}
