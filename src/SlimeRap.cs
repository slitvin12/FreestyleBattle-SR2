using System;
using System.Collections.Generic;
using Il2Cpp;
using UnityEngine;
using Object = UnityEngine.Object;

namespace FreestyleBattle
{
    public static class SlimeRap
    {
        private const string VowelsRu = "аеёиоуыэюя";
        private const string VowelsEn = "aeiouy";
        private static readonly float[] Melody = { 1.00f, 1.06f, 0.94f, 1.12f, 0.98f, 1.08f, 0.90f, 1.15f };

        private sealed class Note
        {
            public float BeatOffset;
            public float Pitch;
            public float Duration;
            public bool Stressed;
            public bool Fired;
        }

        private static GameObject _rapGo;
        private static AudioSource _rapSrc;
        private static AudioClip _fallbackClip;
        private static readonly List<AudioClip> _activeClips = new List<AudioClip>();
        private static readonly List<Note> _notes = new List<Note>();
        private static int _lineSeed;
        private static int _noteCounter;

        public static event Action<bool> OnSyllableBeat;

        public static void PrepareOpponent(GameObject mobGo)
        {
            _activeClips.Clear();
            _noteCounter = 0;
            EnsureAudioSource();

            if (mobGo != null)
            {
                try
                {
                    var sa = mobGo.GetComponent<SlimeAudio>();
                    if (sa == null) sa = mobGo.GetComponentInChildren<SlimeAudio>();
                    if (sa != null && sa.SlimeSounds != null)
                    {
                        TryAddCue(sa.SlimeSounds.VoiceFunClipDefinition);
                        TryAddCue(sa.SlimeSounds.VoiceJumpClipDefinition);
                        TryAddCue(sa.SlimeSounds.VoiceHopClipDefinition);
                        TryAddCue(sa.SlimeSounds.VoiceAlarmClipDefinition);
                        TryAddCue(sa.SlimeSounds.VoiceAweClipDefinition);
                        TryAddCue(sa.SlimeSounds.VoiceRoarClipDefinition);
                    }
                }
                catch { }
            }

            if (_activeClips.Count == 0)
                _activeClips.Add(GetFallbackSlimePopClip());
        }

        public static void ScheduleLine(string lineText, int beatsPerLine)
        {
            _notes.Clear();
            _lineSeed++;
            if (string.IsNullOrWhiteSpace(lineText)) return;

            var words = lineText.Split(new[] { ' ', '\t', ',', '.', '!', '?', '—', '-', ':' }, StringSplitOptions.RemoveEmptyEntries);
            var sylCounts = new List<int>(words.Length);
            int totalSyl = 0;
            foreach (var w in words)
            {
                int c = Math.Max(1, CountSyllables(w));
                sylCounts.Add(c);
                totalSyl += c;
            }
            if (totalSyl <= 0) return;

            // Compress into 4..10 rhythmic rap hits across the bar
            int hits = Math.Clamp(totalSyl, 4, Math.Max(4, beatsPerLine * 2 + 2));
            float span = Math.Max(1.5f, beatsPerLine - 0.35f);
            float step = span / hits;

            for (int i = 0; i < hits; i++)
            {
                bool stressed = (i % 2 == 0) || i == hits - 1;
                float swing = (i % 2 == 1) ? 0.04f : 0f;
                float pitch = Melody[(i + _lineSeed) % Melody.Length] * (stressed ? 1.04f : 0.96f);
                _notes.Add(new Note
                {
                    BeatOffset = i * step + swing,
                    Pitch = Math.Clamp(pitch, 0.72f, 1.45f),
                    Duration = Math.Clamp(step * 0.72f, 0.09f, 0.24f),
                    Stressed = stressed,
                    Fired = false
                });
            }
        }

        public static void Tick(double beatIntoLine, Vector3 mobPos)
        {
            if (_notes.Count == 0) return;
            if (_rapGo == null || _rapSrc == null) EnsureAudioSource();
            if (_rapGo != null) _rapGo.transform.position = mobPos;

            for (int i = 0; i < _notes.Count; i++)
            {
                var n = _notes[i];
                if (n.Fired) continue;
                if (beatIntoLine >= n.BeatOffset)
                {
                    n.Fired = true;
                    PlayChop(n.Pitch, n.Stressed);
                    try { OnSyllableBeat?.Invoke(n.Stressed); } catch { }
                }
            }
        }

        public static void Stop()
        {
            _notes.Clear();
            if (_rapSrc != null)
            {
                try { _rapSrc.Stop(); } catch { }
            }
        }

        private static void PlayChop(float pitch, bool stressed)
        {
            if (_rapSrc == null) return;
            if (_activeClips.Count == 0) _activeClips.Add(GetFallbackSlimePopClip());
            if (_activeClips.Count == 0) return;

            int idx = (_lineSeed * 3 + _noteCounter++) % _activeClips.Count;
            var clip = _activeClips[idx];
            if (clip == null) clip = GetFallbackSlimePopClip();
            if (clip == null) return;

            try
            {
                _rapSrc.Stop();
                _rapSrc.clip = clip;
                _rapSrc.pitch = pitch;
                _rapSrc.volume = Cfg.Current.SlimeRapVolume * (stressed ? 1.0f : 0.78f);
                float maxStart = Math.Max(0f, clip.length - 0.14f);
                _rapSrc.time = maxStart > 0.02f ? (((_lineSeed + _noteCounter) * 0.055f) % maxStart) : 0f;
                _rapSrc.Play();
            }
            catch { }
        }

        private static void TryAddCue(Il2CppMonomiPark.SlimeRancher.Audio.AudioClipDefinition def)
        {
            if (def == null || def.AudioCue == null) return;
            try
            {
                int added = 0;
                var list = def.AudioCue.AudioClips;
                if (list != null)
                {
                    for (int i = 0; i < list.Count && added < 3; i++)
                    {
                        var item = list[i];
                        if (item != null && item.Clip != null)
                        {
                            _activeClips.Add(item.Clip);
                            added++;
                        }
                    }
                }
                if (added == 0)
                {
                    var data = def.AudioCue.GetNextClip(true);
                    if (data != null && data.Clip != null)
                        _activeClips.Add(data.Clip);
                }
            }
            catch { }
        }

        private static void EnsureAudioSource()
        {
            if (_rapGo != null) return;
            var old = GameObject.Find("FreestyleBattle_SlimeRapSrc");
            if (old != null) Object.Destroy(old);

            _rapGo = new GameObject("FreestyleBattle_SlimeRapSrc");
            Object.DontDestroyOnLoad(_rapGo);
            _rapGo.hideFlags = HideFlags.HideAndDontSave;

            _rapSrc = _rapGo.AddComponent<AudioSource>();
            _rapSrc.playOnAwake = false;
            _rapSrc.spatialBlend = 0.35f;
            _rapSrc.minDistance = 2f;
            _rapSrc.maxDistance = 30f;
            _rapSrc.ignoreListenerPause = true;
        }

        private static AudioClip GetFallbackSlimePopClip()
        {
            if (_fallbackClip != null) return _fallbackClip;
            const int sr = 22050;
            int len = (int)(sr * 0.16f);
            float[] pcm = new float[len];
            for (int i = 0; i < len; i++)
            {
                float t = (float)i / sr;
                float env = Mathf.Sin(Mathf.PI * (i / (float)len));
                float freq = Mathf.Lerp(420f, 760f, i / (float)len);
                pcm[i] = Mathf.Sin(2f * Mathf.PI * freq * t) * env * 0.45f;
            }
            _fallbackClip = AudioClip.Create("fb_slime_pop", len, 1, sr, false);
            _fallbackClip.hideFlags = HideFlags.HideAndDontSave;
            var arr = new Il2CppInterop.Runtime.InteropTypes.Arrays.Il2CppStructArray<float>(pcm);
            _fallbackClip.SetData(arr, 0);
            return _fallbackClip;
        }

        private static int CountSyllables(string word)
        {
            int count = 0;
            bool prevVowel = false;
            foreach (char raw in word.ToLowerInvariant())
            {
                bool v = VowelsRu.IndexOf(raw) >= 0 || VowelsEn.IndexOf(raw) >= 0;
                if (v) count++;
                prevVowel = v;
            }
            return count;
        }
    }
}
