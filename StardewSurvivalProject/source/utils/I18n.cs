using StardewModdingAPI;

namespace StardewSurvivalProject.source.utils
{
    /// <summary>
    /// Small wrapper around SMAPI's translation helper (i18n/*.json).
    /// Usage: I18n.Get("key") or I18n.Get("key", new { count = 3 })
    /// </summary>
    public static class I18n
    {
        private static ITranslationHelper translations;

        public static void Init(ITranslationHelper helper)
        {
            translations = helper;
        }

        public static string Get(string key, object tokens = null)
        {
            if (translations == null) return key;
            return tokens == null ? translations.Get(key).ToString() : translations.Get(key, tokens).ToString();
        }
    }
}
