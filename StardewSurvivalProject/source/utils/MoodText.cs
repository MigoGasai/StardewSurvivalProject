using System;
using System.Text.RegularExpressions;

namespace StardewSurvivalProject.source.utils
{
    /// <summary>
    /// Translates mood element names/descriptions at display time.
    /// The English text stays the internal identifier (saved games and mood logic compare it),
    /// so only what is shown on screen is translated. Unknown texts are shown as-is.
    /// Translations live in i18n/*.json (mood.* keys).
    /// </summary>
    public static class MoodText
    {
        private static string Slug(string text)
        {
            var words = Regex.Split(text.ToLowerInvariant(), "[^a-z0-9]+");
            string result = "";
            foreach (var w in words)
            {
                if (w.Length == 0) continue;
                result += result.Length == 0 ? w : char.ToUpperInvariant(w[0]) + w.Substring(1);
            }
            return result;
        }

        public static string Name(string name)
        {
            if (string.IsNullOrEmpty(name)) return name;
            const string talked = "Talked to ";
            if (name.StartsWith(talked))
                return I18n.TryGet("mood.name.talkedTo", new { npc = name.Substring(talked.Length) }) ?? name;
            return I18n.TryGet("mood.name." + Slug(name)) ?? name;
        }

        private static readonly (Regex re, string key, Func<Match, object> tokens)[] Patterns =
        {
            (new Regex("^Had a nice chat with (.+)$"), "mood.desc.chat", m => new { npc = m.Groups[1].Value }),
            (new Regex("^(.+) absolutely loved your gift!$"), "mood.desc.giftLoved", m => new { npc = m.Groups[1].Value }),
            (new Regex("^(.+) liked your gift$"), "mood.desc.giftLiked", m => new { npc = m.Groups[1].Value }),
            (new Regex("^(.+) didn't like your gift$"), "mood.desc.giftDisliked", m => new { npc = m.Groups[1].Value }),
            (new Regex("^(.+) hated your gift$"), "mood.desc.giftHated", m => new { npc = m.Groups[1].Value }),
            (new Regex("^Enjoyed a delicious (.+)$"), "mood.desc.goodFood", m => new { item = m.Groups[1].Value }),
        };

        private static readonly System.Collections.Generic.Dictionary<string, string> StaticDescriptions = new System.Collections.Generic.Dictionary<string, string>
        {
            { "Feeling accomplished after leveling up a skill", "skillLevelUp" },
            { "Frustrated from catching trash while fishing", "caughtTrash" },
            { "Unsatisfied from eating uncooked food", "ateRawFood" },
            { "Excited for today's festival", "festivalDay" },
            { "Fresh start of a new season", "newSeason" },
            { "Got a good night's rest", "wellSlept" },
            { "Exhausted from passing out late", "insomnia" },
            { "Feeling sick with a fever", "fever" },
        };

        public static string Description(string description)
        {
            if (string.IsNullOrEmpty(description)) return description;

            var buffs = Regex.Match(description, @"^Feeling empowered by (\d+) active buffs?$");
            if (buffs.Success)
            {
                string key = buffs.Groups[1].Value == "1" ? "mood.desc.buffs.one" : "mood.desc.buffs.many";
                return I18n.TryGet(key, new { count = buffs.Groups[1].Value }) ?? description;
            }
            var debuffs = Regex.Match(description, @"^Suffering from (\d+) debuffs?$");
            if (debuffs.Success)
            {
                string key = debuffs.Groups[1].Value == "1" ? "mood.desc.debuffs.one" : "mood.desc.debuffs.many";
                return I18n.TryGet(key, new { count = debuffs.Groups[1].Value }) ?? description;
            }
            foreach (var (re, key, tokens) in Patterns)
            {
                var m = re.Match(description);
                if (m.Success)
                    return I18n.TryGet(key, tokens(m)) ?? description;
            }
            if (StaticDescriptions.TryGetValue(description, out string id))
                return I18n.TryGet("mood.desc." + id) ?? description;
            return description;
        }

        public static string Level(string levelName)
        {
            return I18n.TryGet("mood.level." + Slug(levelName)) ?? levelName;
        }
    }
}
