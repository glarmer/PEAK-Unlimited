using System;
using System.Collections.Generic;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using Peak.Network;
using PEAKUnlimited.Configuration;
using PEAKUnlimited.LobbyMenu;
using PEAKUnlimited.Localisation;
using PEAKUnlimited.Patches;
using PEAKUnlimited.Patches.Voice;
using PEAKUnlimited.Util.Debugging;
using Photon.Pun;
using Photon.Realtime;
using Steamworks;
using TMPro;
using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace PEAKUnlimited;

[BepInAutoPlugin]
public partial class Plugin : BaseUnityPlugin
{
    internal new static ManualLogSource Logger;
    public static ConfigurationHandler ConfigurationHandler;
    private readonly Harmony _harmony = new(Id);
    public static readonly HashSet<Campfire> CampfireList = new();
    public const int VanillaMaxPlayers = 4;
    public static readonly Dictionary<Campfire, HashSet<GameObject>> Marshmallows = new();
    public static bool HasHostStarted = false;

    private ModConfigurationUI _modConfigurationUIComponent;
    private GameObject _modUIGameObject;

    private void Awake()
    {
        Logger = base.Logger;
        UnlimitedLogger.GetInstance().DebugMessage(LogLevel.Info, DebugLogType.PluginGeneralLogic, $"Plugin {Id} is loaded!");
        ConfigurationHandler = new ConfigurationHandler(Config);
        
        UnlimitedLogger.GetInstance().DebugMessage(LogLevel.Info, DebugLogType.NetworkingLogic,$"Pre-max-players change: {NetworkingUtilities.MAX_PLAYERS}! Applying patch...");
        _harmony.PatchAll(typeof(NetworkingUtilitiesGetMaxPlayersPatch));
        var value = typeof(NetworkingUtilities).GetProperty("MAX_PLAYERS").GetValue(null);
        UnlimitedLogger.GetInstance().DebugMessage(LogLevel.Info, DebugLogType.NetworkingLogic,$"Post-max-players patch: {value}");
        
        UnlimitedLogger.GetInstance().DebugMessage(LogLevel.Info, DebugLogType.PatchingLogic,$"Plugin {Id} set the Max Players to " + ConfigurationHandler.ConfigMaxPlayers.Value + "!");

        _harmony.PatchAll(typeof(NetworkingUtilitiesHostRoomOptionsPatch));
        
        //Extra marshmallow and backpack patches
        _harmony.PatchAll(typeof(CampfireAwakePatch));
        _harmony.PatchAll(typeof(OnPlayerLeftRoomPatch));
        _harmony.PatchAll(typeof(OnPlayerEnteredRoomPatch));
        UnlimitedLogger.GetInstance().DebugMessage(LogLevel.Info,DebugLogType.PatchingLogic,"Marshmallow patches successful!");

        //Lock Airport Kiosk Patches
        _harmony.PatchAll(typeof(StartGamePatch));
        _harmony.PatchAll(typeof(LoadIslandMasterPatch));
        UnlimitedLogger.GetInstance().DebugMessage(LogLevel.Info,DebugLogType.PatchingLogic,"Kiosk patches successful!");
        
        //End screen patches
        _harmony.PatchAll(typeof(EndSequenceRoutinePatch));
        _harmony.PatchAll(typeof(WaitingForPlayersUIPatch));
        _harmony.PatchAll(typeof(EndScreenStartPatch));
        _harmony.PatchAll(typeof(EndScreenNextPatch));
        UnlimitedLogger.GetInstance().DebugMessage(LogLevel.Info,DebugLogType.PatchingLogic,"End screen patches successful!");
        
        //In-game message patches
        _harmony.PatchAll(typeof(PlayerConnectionLogAwakePatch));
        _harmony.PatchAll(typeof(PlayClickedPatch));
        _harmony.PatchAll(typeof(LeaveLobbyPatch));
        UnlimitedLogger.GetInstance().DebugMessage(LogLevel.Info,DebugLogType.PatchingLogic,"Player connection log patches successful!");
        
        //Possibly help with broken audio bug?
        if (ConfigurationHandler.ConfigVoiceFix.Value)
        {
            _harmony.PatchAll(typeof(CharacterVoiceHandlerStartPatch));
            _harmony.PatchAll(typeof(CharacterVoiceHandlerUpdatePatch));
            _harmony.PatchAll(typeof(PlayerHandlerAssignMixerGroupPatch));
        
            UnlimitedLogger.GetInstance().DebugMessage(LogLevel.Info, DebugLogType.PatchingLogic, "Audio patches enabled!");
        }
        else
        {
            UnlimitedLogger.GetInstance().DebugMessage(LogLevel.Info, DebugLogType.PatchingLogic, "Audio patches disabled.");
        }
        
        //Disable vanilla marshmallow patch
        _harmony.PatchAll(typeof(SingleItemSpawnerTrySpawnItemsPatch));
        UnlimitedLogger.GetInstance().DebugMessage(LogLevel.Info,DebugLogType.PatchingLogic,"Item Spawner patches successful!");

        //Extra audio sliders patch
        _harmony.PatchAll(typeof(AudioLevelsInitNavigationPatch));


        _harmony.PatchAll(typeof(UIPlayerNamesPatches));
        UnlimitedLogger.GetInstance().DebugMessage(LogLevel.Info,DebugLogType.PatchingLogic,"Nameplate patches successful!");
        
        _harmony.PatchAll(typeof(PeakHandlerPatches));
        UnlimitedLogger.GetInstance().DebugMessage(LogLevel.Info,DebugLogType.PatchingLogic,"Helicopter patches successful!");
        
        //Load localisations
        LocalisationLoader.LoadLocalisations();
        
        //Mod Configuration Menu
        _modUIGameObject = new GameObject("PEAKUnlimitedUI");
        DontDestroyOnLoad(_modUIGameObject);
        _modConfigurationUIComponent = _modUIGameObject.AddComponent<ModConfigurationUI>();
        _modConfigurationUIComponent.Init(new List<Option>
        {
            Option.Int(LocalisationKeys.Options.MaxPlayers, ConfigurationHandler.ConfigMaxPlayers, 1, 30, isDisabled: () => PhotonNetwork.InRoom),
            Option.Bool(LocalisationKeys.Options.ExtraBackpacks, ConfigurationHandler.ConfigExtraBackpacks, isDisabled: () => PhotonNetwork.InRoom && GameHandler.IsOnIsland),
            Option.Bool(LocalisationKeys.Options.ExtraCampfireFood, ConfigurationHandler.ConfigExtraMarshmallows, isDisabled: () => PhotonNetwork.InRoom && GameHandler.IsOnIsland),
            Option.Float(LocalisationKeys.Options.HotdogChance, ConfigurationHandler.ConfigHotDogChance, 0f, 1f, 0.005f, isDisabled: () => PhotonNetwork.InRoom && GameHandler.IsOnIsland),
            Option.Bool(LocalisationKeys.Options.LateJoinCampfireFood, ConfigurationHandler.ConfigLateMarshmallows, isDisabled: () => PhotonNetwork.InRoom && GameHandler.IsOnIsland),
            Option.Bool(LocalisationKeys.Options.HostLockKiosk, ConfigurationHandler.ConfigLockKiosk, isDisabled: () => PhotonNetwork.InRoom && GameHandler.IsOnIsland),
            Option.Bool(LocalisationKeys.Options.LobbyDetails, ConfigurationHandler.ConfigLobbyDetails, isDisabled: () => PhotonNetwork.InRoom && GameHandler.IsOnIsland),
            Option.Int(LocalisationKeys.Options.CheatCampfireFood, ConfigurationHandler.ConfigCheatExtraMarshmallows, 0, 30, isDisabled: () => PhotonNetwork.InRoom && GameHandler.IsOnIsland),
            Option.Int(LocalisationKeys.Options.CheatBackpacks, ConfigurationHandler.ConfigCheatExtraBackpacks, 0, 10, isDisabled: () => PhotonNetwork.InRoom && GameHandler.IsOnIsland),
            Option.Bool(LocalisationKeys.Options.FixVoiceChat, ConfigurationHandler.ConfigVoiceFix, isDisabled: () => PhotonNetwork.InRoom),
            Option.Bool(LocalisationKeys.Options.AllScoutsInHelicopter, ConfigurationHandler.ConfigAllScoutsHelicopter, isDisabled: () => PhotonNetwork.InRoom),
            Option.InputAction(LocalisationKeys.Options.MenuKey, ConfigurationHandler.ConfigMenuKey)
        });
        
        #if DEBUG
        UnlimitedLogger.GetInstance().DebugMessage(LogLevel.Info, DebugLogType.PatchingLogic, "Debug patches!");
        _harmony.PatchAll(typeof(SteamLobbyAPIPlayerIsInLobbyPatch));
        #endif
    }

    private Dictionary<CSteamID, string> tempSteamStrings = new Dictionary<CSteamID, string>();
    
    private void Update()
    {
        if (ConfigurationHandler.MenuAction != null && ConfigurationHandler.MenuAction.WasPerformedThisFrame() && ModConfigurationUI.Instance != null && (PlayerConnectionLogAwakePatch.isHost || GameHandler.GetService<RichPresenceService>()._presence.State == RichPresenceState.Status_MainMenu))
        {
            ModConfigurationUI.Instance.ToggleMenu();
        }

        //TODO: temp
        if (Input.GetKeyDown(KeyCode.Z))
        {
            if (GameObject.Find("FriendLobbyUI") == null)
            {
                GameObject original = GameObject.Find("NextLevelUI");
                if (original == null)
                {
                    UnlimitedLogger.GetInstance().DebugMessage(LogLevel.Error,DebugLogType.SteamLobbyLogic, $"Invite UI couldn't be made, original UI is not found");
                    return;
                }
                GameObject unlimitedLobbyUI = Instantiate(original, original.transform.parent);
                unlimitedLobbyUI.gameObject.name = "FriendLobbyUI";
                unlimitedLobbyUI.AddComponent<FriendLobbyMenu>();
            }
        }
    }

    void OnDestroy()
    {
        _harmony.UnpatchSelf();
        Destroy(_modUIGameObject);
        UnlimitedLogger.GetInstance().DebugMessage(LogLevel.Info, DebugLogType.PluginGeneralLogic, $"Plugin {Name} unloaded!");
    }
}