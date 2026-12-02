using System;
using EFT;
using EFT.InventoryLogic;

namespace MagazineAmmoInfo
{
    internal enum UiLanguage
    {
        Chinese,
        English
    }

    internal static class Loc
    {
        internal static bool IsChinese
        {
            get
            {
                string configured = Plugin.Language != null ? Plugin.Language.Value : "Auto";
                if (string.Equals(configured, "Chinese", StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }

                if (string.Equals(configured, "English", StringComparison.OrdinalIgnoreCase))
                {
                    return false;
                }

                try
                {
                    string culture = LocalizationManager.Instance != null
                        ? LocalizationManager.Instance.Culture
                        : null;

                    return !string.IsNullOrEmpty(culture)
                        && (culture.StartsWith("zh", StringComparison.OrdinalIgnoreCase)
                            || culture.IndexOf("chinese", StringComparison.OrdinalIgnoreCase) >= 0);
                }
                catch
                {
                    return false;
                }
            }
        }

        internal static string T(string chinese, string english)
        {
            return IsChinese ? chinese : english;
        }
    }
}
