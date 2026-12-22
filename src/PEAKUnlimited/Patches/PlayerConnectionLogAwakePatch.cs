using HarmonyLib;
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
        
        __instance.AddMessage($"{__instance.GetColorTag(__instance.joinedColor)} {MenuText.Pick("Lobby started with:", "房间已启用：")} </color>{__instance.GetColorTag(__instance.userColor)} PEAK Unlimited </color>");

        if (Plugin.ConfigurationHandler.IsLobbyDetailsEnabled)
        {
            __instance.AddMessage(
                $"{__instance.GetColorTag(__instance.joinedColor)} {MenuText.Pick("Max players:", "人数上限：")} </color>{__instance.GetColorTag(__instance.userColor)} {ConfigurationHandler.ConfigMaxPlayers.Value} </color>");

            string isEnabled = MenuText.Pick("Enabled", "开启");
            if (!Plugin.ConfigurationHandler.IsExtraMarshmallowsEnabled)
            {
                isEnabled = MenuText.Pick("Disabled", "关闭");
            }

            __instance.AddMessage(
                $"{__instance.GetColorTag(__instance.joinedColor)} {MenuText.Pick("Extra marshmallows:", "额外棉花糖：")} </color>{__instance.GetColorTag(__instance.userColor)} {isEnabled} </color>");

            isEnabled = MenuText.Pick("Enabled", "开启");
            if (!Plugin.ConfigurationHandler.IsExtraBackpacksEnabled)
            {
                isEnabled = MenuText.Pick("Disabled", "关闭");
            }

            __instance.AddMessage(
                $"{__instance.GetColorTag(__instance.joinedColor)} {MenuText.Pick("Extra backpacks:", "额外背包：")} </color>{__instance.GetColorTag(__instance.userColor)} {isEnabled} </color>");

            isEnabled = MenuText.Pick("Enabled", "开启");
            if (!Plugin.ConfigurationHandler.IsLateMarshmallowsEnabled)
            {
                isEnabled = MenuText.Pick("Disabled", "关闭");
            }

            __instance.AddMessage(
                $"{__instance.GetColorTag(__instance.joinedColor)} {MenuText.Pick("Late join marshmallows:", "中途加入补充棉花糖：")} </color>{__instance.GetColorTag(__instance.userColor)} {isEnabled} </color>");

            
            isEnabled = MenuText.Pick("Enabled", "开启");
            if (!Plugin.ConfigurationHandler.LockKiosk)
            {
                isEnabled = MenuText.Pick("Disabled", "关闭");
            }

            __instance.AddMessage(
                $"{__instance.GetColorTag(__instance.joinedColor)} {MenuText.Pick("Host only kiosk:", "仅房主可开局：")} </color>{__instance.GetColorTag(__instance.userColor)} {isEnabled} </color>");
            if (Plugin.ConfigurationHandler.CheatMarshmallows > 0)
            {
                __instance.AddMessage(
                    $"{__instance.GetColorTag(__instance.joinedColor)} {MenuText.Pick("Cheat marshmallows:", "指定棉花糖数量：")} </color>{__instance.GetColorTag(__instance.userColor)} {Plugin.ConfigurationHandler.CheatMarshmallows} </color>");
            }
            if (Plugin.ConfigurationHandler.CheatBackpacks > 0)
            {
                __instance.AddMessage(
                    $"{__instance.GetColorTag(__instance.joinedColor)} {MenuText.Pick("Cheat backpacks:", "指定背包数量：")} </color>{__instance.GetColorTag(__instance.userColor)} {Plugin.ConfigurationHandler.CheatBackpacks} </color>");
            }
        }
        
        __instance.AddMessage($"{__instance.GetColorTag(__instance.joinedColor)} {MenuText.Pick("Configure PEAK Unlimited with:", "房间设置快捷键：")} </color>{__instance.GetColorTag(__instance.userColor)} {MenuText.KeyName(Plugin.ConfigurationHandler.ConfigMenuKey.Value)} </color>");

    }
}