using System;
using System.IO;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using PEAKUnlimited.Util.Debugging;
using UnityEngine;
using UnityEngine.InputSystem;

namespace PEAKUnlimited;

public class ConfigurationHandler
{
    private ConfigFile _config;
    public InputAction MenuAction { get; set; }

    public static ConfigEntry<int> ConfigMaxPlayers;
    public ConfigEntry<bool> ConfigLockKiosk;
    public ConfigEntry<bool> ConfigLobbyDetails;
    public ConfigEntry<bool> ConfigExtraMarshmallows;
    public ConfigEntry<bool> ConfigLateMarshmallows;
    public ConfigEntry<int> ConfigCheatExtraMarshmallows;
    public ConfigEntry<bool> ConfigExtraBackpacks;
    public ConfigEntry<int> ConfigCheatExtraBackpacks;
    public ConfigEntry<string> ConfigVisibleLogTypes;
    public ConfigEntry<float> ConfigHotDogChance;
    public ConfigEntry<string> ConfigMenuKey;
    public ConfigEntry<bool> ConfigVoiceFix;
    public ConfigEntry<bool> ConfigAllScoutsHelicopter;
    public ConfigEntry<bool> ConfigNamePlateFix;
    
    
    public int MaxPlayers => ConfigMaxPlayers.Value;
    public bool LockKiosk => ConfigLockKiosk.Value;
    public bool IsLobbyDetailsEnabled => ConfigLobbyDetails.Value;
    public bool IsExtraMarshmallowsEnabled => ConfigExtraMarshmallows.Value;
    public bool IsLateMarshmallowsEnabled => ConfigLateMarshmallows.Value;
    public int CheatMarshmallows => ConfigCheatExtraMarshmallows.Value;
    public bool IsExtraBackpacksEnabled => ConfigExtraBackpacks.Value;
    public string VisibleLogTypes => ConfigVisibleLogTypes.Value;
    public int CheatBackpacks => ConfigCheatExtraBackpacks.Value;
    public bool AllScoutsHelicopter => ConfigAllScoutsHelicopter.Value;
    public bool NamePlateFix => ConfigNamePlateFix.Value;
    
    
    public ConfigurationHandler(ConfigFile configFile)
    {
        _config = configFile;
        
        UnlimitedLogger.GetInstance().DebugMessage(LogLevel.Info, DebugLogType.ConfigurationLogic, "ConfigurationHandler initialising");
        ConfigMaxPlayers = _config.Bind
        (
            "General",
            "MaxPlayers",
            20,
            "The maximum number of players you want to be able to join your lobby (Including yourself). Warning: untested, higher numbers may be unstable! Range: 1-20"
        );
        if (ConfigMaxPlayers.Value == 0)
        {
            ConfigMaxPlayers.Value = 1;
        }
        else if (ConfigMaxPlayers.Value > 30)
        {
            ConfigMaxPlayers.Value = 30;
        }
        UnlimitedLogger.GetInstance().DebugMessage(LogLevel.Info, DebugLogType.ConfigurationLogic, "ConfigurationHandler: Max Players Loaded: " + ConfigMaxPlayers.Value);
        
        //ConfigMaxPlayers.SettingChanged += OnMaxPlayersChanged;
        
        ConfigLockKiosk = _config.Bind
        (
            "General",
            "LockKiosk",
            false,
            "Allows you to stop other players starting the game from the Airport Kiosk"
        );
        UnlimitedLogger.GetInstance().DebugMessage(LogLevel.Info, DebugLogType.ConfigurationLogic, "ConfigurationHandler: Lock Kiosk enabled: " + ConfigLockKiosk.Value);
        
        ConfigLobbyDetails = _config.Bind
        (
            "General",
            "LobbyDetails",
            true,
            "Prints the lobby details in the join log when a game is started"
        );
        UnlimitedLogger.GetInstance().DebugMessage(LogLevel.Info, DebugLogType.ConfigurationLogic, "ConfigurationHandler: Lobby details enabled: " + ConfigLobbyDetails.Value);
        
        ConfigExtraMarshmallows = _config.Bind
        (
            "General",
            "ExtraMarshmallows",
            true,
            "Controls whether additional marshmallows and hot dogs are spawned for the extra players"
        );
        UnlimitedLogger.GetInstance().DebugMessage(LogLevel.Info, DebugLogType.ConfigurationLogic, "ConfigurationHandler: Extra marshmallows enabled: " + ConfigExtraMarshmallows.Value);
        
        ConfigHotDogChance = _config.Bind
        (
            "General",
            "HotDogChance",
            0.375f,
            "Controls the chance of hot dogs being spawned instead of marshmallows for extra players, Range: 0-1"
        );
        UnlimitedLogger.GetInstance().DebugMessage(LogLevel.Info, DebugLogType.ConfigurationLogic, "ConfigurationHandler: Hot dog chance set to: " + ConfigHotDogChance.Value);
        if (ConfigHotDogChance.Value < 0f)
        {
            ConfigHotDogChance.Value = 0f;
        }
        else if (ConfigHotDogChance.Value > 1f)
        {
            ConfigHotDogChance.Value = 1f;
        }
        
        ConfigExtraBackpacks = _config.Bind
        (
            "General",
            "ExtraBackpacks",
            true,
            "Controls whether additional backpacks have a chance to be spawned for extra players"
        );
        UnlimitedLogger.GetInstance().DebugMessage(LogLevel.Info, DebugLogType.ConfigurationLogic, "ConfigurationHandler: Extra backpacks enabled: " + ConfigExtraBackpacks.Value);

        ConfigVisibleLogTypes = _config.Bind(
            "General",
            "VisibleLogTypes",
            $"{nameof(DebugLogType.PatchingLogic)}, {nameof(DebugLogType.NetworkingLogic)}",
            $"Determines what types of debug messages are visible in the Bepinex Logs, Options include: {string.Join(", ", Enum.GetNames(typeof(DebugLogType)))}"
        );
        UnlimitedLogger.GetInstance().DebugMessage(LogLevel.Info, DebugLogType.ConfigurationLogic, $"ConfigurationHandler: Log Types Enabled: {string.Join(", ", Enum.GetNames(typeof(DebugLogType)))}");
        
        ConfigLateMarshmallows = _config.Bind
        (
            "General",
            "LateJoinMarshmallows",
            true,
            "Controls whether additional marshmallows are spawned for players who join late (mid run), and removed for those who leave early"
        );
        UnlimitedLogger.GetInstance().DebugMessage(LogLevel.Info, DebugLogType.ConfigurationLogic, "ConfigurationHandler: Late Marshmallows enabled: " + ConfigLateMarshmallows.Value);

        ConfigCheatExtraMarshmallows = _config.Bind
        (
            "General",
            "Cheat Marshmallows",
            0,
            "(Cheat, disabled by default) This will set the desired amount of marshmallows to the campfires as a cheat, requires ExtraMarshmallows to be enabled. Capped at 30."
        );
        if (ConfigCheatExtraMarshmallows.Value > 30)
        {
            ConfigCheatExtraMarshmallows.Value = 30;
        }
        else if (ConfigCheatExtraMarshmallows.Value < 0)
        {
            ConfigCheatExtraMarshmallows.Value = 0;
        }
        UnlimitedLogger.GetInstance().DebugMessage(LogLevel.Info, DebugLogType.ConfigurationLogic, "ConfigurationHandler: Cheat Marshmallows set to: " + ConfigCheatExtraMarshmallows.Value);
        
        ConfigMenuKey = _config.Bind
        (
            "General",
            "Config Menu Key",
            "<Keyboard>/f2",
            "Control path for opening the mod configuration menu (e.g. <Keyboard>/f2, <Keyboard>/space, <Keyboard>/escape)"
        );
        UnlimitedLogger.GetInstance().DebugMessage(LogLevel.Info, DebugLogType.ConfigurationLogic, "ConfigurationHandler: Config Menu Key: " + ConfigMenuKey.Value);
        SetupInputAction();
        ConfigMenuKey.SettingChanged += OnMenuKeyChanged;
        
        ConfigCheatExtraBackpacks = _config.Bind
        (
            "General",
            "Cheat Backpacks",
            0,
            "(Cheat, disabled by default) Sets how many backpacks will spawn as a cheat, requires ExtraBackpacks to also be enabled. Capped at 10."
        );
        if (ConfigCheatExtraBackpacks.Value > 10)
        {
            ConfigCheatExtraBackpacks.Value = 10;
        }
        else if (ConfigCheatExtraBackpacks.Value < 0)
        {
            ConfigCheatExtraBackpacks.Value = 0;
        }
        UnlimitedLogger.GetInstance().DebugMessage(LogLevel.Info, DebugLogType.ConfigurationLogic, "ConfigurationHandler: Cheat Backpacks set to: " + ConfigCheatExtraBackpacks.Value);
        
        ConfigVoiceFix = _config.Bind
        (
            "Experimental",
            "VoiceFix",
            false,
            "Fixes voice chat issues with >4 players. Experimental, restart game if changed."
        );
        UnlimitedLogger.GetInstance().DebugMessage(LogLevel.Info, DebugLogType.ConfigurationLogic, "ConfigurationHandler: Voice fix enabled: " + ConfigVoiceFix.Value);
        
        ConfigAllScoutsHelicopter = _config.Bind
        (
            "Experimental",
            "AllScoutsInHelicopter",
            false,
            "If enabled, the mod will try to put all of the (alive) scouts into the helicopter when you escape."
        );
        UnlimitedLogger.GetInstance().DebugMessage(LogLevel.Info, DebugLogType.ConfigurationLogic, "ConfigurationHandler: Helicopter fix enabled: " + ConfigAllScoutsHelicopter.Value);
        
        ConfigNamePlateFix = _config.Bind
        (
            "Extra",
            "Nameplate fix",
            true,
            "Fixes incorrect nameplates above people's heads. Should be on, only turn off if it is causing issues"
        );
        UnlimitedLogger.GetInstance().DebugMessage(LogLevel.Info, DebugLogType.ConfigurationLogic, "ConfigurationHandler: Nameplate fix enabled: " + ConfigNamePlateFix.Value);


        
        // BIG COMMENT SO I DON'T ACCIDENTALLY
        // PUT OPTIONS AFTER IT!
        UnlimitedLogger.GetInstance().DebugMessage(LogLevel.Info, DebugLogType.ConfigurationLogic, "ConfigurationHandler initialised");
    }
    
    //private void OnMaxPlayersChanged(object sender, System.EventArgs e)
    //{
    //    NetworkConnector.MAX_PLAYERS = MaxPlayers;
    //    UnlimitedLogger.GetInstance().DebugMessage(LogLevel.Info, DebugLogType.ConfigurationLogic, $"Set the Max Players to " + NetworkConnector.MAX_PLAYERS + "!");
    //}

    private void OnMenuKeyChanged(object sender, System.EventArgs e)
    {
        SetupInputAction();
    }
    
    private void SetupInputAction()
    {
        MenuAction?.Dispose();

        MenuAction = new InputAction(type: InputActionType.Button);
        MenuAction.AddBinding(ConfigMenuKey.Value);
        MenuAction.Enable();
    }
    
}