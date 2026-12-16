using System.Collections.Generic;
using StardewModdingAPI;

namespace StardewSurvivalProject.source.utils
{
    /// <summary>
    /// Small wrapper around SMAPI's translation helper (i18n/*.json).
    /// Usage: I18n.Get("key") or I18n.Get("key", new { count = 3 })
    ///
    /// Results are cached per (locale, key, tokens) because tooltips call this every frame
    /// and token substitution in SMAPI uses reflection. The locale is part of the cache key,
    /// so a language change after the mod loads (e.g. on Android) is picked up correctly.
    /// </summary>
    public static class I18n
    {
        private const int MaxCacheEntries = 512;
        private static ITranslationHelper translations;
        private static readonly Dictionary<string, string> cache = new Dictionary<string, string>();

        public static void Init(ITranslationHelper helper)
        {
            translations = helper;
            cache.Clear();
        }

        public static string Get(string key, object tokens = null)
        {
            if (translations == null) return key;

            string cacheKey = translations.Locale + "|" + key + (tokens == null ? "" : "|" + tokens.ToString());
            if (cache.TryGetValue(cacheKey, out string cached))
                return cached;

            string result = tokens == null ? translations.Get(key).ToString() : translations.Get(key, tokens).ToString();
            if (cache.Count >= MaxCacheEntries) cache.Clear();
            cache[cacheKey] = result;
            return result;
        }
    }
}
