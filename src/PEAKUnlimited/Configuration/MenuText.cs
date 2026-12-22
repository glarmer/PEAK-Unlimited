using System;
using UnityEngine;

namespace PEAKUnlimited;

internal enum MenuLanguage { Auto, English, SimplifiedChinese }

internal static class MenuText
{
    internal static bool Chinese { get; set; }

    internal static bool UseChinese(MenuLanguage mode, SystemLanguage system, string uiCulture)
    {
        if (mode != MenuLanguage.Auto)
            return mode == MenuLanguage.SimplifiedChinese;

        if (system == SystemLanguage.ChineseSimplified) return true;
        if (system != SystemLanguage.Chinese && system != SystemLanguage.Unknown) return false;

        // Some platforms only report generic Chinese. Check the UI locale, not number formatting.
        return uiCulture.Equals("zh-CN", StringComparison.OrdinalIgnoreCase)
            || uiCulture.Equals("zh-SG", StringComparison.OrdinalIgnoreCase)
            || uiCulture.Equals("zh-Hans", StringComparison.OrdinalIgnoreCase)
            || uiCulture.StartsWith("zh-Hans-", StringComparison.OrdinalIgnoreCase);
    }

    internal static string Pick(string english, string chinese) => Chinese ? chinese : english;

    internal static string KeyName(string path) => path.Split('/')[^1].ToUpperInvariant();

    internal static string Hint(string key) => Pick(
        $"{key}: Open/Close • Tab or ↑/↓: Move • Enter/Click: Change\nScroll or ←/→: Adjust values • +/-: Scale menu",
        $"{key} 开关菜单   ·   Tab 或 ↑↓ 选择   ·   回车或单击修改\n滚轮或 ←→ 调整数值   ·   + / - 缩放菜单");
}
