using System;
using System.IO;
using System.Globalization;
using BepInEx;
using BepInEx.Configuration;
using PEAKUnlimited.Util.Debugging;
using UnityEngine;
using UnityEngine.InputSystem;

namespace PEAKUnlimited;

public class ConfigurationHandler
{
    internal ConfigEntry<float> MenuZoom { get; }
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

        var language = _config.Bind("Interface", "Language", MenuLanguage.Auto,
            "Menu language. Auto uses the system language. Restart after changing. 菜单语言，修改后重启。");
        MenuText.Chinese = MenuText.UseChinese(language.Value, Application.systemLanguage,
            CultureInfo.CurrentUICulture.Name);
        MenuZoom = _config.Bind("Interface", "Zoom", 1f, new ConfigDescription(
            MenuText.Pick("Multiplier on top of automatic menu scaling.", "自动缩放基础上的菜单缩放倍数。"),
            new AcceptableValueRange<float>(0.7f, 1.6f)));
        
        Plugin.Logger.LogInfo("ConfigurationHandler initialising");
        ConfigMaxPlayers = _config.Bind
        (
            "General",
            "MaxPlayers",
            20,
            MenuText.Pick("The maximum number of players you want to be able to join your lobby (Including yourself). Warning: untested, higher numbers may be unstable! Range: 1-20",
                "房间人数上限（含自己）。人数过多可能不稳定，建议 1 至 20 人。")
        );
        if (ConfigMaxPlayers.Value == 0)
        {
            ConfigMaxPlayers.Value = 1;
        }
        else if (ConfigMaxPlayers.Value > 30)
        {
            ConfigMaxPlayers.Value = 30;
        }
        Plugin.Logger.LogInfo("ConfigurationHandler: Max Players Loaded: " + ConfigMaxPlayers.Value);
        
        //ConfigMaxPlayers.SettingChanged += OnMaxPlayersChanged;
        
        ConfigLockKiosk = _config.Bind
        (
            "General",
            "LockKiosk",
            false,
            MenuText.Pick("Allows you to stop other players starting the game from the Airport Kiosk",
                "启用后，仅房主能在机场自助机开始游戏。")
        );
        Plugin.Logger.LogInfo("ConfigurationHandler: Lock Kiosk enabled: " + ConfigLockKiosk.Value);
        
        ConfigLobbyDetails = _config.Bind
        (
            "General",
            "LobbyDetails",
            true,
            MenuText.Pick("Prints the lobby details in the join log when a game is started",
                "开局时在加入消息中显示房间设置。")
        );
        Plugin.Logger.LogInfo("ConfigurationHandler: Lobby details enabled: " + ConfigLobbyDetails.Value);
        
        ConfigExtraMarshmallows = _config.Bind
        (
            "General",
            "ExtraMarshmallows",
            true,
            MenuText.Pick("Controls whether additional marshmallows and hot dogs are spawned for the extra players",
                "为额外玩家生成棉花糖或热狗。")
        );
        Plugin.Logger.LogInfo("ConfigurationHandler: Extra marshmallows enabled: " + ConfigExtraMarshmallows.Value);
        
        ConfigHotDogChance = _config.Bind
        (
            "General",
            "HotDogChance",
            0.375f,
            MenuText.Pick("Controls the chance of hot dogs being spawned instead of marshmallows for extra players, Range: 0-1",
                "额外食物中热狗替代棉花糖的概率，取值 0 至 1。")
        );
        Plugin.Logger.LogInfo("ConfigurationHandler: Hot dog chance set to: " + ConfigHotDogChance.Value);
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
            MenuText.Pick("Controls whether additional backpacks have a chance to be spawned for extra players",
                "为额外玩家提供生成额外背包的机会。")
        );
        Plugin.Logger.LogInfo("ConfigurationHandler: Extra backpacks enabled: " + ConfigExtraBackpacks.Value);

        ConfigVisibleLogTypes = _config.Bind(
            "General",
            "VisibleLogTypes",
            $"{nameof(DebugLogType.PatchingLogic)}, {nameof(DebugLogType.NetworkingLogic)}",
            MenuText.Pick("Determines what types of debug messages are visible in the Bepinex Logs, Options include: ", "在 BepInEx 日志中显示的调试类别，可选：") +
                string.Join(", ", Enum.GetNames(typeof(DebugLogType)))
        );
        Plugin.Logger.LogInfo($"ConfigurationHandler: Log Types Enabled: {string.Join(", ", Enum.GetNames(typeof(DebugLogType)))}");
        
        ConfigLateMarshmallows = _config.Bind
        (
            "General",
            "LateJoinMarshmallows",
            true,
            MenuText.Pick("Controls whether additional marshmallows are spawned for players who join late (mid run), and removed for those who leave early",
                "中途加入时补充棉花糖，提前离开时移除对应份额。")
        );
        Plugin.Logger.LogInfo("ConfigurationHandler: Late Marshmallows enabled: " + ConfigLateMarshmallows.Value);

        ConfigCheatExtraMarshmallows = _config.Bind
        (
            "General",
            "Cheat Marshmallows",
            0,
            MenuText.Pick("(Cheat, disabled by default) This will set the desired amount of marshmallows to the campfires as a cheat, requires ExtraMarshmallows to be enabled. Capped at 30.",
                "强制指定营火棉花糖数量，上限 30。需开启额外营火食物，默认关闭。")
        );
        if (ConfigCheatExtraMarshmallows.Value > 30)
        {
            ConfigCheatExtraMarshmallows.Value = 30;
        }
        else if (ConfigCheatExtraMarshmallows.Value < 0)
        {
            ConfigCheatExtraMarshmallows.Value = 0;
        }
        Plugin.Logger.LogInfo("ConfigurationHandler: Cheat Marshmallows set to: " + ConfigCheatExtraMarshmallows.Value);
        
        ConfigMenuKey = _config.Bind
        (
            "General",
            "Config Menu Key",
            "<Keyboard>/f2",
            MenuText.Pick("Control path for opening the mod configuration menu (e.g. <Keyboard>/f2, <Keyboard>/space, <Keyboard>/escape)",
                "打开房间设置的输入路径，例如 <Keyboard>/f2。")
        );
        Plugin.Logger.LogInfo("ConfigurationHandler: Config Menu Key: " + ConfigMenuKey.Value);
        SetupInputAction();
        ConfigMenuKey.SettingChanged += OnMenuKeyChanged;
        
        ConfigCheatExtraBackpacks = _config.Bind
        (
            "General",
            "Cheat Backpacks",
            0,
            MenuText.Pick("(Cheat, disabled by default) Sets how many backpacks will spawn as a cheat, requires ExtraBackpacks to also be enabled. Capped at 10.",
                "强制指定背包数量，上限 10。需开启额外背包，默认关闭。")
        );
        if (ConfigCheatExtraBackpacks.Value > 10)
        {
            ConfigCheatExtraBackpacks.Value = 10;
        }
        else if (ConfigCheatExtraBackpacks.Value < 0)
        {
            ConfigCheatExtraBackpacks.Value = 0;
        }
        Plugin.Logger.LogInfo("ConfigurationHandler: Cheat Backpacks set to: " + ConfigCheatExtraBackpacks.Value);
        
        ConfigVoiceFix = _config.Bind
        (
            "Experimental",
            "VoiceFix",
            false,
            MenuText.Pick("Fixes voice chat issues with >4 players. Experimental, restart game if changed.",
                "尝试修复超过四人时的语音问题。实验功能，修改后需重启。")
        );
        Plugin.Logger.LogInfo("ConfigurationHandler: Voice fix enabled: " + ConfigVoiceFix.Value);
        
        ConfigAllScoutsHelicopter = _config.Bind
        (
            "Experimental",
            "AllScoutsInHelicopter",
            false,
            MenuText.Pick("If enabled, the mod will try to put all of the (alive) scouts into the helicopter when you escape.",
                "撤离时尝试让所有存活的队员登上直升机。")
        );
        Plugin.Logger.LogInfo("ConfigurationHandler: Helicopter fix enabled: " + ConfigAllScoutsHelicopter.Value);
        
        ConfigNamePlateFix = _config.Bind
        (
            "Extra",
            "Nameplate fix",
            true,
            MenuText.Pick("Fixes incorrect nameplates above people's heads. Should be on, only turn off if it is causing issues",
                "修正头顶姓名显示错误。建议开启，遇到问题再关闭。")
        );
        Plugin.Logger.LogInfo("ConfigurationHandler: Nameplate fix enabled: " + ConfigNamePlateFix.Value);


        
        // BIG COMMENT SO I DON'T ACCIDENTALLY
        // PUT OPTIONS AFTER IT!
        Plugin.Logger.LogInfo("ConfigurationHandler initialised");
    }
    
    //private void OnMaxPlayersChanged(object sender, System.EventArgs e)
    //{
    //    NetworkConnector.MAX_PLAYERS = MaxPlayers;
    //    Plugin.Logger.LogInfo($"Set the Max Players to " + NetworkConnector.MAX_PLAYERS + "!");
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