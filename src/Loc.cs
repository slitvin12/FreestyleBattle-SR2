namespace FreestyleBattle
{
    public static class Loc
    {
        public static string T(string ru, string en) => Cfg.IsRussian ? ru : en;

        public static string T(string lang, string ru, string en)
            => Cfg.NormalizeLang(lang) == "ru" ? ru : en;

        public static string LangName()
        {
            return Cfg.LanguageSetting switch
            {
                "ru" => "Русский (RU)",
                "en" => "English (EN)",
                _ => Cfg.IsRussian ? "Авто (RU)" : "Auto (EN)"
            };
        }

        public static string GradeLabel(Grade grade, string lang = null)
        {
            bool ru = string.IsNullOrEmpty(lang) ? Cfg.IsRussian : Cfg.NormalizeLang(lang) == "ru";
            return grade switch
            {
                Grade.Perfect => "COLD!",
                Grade.Good => ru ? "ХОЛОДНО" : "CHILLY",
                Grade.Ok => ru ? "ПРОХЛАДНО" : "COOL",
                Grade.Miss => ru ? "МИМО" : "MISS",
                _ => ""
            };
        }

        public static string OutcomeLabel(string outcome, string lang = null)
        {
            bool ru = string.IsNullOrEmpty(lang) ? Cfg.IsRussian : Cfg.NormalizeLang(lang) == "ru";
            return outcome switch
            {
                "WIN" => ru ? "ПОБЕДА" : "VICTORY",
                "LOSE" => ru ? "ПОРАЖЕНИЕ" : "DEFEAT",
                "NOCONTEST" => ru ? "НИЧЬЯ (СУДЬЯ МОЛЧИТ)" : "DRAW (JUDGE SILENT)",
                _ => ru ? "НИЧЬЯ" : "DRAW"
            };
        }

        public static string JudgeKindLabel(bool isAiJudge, string lang = null)
        {
            bool ru = string.IsNullOrEmpty(lang) ? Cfg.IsRussian : Cfg.NormalizeLang(lang) == "ru";
            if (isAiJudge) return ru ? "СУДЬЯ" : "JUDGE";
            return ru ? "РИТМ" : "RHYTHM";
        }

        public static string CountdownGo(string lang = null)
        {
            bool ru = string.IsNullOrEmpty(lang) ? Cfg.IsRussian : Cfg.NormalizeLang(lang) == "ru";
            return ru ? "ПОГНАЛИ!" : "GO!";
        }

        public static string LineTab(int current, int total, string lang = null)
        {
            bool ru = string.IsNullOrEmpty(lang) ? Cfg.IsRussian : Cfg.NormalizeLang(lang) == "ru";
            return ru ? $"СТРОКА {current}/{total}" : $"LINE {current}/{total}";
        }

        public static string LoyaltyLabel(string lang = null)
        {
            bool ru = string.IsNullOrEmpty(lang) ? Cfg.IsRussian : Cfg.NormalizeLang(lang) == "ru";
            return ru ? "РЕПУТАЦИЯ" : "LOYALTY";
        }

        public static string ThermoHeat(string lang = null)
        {
            bool ru = string.IsNullOrEmpty(lang) ? Cfg.IsRussian : Cfg.NormalizeLang(lang) == "ru";
            return ru ? "ЖАРА" : "HEAT";
        }
    }
}
