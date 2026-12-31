using System;
using System.Collections.Generic;
using System.IO;
using BepInEx.Logging;
using PEAKUnlimited.Util.Debugging;

namespace PEAKUnlimited.Localisation;

public static class LocalisationLoader
{
    public static void LoadLocalisations()
    {
        UnlimitedLogger.GetInstance().DebugMessage(LogLevel.Info,DebugLogType.LocalisationLogic,"LocalisationLoader starting...");
        using Stream stream = typeof(LocalisationLoader).Assembly.GetManifestResourceStream("Localisations.csv");
        using StreamReader reader = new StreamReader(stream);
        UnlimitedLogger.GetInstance().DebugMessage(LogLevel.Info,DebugLogType.LocalisationLogic,"CSV found and opened, proceeding to read localisations");
        while (reader.ReadLine() is string line)
        {
            string[] entry = CSVReader.SplitCsvLine(line);
            string[] entries = new string[15];

            string id = entry[0].ToUpperInvariant();
            entries[(int)LocalizedText.Language.English] = entry[(int)Languages.English];
            entries[(int)LocalizedText.Language.French] = entry[(int)Languages.French];
            entries[(int)LocalizedText.Language.Italian] = entry[(int)Languages.Italian];
            entries[(int)LocalizedText.Language.German] = entry[(int)Languages.German];
            entries[(int)LocalizedText.Language.SpanishSpain] = entry[(int)Languages.SpanishSpain];
            entries[(int)LocalizedText.Language.SpanishLatam] = entry[(int)Languages.SpanishLatam];
            entries[(int)LocalizedText.Language.BRPortuguese] = entry[(int)Languages.BRPortuguese];
            entries[(int)LocalizedText.Language.Russian] = entry[(int)Languages.Russian];
            entries[(int)LocalizedText.Language.Ukrainian] = entry[(int)Languages.Ukrainian];
            entries[(int)LocalizedText.Language.SimplifiedChinese] = entry[(int)Languages.SimplifiedChinese];
            entries[(int)LocalizedText.Language.TraditionalChinese] = entry[(int)Languages.TraditionalChinese];
            entries[(int)LocalizedText.Language.Japanese] = entry[(int)Languages.Japanese];
            entries[(int)LocalizedText.Language.Korean] = entry[(int)Languages.Korean];
            entries[(int)LocalizedText.Language.Polish] = entry[(int)Languages.Polish];
            entries[(int)LocalizedText.Language.Turkish] = entry[(int)Languages.Turkish];

            List<string> localisations = new List<string>(entries);

            LocalizedText.mainTable.Add(id, localisations);
        }
        UnlimitedLogger.GetInstance().DebugMessage(LogLevel.Info,DebugLogType.LocalisationLogic,"LocalisationLoader finished! :)");
    }

    public static string GetText(string id)
    {
        string text = "";
        try
        {
            text = LocalizedText.GetText(id, LocalizedText.CURRENT_LANGUAGE);
            if (string.IsNullOrEmpty(text))
            {
                UnlimitedLogger.GetInstance().DebugMessage(LogLevel.Warning,DebugLogType.LocalisationLogic,$"String ID: {id} for language {nameof(LocalizedText.CURRENT_LANGUAGE)} is missing from the Localisations.csv (translation missing). Please reach out on GitHub if you would be interested in helping translate this!");
                text = "(Translation Missing)" + LocalizedText.GetText(id, LocalizedText.Language.English);
            }
        } catch (IndexOutOfRangeException)
        {
            //It has occured to me that there's probably language mods that add to the PEAK language system
            //If these mods exist, and you use or maintain one, I would be open to supporting it :)
            UnlimitedLogger.GetInstance().DebugMessage(LogLevel.Error,DebugLogType.LocalisationLogic,"Modded or new language detected: falling back to English. Feel free to reach out on GitHub to get support added for this language!");
            text = LocalizedText.GetText(id, LocalizedText.Language.English);
        }
        
        return text;
    }
}