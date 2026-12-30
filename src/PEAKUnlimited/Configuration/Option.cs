using System;
using BepInEx.Configuration;
using PEAKUnlimited.Localisation;

namespace PEAKUnlimited.Configuration;

public class Option
{
    public enum OptionType { Bool, Int, String, InputAction, Float }
    
    public string LocalisationKey {get; set;}
    public OptionType Type {get; set;}
    public ConfigEntry<bool> BoolEntry {get; set;}
    public ConfigEntry<int> IntEntry {get; set;}
    public ConfigEntry<string> StringEntry { get; set; }
    public int MinInt  {get; set;}
    public int MaxInt  {get; set;}
    public int Step {get; set;}
    public Func<bool> IsDisabled { get; set; } = () => false;
    public Func<string> DisplayValue { get; set; } = () => "";
    
    public ConfigEntry<float> FloatEntry { get; set; }
    public float MinFloat {get; set;}
    public float MaxFloat {get; set;}
    public float FloatStep {get; set;}

    public string Label => LocalisationLoader.GetText(LocalisationKey);

    private Option(string localisationKey, OptionType type)
    {
        LocalisationKey = localisationKey;
        Type = type;
    }
    
    public static Option Float(string localisationKey, ConfigEntry<float> entry, float min, float max, float step = 0.05f, Func<bool>? isDisabled = null)
    {
        return new Option(localisationKey, OptionType.Float)
        {
            FloatEntry = entry,
            MinFloat = min,
            MaxFloat = max,
            FloatStep = step,
            IsDisabled = isDisabled ?? (() => false),
            DisplayValue = () => entry.Value.ToString("F3")
        };
    }

    public static Option Bool(string localisationKey, ConfigEntry<bool> entry, Func<bool>? isDisabled = null)
    {
        return new Option(localisationKey, OptionType.Bool)
        {
            BoolEntry = entry,
            IsDisabled = isDisabled ?? (() => false),
            DisplayValue = () => entry.Value ? LocalisationLoader.GetText(LocalisationKeys.Options.On) : LocalisationLoader.GetText(LocalisationKeys.Options.Off)
        };
    }

    public static Option InputAction(string localisationKey, ConfigEntry<string> entry, Func<bool>? isDisabled = null)
    {
        return new Option(localisationKey, OptionType.InputAction)
        {
            StringEntry = entry,
            IsDisabled = isDisabled ?? (() => false),
            DisplayValue = () =>
            {
                string[] strings = entry.Value.Split("/");
                return strings.Length > 1 ? strings[^1].ToUpper() : entry.Value;
            }
        };
    }

    public static Option Int(string localisationKey, ConfigEntry<int> entry, int min, int max, int step = 1, Func<bool>? isDisabled = null)
    {
        return new Option(localisationKey, OptionType.Int)
        {
            IntEntry = entry,
            MinInt = min,
            MaxInt = max,
            Step = step,
            IsDisabled = isDisabled ?? (() => false),
            DisplayValue = () => entry.Value.ToString()
        };
    }
}