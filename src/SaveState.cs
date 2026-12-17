using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;
using Il2Cpp;
using Il2CppMonomiPark.SlimeRancher;
using MelonLoader;

namespace FreestyleBattle
{
    public static class SaveState
    {
        public sealed class BattleRecord
        {
            public long TimestampUnix { get; set; }
            public string MobSpecies { get; set; } = "";
            public string MobName { get; set; } = "";
            public string MobAlias { get; set; } = "";
            public int Tier { get; set; } = 1;
            public string BeatTitle { get; set; } = "";
            public int PlayerPct { get; set; }
            public int ThresholdPct { get; set; }
            public int RhythmPct { get; set; }
            public string Outcome { get; set; } = "WIN"; // WIN | LOSE | DRAW | NOCONTEST
            public string JudgeKind { get; set; } = "РИТМ";
            public string JudgeComment { get; set; } = "";
            public string BestLine { get; set; } = "";
            public int Coherence { get; set; }
            public int MobRoast { get; set; }
            public int MobScore { get; set; }
            public int PlayerScore { get; set; }
            public List<string> PlayerLines { get; set; } = new List<string>();
            public List<string> MobVerse { get; set; } = new List<string>();
            public List<string> TargetWords { get; set; } = new List<string>();
        }

        public sealed class Data
        {
            public bool SetupDone { get; set; } = false;
            public string Alias { get; set; } = "";
            public string JudgeMode { get; set; } = "rhythm";
            public bool WordsEasy { get; set; } = false;
            public int Loyalty { get; set; } = 0;
            public Dictionary<string, int> SpeciesWins { get; set; } = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            public List<string> RecentRhymes { get; set; } = new List<string>();
            public List<BattleRecord> History { get; set; } = new List<BattleRecord>();
        }

        public static Data Current { get; private set; } = new Data();
        public static string CurrentSaveKey { get; private set; } = "default";

        private static readonly JsonSerializerOptions JsonOpts = new JsonSerializerOptions
        {
            WriteIndented = true,
            ReadCommentHandling = JsonCommentHandling.Skip,
            AllowTrailingCommas = true
        };

        public static string ResolveSaveKey()
        {
            try
            {
                var gc = GameContext.Instance;
                var asd = gc != null ? gc.AutoSaveDirector : null;
                if (asd != null)
                {
                    string name = asd.CurrentSaveGameName();
                    if (!string.IsNullOrWhiteSpace(name))
                    {
                        foreach (char c in Path.GetInvalidFileNameChars())
                            name = name.Replace(c, '_');
                        return name.Trim();
                    }
                }
            }
            catch { }
            return "default";
        }

        public static void LoadForCurrentSave()
        {
            string key = ResolveSaveKey();
            CurrentSaveKey = key;
            string path = Path.Combine(Cfg.SavesDir, key + ".json");
            try
            {
                Directory.CreateDirectory(Cfg.SavesDir);
                if (File.Exists(path))
                {
                    string json = File.ReadAllText(path, Encoding.UTF8);
                    var loaded = JsonSerializer.Deserialize<Data>(json, JsonOpts);
                    if (loaded != null)
                    {
                        Current = loaded;
                        Current.Alias ??= "";
                        Current.SpeciesWins ??= new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
                        // Ensure case-insensitive dictionary after JSON deserialize
                        Current.SpeciesWins = new Dictionary<string, int>(Current.SpeciesWins, StringComparer.OrdinalIgnoreCase);
                        Current.RecentRhymes ??= new List<string>();
                        Current.History ??= new List<BattleRecord>();
                        foreach (var rec in Current.History)
                        {
                            if (rec == null) continue;
                            rec.PlayerLines ??= new List<string>();
                            rec.MobVerse ??= new List<string>();
                            rec.TargetWords ??= new List<string>();
                            rec.MobSpecies ??= "";
                            rec.MobName ??= "";
                            rec.MobAlias ??= "";
                            rec.BeatTitle ??= "";
                            rec.Outcome ??= "WIN";
                            rec.JudgeKind ??= Loc.JudgeKindLabel(false);
                            rec.JudgeComment ??= "";
                            rec.BestLine ??= "";
                        }
                        Current.Loyalty = Math.Clamp(Current.Loyalty, -100, 100);
                        Current.JudgeMode = Cfg.NormalizeJudge(Current.JudgeMode);
                        return;
                    }
                }
            }
            catch (Exception e)
            {
                MelonLogger.Warning("[FreestyleBattle] SaveState load failed: " + e.Message);
            }

            Current = new Data
            {
                SetupDone = !string.IsNullOrWhiteSpace(Cfg.Current.Alias),
                Alias = string.IsNullOrWhiteSpace(Cfg.Current.Alias) ? SlimeVerses.RandomPlayerAlias(Cfg.Lang) : Cfg.Current.Alias,
                JudgeMode = Cfg.NormalizeJudge(Cfg.Current.JudgeMode),
                WordsEasy = Cfg.Current.WordsEasy
            };
            Save();
        }

        public static void Save()
        {
            try
            {
                Directory.CreateDirectory(Cfg.SavesDir);
                string path = Path.Combine(Cfg.SavesDir, CurrentSaveKey + ".json");
                string json = JsonSerializer.Serialize(Current, JsonOpts);
                File.WriteAllText(path, json, new UTF8Encoding(false));
            }
            catch (Exception e)
            {
                MelonLogger.Warning("[FreestyleBattle] SaveState save failed: " + e.Message);
            }
        }

        public static string EffectiveAlias()
        {
            if (!string.IsNullOrWhiteSpace(Current.Alias)) return Current.Alias;
            if (!string.IsNullOrWhiteSpace(Cfg.Current.Alias)) return Cfg.Current.Alias;
            Current.Alias = SlimeVerses.RandomPlayerAlias(Cfg.Lang);
            Save();
            return Current.Alias;
        }

        public static string EffectiveJudgeMode()
        {
            if (!string.IsNullOrWhiteSpace(Current.JudgeMode))
                return Cfg.NormalizeJudge(Current.JudgeMode);
            return Cfg.NormalizeJudge(Cfg.Current.JudgeMode);
        }

        public static int GetWins(string species)
        {
            if (string.IsNullOrWhiteSpace(species)) return 0;
            return Current.SpeciesWins.TryGetValue(species, out int v) ? Math.Max(0, v) : 0;
        }

        public static int AddWin(string species, int maxWins)
        {
            if (string.IsNullOrWhiteSpace(species)) return 0;
            int next = Math.Min(maxWins, GetWins(species) + 1);
            Current.SpeciesWins[species] = next;
            Save();
            return next;
        }

        public static bool IsFeared(string species, int tierLevel)
        {
            if (string.IsNullOrWhiteSpace(species)) return false;
            int max = TierSpec.MaxWinsForTier(tierLevel);
            return GetWins(species) >= max;
        }

        public static void AddLoyalty(int delta)
        {
            if (!Cfg.Current.LoyaltyEnabled || delta == 0) return;
            Current.Loyalty = Math.Clamp(Current.Loyalty + delta, -100, 100);
            Save();
        }

        public static void PushRecentRhymes(IEnumerable<string> words)
        {
            if (words == null) return;
            foreach (string w in words)
            {
                string norm = RhymeBank.Norm(w);
                if (string.IsNullOrEmpty(norm)) continue;
                Current.RecentRhymes.RemoveAll(x => string.Equals(x, norm, StringComparison.OrdinalIgnoreCase));
                Current.RecentRhymes.Add(norm);
            }
            while (Current.RecentRhymes.Count > 60)
                Current.RecentRhymes.RemoveAt(0);
            Save();
        }

        public static void RecordBattle(BattleRecord rec)
        {
            if (rec == null) return;
            Current.History.Insert(0, rec);
            while (Current.History.Count > 50)
                Current.History.RemoveAt(Current.History.Count - 1);
            Save();
        }

        public static void ResetProgress()
        {
            Current.SpeciesWins.Clear();
            Current.RecentRhymes.Clear();
            Save();
        }
    }
}
