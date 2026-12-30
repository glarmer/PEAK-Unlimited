using System.Collections.Generic;
using System.IO;
using WebSocketSharp;

namespace PEAKUnlimited.Localisation;

public static class LocalisationLoader
{
    public static void LoadLocalisations()
    {
        using Stream stream = typeof(LocalisationLoader).Assembly.GetManifestResourceStream("Localisations.csv");
        using var reader = new StreamReader(stream);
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
    }

    public static string GetText(string id)
    {
        string text = LocalizedText.GetText(id, LocalizedText.CURRENT_LANGUAGE);
        if (text.IsNullOrEmpty())
        {
            text = "Not yet localised:" + LocalizedText.GetText(id, LocalizedText.Language.English);
        }
        return text;
    }
}