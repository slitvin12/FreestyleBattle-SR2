using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Threading;
using MelonLoader;

namespace FreestyleBattle
{
    public static class VoskEngine
    {
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        private delegate void vosk_set_log_level_d(int level);

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        private delegate IntPtr vosk_model_new_d(byte[] modelPathUtf8);

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        private delegate void vosk_model_free_d(IntPtr model);

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        private delegate IntPtr vosk_recognizer_new_d(IntPtr model, float sampleRate);

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        private delegate IntPtr vosk_recognizer_new_grm_d(IntPtr model, float sampleRate, byte[] grammarJsonUtf8);

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        private delegate void vosk_recognizer_set_words_d(IntPtr rec, int words);

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        private delegate int vosk_recognizer_accept_waveform_d(IntPtr rec, byte[] data, int length);

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        private delegate IntPtr vosk_recognizer_result_d(IntPtr rec);

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        private delegate IntPtr vosk_recognizer_partial_result_d(IntPtr rec);

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        private delegate IntPtr vosk_recognizer_final_result_d(IntPtr rec);

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        private delegate void vosk_recognizer_free_d(IntPtr rec);

        private static vosk_set_log_level_d _setLogLevel;
        private static vosk_model_new_d _modelNew;
        private static vosk_model_free_d _modelFree;
        private static vosk_recognizer_new_d _recNew;
        private static vosk_recognizer_new_grm_d _recNewGrm;
        private static vosk_recognizer_set_words_d _recSetWords;
        private static vosk_recognizer_accept_waveform_d _recAccept;
        private static vosk_recognizer_result_d _recResult;
        private static vosk_recognizer_partial_result_d _recPartial;
        private static vosk_recognizer_final_result_d _recFinal;
        private static vosk_recognizer_free_d _recFree;

        private static readonly object NativeLock = new object();
        private static readonly object RecLock = new object();
        private static readonly List<IntPtr> LoadedLibHandles = new List<IntPtr>();
        private static bool _nativesLoaded;
        private static string _nativeError = "";
        private static readonly object ModelLock = new object();
        private static readonly Dictionary<string, IntPtr> Models = new Dictionary<string, IntPtr>(StringComparer.OrdinalIgnoreCase);
        private static readonly HashSet<string> Loading = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        private static readonly Dictionary<string, string> Errors = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        private static IntPtr _recFreeText = IntPtr.Zero;
        private static IntPtr _recGrammar = IntPtr.Zero;
        private static readonly HashSet<string> EmittedWords = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        private static readonly StringBuilder TurnFinalBuilder = new StringBuilder();
        private static string _lastHeard = "";

        public static string LastHeard => _lastHeard;
        public static string TurnTranscript
        {
            get
            {
                lock (RecLock)
                {
                    if (TurnFinalBuilder.Length > 0) return TurnFinalBuilder.ToString().Trim();
                    return _lastHeard;
                }
            }
        }

        public static bool IsReady(string lang)
        {
            lock (ModelLock)
                return Models.TryGetValue(Cfg.NormalizeLang(lang), out var p) && p != IntPtr.Zero;
        }

        public static bool IsLoading(string lang)
        {
            lock (ModelLock)
                return Loading.Contains(Cfg.NormalizeLang(lang));
        }

        public static string GetError(string lang)
        {
            if (!string.IsNullOrEmpty(_nativeError)) return _nativeError;
            lock (ModelLock)
                return Errors.TryGetValue(Cfg.NormalizeLang(lang), out var err) ? err : "";
        }

        private static bool EnsureNativesLoaded()
        {
            lock (NativeLock)
            {
                if (_nativesLoaded) return true;
                if (!string.IsNullOrEmpty(_nativeError)) return false;

                try
                {
                    string dir = Path.GetFullPath(Cfg.VoskNativesDir);
                    string[] deps = { "libwinpthread-1.dll", "libgcc_s_seh-1.dll", "libstdc++-6.dll", "libvosk.dll" };
                    IntPtr voskLib = IntPtr.Zero;
                    foreach (var dll in deps)
                    {
                        string p = Path.Combine(dir, dll);
                        if (!File.Exists(p))
                        {
                            _nativeError = "Missing Vosk DLL: " + p;
                            return false;
                        }
                        IntPtr h = System.Runtime.InteropServices.NativeLibrary.Load(p);
                        LoadedLibHandles.Add(h);
                        if (dll == "libvosk.dll") voskLib = h;
                    }

                    _setLogLevel = Marshal.GetDelegateForFunctionPointer<vosk_set_log_level_d>(System.Runtime.InteropServices.NativeLibrary.GetExport(voskLib, "vosk_set_log_level"));
                    _modelNew = Marshal.GetDelegateForFunctionPointer<vosk_model_new_d>(System.Runtime.InteropServices.NativeLibrary.GetExport(voskLib, "vosk_model_new"));
                    _modelFree = Marshal.GetDelegateForFunctionPointer<vosk_model_free_d>(System.Runtime.InteropServices.NativeLibrary.GetExport(voskLib, "vosk_model_free"));
                    _recNew = Marshal.GetDelegateForFunctionPointer<vosk_recognizer_new_d>(System.Runtime.InteropServices.NativeLibrary.GetExport(voskLib, "vosk_recognizer_new"));
                    _recNewGrm = Marshal.GetDelegateForFunctionPointer<vosk_recognizer_new_grm_d>(System.Runtime.InteropServices.NativeLibrary.GetExport(voskLib, "vosk_recognizer_new_grm"));
                    _recSetWords = Marshal.GetDelegateForFunctionPointer<vosk_recognizer_set_words_d>(System.Runtime.InteropServices.NativeLibrary.GetExport(voskLib, "vosk_recognizer_set_words"));
                    _recAccept = Marshal.GetDelegateForFunctionPointer<vosk_recognizer_accept_waveform_d>(System.Runtime.InteropServices.NativeLibrary.GetExport(voskLib, "vosk_recognizer_accept_waveform"));
                    _recResult = Marshal.GetDelegateForFunctionPointer<vosk_recognizer_result_d>(System.Runtime.InteropServices.NativeLibrary.GetExport(voskLib, "vosk_recognizer_result"));
                    _recPartial = Marshal.GetDelegateForFunctionPointer<vosk_recognizer_partial_result_d>(System.Runtime.InteropServices.NativeLibrary.GetExport(voskLib, "vosk_recognizer_partial_result"));
                    _recFinal = Marshal.GetDelegateForFunctionPointer<vosk_recognizer_final_result_d>(System.Runtime.InteropServices.NativeLibrary.GetExport(voskLib, "vosk_recognizer_final_result"));
                    _recFree = Marshal.GetDelegateForFunctionPointer<vosk_recognizer_free_d>(System.Runtime.InteropServices.NativeLibrary.GetExport(voskLib, "vosk_recognizer_free"));

                    _setLogLevel(-1);
                    _nativesLoaded = true;
                    return true;
                }
                catch (Exception e)
                {
                    _nativeError = e.Message;
                    MelonLogger.Warning("[FreestyleBattle] Vosk native load failed: " + e.Message);
                    return false;
                }
            }
        }

        public static void PreloadAsync(string lang)
        {
            string l = Cfg.NormalizeLang(lang);
            lock (ModelLock)
            {
                if (Models.ContainsKey(l) || Loading.Contains(l)) return;
                Loading.Add(l);
                Errors.Remove(l);
            }

            var th = new Thread(() =>
            {
                try
                {
                    if (!EnsureNativesLoaded())
                    {
                        lock (ModelLock)
                        {
                            Loading.Remove(l);
                            Errors[l] = _nativeError;
                        }
                        return;
                    }

                    string modelDir = Path.GetFullPath(Path.Combine(Cfg.VoskModelsDir, l));
                    if (!Directory.Exists(modelDir))
                    {
                        lock (ModelLock)
                        {
                            Loading.Remove(l);
                            Errors[l] = "Model folder not found: " + modelDir;
                        }
                        return;
                    }

                    byte[] pathBytes = ToNullUtf8(modelDir);
                    IntPtr model = _modelNew(pathBytes);
                    lock (ModelLock)
                    {
                        Loading.Remove(l);
                        if (model == IntPtr.Zero)
                            Errors[l] = "vosk_model_new returned null";
                        else
                        {
                            Models[l] = model;
                            MelonLogger.Msg($"[FreestyleBattle] Vosk model '{l}' loaded ready.");
                        }
                    }
                }
                catch (Exception e)
                {
                    lock (ModelLock)
                    {
                        Loading.Remove(l);
                        Errors[l] = e.Message;
                    }
                }
            })
            {
                IsBackground = true,
                Name = "FreestyleVoskLoader_" + l
            };
            th.Start();
        }

        public static bool BeginTurnRecognizer(string lang, IEnumerable<string> vocabulary)
        {
            lock (RecLock)
            {
                EndTurnRecognizerInternal();
                _lastHeard = "";
                TurnFinalBuilder.Clear();
                EmittedWords.Clear();

                string l = Cfg.NormalizeLang(lang);
                IntPtr model;
                lock (ModelLock)
                {
                    if (!Models.TryGetValue(l, out model) || model == IntPtr.Zero)
                        return false;
                }

                try
                {
                    _recFreeText = _recNew(model, MicCapture.SampleRate);
                    if (_recFreeText != IntPtr.Zero) _recSetWords(_recFreeText, 0);

                    var vocab = new List<string>();
                    if (vocabulary != null)
                    {
                        foreach (var w in vocabulary)
                        {
                            string norm = RhymeBank.Norm(w);
                            if (!string.IsNullOrEmpty(norm) && !vocab.Contains(norm))
                                vocab.Add(norm);
                        }
                    }
                    if (vocab.Count > 0)
                    {
                        vocab.Add("[unk]");
                        string grmJson = JsonSerializer.Serialize(vocab);
                        _recGrammar = _recNewGrm(model, MicCapture.SampleRate, ToNullUtf8(grmJson));
                    }
                    return _recFreeText != IntPtr.Zero || _recGrammar != IntPtr.Zero;
                }
                catch (Exception e)
                {
                    MelonLogger.Warning("[FreestyleBattle] BeginTurnRecognizer failed: " + e.Message);
                    EndTurnRecognizerInternal();
                    return false;
                }
            }
        }

        public static void EndTurnRecognizer()
        {
            lock (RecLock)
            {
                EndTurnRecognizerInternal();
            }
        }

        private static void EndTurnRecognizerInternal()
        {
            if (_recFreeText != IntPtr.Zero)
            {
                try { _recFree(_recFreeText); } catch { }
                _recFreeText = IntPtr.Zero;
            }
            if (_recGrammar != IntPtr.Zero)
            {
                try { _recFree(_recGrammar); } catch { }
                _recGrammar = IntPtr.Zero;
            }
        }

        public static void ResetLineWords()
        {
            lock (RecLock)
            {
                EmittedWords.Clear();
            }
        }

        public static void FeedPcm(byte[] pcm, List<string> newRecognizedWords)
        {
            if (pcm == null || pcm.Length == 0) return;

            lock (RecLock)
            {
                if (_recFreeText != IntPtr.Zero)
                {
                    int done = _recAccept(_recFreeText, pcm, pcm.Length);
                    string json = PtrToUtf8(done != 0 ? _recResult(_recFreeText) : _recPartial(_recFreeText));
                    string txt = ExtractField(json, done != 0 ? "text" : "partial");
                    if (!string.IsNullOrWhiteSpace(txt))
                    {
                        string trimmed = txt.Trim();
                        _lastHeard = trimmed;
                        if (done != 0)
                        {
                            if (TurnFinalBuilder.Length > 0) TurnFinalBuilder.Append(" / ");
                            TurnFinalBuilder.Append(trimmed);
                        }
                        CollectNewWords(trimmed, newRecognizedWords);
                    }
                }

                if (_recGrammar != IntPtr.Zero)
                {
                    int done = _recAccept(_recGrammar, pcm, pcm.Length);
                    string json = PtrToUtf8(done != 0 ? _recResult(_recGrammar) : _recPartial(_recGrammar));
                    string txt = ExtractField(json, done != 0 ? "text" : "partial");
                    if (!string.IsNullOrWhiteSpace(txt))
                        CollectNewWords(txt, newRecognizedWords);
                }
            }
        }

        public static void FlushFinal(List<string> newRecognizedWords)
        {
            lock (RecLock)
            {
                if (_recGrammar != IntPtr.Zero)
                {
                    string json = PtrToUtf8(_recFinal(_recGrammar));
                    string txt = ExtractField(json, "text");
                    if (!string.IsNullOrWhiteSpace(txt))
                        CollectNewWords(txt, newRecognizedWords);
                }
                if (_recFreeText != IntPtr.Zero)
                {
                    string json = PtrToUtf8(_recFinal(_recFreeText));
                    string txt = ExtractField(json, "text");
                    if (!string.IsNullOrWhiteSpace(txt))
                    {
                        string trimmed = txt.Trim();
                        _lastHeard = trimmed;
                        if (TurnFinalBuilder.Length > 0) TurnFinalBuilder.Append(" / ");
                        TurnFinalBuilder.Append(trimmed);
                        CollectNewWords(trimmed, newRecognizedWords);
                    }
                }
            }
        }

        public static void Shutdown()
        {
            EndTurnRecognizer();
            lock (ModelLock)
            {
                foreach (var kv in Models)
                {
                    if (kv.Value != IntPtr.Zero)
                    {
                        try { _modelFree(kv.Value); } catch { }
                    }
                }
                Models.Clear();
            }
        }

        private static void CollectNewWords(string text, List<string> outList)
        {
            if (outList == null || string.IsNullOrWhiteSpace(text)) return;
            foreach (var raw in text.Split((char[])null, StringSplitOptions.RemoveEmptyEntries))
            {
                if (raw == "[unk]") continue;
                string norm = RhymeBank.Norm(raw);
                if (string.IsNullOrEmpty(norm)) continue;
                if (EmittedWords.Add(norm))
                    outList.Add(norm);
            }
        }

        private static string ExtractField(string json, string field)
        {
            if (string.IsNullOrWhiteSpace(json)) return "";
            try
            {
                using var doc = JsonDocument.Parse(json);
                if (doc.RootElement.TryGetProperty(field, out var el) && el.ValueKind == JsonValueKind.String)
                    return el.GetString() ?? "";
            }
            catch { }
            return "";
        }

        private static byte[] ToNullUtf8(string s)
        {
            byte[] utf = Encoding.UTF8.GetBytes(s ?? "");
            byte[] res = new byte[utf.Length + 1];
            Buffer.BlockCopy(utf, 0, res, 0, utf.Length);
            return res;
        }

        private static string PtrToUtf8(IntPtr p)
        {
            if (p == IntPtr.Zero) return "";
            return Marshal.PtrToStringUTF8(p) ?? "";
        }
    }
}
