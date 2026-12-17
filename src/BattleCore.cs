using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using MelonLoader;

namespace FreestyleBattle
{
    public sealed class TierSpec
    {
        public int Level { get; }
        public int Rounds { get; }
        public int Lines { get; }
        public double Window { get; }
        public double Threshold { get; }
        public int MaxWins { get; }

        private TierSpec(int level, int rounds, int lines, double window, double threshold, int maxWins)
        {
            Level = level;
            Rounds = rounds;
            Lines = lines;
            Window = window;
            Threshold = threshold;
            MaxWins = maxWins;
        }

        public static readonly TierSpec One = new TierSpec(1, 1, 4, 1.00, 0.25, 5);
        public static readonly TierSpec Two = new TierSpec(2, 1, 6, 0.85, 0.40, 3);
        public static readonly TierSpec Three = new TierSpec(3, 2, 6, 0.75, 0.50, 3);
        public static readonly TierSpec Four = new TierSpec(4, 2, 8, 0.60, 0.60, 3);
        public static readonly TierSpec Five = new TierSpec(5, 3, 8, 0.50, 0.70, 1);

        public static TierSpec Of(int level)
        {
            return Math.Clamp(level, 1, 5) switch
            {
                1 => One,
                2 => Two,
                3 => Three,
                4 => Four,
                _ => Five
            };
        }

        public static int MaxWinsForTier(int level) => Of(level).MaxWins;

        public static string TierTitle(int level, string lang)
        {
            bool ru = Cfg.NormalizeLang(lang) == "ru";
            return Math.Clamp(level, 1, 5) switch
            {
                1 => ru ? "Мелочь" : "Small Fry",
                2 => ru ? "Шпана" : "Rookie",
                3 => ru ? "Середняк" : "Mid-Tier",
                4 => ru ? "Серьёзный" : "Heavy",
                _ => ru ? "Босс" : "Boss"
            };
        }

        // Maps SR2 slime species keys (normalized lower) + special flags
        private static readonly Dictionary<string, TierSpec> SpeciesTiers = new Dictionary<string, TierSpec>(StringComparer.OrdinalIgnoreCase)
        {
            // Tier 1 (friendly / starter slimes: 1r/4l/1.00/25%/5 wins)
            ["pink"] = One,
            ["cotton"] = One,
            ["tabby"] = One,
            ["phosphor"] = One,
            ["puddle"] = One,
            ["yolky"] = One,

            // Tier 2 (mid zone slimes: 1r/6l/0.85/40%/3 wins)
            ["rock"] = Two,
            ["honey"] = Two,
            ["angler"] = Two,
            ["batty"] = Two,
            ["flutter"] = Two,
            ["fire"] = Two,
            ["rad"] = Two,

            // Tier 3 (tricky / rare / elemental slimes: 2r/6l/0.75/50%/3 wins)
            ["boom"] = Three,
            ["crystal"] = Three,
            ["hunter"] = Three,
            ["ringtail"] = Three,
            ["twin"] = Three,
            ["sloomber"] = Three,
            ["quantum"] = Three,
            ["mosaic"] = Three,
            ["tsundere"] = Three,

            // Tier 4 (hazardous / labyrinth / elite slimes: 2r/8l/0.60/60%/3 wins)
            ["saber"] = Four,
            ["dervish"] = Four,
            ["tangle"] = Four,
            ["shadow"] = Four,
            ["quicksilver"] = Four,
            ["glitch"] = Four,
            ["gold"] = Four,
            ["lucky"] = Four,

            // Tier 5 (Bosses: 3r/8l/0.50/70%/1 win)
            ["tarr"] = Five,
            ["gordo"] = Five
        };

        public static int Stage(int wins, int maxWins)
        {
            if (wins <= 0) return 0;
            return (2 * wins >= Math.Max(1, maxWins)) ? 2 : 1;
        }

        public static TierSpec ForSlime(string speciesKey, bool isLargo, bool isFeral, bool isTarr, bool isGordo)
        {
            if (isGordo || isTarr) return Five;
            string norm = NormalizeSpecies(speciesKey);
            if (SpeciesTiers.TryGetValue(norm, out var spec))
            {
                if (isFeral && spec.Level < 4) return Of(Math.Max(3, spec.Level + 1));
                if (isLargo && spec.Level < 2) return Two;
                return spec;
            }
            if (isFeral) return Three;
            return isLargo ? Two : One;
        }

        private static string NormalizeSpecies(string speciesKey)
        {
            if (string.IsNullOrWhiteSpace(speciesKey)) return "";
            string s = speciesKey.Trim().ToLowerInvariant();
            if (s.EndsWith("slime", StringComparison.Ordinal) && s.Length > 5)
                s = s.Substring(0, s.Length - 5);
            if (s.EndsWith("gordo", StringComparison.Ordinal) && s.Length > 5)
                return "gordo";
            if (s.Contains("tarr"))
                return "tarr";
            return s.Trim();
        }
    }

    public sealed class BeatInfo
    {
        public string Id { get; set; } = "";
        public string File { get; set; } = "";
        public string Title { get; set; } = "";
        public double Bpm { get; set; } = 85.0;
        public double FirstBeat { get; set; } = 0.02;
        public int Bars { get; set; } = 32;
        public int BeatsPerLine { get; set; } = 4;
        public int Tier { get; set; } = 1;

        public double BeatSeconds => 60.0 / Math.Max(40.0, Bpm);
        public double BeatAt(double seconds) => (seconds - FirstBeat) * Bpm / 60.0;
        public double SecondsAt(double beat) => FirstBeat + beat * 60.0 / Bpm;
    }

    public static class BeatCatalog
    {
        private static readonly List<BeatInfo> Beats = new List<BeatInfo>();
        private static bool _loaded;
        private static string _lastBeatId = "";
        private static readonly Random Rng = new Random();

        private sealed class BeatsRoot
        {
            public List<BeatJson> beats { get; set; }
        }

        private sealed class BeatJson
        {
            public string id { get; set; }
            public string file { get; set; }
            public string title { get; set; }
            public double bpm { get; set; }
            public double firstBeat { get; set; }
            public int bars { get; set; }
            public int beatsPerLine { get; set; }
            public int tier { get; set; }
        }

        public static void EnsureLoaded()
        {
            if (_loaded) return;
            _loaded = true;
            Beats.Clear();
            string path = Path.Combine(Cfg.BeatsDir, "beats.json");
            try
            {
                if (!File.Exists(path))
                {
                    MelonLogger.Warning("[FreestyleBattle] beats.json not found at " + path);
                    return;
                }
                string json = File.ReadAllText(path, Encoding.UTF8);
                var root = JsonSerializer.Deserialize<BeatsRoot>(json);
                if (root?.beats != null)
                {
                    foreach (var b in root.beats)
                    {
                        if (string.IsNullOrWhiteSpace(b.id) || string.IsNullOrWhiteSpace(b.file)) continue;
                        Beats.Add(new BeatInfo
                        {
                            Id = b.id.Trim(),
                            File = b.file.Trim(),
                            Title = string.IsNullOrWhiteSpace(b.title) ? b.id : b.title.Trim(),
                            Bpm = b.bpm > 20 ? b.bpm : 85.0,
                            FirstBeat = b.firstBeat,
                            Bars = b.bars > 0 ? b.bars : 32,
                            BeatsPerLine = b.beatsPerLine > 0 ? b.beatsPerLine : 4,
                            Tier = Math.Clamp(b.tier, 1, 5)
                        });
                    }
                }
                MelonLogger.Msg($"[FreestyleBattle] Loaded {Beats.Count} beats from beats.json");
            }
            catch (Exception e)
            {
                MelonLogger.Warning("[FreestyleBattle] BeatCatalog load error: " + e.Message);
            }
        }

        public static IReadOnlyList<BeatInfo> All
        {
            get { EnsureLoaded(); return Beats; }
        }

        public static BeatInfo Find(string id)
        {
            EnsureLoaded();
            foreach (var b in Beats)
                if (string.Equals(b.Id, id, StringComparison.OrdinalIgnoreCase))
                    return b;
            return null;
        }

        public static BeatInfo PickForTier(int tier)
        {
            EnsureLoaded();
            if (Beats.Count == 0) return null;

            int t = Math.Clamp(tier, 1, 5);
            var pool = new List<BeatInfo>();
            foreach (var b in Beats)
            {
                if (b.Tier == t && !string.Equals(b.Id, _lastBeatId, StringComparison.OrdinalIgnoreCase))
                    pool.Add(b);
            }
            if (pool.Count == 0)
            {
                foreach (var b in Beats)
                {
                    if (Math.Abs(b.Tier - t) <= 1 && !string.Equals(b.Id, _lastBeatId, StringComparison.OrdinalIgnoreCase))
                        pool.Add(b);
                }
            }
            if (pool.Count == 0) pool.AddRange(Beats);

            var picked = pool[Rng.Next(pool.Count)];
            _lastBeatId = picked.Id;
            return picked;
        }
    }

    public static class RhymeBank
    {
        public const int BlockSize = 4;
        private const double RareWordChance = 0.15;

        private sealed class Group
        {
            public int Level; // 1..3 matching ru.txt / en.txt difficulty levels
            public bool IsRareGroup;
            public string Key = "";
            public List<string> AllWords = new List<string>();
            public List<string> CleanWords = new List<string>();
            public HashSet<string> RareWords = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            public List<string> GetWords(bool mat, bool easy)
            {
                var src = mat ? AllWords : CleanWords;
                if (!easy) return src;
                if (IsRareGroup) return EmptyList;
                var list = new List<string>(src.Count);
                for (int i = 0; i < src.Count; i++)
                {
                    if (!RareWords.Contains(src[i]))
                        list.Add(src[i]);
                }
                return list;
            }

            public List<string> OrderedWords(bool mat, bool easy, Random rng)
            {
                var src = GetWords(mat, easy);
                if (src.Count == 0) return EmptyList;
                var common = new List<string>(src.Count);
                var rare = new List<string>();
                for (int i = 0; i < src.Count; i++)
                {
                    if (!easy && RareWords.Contains(src[i]))
                        rare.Add(src[i]);
                    else
                        common.Add(src[i]);
                }
                Shuffle(common, rng);
                Shuffle(rare, rng);
                if (rare.Count > 0 && rng.NextDouble() < RareWordChance)
                {
                    // Mix one rare word into the early slots for spicy variety
                    int pos = Math.Min(common.Count, rng.Next(Math.Min(BlockSize, common.Count + 1)));
                    common.Insert(pos, rare[0]);
                    for (int i = 1; i < rare.Count; i++) common.Add(rare[i]);
                }
                else
                {
                    common.AddRange(rare);
                }
                return common;
            }
        }

        private static readonly List<string> EmptyList = new List<string>(0);
        private static readonly Dictionary<string, List<Group>> ByLang = new Dictionary<string, List<Group>>(StringComparer.OrdinalIgnoreCase);
        private static readonly Random Rng = new Random();

        private static readonly List<List<string>> FallbackRu = new List<List<string>>
        {
            new List<string> { "слайм", "лайм", "прайм", "тайм" },
            new List<string> { "бит", "хит", "щит", "горит" },
            new List<string> { "плорт", "спорт", "порт", "торт" },
            new List<string> { "домой", "герой", "порой", "живой" },
            new List<string> { "урок", "кусок", "песок", "звонок" },
            new List<string> { "алмаз", "приказ", "сейчас", "глаз" }
        };

        private static readonly List<List<string>> FallbackEn = new List<List<string>>
        {
            new List<string> { "slime", "rhyme", "time", "prime" },
            new List<string> { "beat", "heat", "seat", "sweet" },
            new List<string> { "plort", "court", "sport", "short" },
            new List<string> { "flow", "glow", "show", "snow" },
            new List<string> { "night", "light", "bright", "flight" },
            new List<string> { "star", "far", "bar", "jar" }
        };

        public static string Norm(string word)
        {
            if (string.IsNullOrWhiteSpace(word)) return "";
            string s = word.Trim().ToLowerInvariant().Replace('ё', 'е');
            var sb = new StringBuilder(s.Length);
            foreach (char c in s)
            {
                if (char.IsLetterOrDigit(c) || c == '-')
                    sb.Append(c);
            }
            return sb.ToString();
        }

        private static void Shuffle<T>(List<T> list, Random rng)
        {
            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = rng.Next(i + 1);
                (list[i], list[j]) = (list[j], list[i]);
            }
        }

        private static List<Group> GetGroups(string lang)
        {
            string l = Cfg.NormalizeLang(lang);
            if (ByLang.TryGetValue(l, out var cached)) return cached;

            var list = LoadGroupsFile(Path.Combine(Cfg.RhymesDir, l + ".txt"));
            if (list.Count == 0 && l != "ru")
                list = LoadGroupsFile(Path.Combine(Cfg.RhymesDir, "ru.txt"));

            ByLang[l] = list;
            return list;
        }

        private static List<Group> LoadGroupsFile(string path)
        {
            var list = new List<Group>();
            try
            {
                if (!File.Exists(path)) return list;
                foreach (string raw in File.ReadLines(path, Encoding.UTF8))
                {
                    var g = ParseGroup(raw);
                    if (g != null) list.Add(g);
                }
            }
            catch (Exception e)
            {
                MelonLogger.Warning("[FreestyleBattle] RhymeBank load error: " + e.Message);
            }
            return list;
        }

        private static Group ParseGroup(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return null;
            string line = raw.Trim();
            if (line.Length == 0 || line.StartsWith("#", StringComparison.Ordinal)) return null;
            int bar = line.IndexOf('|');
            if (bar < 0) return null;

            string prefix = line.Substring(0, bar).Trim();
            bool isRareGroup = prefix.EndsWith("~", StringComparison.Ordinal);
            if (isRareGroup) prefix = prefix.Substring(0, prefix.Length - 1).Trim();
            if (!int.TryParse(prefix, out int level)) return null;
            level = Math.Clamp(level, 1, 3);

            string rest = line.Substring(bar + 1).Trim();
            if (string.IsNullOrEmpty(rest)) return null;

            var g = new Group { Level = level, IsRareGroup = isRareGroup };
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (string token in rest.Split((char[])null, StringSplitOptions.RemoveEmptyEntries))
            {
                string w = token.Trim();
                bool isMat = false;
                bool isRareWord = false;
                while (w.EndsWith("*", StringComparison.Ordinal) || w.EndsWith("~", StringComparison.Ordinal))
                {
                    if (w.EndsWith("*", StringComparison.Ordinal)) isMat = true;
                    else isRareWord = true;
                    w = w.Substring(0, w.Length - 1);
                }
                w = w.Trim();
                if (w.Length < 2) continue;
                if (!seen.Add(w)) continue;

                g.AllWords.Add(w);
                if (!isMat) g.CleanWords.Add(w);
                if (isRareWord) g.RareWords.Add(w);
            }

            if (g.AllWords.Count < 2) return null;
            g.Key = Norm(g.CleanWords.Count > 0 ? g.CleanWords[0] : g.AllWords[0]);
            return g;
        }

        public static List<List<string>> ForRounds(string lang, int rounds, int linesPerRound, int tierLevel, bool easy, bool mat, List<string> recent)
        {
            return ForRounds(lang, rounds, linesPerRound, tierLevel, easy, mat, recent, 0);
        }

        public static List<List<string>> ForRounds(string lang, int rounds, int linesPerRound, int tierLevel, bool easy, bool mat, List<string> recent, int stage)
        {
            var groups = GetGroups(lang);
            int targetTier = easy ? 1 : Math.Clamp(tierLevel, 1, 5);
            var result = new List<List<string>>(rounds);

            if (groups.Count == 0)
            {
                var fb = Cfg.NormalizeLang(lang) == "en" ? FallbackEn : FallbackRu;
                for (int r = 0; r < rounds; r++)
                {
                    var row = new List<string>(linesPerRound);
                    while (row.Count < linesPerRound)
                    {
                        var blk = fb[(r + row.Count / BlockSize) % fb.Count];
                        int need = Math.Min(BlockSize, linesPerRound - row.Count);
                        for (int i = 0; i < need; i++)
                            row.Add(blk[i % blk.Count]);
                    }
                    result.Add(row);
                }
                return result;
            }

            // Bucket eligible groups into levels 0..2 (file levels 1..3)
            var buckets = new List<Group>[] { new List<Group>(), new List<Group>(), new List<Group>() };
            foreach (var g in groups)
            {
                var avail = g.GetWords(mat, easy);
                if (avail.Count >= 2)
                    buckets[Math.Clamp(g.Level - 1, 0, 2)].Add(g);
            }
            for (int i = 0; i < 3; i++) Shuffle(buckets[i], Rng);

            double[] weights = Weights(targetTier, stage);
            var levelOrder = new List<int> { 0, 1, 2 };
            levelOrder.Sort((a, b) => weights[b].CompareTo(weights[a]));

            var recentSet = new HashSet<string>(recent ?? EmptyList, StringComparer.OrdinalIgnoreCase);
            var usedGroups = new HashSet<Group>();
            var usedWords = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            for (int r = 0; r < rounds; r++)
            {
                var row = new List<string>(linesPerRound);
                while (row.Count < linesPerRound)
                {
                    int need = Math.Min(BlockSize, linesPerRound - row.Count);
                    int rolled = RollLevel(weights);

                    Group picked = TakeGroup(buckets[rolled], need, mat, easy, usedGroups, recentSet, usedWords);
                    if (picked == null)
                    {
                        foreach (int lvl in levelOrder)
                        {
                            if (weights[lvl] <= 0) continue;
                            picked = TakeGroup(buckets[lvl], need, mat, easy, usedGroups, recentSet, usedWords);
                            if (picked != null) break;
                        }
                    }
                    if (picked == null)
                    {
                        foreach (int lvl in levelOrder)
                        {
                            picked = TakeGroup(buckets[lvl], need, mat, easy, usedGroups, null, usedWords);
                            if (picked != null) break;
                        }
                    }
                    if (picked == null)
                    {
                        foreach (int lvl in levelOrder)
                        {
                            picked = TakeGroup(buckets[lvl], 2, mat, easy, null, null, null);
                            if (picked != null) break;
                        }
                    }

                    if (picked == null)
                    {
                        var fb = Cfg.NormalizeLang(lang) == "en" ? FallbackEn : FallbackRu;
                        var blk = fb[Rng.Next(fb.Count)];
                        for (int i = 0; i < need; i++) row.Add(blk[i % blk.Count]);
                        continue;
                    }

                    usedGroups.Add(picked);
                    var ordered = picked.OrderedWords(mat, easy, Rng);
                    var fresh = new List<string>(ordered.Count);
                    foreach (var w in ordered)
                        if (!usedWords.Contains(Norm(w))) fresh.Add(w);
                    if (fresh.Count < need) fresh = ordered;

                    for (int i = 0; i < need; i++)
                    {
                        string w = fresh[i % fresh.Count];
                        usedWords.Add(Norm(w));
                        row.Add(w);
                    }
                }
                result.Add(row);
            }

            return result;
        }

        private static double[] Weights(int tier, int stage)
        {
            int s = Math.Clamp(stage, 0, 2);
            return tier switch
            {
                1 => new[] { 1.0 - 0.1 * s, 0.1 * s, 0.0 },
                2 => new[] { 0.5 - 0.1 * s, 0.5 + 0.1 * s, 0.0 },
                3 => new[] { 0.25, 0.75 - 0.05 * s, 0.05 * s },
                4 => new[] { 0.0, 0.85 - 0.05 * s, 0.15 + 0.05 * s },
                _ => new[] { 0.0, 0.75 - 0.05 * s, 0.25 + 0.05 * s }
            };
        }

        private static int RollLevel(double[] w)
        {
            double total = w[0] + w[1] + w[2];
            double roll = Rng.NextDouble() * total;
            for (int i = 0; i < 2; i++)
            {
                if (roll < w[i]) return i;
                roll -= w[i];
            }
            return 2;
        }

        private static Group TakeGroup(List<Group> bucket, int need, bool mat, bool easy, HashSet<Group> usedGroups, HashSet<string> recentWords, HashSet<string> usedWords)
        {
            Group fallback = null;
            for (int i = 0; i < bucket.Count; i++)
            {
                var g = bucket[i];
                if (usedGroups != null && usedGroups.Contains(g)) continue;
                var words = g.GetWords(mat, easy);
                if (words.Count < need) continue;

                int freshCount = 0;
                bool touchesRecent = false;
                for (int j = 0; j < words.Count; j++)
                {
                    string n = Norm(words[j]);
                    if (recentWords != null && recentWords.Contains(n)) touchesRecent = true;
                    if (usedWords == null || !usedWords.Contains(n)) freshCount++;
                }

                if (freshCount < need) continue;
                if (!touchesRecent) return g;
                if (fallback == null) fallback = g;
            }
            return recentWords == null ? fallback : null;
        }
    }

    public enum Grade
    {
        None,
        Perfect, // COLD
        Good,    // ХОЛОДНО
        Ok,      // ПРОХЛАДНО
        Miss     // МИМО
    }

    public sealed class RoundLine
    {
        public string Word { get; }
        public string NormWord { get; }
        public double StartBeat { get; }
        public double TargetBeat { get; }
        public Grade Grade { get; set; } = Grade.None;
        public double DeltaMs { get; set; } // negative = early, positive = late
        public bool Voiced { get; set; }
        public int VoiceTicks { get; set; }
        public int TotalTicks { get; set; }
        public List<string> Heard { get; } = new List<string>();

        public RoundLine(string word, double startBeat, double targetBeat)
        {
            Word = word;
            NormWord = RhymeBank.Norm(word);
            StartBeat = startBeat;
            TargetBeat = targetBeat;
        }

        public float VoiceRatio => TotalTicks > 0 ? (float)VoiceTicks / TotalTicks : (Voiced ? 1f : 0f);
    }

    public sealed class RoundTracker
    {
        public const double RecognitionGraceBeats = 1.2;
        public const int ChillFrom = -35;
        public const float ColdFinaleThreshold = 0.90f;
        public const float AbsoluteZeroThreshold = 0.98f;

        public BeatInfo Beat { get; }
        public double WindowBeats { get; }
        public List<RoundLine> Lines { get; } = new List<RoundLine>();

        public RoundTracker(BeatInfo beat, double windowBeats)
        {
            Beat = beat;
            WindowBeats = Math.Max(0.25, windowBeats);
        }

        public RoundLine Add(string word, double startBeat)
        {
            var line = new RoundLine(word, startBeat, startBeat + Beat.BeatsPerLine - 1.0);
            Lines.Add(line);
            return line;
        }

        public double EndBeat => Lines.Count == 0 ? 0.0 : Lines[Lines.Count - 1].StartBeat + Beat.BeatsPerLine;

        public bool Done
        {
            get
            {
                foreach (var l in Lines)
                    if (l.Grade == Grade.None) return false;
                return Lines.Count > 0;
            }
        }

        public List<string> Vocabulary()
        {
            var vocab = new List<string>(Lines.Count);
            foreach (var l in Lines)
                if (!vocab.Contains(l.Word)) vocab.Add(l.Word);
            return vocab;
        }

        public int LineAt(double beat)
        {
            for (int i = 0; i < Lines.Count; i++)
            {
                double s = Lines[i].StartBeat;
                double e = s + Beat.BeatsPerLine;
                if (beat >= s - 0.5 && beat < e + RecognitionGraceBeats)
                {
                    if (Lines[i].Grade == Grade.None) return i;
                }
            }
            for (int i = 0; i < Lines.Count; i++)
            {
                double s = Lines[i].StartBeat;
                double e = s + Beat.BeatsPerLine;
                if (beat >= s && beat < e) return i;
            }
            return -1;
        }

        public RoundLine OnWord(string spokenWord, double beat)
        {
            string norm = RhymeBank.Norm(spokenWord);
            if (string.IsNullOrEmpty(norm)) return null;

            int curIdx = LineAt(beat);
            if (curIdx >= 0 && curIdx < Lines.Count)
            {
                var heard = Lines[curIdx].Heard;
                if (heard.Count == 0 || !string.Equals(heard[heard.Count - 1], norm, StringComparison.Ordinal))
                    heard.Add(norm);
            }

            RoundLine best = null;
            double bestAbsBeatDist = double.MaxValue;

            foreach (var l in Lines)
            {
                if (l.Grade != Grade.None) continue;
                if (!WordMatches(l.NormWord, norm)) continue;

                double dist = Math.Abs(beat - l.TargetBeat);
                if (dist <= WindowBeats + RecognitionGraceBeats && dist < bestAbsBeatDist)
                {
                    bestAbsBeatDist = dist;
                    best = l;
                }
            }

            if (best == null) return null;

            double deltaMs = (beat - best.TargetBeat) * Beat.BeatSeconds * 1000.0;
            double windowMs = WindowBeats * Beat.BeatSeconds * 1000.0;
            double absMs = Math.Abs(deltaMs);

            double perfectMs = Math.Max(70.0, windowMs * 0.30);
            double goodMs = Math.Max(perfectMs, windowMs * 0.60);

            if (absMs <= perfectMs) best.Grade = Grade.Perfect;
            else if (absMs <= goodMs) best.Grade = Grade.Good;
            else if (absMs <= windowMs + RecognitionGraceBeats * Beat.BeatSeconds * 1000.0) best.Grade = Grade.Ok;
            else best.Grade = Grade.Miss;

            best.DeltaMs = deltaMs;
            CapByVoice(best);
            return best;
        }

        public static bool WordMatches(string targetNorm, string spokenNorm)
        {
            if (string.IsNullOrEmpty(targetNorm) || string.IsNullOrEmpty(spokenNorm)) return false;
            if (targetNorm == spokenNorm) return true;
            // Allow minor inflection / Vosk stem match on 5+ char words (different rhymes differ at start, not ending)
            if (targetNorm.Length >= 5 && spokenNorm.Length >= 5)
            {
                int minLen = Math.Min(targetNorm.Length, spokenNorm.Length);
                int maxLen = Math.Max(targetNorm.Length, spokenNorm.Length);
                if (maxLen - minLen <= 2)
                {
                    int prefix = minLen - 1;
                    if (prefix >= 4 && string.Compare(targetNorm, 0, spokenNorm, 0, prefix, StringComparison.Ordinal) == 0)
                        return true;
                }
            }
            return false;
        }

        public static void CapByVoice(RoundLine line)
        {
            if (line == null) return;
            if (line.TotalTicks >= 4 && line.VoiceRatio < 0.25f)
            {
                if (line.Grade == Grade.Perfect || line.Grade == Grade.Good)
                    line.Grade = Grade.Ok;
            }
        }

        public void OnVoiceSample(double beat, bool voiced)
        {
            for (int i = 0; i < Lines.Count; i++)
            {
                var l = Lines[i];
                if (beat >= l.StartBeat && beat < l.StartBeat + Beat.BeatsPerLine)
                {
                    l.TotalTicks++;
                    if (voiced)
                    {
                        l.VoiceTicks++;
                        l.Voiced = true;
                    }
                    break;
                }
            }
        }

        public void Expire(double beat) => Expire(beat, out _);

        public void Expire(double beat, out RoundLine latestMiss)
        {
            latestMiss = null;
            foreach (var l in Lines)
            {
                if (l.Grade == Grade.None && beat > l.TargetBeat + WindowBeats + RecognitionGraceBeats)
                {
                    l.Grade = Grade.Miss;
                    latestMiss = l;
                }
            }
        }

        public void MissRemaining()
        {
            foreach (var l in Lines)
                if (l.Grade == Grade.None) l.Grade = Grade.Miss;
        }

        public double Accuracy
        {
            get
            {
                if (Lines.Count == 0) return 0.0;
                double sum = 0.0;
                foreach (var l in Lines)
                {
                    sum += l.Grade switch
                    {
                        Grade.Perfect => 1.0,
                        Grade.Good => 0.8,
                        Grade.Ok => 0.5,
                        _ => 0.0
                    };
                }
                return sum / Lines.Count;
            }
        }

        public double GradedAccuracy
        {
            get
            {
                int graded = 0;
                double sum = 0.0;
                foreach (var l in Lines)
                {
                    if (l.Grade == Grade.None) continue;
                    graded++;
                    sum += l.Grade switch
                    {
                        Grade.Perfect => 1.0,
                        Grade.Good => 0.8,
                        Grade.Ok => 0.5,
                        _ => 0.0
                    };
                }
                return graded == 0 ? 0.5 : sum / graded;
            }
        }

        public int Score
        {
            get
            {
                int s = 0;
                int combo = 0;
                foreach (var l in Lines)
                {
                    int pts = l.Grade switch
                    {
                        Grade.Perfect => 300,
                        Grade.Good => 200,
                        Grade.Ok => 100,
                        _ => 0
                    };
                    if (pts > 0)
                    {
                        combo++;
                        s += pts * Math.Min(combo, 4) + (int)Math.Round(l.VoiceRatio * 100f);
                    }
                    else
                    {
                        combo = 0;
                    }
                }
                return s;
            }
        }

        public int CurrentCombo
        {
            get
            {
                int c = 0;
                foreach (var l in Lines)
                {
                    if (l.Grade == Grade.None) break;
                    if (l.Grade == Grade.Miss) c = 0;
                    else c++;
                }
                return c;
            }
        }

        public static int Degrees(double acc)
        {
            double a = Math.Clamp(acc, 0.0, 1.0);
            if (a >= AbsoluteZeroThreshold) return -273;
            if (a >= ColdFinaleThreshold)
            {
                double t = (a - ColdFinaleThreshold) / (AbsoluteZeroThreshold - ColdFinaleThreshold);
                return (int)Math.Round(-60.0 - t * 213.0);
            }
            return (int)Math.Round(30.0 - 90.0 * a);
        }

        public static int TempFromPct(int pct)
        {
            return Degrees(Math.Clamp(pct, 0, 100) / 100.0);
        }

        public static int MobDegrees(double threshold)
        {
            double t = Math.Clamp(threshold, 0.0, 1.0);
            return (int)Math.Round(30.0 - 90.0 * t);
        }

        public static string FormatTemp(int deg)
        {
            return deg > 0 ? $"+{deg}°" : $"{deg}°";
        }

        public static float Chill(double acc)
        {
            int deg = Degrees(acc);
            if (deg > ChillFrom) return 0f;
            float t = (ChillFrom - deg) / 100f;
            return Math.Clamp(t, 0f, 1f);
        }
    }

    public sealed class BattlePlan
    {
        public const int CountInBeats = 8;

        public int Id { get; set; }
        public string MobSpecies { get; set; } = "";
        public string MobName { get; set; } = "";
        public string MobAlias { get; set; } = "";
        public string MobLang { get; set; } = "";
        public string Intro { get; set; } = "";
        public int TierLevel { get; set; } = 1;
        public int Stage { get; set; } = 1;
        public int ChallengeCount { get; set; } = 1;
        public int ChallengeMax { get; set; } = 5;
        public bool IsLargo { get; set; }
        public bool IsFeral { get; set; }
        public bool IsTarr { get; set; }
        public bool IsGordo { get; set; }
        public BeatInfo Beat { get; set; }
        public double WindowBeats { get; set; }
        public double Threshold { get; set; }
        public List<List<string>> Verses { get; set; } = new List<List<string>>();
        public List<List<string>> Words { get; set; } = new List<List<string>>();
        public int Loyalty { get; set; }
        public string Lang { get; set; } = "ru";
        public string JudgeMode { get; set; } = "rhythm";
        public string WinLine { get; set; } = "";
        public string LoseLine { get; set; } = "";

        public int Rounds => Verses.Count;
        public int LinesPerRound => Words.Count > 0 ? Words[0].Count : 4;
        public int BeatsPerRoundBlock => LinesPerRound * (Beat != null ? Beat.BeatsPerLine : 4);

        public double RoundStartBeat(int roundIdx) => CountInBeats + roundIdx * (BeatsPerRoundBlock * 2);
        public double MobStartBeat(int roundIdx) => RoundStartBeat(roundIdx);
        public double PlayerStartBeat(int roundIdx) => RoundStartBeat(roundIdx) + BeatsPerRoundBlock;
        public double EndBeat => CountInBeats + Rounds * (BeatsPerRoundBlock * 2);
    }

    public static class LoyaltyMath
    {
        public static int ForMargin(int playerPct, int mobPct)
        {
            return ForMargin(playerPct, mobPct, 2);
        }

        public static int ForMargin(int playerPct, int mobPct, int tier)
        {
            int diff = playerPct - mobPct;
            int abs = Math.Abs(diff);
            if (abs <= 2) return 0;
            int t = Math.Clamp(tier, 1, 5);
            int mag = Math.Clamp(Math.Max(1, (abs * (3 + t) + 8) / 16), 1, 18);
            return diff > 0 ? mag : -mag;
        }

        public static float DamageFactor(int loyalty)
        {
            int clamped = Math.Clamp(loyalty, -100, 100);
            if (clamped < 0) return 1.0f + (-clamped) / 100.0f;
            return 1.0f - clamped / 250.0f;
        }

        public static string Band(int loyalty)
        {
            if (loyalty <= -60) return "bottom";
            if (loyalty <= -20) return "low";
            if (loyalty >= 60) return "top";
            if (loyalty >= 20) return "high";
            return "normal";
        }
    }
}
