using HarmonyLib;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

namespace GunsawAP;

[HarmonyPatch(typeof(MissionSelect), "TryLoadMission")]
// Handles the locking and unlocking of levels
class MissionLockerPatch
{
    private static Dictionary<int, string> IndexToLevelName = new()
    {
        {0,"Basic Training Unlock"},
        {1,"Lock Break Unlock"},
        {2,"Box Check Unlock"},
        {3,"Green Skies Unlock"},
        {4,"Zigzag Unlock"},
        {5,"Downdrops Unlock"},
        {6,"Crush Forces Unlock"},
        {7,"Mount Basins Unlock"},
        {8,"Blue Sewers Unlock"},
        {9,"Weird Technology Unlock"},
        {10,"Foggy Whites Unlock"},
        {11,"Rooftops Unlock"},
        {12,"Vanished Forts Unlock"},
        {13,"Acid Plants Unlock"},
        {14,"Trash Containment Unlock"},
        {15,"Belt Dropdown Unlock"},
    };
    static bool Prefix(MissionSelect __instance, int index)
    {
        if (IndexToLevelName.TryGetValue(index, out string name))
        {
            if (APClientClass.UnlockedLevels.Contains(name))
            {
                SceneLoader.main.LoadScene(__instance.missions[index].sceneName);
            }
            else
            {
                APCanvas.EnqueueArchipelagoNotification("Level locked!",0);
            }
        }
        return false;
    }
}
