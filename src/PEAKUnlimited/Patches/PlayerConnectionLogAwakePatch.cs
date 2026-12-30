using HarmonyLib;
using PEAKUnlimited.Localisation;
using Photon.Pun;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace PEAKUnlimited.Patches;

public class PlayerConnectionLogAwakePatch
{
    public static bool isHost = false;
    [HarmonyPatch(typeof(PlayerConnectionLog), nameof(PlayerConnectionLog.Awake))]
    [HarmonyPostfix]
    static void Postfix(PlayerConnectionLog __instance)
    {

        if (!isHost) return;
        if (GameObject.Find("AirportGateKiosk") == null) return;
        
        __instance.AddMessage($"{__instance.GetColorTag(__instance.joinedColor)} {LocalisationLoader.GetText(LocalisationKeys.OnJoinSummary.StartedWith)}: </color>{__instance.GetColorTag(__instance.userColor)} {LocalisationLoader.GetText(LocalisationKeys.OnJoinSummary.PluginTitle)} </color>");

        if (Plugin.ConfigurationHandler.IsLobbyDetailsEnabled)
        {
            __instance.AddMessage(
                $"{__instance.GetColorTag(__instance.joinedColor)} {LocalisationLoader.GetText(LocalisationKeys.Options.MaxPlayers)}: </color>{__instance.GetColorTag(__instance.userColor)} {ConfigurationHandler.ConfigMaxPlayers.Value} </color>");

            string isEnabled = LocalisationLoader.GetText(LocalisationKeys.OnJoinSummary.Enabled);
            if (!Plugin.ConfigurationHandler.IsExtraMarshmallowsEnabled)
            {
                isEnabled = LocalisationLoader.GetText(LocalisationKeys.OnJoinSummary.Disabled);
            }

            __instance.AddMessage(
                $"{__instance.GetColorTag(__instance.joinedColor)} {LocalisationLoader.GetText(LocalisationKeys.Options.ExtraCampfireFood)}: </color>{__instance.GetColorTag(__instance.userColor)} {isEnabled} </color>");

            isEnabled = LocalisationLoader.GetText(LocalisationKeys.OnJoinSummary.Enabled);
            if (!Plugin.ConfigurationHandler.IsExtraBackpacksEnabled)
            {
                isEnabled = LocalisationLoader.GetText(LocalisationKeys.OnJoinSummary.Disabled);
            }

            __instance.AddMessage(
                $"{__instance.GetColorTag(__instance.joinedColor)} {LocalisationLoader.GetText(LocalisationKeys.Options.ExtraBackpacks)}: </color>{__instance.GetColorTag(__instance.userColor)} {isEnabled} </color>");

            isEnabled = LocalisationLoader.GetText(LocalisationKeys.OnJoinSummary.Enabled);
            if (!Plugin.ConfigurationHandler.IsLateMarshmallowsEnabled)
            {
                isEnabled = LocalisationLoader.GetText(LocalisationKeys.OnJoinSummary.Disabled);
            }

            __instance.AddMessage(
                $"{__instance.GetColorTag(__instance.joinedColor)} {LocalisationLoader.GetText(LocalisationKeys.Options.LateJoinCampfireFood)}: </color>{__instance.GetColorTag(__instance.userColor)} {isEnabled} </color>");

            
            isEnabled = LocalisationLoader.GetText(LocalisationKeys.OnJoinSummary.Enabled);
            if (!Plugin.ConfigurationHandler.LockKiosk)
            {
                isEnabled = LocalisationLoader.GetText(LocalisationKeys.OnJoinSummary.Disabled);
            }

            __instance.AddMessage(
                $"{__instance.GetColorTag(__instance.joinedColor)} {LocalisationLoader.GetText(LocalisationKeys.Options.HostLockKiosk)}: </color>{__instance.GetColorTag(__instance.userColor)} {isEnabled} </color>");
            if (Plugin.ConfigurationHandler.CheatMarshmallows > 0)
            {
                __instance.AddMessage(
                    $"{__instance.GetColorTag(__instance.joinedColor)} {LocalisationLoader.GetText(LocalisationKeys.Options.CheatCampfireFood)}: </color>{__instance.GetColorTag(__instance.userColor)} {Plugin.ConfigurationHandler.CheatMarshmallows} </color>");
            }
            if (Plugin.ConfigurationHandler.CheatBackpacks > 0)
            {
                __instance.AddMessage(
                    $"{__instance.GetColorTag(__instance.joinedColor)} {LocalisationLoader.GetText(LocalisationKeys.Options.CheatBackpacks)}: </color>{__instance.GetColorTag(__instance.userColor)} {Plugin.ConfigurationHandler.CheatBackpacks} </color>");
            }
        }
        
        __instance.AddMessage($"{__instance.GetColorTag(__instance.joinedColor)} {LocalisationLoader.GetText(LocalisationKeys.OnJoinSummary.ConfigureWith)}: </color>{__instance.GetColorTag(__instance.userColor)} F2 </color>");

    }
}