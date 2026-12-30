using System.Collections.Generic;
using System.Linq;
using BepInEx.Logging;
using HarmonyLib;
using PEAKUnlimited.Util.Debugging;
using UnityEngine;

namespace PEAKUnlimited.Patches;

[HarmonyPatch(typeof(PeakHandler))]
public class PeakHandlerPatches
{
    [HarmonyPatch(nameof(PeakHandler.EndCutscene))]
    [HarmonyPrefix]
    static void EndCutscenePrefix(PeakHandler __instance)
    {
        if (!Plugin.ConfigurationHandler.AllScoutsHelicopter) return;
        UnlimitedLogger.GetInstance().DebugMessage(LogLevel.Info, DebugLogType.PatchingLogic, "EndCutscene Prefix called");

        int maxPlayers = Plugin.ConfigurationHandler.MaxPlayers;

        if (__instance.cutsceneScoutRefs == null || __instance.cutsceneScoutRefs.Length == 0)
        {
            UnlimitedLogger.GetInstance().DebugMessage(LogLevel.Info, DebugLogType.PatchingLogic, "cutsceneScoutRefs is null or empty");
            return;
        }

        if (__instance.cutsceneScoutRefs.Length >= maxPlayers)
        {
            UnlimitedLogger.GetInstance().DebugMessage(LogLevel.Info, DebugLogType.PatchingLogic, "Arrays are already large enough");
            return;
        }

        CustomizationRefs[] oldRefs = __instance.cutsceneScoutRefs;
        EndCutsceneScoutHelper[] oldAnims = __instance.cutsceneScoutAnims;

        GameObject templateRoot = oldRefs[0].transform.parent.gameObject;
        Transform parent = templateRoot.transform.parent;

        CustomizationRefs[] newRefs = new CustomizationRefs[maxPlayers];
        EndCutsceneScoutHelper[] newAnims = new EndCutsceneScoutHelper[maxPlayers];
        
        for (int i = 0; i < oldRefs.Length; i++)
        {
            newRefs[i] = oldRefs[i];
            newAnims[i] = oldAnims[i];
        }
        
        for (int i = oldRefs.Length; i < maxPlayers; i++)
        {
            UnlimitedLogger.GetInstance().DebugMessage(LogLevel.Info, DebugLogType.PatchingLogic, $"Creating a clone: P ({i + 1})");

            GameObject cloneRoot = Object.Instantiate(templateRoot, parent);
            cloneRoot.name = $"P ({i + 1})";

            CustomizationRefs cloneRef = cloneRoot.GetComponentInChildren<CustomizationRefs>(true);
            EndCutsceneScoutHelper cloneAnim = cloneRoot.GetComponentInChildren<EndCutsceneScoutHelper>(true);
            
            cloneRef.transform.name = $"Scout P{i + 1} Sit";

            cloneRoot.SetActive(false);

            newRefs[i] = cloneRef;
            newAnims[i] = cloneAnim;
        }

        __instance.cutsceneScoutRefs = newRefs;
        __instance.cutsceneScoutAnims = newAnims;

        UnlimitedLogger.GetInstance().DebugMessage(LogLevel.Info, DebugLogType.PatchingLogic, "Finished expanding arrays");
    }
    
    [HarmonyPatch(nameof(PeakHandler.SetCosmetics))]
    [HarmonyPostfix]
    static void SetCosmeticsPostfix(PeakHandler __instance, List<Character> characters)
    {
        if (!Plugin.ConfigurationHandler.AllScoutsHelicopter) return;
        
        UnlimitedLogger.GetInstance().DebugMessage(LogLevel.Info, DebugLogType.PatchingLogic, "SetCosmetics Postfix called");

        if (characters == null)
        {
            UnlimitedLogger.GetInstance().DebugMessage(LogLevel.Info, DebugLogType.PatchingLogic, "characters list is null");
            return;
        }

        UnlimitedLogger.GetInstance().DebugMessage(LogLevel.Info, DebugLogType.PatchingLogic, $"Total characters passed in: {characters.Count}");

        List<Character> valid = characters
            .Where(c => c.refs.stats.won)
            .OrderBy(c => c.photonView.ViewID)
            .ToList();

        UnlimitedLogger.GetInstance().DebugMessage(LogLevel.Info, DebugLogType.PatchingLogic, $"Valid (won) characters: {valid.Count}");

        if (valid.Count <= 4)
        {
            UnlimitedLogger.GetInstance().DebugMessage(LogLevel.Info, DebugLogType.PatchingLogic, "<= 4 players, nothing to extend");
            return;
        }

        List<AnimatedMouth> localMouths = (List<AnimatedMouth>)AccessTools
            .Field(typeof(PeakHandler), "localMouths")
            .GetValue(__instance);
        
        for (int i = 4; i < valid.Count && i < __instance.cutsceneScoutRefs.Length; i++)
        {
            UnlimitedLogger.GetInstance().DebugMessage(LogLevel.Info, DebugLogType.PatchingLogic, $"Processing extra player index {i}");

            Character character = valid[i];
            CustomizationRefs scout = __instance.cutsceneScoutRefs[i];

            if (scout == null)
            {
                UnlimitedLogger.GetInstance().DebugMessage(LogLevel.Info, DebugLogType.PatchingLogic, $"scout at index {i} is null");
                continue;
            }
            
            GameObject root = scout.transform.parent.gameObject;
            root.SetActive(true);

            character.refs.customization.SetCustomizationForRef(scout);

            if (character.data.isSkeleton)
                scout.SetSkeleton(true, false);

            BadgeUnlocker.SetBadges(character, scout.sashRenderer);

            AnimatedMouth mouth = scout.GetComponent<AnimatedMouth>();
            mouth.audioSource = character.GetComponent<AnimatedMouth>().audioSource;

            if (character.IsLocal)
            {
                UnlimitedLogger.GetInstance().DebugMessage(LogLevel.Info, DebugLogType.PatchingLogic, $"Adding local mouth for player {i}");
                localMouths.Add(mouth);
            }
        }
        
        int total = valid.Count;
        if (total > 1)
        {
            CustomizationRefs[] refs = __instance.cutsceneScoutRefs;

            Transform leftScout = refs[0].transform;
            Transform rightScout = refs[3].transform;

            float leftX = leftScout.localPosition.x;
            float rightX = rightScout.localPosition.x;

            UnlimitedLogger.GetInstance().DebugMessage(LogLevel.Info, DebugLogType.PatchingLogic, $"Repositioning & scaling {total} players");

            Vector3 originalScale = refs[0].transform.localScale;
            Vector3 originalScale2 = refs[0].transform.parent.localScale;
            for (int i = 0; i < total && i < refs.Length; i++)
            {
                CustomizationRefs scout = refs[i];
                if (scout == null)
                    continue;

                Transform root = scout.transform.parent;
                root.gameObject.SetActive(true);

                float t = (float) i / (total - 1);
                float newX = Mathf.Lerp(leftX, rightX, t);

                Vector3 position = scout.transform.localPosition;
                position.x = newX;
                scout.transform.localPosition = position;
                
                float scaleFactor = Mathf.Clamp(4f / total, 0.01f, 1f);
                scout.transform.localScale = originalScale * scaleFactor;
                //root.transform.localScale = originalScale2 * scaleFactor;
                root.localRotation = refs[0].transform.parent.localRotation;
            }
        }
    }
}