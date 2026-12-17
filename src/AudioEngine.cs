using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using MelonLoader;
using UnityEngine;
using Object = UnityEngine.Object;

namespace FreestyleBattle
{
    public static class AudioEngine
    {
        private sealed class DecodedPcm
        {
            public float[] Samples;
            public int Channels;
            public int SampleRate;
            public string Error;
        }

        private sealed class PendingLoad
        {
            public string Key;
            public Task<DecodedPcm> Task;
            public Action<AudioClip> OnDone;
        }

        private static readonly Dictionary<string, AudioClip> ClipCache = new Dictionary<string, AudioClip>(StringComparer.OrdinalIgnoreCase);
        private static readonly List<string> LruOrder = new List<string>();
        private static readonly List<PendingLoad> Pending = new List<PendingLoad>();
        private static readonly HashSet<string> PinnedKeys = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "metronome_90", "metronome_140", "drumroll", "boom"
        };

        // Dynamic NVorbis reflection cache (loaded from UserData/FreestyleBattle/lib/NVorbis.dll)
        private static readonly object VorbisLock = new object();
        private static bool _vorbisInitDone;
        private static string _vorbisInitError = "";
        private static ConstructorInfo _vorbisCtorPath;
        private static PropertyInfo _vorbisPropChannels;
        private static PropertyInfo _vorbisPropSampleRate;
        private static PropertyInfo _vorbisPropTotalSamples;
        private static MethodInfo _vorbisMethodReadSamples;

        private static GameObject _hostGo;
        private static AudioSource _beatSource;
        private static AudioSource _sfxSource;
        private static AudioSource _drumSource;

        private static BeatInfo _currentBeat;
        private static AudioClip _currentBeatClip;
        private static double _loopAccumulatedSec;
        private static int _lastTimeSamples;
        private static double _beatClipLengthSec;
        private static double _beatStartDspTime;
        private static bool _wantDrumroll;
        private static double _fadeOutUntil;
        private static double _fadeOutDuration;
        private static float _fadeStartVol;
        private static bool _fadingOut;

        public static bool IsBeatPlaying
        {
            get
            {
                if (_beatSource == null) return false;
                try { return _beatSource.isPlaying && !_fadingOut; } catch { return false; }
            }
        }

        public static BeatInfo ActiveBeat => _currentBeat;

        public static double BeatPlaybackSeconds
        {
            get
            {
                if (_beatSource == null || _currentBeatClip == null) return 0.0;
                try
                {
                    if (!_beatSource.isPlaying && !_fadingOut && _beatStartDspTime > 0.0)
                        return Math.Max(0.0, AudioSettings.dspTime - _beatStartDspTime);

                    int freq = _currentBeatClip.frequency;
                    if (freq <= 0)
                        return _loopAccumulatedSec + _beatSource.time;

                    int curSamples = _beatSource.timeSamples;
                    if (curSamples + freq / 2 < _lastTimeSamples && _beatClipLengthSec > 0.5)
                        _loopAccumulatedSec += _beatClipLengthSec;
                    _lastTimeSamples = curSamples;
                    return _loopAccumulatedSec + (double)curSamples / freq;
                }
                catch { return 0.0; }
            }
        }

        public static double CurrentBeatPosition
        {
            get
            {
                if (_currentBeat == null) return 0.0;
                return _currentBeat.BeatAt(BeatPlaybackSeconds);
            }
        }

        public static void EnsureHost()
        {
            if (_hostGo != null) return;
            var old = GameObject.Find("FreestyleBattle_AudioHost");
            if (old != null) Object.Destroy(old);

            _hostGo = new GameObject("FreestyleBattle_AudioHost");
            Object.DontDestroyOnLoad(_hostGo);
            _hostGo.hideFlags = HideFlags.HideAndDontSave;

            _beatSource = _hostGo.AddComponent<AudioSource>();
            _beatSource.playOnAwake = false;
            _beatSource.spatialBlend = 0f;
            _beatSource.loop = false;
            _beatSource.ignoreListenerPause = true;

            _sfxSource = _hostGo.AddComponent<AudioSource>();
            _sfxSource.playOnAwake = false;
            _sfxSource.spatialBlend = 0f;
            _sfxSource.loop = false;
            _sfxSource.ignoreListenerPause = true;

            _drumSource = _hostGo.AddComponent<AudioSource>();
            _drumSource.playOnAwake = false;
            _drumSource.spatialBlend = 0f;
            _drumSource.loop = true;
            _drumSource.ignoreListenerPause = true;
        }

        public static void PreloadStaticSounds()
        {
            EnsureHost();
            LoadClipAsync("metronome_90", Path.Combine(Cfg.BeatsDir, "metronome_90.ogg"), null);
            LoadClipAsync("metronome_140", Path.Combine(Cfg.BeatsDir, "metronome_140.ogg"), null);
            LoadClipAsync("drumroll", Path.Combine(Cfg.SoundsDir, "drumroll.ogg"), null);
            LoadClipAsync("boom", Path.Combine(Cfg.SoundsDir, "boom.ogg"), null);
        }

        public static void LoadClipAsync(string key, string fullOrRelPath, Action<AudioClip> onDone)
        {
            if (string.IsNullOrWhiteSpace(key) || string.IsNullOrWhiteSpace(fullOrRelPath))
            {
                onDone?.Invoke(null);
                return;
            }

            if (ClipCache.TryGetValue(key, out var cached) && cached != null)
            {
                TouchLru(key);
                onDone?.Invoke(cached);
                return;
            }

            string abs = Path.GetFullPath(fullOrRelPath);
            if (!File.Exists(abs))
            {
                // Optional fallback if user placed a .wav with the same stem
                string wavAlt = Path.ChangeExtension(abs, ".wav");
                if (File.Exists(wavAlt))
                {
                    abs = wavAlt;
                }
                else
                {
                    MelonLogger.Warning("[FreestyleBattle] Audio file missing: " + abs);
                    onDone?.Invoke(null);
                    return;
                }
            }

            for (int i = 0; i < Pending.Count; i++)
            {
                if (string.Equals(Pending[i].Key, key, StringComparison.OrdinalIgnoreCase))
                {
                    if (onDone != null) Pending[i].OnDone += onDone;
                    return;
                }
            }

            string capturePath = abs;
            var task = Task.Run(() => DecodeFileToPcm(capturePath));
            Pending.Add(new PendingLoad { Key = key, Task = task, OnDone = onDone });
        }

        public static void PlayBeat(BeatInfo beat, AudioClip clip)
        {
            if (beat == null || clip == null) return;
            EnsureHost();
            _fadingOut = false;
            _currentBeat = beat;
            _currentBeatClip = clip;
            _loopAccumulatedSec = 0.0;
            _lastTimeSamples = 0;
            int freq = clip.frequency;
            _beatClipLengthSec = freq > 0 && clip.samples > 0 ? (double)clip.samples / freq : clip.length;
            _beatStartDspTime = AudioSettings.dspTime;
            _beatSource.Stop();
            _beatSource.clip = clip;
            _beatSource.loop = true;
            _beatSource.volume = Cfg.Current.BeatVolume;
            _beatSource.timeSamples = 0;
            _beatSource.Play();
        }

        public static void PlayMetronome(int bpm)
        {
            EnsureHost();
            string key = bpm >= 120 ? "metronome_140" : "metronome_90";
            string path = Path.Combine(Cfg.BeatsDir, key + ".ogg");
            var info = new BeatInfo
            {
                Id = key,
                File = key + ".ogg",
                Title = key,
                Bpm = bpm >= 120 ? 140.0 : 90.0,
                FirstBeat = 0.0,
                BeatsPerLine = 4,
                Bars = 8,
                Tier = 1
            };

            if (ClipCache.TryGetValue(key, out var clip) && clip != null)
            {
                PlayBeat(info, clip);
            }
            else
            {
                LoadClipAsync(key, path, loaded =>
                {
                    if (loaded != null) PlayBeat(info, loaded);
                });
            }
        }

        public static void FadeOutBeat(double seconds = 0.8)
        {
            if (_beatSource == null) return;
            try
            {
                if (!_beatSource.isPlaying)
                {
                    _currentBeat = null;
                    _currentBeatClip = null;
                    return;
                }
                _fadingOut = true;
                _fadeStartVol = _beatSource.volume;
                _fadeOutDuration = Math.Max(0.1, seconds);
                _fadeOutUntil = Time.unscaledTimeAsDouble + _fadeOutDuration;
            }
            catch { }
        }

        public static void StopBeatImmediate()
        {
            _fadingOut = false;
            _currentBeat = null;
            _currentBeatClip = null;
            _loopAccumulatedSec = 0.0;
            _lastTimeSamples = 0;
            _beatClipLengthSec = 0.0;
            _beatStartDspTime = 0.0;
            if (_beatSource != null)
            {
                try { _beatSource.Stop(); _beatSource.clip = null; } catch { }
            }
        }

        public static void PlayDrumroll(bool on)
        {
            EnsureHost();
            _wantDrumroll = on;
            if (_drumSource == null) return;
            try
            {
                if (!on)
                {
                    if (_drumSource.isPlaying) _drumSource.Stop();
                    return;
                }
                if (ClipCache.TryGetValue("drumroll", out var clip) && clip != null)
                {
                    _drumSource.clip = clip;
                    _drumSource.volume = Cfg.Current.SfxVolume * 0.7f;
                    _drumSource.loop = true;
                    if (!_drumSource.isPlaying) _drumSource.Play();
                }
                else
                {
                    LoadClipAsync("drumroll", Path.Combine(Cfg.SoundsDir, "drumroll.ogg"), loaded =>
                    {
                        if (loaded != null && _wantDrumroll && _drumSource != null)
                        {
                            try
                            {
                                _drumSource.clip = loaded;
                                _drumSource.volume = Cfg.Current.SfxVolume * 0.7f;
                                _drumSource.loop = true;
                                if (!_drumSource.isPlaying) _drumSource.Play();
                            }
                            catch { }
                        }
                    });
                }
            }
            catch { }
        }

        public static void PlayBoom(float volumeMul = 1f)
        {
            EnsureHost();
            if (_sfxSource == null) return;
            try
            {
                if (ClipCache.TryGetValue("boom", out var clip) && clip != null)
                {
                    _sfxSource.PlayOneShot(clip, Math.Clamp(Cfg.Current.SfxVolume * volumeMul, 0f, 1f));
                }
                else
                {
                    LoadClipAsync("boom", Path.Combine(Cfg.SoundsDir, "boom.ogg"), loaded =>
                    {
                        if (loaded != null && _sfxSource != null)
                        {
                            try { _sfxSource.PlayOneShot(loaded, Math.Clamp(Cfg.Current.SfxVolume * volumeMul, 0f, 1f)); } catch { }
                        }
                    });
                }
            }
            catch { }
        }

        public static void Tick()
        {
            for (int i = Pending.Count - 1; i >= 0; i--)
            {
                var p = Pending[i];
                if (!p.Task.IsCompleted) continue;

                AudioClip clip = null;
                try
                {
                    DecodedPcm pcm = p.Task.Status == TaskStatus.RanToCompletion ? p.Task.Result : null;
                    if (pcm != null && string.IsNullOrEmpty(pcm.Error) && pcm.Samples != null && pcm.Samples.Length > 0 && pcm.Channels > 0 && pcm.SampleRate > 0)
                    {
                        int frameCount = pcm.Samples.Length / pcm.Channels;
                        if (frameCount > 0)
                        {
                            clip = AudioClip.Create("fb_" + p.Key, frameCount, pcm.Channels, pcm.SampleRate, false);
                            clip.hideFlags = HideFlags.HideAndDontSave;
                            var arr = new Il2CppStructArray<float>(pcm.Samples);
                            clip.SetData(arr, 0);
                            ClipCache[p.Key] = clip;
                            TouchLru(p.Key);
                        }
                    }
                    else
                    {
                        string err = pcm != null && !string.IsNullOrEmpty(pcm.Error)
                            ? pcm.Error
                            : (p.Task.Exception != null ? p.Task.Exception.GetBaseException().Message : "empty pcm");
                        MelonLogger.Warning($"[FreestyleBattle] Audio decode error ({p.Key}): {err}");
                    }
                }
                catch (Exception e)
                {
                    MelonLogger.Warning($"[FreestyleBattle] Audio clip create ({p.Key}): {e.Message}");
                }
                finally
                {
                    Pending.RemoveAt(i);
                }

                try { p.OnDone?.Invoke(clip); } catch { }
            }

            if (_beatSource != null && _currentBeatClip != null && _beatSource.isPlaying)
            {
                try
                {
                    int freq = _currentBeatClip.frequency;
                    if (freq > 0)
                    {
                        int curSamples = _beatSource.timeSamples;
                        if (curSamples + freq / 2 < _lastTimeSamples && _beatClipLengthSec > 0.5)
                            _loopAccumulatedSec += _beatClipLengthSec;
                        _lastTimeSamples = curSamples;
                    }
                }
                catch { }
            }

            if (_fadingOut && _beatSource != null)
            {
                double rem = _fadeOutUntil - Time.unscaledTimeAsDouble;
                if (rem <= 0.0)
                {
                    StopBeatImmediate();
                }
                else
                {
                    float t = (float)(rem / _fadeOutDuration);
                    _beatSource.volume = _fadeStartVol * Math.Clamp(t, 0f, 1f);
                }
            }
            else if (_beatSource != null && _beatSource.isPlaying)
            {
                _beatSource.volume = Cfg.Current.BeatVolume;
            }
        }

        private static void TouchLru(string key)
        {
            if (PinnedKeys.Contains(key)) return;
            LruOrder.RemoveAll(k => string.Equals(k, key, StringComparison.OrdinalIgnoreCase));
            LruOrder.Add(key);
            while (LruOrder.Count > 5)
            {
                string oldest = LruOrder[0];
                LruOrder.RemoveAt(0);
                if (ClipCache.TryGetValue(oldest, out var oldClip))
                {
                    ClipCache.Remove(oldest);
                    if (oldClip != null && oldClip != _currentBeatClip)
                    {
                        try { Object.Destroy(oldClip); } catch { }
                    }
                }
            }
        }

        private static DecodedPcm DecodeFileToPcm(string absPath)
        {
            try
            {
                string ext = Path.GetExtension(absPath)?.ToLowerInvariant() ?? "";
                if (ext == ".wav")
                    return DecodeWav(absPath);
                return DecodeOggVorbis(absPath);
            }
            catch (Exception e)
            {
                return new DecodedPcm { Error = e.Message };
            }
        }

        private static bool EnsureNVorbisLoaded()
        {
            lock (VorbisLock)
            {
                if (_vorbisInitDone)
                    return _vorbisCtorPath != null;

                _vorbisInitDone = true;
                try
                {
                    Assembly asm = null;
                    foreach (var loaded in AppDomain.CurrentDomain.GetAssemblies())
                    {
                        if (string.Equals(loaded.GetName().Name, "NVorbis", StringComparison.OrdinalIgnoreCase))
                        {
                            asm = loaded;
                            break;
                        }
                    }

                    if (asm == null)
                    {
                        string[] candidates =
                        {
                            Path.GetFullPath(Path.Combine(Cfg.UserDataDir, "lib", "NVorbis.dll")),
                            Path.GetFullPath(Path.Combine(Cfg.VoskNativesDir, "NVorbis.dll")),
                            Path.GetFullPath(Path.Combine("UserLibs", "NVorbis.dll")),
                            Path.GetFullPath(Path.Combine("Mods", "NVorbis.dll"))
                        };

                        string foundPath = null;
                        for (int i = 0; i < candidates.Length; i++)
                        {
                            if (File.Exists(candidates[i]))
                            {
                                foundPath = candidates[i];
                                break;
                            }
                        }

                        if (foundPath == null)
                        {
                            _vorbisInitError = "NVorbis.dll not found in UserData/FreestyleBattle/lib/";
                            return false;
                        }

                        asm = Assembly.LoadFrom(foundPath);
                    }

                    var readerType = asm.GetType("NVorbis.VorbisReader", throwOnError: true);
                    _vorbisCtorPath = readerType.GetConstructor(new[] { typeof(string) });
                    _vorbisPropChannels = readerType.GetProperty("Channels");
                    _vorbisPropSampleRate = readerType.GetProperty("SampleRate");
                    _vorbisPropTotalSamples = readerType.GetProperty("TotalSamples");
                    _vorbisMethodReadSamples = readerType.GetMethod("ReadSamples", new[] { typeof(float[]), typeof(int), typeof(int) });

                    if (_vorbisCtorPath == null || _vorbisPropChannels == null || _vorbisPropSampleRate == null || _vorbisMethodReadSamples == null)
                    {
                        _vorbisCtorPath = null;
                        _vorbisInitError = "NVorbis.VorbisReader API mismatch";
                        return false;
                    }

                    return true;
                }
                catch (Exception e)
                {
                    _vorbisCtorPath = null;
                    _vorbisInitError = e.Message;
                    return false;
                }
            }
        }

        private static DecodedPcm DecodeOggVorbis(string absPath)
        {
            if (!EnsureNVorbisLoaded())
                return new DecodedPcm { Error = _vorbisInitError };

            object reader = null;
            try
            {
                reader = _vorbisCtorPath.Invoke(new object[] { absPath });
                int channels = (int)_vorbisPropChannels.GetValue(reader);
                int sampleRate = (int)_vorbisPropSampleRate.GetValue(reader);
                long totalFrames = _vorbisPropTotalSamples != null ? (long)_vorbisPropTotalSamples.GetValue(reader) : 0L;

                if (channels <= 0 || sampleRate <= 0)
                    return new DecodedPcm { Error = $"Invalid OGG stream ({channels}ch, {sampleRate}Hz)" };

                const int chunkSize = 65536;
                var readArgs = new object[] { null, 0, 0 };

                if (totalFrames > 0 && totalFrames * channels <= 48_000_000)
                {
                    int cap = (int)(totalFrames * channels) + channels * 2048;
                    float[] buf = new float[cap];
                    int offset = 0;
                    while (true)
                    {
                        if (offset + chunkSize > buf.Length)
                            Array.Resize(ref buf, Math.Max(buf.Length * 2, offset + chunkSize));

                        int toRead = Math.Min(chunkSize, buf.Length - offset);
                        readArgs[0] = buf;
                        readArgs[1] = offset;
                        readArgs[2] = toRead;
                        int n = (int)_vorbisMethodReadSamples.Invoke(reader, readArgs);
                        if (n <= 0) break;
                        offset += n;
                    }

                    offset -= offset % channels;
                    if (offset != buf.Length)
                        Array.Resize(ref buf, offset);

                    return new DecodedPcm { Samples = buf, Channels = channels, SampleRate = sampleRate };
                }
                else
                {
                    var chunks = new List<float[]>();
                    int totalFloats = 0;
                    while (true)
                    {
                        float[] tmp = new float[chunkSize];
                        readArgs[0] = tmp;
                        readArgs[1] = 0;
                        readArgs[2] = chunkSize;
                        int n = (int)_vorbisMethodReadSamples.Invoke(reader, readArgs);
                        if (n <= 0) break;
                        if (n < tmp.Length) Array.Resize(ref tmp, n);
                        chunks.Add(tmp);
                        totalFloats += n;
                    }

                    totalFloats -= totalFloats % channels;
                    float[] all = new float[totalFloats];
                    int pos = 0;
                    for (int i = 0; i < chunks.Count && pos < totalFloats; i++)
                    {
                        int copy = Math.Min(chunks[i].Length, totalFloats - pos);
                        Buffer.BlockCopy(chunks[i], 0, all, pos * sizeof(float), copy * sizeof(float));
                        pos += copy;
                    }
                    return new DecodedPcm { Samples = all, Channels = channels, SampleRate = sampleRate };
                }
            }
            catch (TargetInvocationException tie)
            {
                return new DecodedPcm { Error = tie.InnerException != null ? tie.InnerException.Message : tie.Message };
            }
            catch (Exception e)
            {
                return new DecodedPcm { Error = e.Message };
            }
            finally
            {
                if (reader is IDisposable disp)
                {
                    try { disp.Dispose(); } catch { }
                }
            }
        }

        private static DecodedPcm DecodeWav(string absPath)
        {
            byte[] bytes = File.ReadAllBytes(absPath);
            if (bytes.Length < 44) return new DecodedPcm { Error = "WAV too small" };
            if (Encoding.ASCII.GetString(bytes, 0, 4) != "RIFF" || Encoding.ASCII.GetString(bytes, 8, 4) != "WAVE")
                return new DecodedPcm { Error = "Invalid WAV header" };

            int pos = 12;
            int audioFormat = 1;
            int channels = 0;
            int sampleRate = 0;
            int bitsPerSample = 16;
            int dataOffset = -1;
            int dataSize = 0;

            while (pos + 8 <= bytes.Length)
            {
                string id = Encoding.ASCII.GetString(bytes, pos, 4);
                int size = BitConverter.ToInt32(bytes, pos + 4);
                pos += 8;
                if (size < 0 || pos + size > bytes.Length) size = Math.Max(0, bytes.Length - pos);

                if (id == "fmt " && size >= 16)
                {
                    audioFormat = BitConverter.ToInt16(bytes, pos);
                    channels = BitConverter.ToInt16(bytes, pos + 2);
                    sampleRate = BitConverter.ToInt32(bytes, pos + 4);
                    bitsPerSample = BitConverter.ToInt16(bytes, pos + 14);
                }
                else if (id == "data")
                {
                    dataOffset = pos;
                    dataSize = size;
                    break;
                }

                pos += size + (size & 1);
            }

            if (dataOffset < 0 || channels <= 0 || sampleRate <= 0)
                return new DecodedPcm { Error = "Incomplete WAV chunks" };

            int bytesPerSample = bitsPerSample / 8;
            if (bytesPerSample <= 0) return new DecodedPcm { Error = "Unsupported WAV bit depth" };

            int totalSamples = dataSize / bytesPerSample;
            totalSamples -= totalSamples % channels;
            float[] samples = new float[totalSamples];

            if (audioFormat == 3 && bitsPerSample == 32)
            {
                for (int i = 0; i < totalSamples; i++)
                    samples[i] = BitConverter.ToSingle(bytes, dataOffset + i * 4);
            }
            else if (bitsPerSample == 16)
            {
                for (int i = 0; i < totalSamples; i++)
                    samples[i] = BitConverter.ToInt16(bytes, dataOffset + i * 2) / 32768f;
            }
            else if (bitsPerSample == 24)
            {
                for (int i = 0; i < totalSamples; i++)
                {
                    int o = dataOffset + i * 3;
                    int v = bytes[o] | (bytes[o + 1] << 8) | ((sbyte)bytes[o + 2] << 16);
                    samples[i] = v / 8388608f;
                }
            }
            else if (bitsPerSample == 32)
            {
                for (int i = 0; i < totalSamples; i++)
                    samples[i] = BitConverter.ToInt32(bytes, dataOffset + i * 4) / 2147483648f;
            }
            else
            {
                return new DecodedPcm { Error = $"Unsupported WAV format {audioFormat}/{bitsPerSample}bit" };
            }

            return new DecodedPcm { Samples = samples, Channels = channels, SampleRate = sampleRate };
        }
    }
}
