using System.Collections.Generic;

namespace PEAKUnlimited.Localisation;

using CsvHelper;

public static class LocalisationLoader
{
    public static void LoadLocalisations()
    {
        CsvReader reader = CsvReader.FromFile("src/PEAKUnlimited/Localisation/Localisations.csv");

        foreach (var row in reader)
        {
            string[] entries = new string[LocalizedText.LANGUAGE_COUNT];

            string id = row[0].Parse<string>().ToUpperInvariant();
            entries[(int)LocalizedText.Language.English] = row[(int)Languages.English].Parse<string>();
            entries[(int)LocalizedText.Language.French] = row[(int)Languages.French].Parse<string>();
            entries[(int)LocalizedText.Language.Italian] = row[(int)Languages.Italian].Parse<string>();
            entries[(int)LocalizedText.Language.German] = row[(int)Languages.German].Parse<string>();
            entries[(int)LocalizedText.Language.SpanishSpain] = row[(int)Languages.SpanishSpain].Parse<string>();
            entries[(int)LocalizedText.Language.SpanishLatam] = row[(int)Languages.SpanishLatam].Parse<string>();
            entries[(int)LocalizedText.Language.BRPortuguese] = row[(int)Languages.BRPortuguese].Parse<string>();
            entries[(int)LocalizedText.Language.Russian] = row[(int)Languages.Russian].Parse<string>();
            entries[(int)LocalizedText.Language.Ukrainian] = row[(int)Languages.Ukrainian].Parse<string>();
            entries[(int)LocalizedText.Language.SimplifiedChinese] = row[(int)Languages.SimplifiedChinese].Parse<string>();
            entries[(int)LocalizedText.Language.TraditionalChinese] = row[(int)Languages.TraditionalChinese].Parse<string>();
            entries[(int)LocalizedText.Language.Japanese] = row[(int)Languages.Japanese].Parse<string>();
            entries[(int)LocalizedText.Language.Korean] = row[(int)Languages.Korean].Parse<string>();
            entries[(int)LocalizedText.Language.Polish] = row[(int)Languages.Polish].Parse<string>();
            entries[(int)LocalizedText.Language.Turkish] = row[(int)Languages.Turkish].Parse<string>();

            List<string> localisations = new List<string>(entries);

            LocalizedText.mainTable.Add(id, localisations);
        }

        reader.Dispose();
    }
}