using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace FreestyleBattle
{
    public static class AiJudge
    {
        public sealed class TestResult
        {
            public bool Ok;
            public string Msg = "";
            public double Sec;
        }

        public sealed class Verdict
        {
            public bool Ok;
            public bool NoContest;
            public string FailReason = "";
            public string Transcript = "";
            public List<string> Lines = new List<string>();
            public string BestLine = "";
            public int Coherence;
            public int MobScore;
            public int PlayerScore;
            public int MobRoast;
            public string Winner = "draw"; // "player" | "mob" | "draw"
            public string Comment = "";
            public string Provider = "";
        }

        private static readonly object HttpLock = new object();
        private static HttpClient _http;
        private static string _httpProxyKey = "__uninit__";

        private static readonly string[] SilenceCleanRu =
        {
            "Тишина в эфире. Слайм даже не подпрыгнул — ты пришла помолчать?",
            "Микрофон есть, рэпера нет. Пинк-слайм в соседнем корале читает лучше.",
            "Ты зачитала ровно ничего. Это не баттл, это минута молчания по твоей карьере."
        };

        private static readonly string[] SilenceMatRu =
        {
            "Тишина в эфире. Слайм даже не вспотел — ты, блядь, пришла помолчать?",
            "Нихуя не зачитала. Это не баттл, это минута молчания по твоей карьере.",
            "Микрофон есть, рэпера нет. Слайм разъебал тебя, просто постояв рядом."
        };

        private static readonly string[] SilenceCleanEn =
        {
            "Dead air. The slime didn't even bounce — did you come here to nap?",
            "Mic on, rapper off. A pink slime next door spits better than that.",
            "You rapped exactly nothing. That's a moment of silence for your career."
        };

        private static readonly Random Rng = new Random();

        public static void ResetHttp()
        {
            lock (HttpLock)
            {
                try { _http?.Dispose(); } catch { }
                _http = null;
                _httpProxyKey = "__uninit__";
            }
        }

        private static HttpClient GetClient()
        {
            string proxyCfg = (Cfg.Current.Proxy ?? "").Trim();
            lock (HttpLock)
            {
                if (_http != null && string.Equals(_httpProxyKey, proxyCfg, StringComparison.Ordinal))
                    return _http;

                try { _http?.Dispose(); } catch { }
                var handler = new HttpClientHandler
                {
                    AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate
                };

                if (TryParseProxy(proxyCfg, out var webProxy))
                {
                    handler.Proxy = webProxy;
                    handler.UseProxy = true;
                }
                else
                {
                    handler.UseProxy = false;
                }

                _http = new HttpClient(handler) { Timeout = TimeSpan.FromSeconds(75) };
                _httpProxyKey = proxyCfg;
                return _http;
            }
        }

        public static bool TryParseProxy(string raw, out WebProxy proxy)
        {
            proxy = null;
            if (string.IsNullOrWhiteSpace(raw)) return false;
            string s = raw.Trim();
            if (!s.Contains("://"))
                s = "http://" + s;

            if (!Uri.TryCreate(s, UriKind.Absolute, out var uri) || string.IsNullOrWhiteSpace(uri.Host) || uri.Port <= 0)
                return false;

            proxy = new WebProxy(uri.Scheme + "://" + uri.Host + ":" + uri.Port);
            if (!string.IsNullOrEmpty(uri.UserInfo))
            {
                int colon = uri.UserInfo.IndexOf(':');
                if (colon >= 0)
                {
                    string user = Uri.UnescapeDataString(uri.UserInfo.Substring(0, colon));
                    string pass = Uri.UnescapeDataString(uri.UserInfo.Substring(colon + 1));
                    proxy.Credentials = new NetworkCredential(user, pass);
                }
            }
            return true;
        }

        public static bool HasAnyKeyForMode(string mode)
        {
            string m = Cfg.NormalizeJudge(mode);
            if (m == "rhythm") return false;
            if (m == "accurate") return !string.IsNullOrWhiteSpace(Cfg.Current.GeminiKey);
            return !string.IsNullOrWhiteSpace(Cfg.Current.GeminiKey)
                || !string.IsNullOrWhiteSpace(Cfg.Current.GroqKey)
                || (!string.IsNullOrWhiteSpace(Cfg.Current.CustomUrl) && !string.IsNullOrWhiteSpace(Cfg.Current.CustomModel));
        }

        public static Verdict Silence(string lang, int mobScore = 58)
        {
            string[] pool = lang == "en" ? SilenceCleanEn : (Cfg.Current.MatMode ? SilenceMatRu : SilenceCleanRu);
            return new Verdict
            {
                Ok = true,
                Transcript = "",
                Coherence = 0,
                MobScore = mobScore,
                PlayerScore = 5,
                MobRoast = 85,
                Winner = "mob",
                Comment = pool[Rng.Next(pool.Length)],
                Provider = "silence"
            };
        }

        public static async Task<TestResult> TestConnectionAsync(string judgeMode)
        {
            string mode = Cfg.NormalizeJudge(judgeMode);
            var sw = Stopwatch.StartNew();
            try
            {
                bool allowCustomOrGroq = mode == "fast" || mode == "rhythm";
                if (allowCustomOrGroq && !string.IsNullOrWhiteSpace(Cfg.Current.CustomUrl) && !string.IsNullOrWhiteSpace(Cfg.Current.CustomModel))
                {
                    var res = await SendCustomChatAsync("Reply with exact JSON: {\"ok\":true,\"reply\":\"ready\"}", null, 12);
                    sw.Stop();
                    return new TestResult
                    {
                        Ok = res.ok,
                        Msg = res.ok
                            ? Loc.T($"Свой API ({Cfg.Current.CustomModel}): работает, ответ за {sw.Elapsed.TotalSeconds:0.1} с", $"Custom API ({Cfg.Current.CustomModel}): OK, replied in {sw.Elapsed.TotalSeconds:0.1}s")
                            : Loc.T($"Свой API: {res.err}", $"Custom API: {res.err}"),
                        Sec = sw.Elapsed.TotalSeconds
                    };
                }

                if (allowCustomOrGroq && string.IsNullOrWhiteSpace(Cfg.Current.GeminiKey) && !string.IsNullOrWhiteSpace(Cfg.Current.GroqKey))
                {
                    var res = await SendGroqChatAsync("Reply with exact JSON: {\"ok\":true,\"reply\":\"ready\"}", 12);
                    sw.Stop();
                    return new TestResult
                    {
                        Ok = res.ok,
                        Msg = res.ok
                            ? Loc.T($"Groq ({Cfg.Current.GroqModel}): работает, ответ за {sw.Elapsed.TotalSeconds:0.1} с", $"Groq ({Cfg.Current.GroqModel}): OK, replied in {sw.Elapsed.TotalSeconds:0.1}s")
                            : $"Groq: {res.err}",
                        Sec = sw.Elapsed.TotalSeconds
                    };
                }

                if (string.IsNullOrWhiteSpace(Cfg.Current.GeminiKey))
                    return new TestResult { Ok = false, Msg = Loc.T("Нужен ключ Gemini (или Groq / свой API для быстрого судьи)", "Gemini key required (or Groq / Custom API for Fast judge)"), Sec = 0 };

                string model = mode == "accurate" ? Cfg.Current.GeminiModelAccurate : Cfg.Current.GeminiModelFast;
                var g = await SendGeminiAsync("Reply with exact JSON: {\"ok\":true,\"reply\":\"ready\"}", null, model, 12);
                sw.Stop();
                return new TestResult
                {
                    Ok = g.ok,
                    Msg = g.ok
                        ? Loc.T($"Gemini ({model}): работает, ответ за {sw.Elapsed.TotalSeconds:0.1} с", $"Gemini ({model}): OK, replied in {sw.Elapsed.TotalSeconds:0.1}s")
                        : $"Gemini ({model}): {g.err}",
                    Sec = sw.Elapsed.TotalSeconds
                };
            }
            catch (Exception e)
            {
                sw.Stop();
                return new TestResult { Ok = false, Msg = MapException(e), Sec = sw.Elapsed.TotalSeconds };
            }
        }

        public static async Task<Verdict> JudgeAsync(BattlePlan plan, RoundTracker tracker, byte[] wavBytes, string voskTranscript, float voicedSeconds)
        {
            if (voicedSeconds < 0.55f && string.IsNullOrWhiteSpace(voskTranscript))
                return Silence(plan.Lang);

            string mode = Cfg.NormalizeJudge(plan.JudgeMode);
            int timeout = mode == "fast" ? Cfg.Current.AiTimeoutFastSec : Cfg.Current.AiTimeoutSec;
            string prompt = BuildPrompt(plan, tracker, voskTranscript);

            // 1. Custom API (fast mode)
            if (mode == "fast" && !string.IsNullOrWhiteSpace(Cfg.Current.CustomUrl) && !string.IsNullOrWhiteSpace(Cfg.Current.CustomModel))
            {
                byte[] audioForCustom = string.Equals(Cfg.Current.CustomAudio, "none", StringComparison.OrdinalIgnoreCase) ? null : wavBytes;
                var res = await SendCustomChatAsync(prompt, audioForCustom, timeout);
                if (!res.ok) return NoContest(res.err);
                return ParseVerdict(res.text, "custom", tracker);
            }

            // 2. Groq (fast mode when no Gemini key, or explicit Groq fallback)
            if (mode == "fast" && string.IsNullOrWhiteSpace(Cfg.Current.GeminiKey) && !string.IsNullOrWhiteSpace(Cfg.Current.GroqKey))
            {
                string tx = voskTranscript ?? "";
                if (wavBytes != null && wavBytes.Length > 44)
                {
                    var w = await SendGroqWhisperAsync(wavBytes, plan.Lang, timeout);
                    if (w.ok && !string.IsNullOrWhiteSpace(w.text))
                        tx = w.text;
                }
                string groqPrompt = BuildPrompt(plan, tracker, tx);
                var g = await SendGroqChatAsync(groqPrompt, timeout);
                if (!g.ok) return NoContest(g.err);
                var v = ParseVerdict(g.text, "groq", tracker);
                if (string.IsNullOrWhiteSpace(v.Transcript) && !string.IsNullOrWhiteSpace(tx))
                    v.Transcript = tx;
                return v;
            }

            // 3. Gemini (Fast or Accurate)
            if (string.IsNullOrWhiteSpace(Cfg.Current.GeminiKey))
                return NoContest(Loc.T(plan.Lang, "ключ Gemini не задан", "Gemini key not set"));

            string model = mode == "accurate" ? Cfg.Current.GeminiModelAccurate : Cfg.Current.GeminiModelFast;
            var gem = await SendGeminiAsync(prompt, wavBytes, model, timeout);
            if (!gem.ok) return NoContest(gem.err);
            return ParseVerdict(gem.text, "gemini:" + model, tracker);
        }

        private static Verdict NoContest(string reason) => new Verdict
        {
            Ok = false,
            NoContest = true,
            FailReason = reason ?? Loc.T("неизвестна", "unknown")
        };

        private static string BuildPrompt(BattlePlan plan, RoundTracker tracker, string voskTranscript)
        {
            var sb = new StringBuilder();
            if (plan.Lang == "en")
            {
                sb.AppendLine("You are the host and judge of a rap battle in Slime Rancher 2. Judge fairly who roasted whom harder.");
                sb.AppendLine($"Slime opponent: {plan.MobAlias} ({plan.MobName}), Tier {plan.TierLevel}.");
                sb.AppendLine("Mob's verses:");
                for (int r = 0; r < plan.Verses.Count; r++)
                {
                    sb.AppendLine($"Round {r + 1}:");
                    foreach (var line in plan.Verses[r]) sb.AppendLine("  " + line);
                }
                sb.AppendLine("\nPlayer's target rhyme words and beat accuracy per line:");
            }
            else
            {
                sb.AppendLine("Ты ведущий и судья рэп-баттла в Slime Rancher 2. Оцени честно, кто кого сильнее разнёс.");
                sb.AppendLine($"Соперник: {plan.MobAlias} ({plan.MobName}), уровень {plan.TierLevel}.");
                sb.AppendLine("Куплеты слайма:");
                for (int r = 0; r < plan.Verses.Count; r++)
                {
                    sb.AppendLine($"Раунд {r + 1}:");
                    foreach (var line in plan.Verses[r]) sb.AppendLine("  " + line);
                }
                sb.AppendLine("\nЦелевые слова игрока и попадание в бит:");
            }

            for (int i = 0; i < tracker.Lines.Count; i++)
            {
                var l = tracker.Lines[i];
                string g = l.Grade switch
                {
                    Grade.Perfect => "PERFECT",
                    Grade.Good => "GOOD",
                    Grade.Ok => "OK",
                    _ => "MISS"
                };
                sb.AppendLine($"  Line {i + 1}: target='{l.Word}', timing={g}, voiced={(l.Voiced ? "yes" : "no")}");
            }

            if (!string.IsNullOrWhiteSpace(voskTranscript))
                sb.AppendLine($"\nLocal speech transcript hint: \"{voskTranscript}\"");

            if (plan.Lang == "en")
            {
                sb.AppendLine("\nCriteria: 1) Leading to target word with meaning, 2) Rhymes, 3) Rhythm/delivery, 4) Punchlines answering the slime.");
                sb.AppendLine("Return ONLY valid JSON with keys: transcript (string), lines (string array), best_line (string), coherence (0..100 int), mob_score (0..100 int), mob_roast (0..100 int), score (0..100 int), winner ('player'|'mob'|'draw'), comment (funny punchy verdict <= 20 words, NO numbers or percentages).");
            }
            else
            {
                sb.AppendLine("\nКритерии: 1) Подводка к целевому слову со смыслом, 2) Рифмы, 3) Подача и ритм, 4) Панчи в ответ слайму. За мат не снижай.");
                sb.AppendLine("Верни ТОЛЬКО валидный JSON с полями: transcript (строка), lines (массив строк игрока), best_line (строка), coherence (0..100), mob_score (0..100), mob_roast (0..100), score (0..100), winner ('player'|'mob'|'draw'), comment (дерзкий панчлайн-вердикт на русском <= 20 слов, БЕЗ цифр и процентов).");
            }
            return sb.ToString();
        }

        private static async Task<(bool ok, string text, string err)> SendGeminiAsync(string prompt, byte[] wavBytes, string model, int timeoutSec)
        {
            string url = $"https://generativelanguage.googleapis.com/v1beta/models/{Uri.EscapeDataString(model)}:generateContent?key={Uri.EscapeDataString(Cfg.Current.GeminiKey.Trim())}";
            var parts = new List<object> { new { text = prompt } };
            if (wavBytes != null && wavBytes.Length > 44)
            {
                parts.Add(new
                {
                    inlineData = new
                    {
                        mimeType = "audio/wav",
                        data = Convert.ToBase64String(wavBytes)
                    }
                });
            }

            var payload = new
            {
                contents = new[] { new { role = "user", parts = parts } },
                generationConfig = new
                {
                    responseMimeType = "application/json",
                    temperature = 0.7
                }
            };

            string body = JsonSerializer.Serialize(payload);
            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(timeoutSec));
            using var req = new HttpRequestMessage(HttpMethod.Post, url)
            {
                Content = new StringContent(body, Encoding.UTF8, "application/json")
            };

            try
            {
                using var resp = await GetClient().SendAsync(req, cts.Token);
                string respText = await resp.Content.ReadAsStringAsync();
                if (!resp.IsSuccessStatusCode)
                    return (false, "", MapHttpError((int)resp.StatusCode, respText));

                using var doc = JsonDocument.Parse(respText);
                if (doc.RootElement.TryGetProperty("candidates", out var cands) && cands.GetArrayLength() > 0)
                {
                    var cand0 = cands[0];
                    if (cand0.TryGetProperty("content", out var content) && content.TryGetProperty("parts", out var pArr) && pArr.GetArrayLength() > 0)
                    {
                        string chosenText = null;
                        foreach (var part in pArr.EnumerateArray())
                        {
                            bool isThought = part.TryGetProperty("thought", out var thEl) && thEl.ValueKind == JsonValueKind.True;
                            if (part.TryGetProperty("text", out var tEl) && tEl.ValueKind == JsonValueKind.String)
                            {
                                string s = tEl.GetString() ?? "";
                                if (!isThought && !string.IsNullOrWhiteSpace(s))
                                    chosenText = s;
                                else if (chosenText == null && !string.IsNullOrWhiteSpace(s))
                                    chosenText = s;
                            }
                        }
                        if (chosenText != null)
                            return (true, chosenText, "");
                    }
                    if (cand0.TryGetProperty("finishReason", out var fr) && string.Equals(fr.GetString(), "SAFETY", StringComparison.OrdinalIgnoreCase))
                        return (false, "", Loc.T("сработал фильтр безопасности нейросети", "AI safety filter triggered"));
                }
                return (false, "", Loc.T("пустой ответ нейросети", "empty AI response"));
            }
            catch (Exception e)
            {
                return (false, "", MapException(e));
            }
        }

        private static async Task<(bool ok, string text, string err)> SendGroqWhisperAsync(byte[] wavBytes, string lang, int timeoutSec)
        {
            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(timeoutSec));
            using var form = new MultipartFormDataContent();
            var fileContent = new ByteArrayContent(wavBytes);
            fileContent.Headers.ContentType = new MediaTypeHeaderValue("audio/wav");
            form.Add(fileContent, "file", "battle.wav");
            form.Add(new StringContent(Cfg.Current.GroqWhisper), "model");
            form.Add(new StringContent(Cfg.NormalizeLang(lang)), "language");

            using var req = new HttpRequestMessage(HttpMethod.Post, "https://api.groq.com/openai/v1/audio/transcriptions")
            {
                Content = form
            };
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", Cfg.Current.GroqKey.Trim());

            try
            {
                using var resp = await GetClient().SendAsync(req, cts.Token);
                string txt = await resp.Content.ReadAsStringAsync();
                if (!resp.IsSuccessStatusCode)
                    return (false, "", MapHttpError((int)resp.StatusCode, txt));
                using var doc = JsonDocument.Parse(txt);
                if (doc.RootElement.TryGetProperty("text", out var el))
                    return (true, el.GetString() ?? "", "");
                return (true, "", "");
            }
            catch (Exception e)
            {
                return (false, "", MapException(e));
            }
        }

        private static async Task<(bool ok, string text, string err)> SendGroqChatAsync(string prompt, int timeoutSec)
        {
            var payload = new
            {
                model = Cfg.Current.GroqModel,
                messages = new[] { new { role = "user", content = prompt } },
                response_format = new { type = "json_object" },
                temperature = 0.7
            };

            return await SendOpenAiCompatAsync(
                "https://api.groq.com/openai/v1/chat/completions",
                Cfg.Current.GroqKey.Trim(),
                JsonSerializer.Serialize(payload),
                timeoutSec);
        }

        private static async Task<(bool ok, string text, string err)> SendCustomChatAsync(string prompt, byte[] wavBytes, int timeoutSec)
        {
            string baseUrl = (Cfg.Current.CustomUrl ?? "").Trim().TrimEnd('/');
            if (string.IsNullOrEmpty(baseUrl))
                return (false, "", Loc.T("не задан URL своего API", "custom API URL not set"));
            if (!baseUrl.EndsWith("/chat/completions", StringComparison.OrdinalIgnoreCase))
                baseUrl += "/chat/completions";

            object userContent;
            if (wavBytes != null && wavBytes.Length > 44 && string.Equals(Cfg.Current.CustomAudio, "input_audio", StringComparison.OrdinalIgnoreCase))
            {
                userContent = new object[]
                {
                    new { type = "text", text = prompt },
                    new { type = "input_audio", input_audio = new { data = Convert.ToBase64String(wavBytes), format = "wav" } }
                };
            }
            else
            {
                userContent = prompt;
            }

            var payload = new
            {
                model = Cfg.Current.CustomModel.Trim(),
                messages = new[] { new { role = "user", content = userContent } },
                temperature = 0.7
            };

            return await SendOpenAiCompatAsync(baseUrl, (Cfg.Current.CustomKey ?? "").Trim(), JsonSerializer.Serialize(payload), timeoutSec);
        }

        private static async Task<(bool ok, string text, string err)> SendOpenAiCompatAsync(string url, string key, string jsonBody, int timeoutSec)
        {
            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(timeoutSec));
            using var req = new HttpRequestMessage(HttpMethod.Post, url)
            {
                Content = new StringContent(jsonBody, Encoding.UTF8, "application/json")
            };
            if (!string.IsNullOrEmpty(key))
                req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", key);

            try
            {
                using var resp = await GetClient().SendAsync(req, cts.Token);
                string txt = await resp.Content.ReadAsStringAsync();
                if (!resp.IsSuccessStatusCode)
                    return (false, "", MapHttpError((int)resp.StatusCode, txt));

                using var doc = JsonDocument.Parse(txt);
                if (doc.RootElement.TryGetProperty("choices", out var ch) && ch.GetArrayLength() > 0)
                {
                    var msg = ch[0].GetProperty("message");
                    if (msg.TryGetProperty("content", out var cEl))
                        return (true, cEl.GetString() ?? "", "");
                }
                return (false, "", Loc.T("пустой ответ API", "empty API response"));
            }
            catch (Exception e)
            {
                return (false, "", MapException(e));
            }
        }

        private static Verdict ParseVerdict(string rawText, string provider, RoundTracker tracker)
        {
            string clean = (rawText ?? "").Trim();
            int firstBrace = clean.IndexOf('{');
            int lastBrace = clean.LastIndexOf('}');
            if (firstBrace >= 0 && lastBrace > firstBrace)
                clean = clean.Substring(firstBrace, lastBrace - firstBrace + 1);

            try
            {
                using var doc = JsonDocument.Parse(clean);
                var root = doc.RootElement;
                var v = new Verdict
                {
                    Ok = true,
                    Provider = provider,
                    Transcript = GetStr(root, "transcript"),
                    BestLine = GetStr(root, "best_line"),
                    Coherence = GetInt(root, "coherence", 0, 100, 50),
                    MobScore = GetInt(root, "mob_score", 0, 100, 55),
                    MobRoast = GetInt(root, "mob_roast", 0, 100, 55),
                    PlayerScore = GetInt(root, "score", 0, 100, (int)Math.Round(tracker.Accuracy * 100)),
                    Winner = GetStr(root, "winner").ToLowerInvariant(),
                    Comment = GetStr(root, "comment")
                };

                if (root.TryGetProperty("lines", out var linesEl) && linesEl.ValueKind == JsonValueKind.Array)
                {
                    foreach (var item in linesEl.EnumerateArray())
                    {
                        if (item.ValueKind == JsonValueKind.String)
                            v.Lines.Add(item.GetString() ?? "");
                    }
                }
                if (v.Lines.Count == 0 && !string.IsNullOrWhiteSpace(v.Transcript))
                {
                    foreach (var part in v.Transcript.Split(new[] { " / ", "\n" }, StringSplitOptions.RemoveEmptyEntries))
                        v.Lines.Add(part.Trim());
                }
                if (v.Winner != "player" && v.Winner != "mob" && v.Winner != "draw")
                    v.Winner = v.PlayerScore > v.MobScore ? "player" : (v.PlayerScore < v.MobScore ? "mob" : "draw");

                return v;
            }
            catch
            {
                return NoContest(Loc.T("ответ нейросети не JSON", "AI response is not valid JSON"));
            }
        }

        private static string GetStr(JsonElement root, string name)
        {
            return root.TryGetProperty(name, out var el) && el.ValueKind == JsonValueKind.String
                ? (el.GetString() ?? "").Trim()
                : "";
        }

        private static int GetInt(JsonElement root, string name, int min, int max, int def)
        {
            if (!root.TryGetProperty(name, out var el)) return def;
            if (el.ValueKind == JsonValueKind.Number && el.TryGetInt32(out int v))
                return Math.Clamp(v, min, max);
            if (el.ValueKind == JsonValueKind.Number && el.TryGetDouble(out double d))
                return Math.Clamp((int)Math.Round(d), min, max);
            return def;
        }

        private static string MapHttpError(int status, string body)
        {
            if (status == 401 || status == 403)
            {
                if (body != null && body.IndexOf("location", StringComparison.OrdinalIgnoreCase) >= 0)
                    return Loc.T("недоступен в твоей стране — нужен VPN или прокси", "unavailable in your region — VPN or proxy required");
                return Loc.T("ключ не подходит", "invalid API key");
            }
            if (status == 404) return Loc.T("нет такой модели", "model not found");
            if (status == 429) return Loc.T("лимит запросов исчерпан", "rate limit exceeded");
            if (status >= 500) return Loc.T("у нейросети сбой на её стороне", "AI service server error");
            return $"HTTP {status}";
        }

        private static string MapException(Exception e)
        {
            if (e is TaskCanceledException || e is OperationCanceledException)
                return Loc.T("не ответил вовремя (таймаут)", "timed out");
            if (e is HttpRequestException)
                return Loc.T("нет связи — проверь адрес, VPN или прокси", "connection failed — check URL, VPN or proxy");
            return e.Message;
        }
    }
}
