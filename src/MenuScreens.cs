using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Il2CppTMPro;
using UnityEngine;
using UnityEngine.UI;
using static FreestyleBattle.Stage;

namespace FreestyleBattle
{
    public static class MenuScreens
    {
        public enum Tab
        {
            Setup,
            Api,
            Mic,
            Help
        }

        private static GameObject _canvasGo;
        private static RectTransform _rootPanel;
        private static Tab _currentTab = Tab.Setup;
        private static bool _open;
        private static string _builtLang = "";
        private static bool _apiStatusCustom;

        private static readonly Dictionary<Tab, (RectTransform Body, Button TabButton, Image Icon, TextMeshProUGUI Title, Image Arrow)> Pages = new();
        private static readonly Dictionary<string, (Button Button, Image Border, Image Check)> Judges = new();
        private static readonly List<(Func<bool> Read, Image Track, Image Knob)> Switches = new();
        private static readonly List<Action> LocaleUpdaters = new();
        private static TMP_InputField _aliasInput;
        private static TextMeshProUGUI _title, _footer, _language, _judgeDescText, _micError;
        private static Button _testButton;

        // API widgets
        private static TMP_InputField _geminiKeyInput, _geminiFastModelInput, _geminiAccModelInput;
        private static TMP_InputField _groqKeyInput, _groqModelInput;
        private static TMP_InputField _customUrlInput, _customModelInput, _customKeyInput, _proxyInput;
        private static Button _toggleSecretsBtn;
        private static bool _showKeys;
        private static Image _apiStatusBg;
        private static TextMeshProUGUI _apiStatusText;
        private static Task<AiJudge.TestResult> _apiTestTask;

        // Mic widgets
        private static List<string> _micDevices = new List<string>();
        private static int _micIndex;
        private static TextMeshProUGUI _micNameText, _micCountText, _micLatencyText, _micLevelPctText;
        private static RectTransform _micLevelFill;
        private static Image _micLevelFillImg;
        private static Image _micVoicedBadgeBg;
        private static TextMeshProUGUI _micVoicedBadgeText;
        private static float _micShownLevel;

        public static bool IsSettingsOpen => _open;
        public static bool IsAnyModalOpen => _open || TabletScreen.IsOpen;

        public static void OpenSettings(Tab tab = Tab.Setup)
        {
            if (TabletScreen.IsOpen) TabletScreen.Close();
            if (ShowHud.IsCalibrating) ShowHud.StopCalibration();
            UiKit.EnsureEventSystem();
            EnsureBuilt();
            _showKeys = false;
            _apiStatusCustom = false;
            _open = true;
            _canvasGo.SetActive(true);
            PositionWindow(_rootPanel);
            RefreshFieldsFromConfig();
            RefreshLocale(force: true);
            SwitchTab(tab);
            UiKit.SetModalCursor(true);
        }

        public static void CloseAll()
        {
            if (!_open) return;
            SaveFieldsToConfig();
            _open = false;
            if (_canvasGo != null) _canvasGo.SetActive(false);
            if (!BattleManager.IsActive && !ShowHud.IsCalibrating)
                MicCapture.Close();
            if (!TabletScreen.IsOpen)
                UiKit.SetModalCursor(false);
        }

        public static void Tick()
        {
            if (!_open) return;

            if (!string.Equals(_builtLang, Cfg.Lang, StringComparison.Ordinal))
            {
                RefreshLocale(force: true);
                UpdateHeaderAndFooter();
                UpdateToggleLabels();
            }

            if (_apiTestTask != null && _apiTestTask.IsCompleted)
            {
                var res = _apiTestTask.Status == TaskStatus.RanToCompletion && _apiTestTask.Result != null
                    ? _apiTestTask.Result
                    : new AiJudge.TestResult { Ok = false, Msg = Loc.T("ошибка запроса", "request error") };
                _apiTestTask = null;
                _apiStatusCustom = true;
                _testButton.interactable = true;
                if (_apiStatusText != null)
                {
                    var font = UiKit.GetFont(_canvasGo);
                    if (font != null) _apiStatusText.font = font;
                    _apiStatusText.text = UiKit.Sanitize(font, (res.Ok ? "OK: " : Loc.T("Ошибка: ", "Error: ")) + res.Msg);
                    _apiStatusText.color = res.Ok ? Mint : Red;
                }
                if (_apiStatusBg != null)
                {
                    _apiStatusBg.color = res.Ok
                        ? new Color(0.08f, 0.22f, 0.14f, 0.95f)
                        : new Color(0.24f, 0.08f, 0.10f, 0.95f);
                }
            }

            if (_currentTab == Tab.Mic && _micLevelFill != null)
            {
                float raw = Mathf.Clamp01(MicCapture.Level);
                float dt = Mathf.Clamp(Time.unscaledDeltaTime, 0.001f, 0.08f);
                _micShownLevel = raw > _micShownLevel
                    ? Mathf.Lerp(_micShownLevel, raw, 1f - Mathf.Exp(-24f * dt))
                    : Mathf.Lerp(_micShownLevel, raw, 1f - Mathf.Exp(-8f * dt));

                const float barW = 472f;
                float w = barW * _micShownLevel;
                _micLevelFill.sizeDelta = new Vector2(w, 20f);
                _micLevelFill.anchoredPosition = new Vector2(-barW * 0.5f + w * 0.5f, 0f);

                // Smooth green -> yellow -> red audio level meter
                Color lvlCol;
                if (_micShownLevel < 0.55f)
                    lvlCol = Color.Lerp(Mint, Gold, _micShownLevel / 0.55f);
                else
                    lvlCol = Color.Lerp(Gold, Red, (_micShownLevel - 0.55f) / 0.45f);
                _micLevelFillImg.color = lvlCol;

                if (_micLevelPctText != null)
                    _micLevelPctText.text = $"{Mathf.RoundToInt(_micShownLevel * 100f)}%";

                bool voiced = MicCapture.IsVoiced;
                if (_micVoicedBadgeBg != null && _micVoicedBadgeText != null)
                {
                    var font = UiKit.GetFont(_canvasGo);
                    bool open = MicCapture.IsOpen;
                    _micVoicedBadgeBg.color = voiced ? Mint : Well;
                    _micVoicedBadgeText.color = !open ? Red : voiced ? Ink : Muted;
                    if (font != null)
                    {
                        _micVoicedBadgeText.font = font;
                        _micError.font = font;
                    }
                    _micVoicedBadgeText.text = UiKit.Sanitize(font, !open
                        ? Loc.T("Нет доступа", "No access")
                        : (voiced ? Loc.T("Есть голос", "Voice") : Loc.T("Тишина", "Silent")));
                    _micError.text = open ? "" : UiKit.Sanitize(font, Loc.T(
                        "Проверь доступ к микрофону или выбери другое устройство.",
                        "Check microphone permissions or pick another device."));
                }
            }
        }

        private static void UpdateHeaderAndFooter()
        {
            var font = UiKit.GetFont(_canvasGo);
            if (_title != null)
            {
                if (font != null) _title.font = font;
                _title.text = UiKit.Sanitize(font, _currentTab switch
                {
                    Tab.Setup => Loc.T("Настройки баттла", "Battle Settings"),
                    Tab.Api => Loc.T("Подключение ИИ", "AI Connection"),
                    Tab.Mic => Loc.T("Микрофон", "Microphone"),
                    _ => Loc.T("Как играть", "How to Play")
                });
            }
            if (_footer != null)
            {
                if (font != null) _footer.font = font;
                _footer.text = UiKit.Sanitize(font, _currentTab switch
                {
                    Tab.Api => Loc.T("Для режима «Только ритм» ключи не нужны.", "No API keys needed for Rhythm-only mode."),
                    Tab.Mic => Loc.T("Скажи пару слов и проверь уровень сигнала.", "Say a few words and check the signal meter."),
                    Tab.Help => Loc.T("Нажми B рядом со слаймом, чтобы начать баттл.", "Press B near a slime to start a battle."),
                    _ => Loc.T("Изменения сохранятся при закрытии.", "Changes are saved when you close.")
                });
            }
        }

        private static void SwitchTab(Tab tab)
        {
            if (tab != Tab.Mic && _currentTab == Tab.Mic && !BattleManager.IsActive && !ShowHud.IsCalibrating)
                MicCapture.Close();
            if (tab != Tab.Api && _showKeys)
            {
                _showKeys = false;
                ApplySecretVisibility();
            }
            _currentTab = tab;
            foreach (var page in Pages)
            {
                bool active = page.Key == tab;
                var ui = page.Value;
                ui.Body.gameObject.SetActive(active);
                ui.TabButton.GetComponent<Image>().color = active ? Mint : new Color(0, 0, 0, 0.20f);
                ui.Icon.color = ui.Title.color = active ? Ink : Paper;
                ui.Arrow.gameObject.SetActive(active);
            }
            UpdateHeaderAndFooter();
            if (tab == Tab.Mic)
            {
                _micShownLevel = 0;
                if (!MicCapture.IsOpen) MicCapture.Open(Cfg.Current.MicDevice);
            }
            UpdateToggleLabels();
        }

        private static void RefreshLocale(bool force = false)
        {
            if (_canvasGo == null) return;
            string curLang = Cfg.Lang;
            if (!force && string.Equals(_builtLang, curLang, StringComparison.Ordinal)) return;
            _builtLang = curLang;

            for (int i = 0; i < LocaleUpdaters.Count; i++)
                LocaleUpdaters[i]();

            ApplySecretVisibility();
            if (!_apiStatusCustom && _apiStatusText != null)
            {
                var font = UiKit.GetFont(_canvasGo);
                if (font != null) _apiStatusText.font = font;
                _apiStatusText.text = UiKit.Sanitize(font, Loc.T(
                    "Заполни данные одного сервиса и проверь связь.",
                    "Fill in any provider and test the connection."));
                _apiStatusText.color = Paper;
                if (_apiStatusBg != null) _apiStatusBg.color = Tile;
            }
        }

        private static void Bind(TextMeshProUGUI tmp, string ru, string en)
        {
            if (tmp == null) return;
            LocaleUpdaters.Add(() =>
            {
                if (tmp == null) return;
                var font = UiKit.GetFont(_canvasGo);
                if (font != null) tmp.font = font;
                tmp.text = UiKit.Sanitize(font, Loc.T(ru, en));
            });
        }

        private static void BindBtn(Button btn, string ru, string en)
        {
            if (btn == null) return;
            LocaleUpdaters.Add(() => SetBtnText(btn, Loc.T(ru, en)));
        }

        private static void BindHint(TMP_InputField field, string ru, string en)
        {
            if (field == null) return;
            LocaleUpdaters.Add(() => UiKit.SetPlaceholder(field, Loc.T(ru, en), _canvasGo));
        }

        private static void RefreshFieldsFromConfig()
        {
            if (_aliasInput != null) _aliasInput.text = SaveState.EffectiveAlias();
            if (_geminiKeyInput != null) _geminiKeyInput.text = Cfg.Current.GeminiKey ?? "";
            if (_geminiFastModelInput != null) _geminiFastModelInput.text = Cfg.Current.GeminiModelFast ?? "gemini-2.5-flash";
            if (_geminiAccModelInput != null) _geminiAccModelInput.text = Cfg.Current.GeminiModelAccurate ?? "gemini-2.5-pro";
            if (_groqKeyInput != null) _groqKeyInput.text = Cfg.Current.GroqKey ?? "";
            if (_groqModelInput != null) _groqModelInput.text = Cfg.Current.GroqModel ?? "llama-3.3-70b-versatile";
            if (_customUrlInput != null) _customUrlInput.text = Cfg.Current.CustomUrl ?? "";
            if (_customModelInput != null) _customModelInput.text = Cfg.Current.CustomModel ?? "";
            if (_customKeyInput != null) _customKeyInput.text = Cfg.Current.CustomKey ?? "";
            if (_proxyInput != null) _proxyInput.text = Cfg.Current.Proxy ?? "";

            ApplySecretVisibility();

            _micDevices = Devices();
            _micIndex = 0;
            for (int i = 0; i < _micDevices.Count; i++)
            {
                if (string.Equals(_micDevices[i], Cfg.Current.MicDevice, StringComparison.OrdinalIgnoreCase))
                {
                    _micIndex = i;
                    break;
                }
            }
        }

        private static void SaveFieldsToConfig()
        {
            if (_aliasInput != null && !string.IsNullOrWhiteSpace(_aliasInput.text))
            {
                SaveState.Current.Alias = _aliasInput.text.Trim();
                SaveState.Current.SetupDone = true;
                SaveState.Save();
                Cfg.Current.Alias = SaveState.Current.Alias;
            }
            if (_geminiKeyInput != null) Cfg.Current.GeminiKey = (_geminiKeyInput.text ?? "").Trim();
            if (_geminiFastModelInput != null && !string.IsNullOrWhiteSpace(_geminiFastModelInput.text))
                Cfg.Current.GeminiModelFast = _geminiFastModelInput.text.Trim();
            if (_geminiAccModelInput != null && !string.IsNullOrWhiteSpace(_geminiAccModelInput.text))
                Cfg.Current.GeminiModelAccurate = _geminiAccModelInput.text.Trim();
            if (_groqKeyInput != null) Cfg.Current.GroqKey = (_groqKeyInput.text ?? "").Trim();
            if (_groqModelInput != null && !string.IsNullOrWhiteSpace(_groqModelInput.text))
                Cfg.Current.GroqModel = _groqModelInput.text.Trim();
            if (_customUrlInput != null) Cfg.Current.CustomUrl = (_customUrlInput.text ?? "").Trim();
            if (_customModelInput != null) Cfg.Current.CustomModel = (_customModelInput.text ?? "").Trim();
            if (_customKeyInput != null) Cfg.Current.CustomKey = (_customKeyInput.text ?? "").Trim();
            if (_proxyInput != null)
            {
                Cfg.Current.Proxy = (_proxyInput.text ?? "").Trim();
                AiJudge.ResetHttp();
            }
            Cfg.Save();
        }

        private static void ApplySecretVisibility()
        {
            bool masked = !_showKeys;
            UiKit.SetInputPassword(_geminiKeyInput, masked);
            UiKit.SetInputPassword(_groqKeyInput, masked);
            UiKit.SetInputPassword(_customKeyInput, masked);
            SetBtnText(_toggleSecretsBtn, _showKeys
                ? Loc.T("Скрыть ключи", "Hide keys")
                : Loc.T("Показать ключи", "Show keys"));
            UiKit.SetInputPassword(_proxyInput, masked);
        }

        private static void UpdateToggleLabels()
        {
            var font = UiKit.GetFont(_canvasGo);
            string judge = SaveState.EffectiveJudgeMode();
            foreach (var option in Judges)
            {
                bool active = option.Key == judge;
                var ui = option.Value;
                ui.Border.gameObject.SetActive(active);
                ui.Check.gameObject.SetActive(active);
                ui.Button.GetComponent<Image>().color = active ? Raised : Tile;
            }
            bool missing = judge != "rhythm" && !AiJudge.HasAnyKeyForMode(judge);
            _judgeDescText.color = missing ? Gold : Muted;
            if (font != null) _judgeDescText.font = font;
            _judgeDescText.text = UiKit.Sanitize(font, missing
                ? (judge == "accurate"
                    ? Loc.T("Добавь ключ Gemini в разделе «Подключение ИИ». Пока оценивается только ритм.", "Add a Gemini key in AI Connection. Using rhythm-only for now.")
                    : Loc.T("Настрой сервис в разделе «Подключение ИИ». Пока оценивается только ритм.", "Set up a provider in AI Connection. Using rhythm-only for now."))
                : judge switch
                {
                    "fast" => Loc.T("ИИ оценивает ритм и панчи. Голос или текст уйдёт в выбранный сервис.", "AI scores rhythm and punchlines. Audio or transcript goes to your chosen provider."),
                    "accurate" => Loc.T("Gemini получит запись твоего голоса и оценит ритм, подачу и смысл.", "Gemini listens to your full voice recording and scores rhythm, delivery, and sense."),
                    _ => Loc.T("Закончи строку нужным словом в бит. Голос распознаётся на компьютере.", "End each line with the target word on the beat. Speech runs locally on your PC.")
                });
            foreach (var item in Switches)
            {
                bool on = item.Read();
                item.Track.color = on ? Mint : Line;
                item.Knob.color = on ? Ink : Paper;
                item.Knob.rectTransform.anchoredPosition = new Vector2(on ? 13 : -13, 0);
            }
            if (font != null)
            {
                _language.font = font;
                _micNameText.font = font;
                _micCountText.font = font;
                _micLatencyText.font = font;
            }
            _language.text = UiKit.Sanitize(font, Loc.LangName());
            _micNameText.text = UiKit.Sanitize(font, _micIndex == 0 ? Loc.T("По умолчанию в Windows", "Windows default") : _micDevices[_micIndex]);
            _micCountText.text = $"{_micIndex + 1} / {_micDevices.Count}";
            int latency = Cfg.Current.LatencyMs;
            _micLatencyText.text = UiKit.Sanitize(font, $"{(latency > 0 ? "+" : "")}{latency} " + Loc.T("мс", "ms"));
        }

        private static void SetBtnText(Button btn, string text)
        {
            if (btn == null) return;
            var tmp = btn.GetComponentInChildren<TextMeshProUGUI>();
            if (tmp != null)
            {
                var font = UiKit.GetFont(_canvasGo);
                if (font != null) tmp.font = font;
                tmp.text = UiKit.Sanitize(font, text);
            }
        }

        private static void EnsureBuilt()
        {
            if (_canvasGo != null) return;
            LocaleUpdaters.Clear();
            _canvasGo = UiKit.CreateCanvas("FreestyleBattle_MenuCanvas", 500, true);
            _rootPanel = Window(_canvasGo.transform, CloseAll);
            var rail = Art(_rootPanel, "rail", -480, 0, 324, 804).rectTransform;
            Art(rail, "logo", 0, 312, 284, 142);
            _title = Label(_rootPanel, "Title", "", 100, 350, 748, 36, Paper);
            Rule(_rootPanel, 170, 302, 888);
            Rule(_rootPanel, 170, -294, 888);
            _footer = Label(_rootPanel, "Hint", "", 32, -349, 612, 18, Muted, TextAlignmentOptions.Left, false);
            var doneBtn = Key(_rootPanel, "Done", "Готово", 489, -349, 250, 58, CloseAll, true);
            BindBtn(doneBtn, "Готово", "Done");

            BuildSetupTab(Page(rail, Tab.Setup, 0, "Баттл", "Battle", "mix"));
            BuildMicTab(Page(rail, Tab.Mic, 1, "Микрофон", "Microphone", "voice"));
            BuildApiTab(Page(rail, Tab.Api, 2, "Подключение ИИ", "AI Setup", "link"));
            BuildHelpTab(Page(rail, Tab.Help, 3, "Как играть", "How to Play", "help"));
            RefreshLocale(force: true);
            _canvasGo.SetActive(false);
        }

        private static RectTransform Page(Transform rail, Tab tab, int index, string ruTitle, string enTitle, string icon)
        {
            var button = Key(rail, tab.ToString(), "", 0, 174 - index * 72, 286, 60, () => SwitchTab(tab));
            var glyph = Art(button.transform, icon, -112, 0, 30, 30);
            var label = Label(button.transform, "Name", ruTitle, 5, 0, 182, 21, Paper);
            Bind(label, ruTitle, enTitle);
            var arrow = Art(button.transform, "next", 118, 0, 24, 24, Ink);
            var body = Box(_rootPanel, "Page_" + tab, 170, 0, 888, 580, Color.clear);
            Pages[tab] = (body, button, glyph, label, arrow);
            return body;
        }

        private static void Judge(Transform p, string key, string ruTitle, string enTitle, string ruCaption, string enCaption, string icon, float x, Color color)
        {
            var button = Key(p, key, "", x, 54, 284, 104, () => SetJudge(key));
            var border = UiKit.MakeImage("Selection", button.transform, UiKit.BorderOutlineSprite, Mint,
                Vector2.zero, new Vector2(284, 104), Image.Type.Sliced);
            Art(button.transform, icon, -101, 0, 42, 42, color);
            var tLbl = Label(button.transform, "Title", ruTitle, 14, 15, 170, 21, Paper);
            var dLbl = Label(button.transform, "Detail", ruCaption, 27, -16, 196, 17, Muted, TextAlignmentOptions.Left, false);
            Bind(tLbl, ruTitle, enTitle);
            Bind(dLbl, ruCaption, enCaption);
            var check = Art(button.transform, "check", 114, 15, 25, 25, Mint);
            Judges[key] = (button, border, check);
        }

        private static void Toggle(Transform p, string id, string ruName, string enName, float x, float y, Func<bool> read, Action<bool> write)
        {
            var btn = Key(p, id, "", x, y, 434, 60, () =>
            {
                write(!read());
                UpdateToggleLabels();
            });
            btn.GetComponent<Image>().color = Tile;
            var lbl = Label(btn.transform, "Label", ruName, -34, 0, 316, 20, Paper, TextAlignmentOptions.Left, false);
            Bind(lbl, ruName, enName);
            var track = UiKit.MakePill("Switch", btn.transform, Line, new Vector2(163, 0), new Vector2(58, 32));
            var knob = UiKit.MakeImage("Knob", track, UiKit.CircleSprite, Paper, Vector2.zero, new Vector2(24, 24));
            Switches.Add((read, track.GetComponent<Image>(), knob));
        }

        private static void BuildSetupTab(RectTransform p)
        {
            Bind(Label(p, "AliasLabel", "Твой псевдоним", 0, 265, 888, 22, Paper), "Твой псевдоним", "Your rap alias");
            _aliasInput = UiKit.MakeInput("Alias", p, "", "МС Вакпак", new Vector2(-128, 212), new Vector2(632, 56));
            BindHint(_aliasInput, "МС Вакпак", "MC Vacpack");
            var random = Key(p, "Random", "", 326, 212, 236, 56, () => _aliasInput.text = SlimeVerses.RandomPlayerAlias(Cfg.Lang));
            Art(random.transform, "dice", -79, 0, 30, 30, Gold);
            Bind(Label(random.transform, "RandomLabel", "Случайный", 26, 0, 150, 20, Paper, TextAlignmentOptions.Center), "Случайный", "Random");

            Bind(Label(p, "JudgeLabel", "Кто судит", 0, 137, 888, 22, Paper), "Кто судит", "Battle judge");
            Judge(p, "rhythm", "Только ритм", "Rhythm only", "Офлайн", "Offline", "disc", -302, Mint);
            Judge(p, "fast", "Быстрый ИИ", "Fast AI", "Голос или текст", "Audio or text", "bolt", 0, Gold);
            Judge(p, "accurate", "Точный ИИ", "Accurate AI", "Запись голоса", "Full voice audio", "crown", 302, Pink);
            _judgeDescText = Label(p, "JudgeHelp", "", 0, -28, 888, 18, Muted, TextAlignmentOptions.Left, false);

            var lang = Key(p, "Language", "", -227, -95, 434, 60, () =>
            {
                Cfg.CycleLanguage();
                VoskEngine.PreloadAsync(Cfg.Lang);
                RefreshLocale(force: true);
                UpdateHeaderAndFooter();
                UpdateToggleLabels();
                TabletScreen.RefreshIfLocaleChanged();
            });
            lang.GetComponent<Image>().color = Tile;
            Bind(Label(lang.transform, "Caption", "Язык баттла", -96, 0, 192, 20, Paper, TextAlignmentOptions.Left, false), "Язык баттла", "Language");
            _language = Label(lang.transform, "Language", "", 84, 0, 176, 20, Mint, TextAlignmentOptions.Right);
            Art(lang.transform, "next", 190, 0, 22, 22, Mint);
            Toggle(p, "SimMode", "Симуляция без микрофона", "No-mic simulation", 227, -95, () => Cfg.Current.SimMode, v => { Cfg.Current.SimMode = v; Cfg.Save(); });
            Toggle(p, "EasyWords", "Простые слова", "Easy words", -227, -167, () => SaveState.Current.WordsEasy, v => { SaveState.Current.WordsEasy = v; SaveState.Save(); });
            Toggle(p, "FancyHud", "Термометр", "Thermometer HUD", 227, -167, () => Cfg.Current.FancyHud, v => { Cfg.Current.FancyHud = v; Cfg.Save(); });
            Toggle(p, "MatMode", "Разрешить мат", "Explicit words", -227, -239, () => Cfg.Current.MatMode, v => { Cfg.Current.MatMode = v; Cfg.Save(); });
            Toggle(p, "ColdFx", "Ледяные эффекты", "Ice FX & particles", 227, -239, () => Cfg.Current.ColdFx, v => { Cfg.Current.ColdFx = v; Cfg.Save(); });
        }

        private static void SetJudge(string mode)
        {
            SaveState.Current.JudgeMode = Cfg.NormalizeJudge(mode);
            SaveState.Current.SetupDone = true;
            SaveState.Save();
            Cfg.Current.JudgeMode = SaveState.Current.JudgeMode;
            Cfg.Save();
            UpdateToggleLabels();
        }

        private static TMP_InputField ApiField(Transform p, string name, string ruCaption, string enCaption, string ruHint, string enHint,
            float x, float y, float width, bool secret = false)
        {
            Bind(Label(p, name + "Label", ruCaption, x, y + 43, width, 17, Muted), ruCaption, enCaption);
            var field = UiKit.MakeInput(name, p, "", ruHint, new Vector2(x, y), new Vector2(width, 46), secret);
            if (!string.Equals(ruHint, enHint, StringComparison.Ordinal))
                BindHint(field, ruHint, enHint);
            return field;
        }

        private static void BuildApiTab(RectTransform p)
        {
            Bind(Label(p, "Services", "Сервисы судьи", -150, 258, 588, 23, Paper), "Сервисы судьи", "Judge Providers");
            _toggleSecretsBtn = Key(p, "Secrets", "Показать ключи", 327, 258, 234, 46, () =>
            {
                _showKeys = !_showKeys;
                ApplySecretVisibility();
            });

            _geminiKeyInput = ApiField(p, "GemKey", "Ключ Gemini", "Gemini Key", "AIza...", "AIza...", -264, 158, 360, true);
            _geminiFastModelInput = ApiField(p, "FastModel", "Быстрая модель", "Fast Model", "gemini-2.5-flash", "gemini-2.5-flash", 51, 158, 230);
            _geminiAccModelInput = ApiField(p, "ProModel", "Точная модель", "Accurate Model", "gemini-2.5-pro", "gemini-2.5-pro", 315, 158, 258);
            _groqKeyInput = ApiField(p, "GroqKey", "Ключ Groq", "Groq Key", "gsk_...", "gsk_...", -264, 58, 360, true);
            _groqModelInput = ApiField(p, "GroqModel", "Модель Groq", "Groq Model", "llama-3.3-70b-versatile", "llama-3.3-70b-versatile", 190, 58, 508);
            _customUrlInput = ApiField(p, "CustomUrl", "Адрес своего API", "Custom API URL", "https://openrouter.ai/api/v1", "https://openrouter.ai/api/v1", -264, -42, 360);
            _customModelInput = ApiField(p, "CustomModel", "Модель", "Model", "Название", "Model name", 51, -42, 230);
            _customKeyInput = ApiField(p, "CustomKey", "Ключ своего API", "Custom API Key", "Ключ", "API key", 315, -42, 258, true);
            _proxyInput = ApiField(p, "Proxy", "Прокси    /    HTTP или SOCKS5", "Proxy    /    HTTP or SOCKS5", "хост:порт или логин:пароль@хост:порт", "host:port or user:pass@host:port", 0, -142, 888, true);

            var status = Box(p, "Status", -132, -237, 624, 82, Tile);
            _apiStatusBg = status.GetComponent<Image>();
            _apiStatusText = UiKit.MakeText("Response", status, "", 18, Paper,
                Vector2.zero, new Vector2(586, 68), TextAlignmentOptions.MidlineLeft);
            _testButton = Key(p, "TestApi", "Проверить связь", 322, -237, 244, 54, () =>
            {
                if (_apiTestTask != null) return;
                SaveFieldsToConfig();
                _apiStatusCustom = true;
                var font = UiKit.GetFont(_canvasGo);
                if (font != null) _apiStatusText.font = font;
                _apiStatusText.text = UiKit.Sanitize(font, Loc.T("Проверяем связь...", "Testing connection..."));
                _apiStatusText.color = Gold;
                _apiStatusBg.color = Tile;
                _testButton.interactable = false;
                _apiTestTask = AiJudge.TestConnectionAsync(SaveState.EffectiveJudgeMode());
            });
            BindBtn(_testButton, "Проверить связь", "Test Connection");
        }

        private static void BuildMicTab(RectTransform p)
        {
            Bind(Label(p, "DeviceLabel", "Устройство записи", -120, 250, 648, 23, Paper), "Устройство записи", "Input device");
            _micCountText = Label(p, "Count", "", 340, 250, 208, 19, Muted, TextAlignmentOptions.Right);
            var prev = Key(p, "Prev", "", -412, 181, 64, 62, () => CycleMic(-1));
            var next = Key(p, "Next", "", 412, 181, 64, 62, () => CycleMic(1));
            Art(prev.transform, "back", 0, 0, 32, 32);
            Art(next.transform, "next", 0, 0, 32, 32);
            Box(p, "Device", 0, 181, 728, 62, Well);
            _micNameText = Label(p, "MicName", "", 0, 181, 680, 22, Paper, TextAlignmentOptions.Center);

            var meter = Box(p, "Meter", 0, 64, 888, 112, Tile);
            Art(meter, "voice", -396, 0, 42, 42, Mint);
            var track = Box(meter, "Track", -102, 0, 480, 26, Well);
            _micLevelFill = Box(track, "Fill", 0, 0, 1, 20, Mint);
            _micLevelFillImg = _micLevelFill.GetComponent<Image>();
            _micLevelPctText = Label(meter, "Percent", "", 193, 0, 94, 22, Paper, TextAlignmentOptions.Center);
            var badge = UiKit.MakePill("Signal", meter, Raised, new Vector2(331, 0), new Vector2(174, 46));
            _micVoicedBadgeBg = badge.GetComponent<Image>();
            _micVoicedBadgeText = Label(badge, "Voice", "", 0, 0, 156, 18, Muted, TextAlignmentOptions.Center);
            _micError = Label(p, "Error", "", 0, -17, 888, 17, Red);

            Bind(Label(p, "LatencyLabel", "Задержка", -130, -61, 628, 23, Paper), "Задержка", "Latency");
            _micLatencyText = Label(p, "Latency", "", 314, -61, 260, 23, Gold, TextAlignmentOptions.Right);
            Bind(Label(p, "Hint", "Если слова засчитываются поздно, увеличь задержку.", 0, -98, 888, 18, Muted, TextAlignmentOptions.Left, false),
                "Если слова засчитываются поздно, увеличь задержку.",
                "If words register late, increase the latency offset.");
            int[] steps = { -25, -5, 0, 5, 25 };
            for (int i = 0; i < steps.Length; i++)
            {
                int step = steps[i];
                string ruLabel = step == 0 ? "Сбросить" : $"{(step > 0 ? "+" : "")}{step} мс";
                string enLabel = step == 0 ? "Reset" : $"{(step > 0 ? "+" : "")}{step} ms";
                var stepBtn = Key(p, "Step" + i, ruLabel, (i - 2) * 181, -154, 164, 50, () => SetLatency(step == 0 ? 0 : Cfg.Current.LatencyMs + step));
                BindBtn(stepBtn, ruLabel, enLabel);
            }
            var calBtn = Key(p, "Calibrate", "Калибровать по метроному", 0, -243, 408, 54, () =>
            {
                CloseAll();
                ShowHud.StartCalibration();
            });
            BindBtn(calBtn, "Калибровать по метроному", "Calibrate with metronome");
        }

        private static List<string> Devices()
        {
            var devices = MicCapture.ListDevices();
            devices.Insert(0, "");
            return devices;
        }

        private static void CycleMic(int delta)
        {
            _micDevices = Devices();
            if (_micDevices.Count == 0) return;
            _micIndex = (_micIndex + delta + _micDevices.Count) % _micDevices.Count;
            Cfg.Current.MicDevice = _micDevices[_micIndex];
            Cfg.Save();
            MicCapture.Open(Cfg.Current.MicDevice);
            UpdateToggleLabels();
        }

        private static void SetLatency(int val)
        {
            Cfg.Current.LatencyMs = Math.Clamp(val, -400, 600);
            Cfg.Save();
            UpdateToggleLabels();
        }

        private static void BuildHelpTab(RectTransform p)
        {
            void Step(int n, string ruTitle, string enTitle, string ruInstruction, string enInstruction)
            {
                float y = 227 - (n - 1) * 115;
                var number = UiKit.MakeImage("Number", p, UiKit.CircleSprite, Mint, new Vector2(-415, y), new Vector2(56, 56));
                Label(number.transform, "Step", n.ToString(), 0, 0, 48, 25, Ink, TextAlignmentOptions.Center);
                Bind(Label(p, "Title", ruTitle, -108, y + 17, 518, 22, Paper), ruTitle, enTitle);
                Bind(UiKit.MakeText("Instruction", p, ruInstruction, 18, Muted, new Vector2(-108, y - 32), new Vector2(518, 68), TextAlignmentOptions.TopLeft),
                    ruInstruction, enInstruction);
            }
            Step(1, "Вызови слайма", "Challenge a slime",
                "Наведи прицел и нажми B. Попытка всосать дикого слайма тоже начнёт баттл.",
                "Aim at a slime and press B. Trying to vacpack a wild slime also starts a battle.");
            Step(2, "Послушай соперника", "Listen to the verse",
                "Пока слайм читает куплет, придумай первую строку. В центре уже есть твоя рифма.",
                "While the slime raps, plan your opening line. Your target rhyme is already boxed below.");
            Step(3, "Попади в бит", "Hit the beat",
                "Читай в микрофон. Скажи слово из жёлтой плашки, когда шарик коснётся последней доли.",
                "Rap into your mic. Say the gold target word right when the bouncing ball hits the final beat.");
            Step(4, "Забери победу", "Claim victory",
                "Победи, чтобы поймать слайма. Дикий ларго успокоится, Тарр исчезнет, а Гордо лопнет.",
                "Win to unlock vacpacking. Feral largos calm down, Tarrs vanish, and Gordos burst!");

            var keys = Box(p, "Keys", 310, 66, 268, 410, Tile);
            Bind(Label(keys, "Title", "Клавиши", 0, 161, 216, 23, Gold), "Клавиши", "Hotkeys");
            void Shortcut(float y, string key, string ruText, string enText)
            {
                var cap = Box(keys, key, -69, y, 84, 46, Raised);
                Label(cap, "Key", key, 0, 0, 78, 18, Paper, TextAlignmentOptions.Center);
                Bind(Label(keys, "Action", ruText, 52, y, 132, 18, Paper, TextAlignmentOptions.Left, false), ruText, enText);
            }
            Shortcut(86, "B", "Вызов", "Battle");
            Shortcut(11, "J", "Разбор", "Battle log");
            Shortcut(-64, "F8", "Настройки", "Settings");
            Shortcut(-139, "Esc x2", "Сдаться", "Forfeit");
            Bind(Label(p, "Risk", "При поражении ты теряешь здоровье и репутацию.", 0, -242, 888, 19, Pink),
                "При поражении ты теряешь здоровье и репутацию.",
                "Losing deals damage to Beatrix and lowers your Loyalty.");
        }
    }
}
