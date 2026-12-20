using HarmonyLib;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GunsawAP;

[HarmonyPatch(typeof(MainMenuManager), "ToLevelEditor")]
// Prevents accessing the level editor when the mod is loaded
class LevelEditorRemoverPatch
{
    static bool Prefix(MainMenuManager __instance)
    {
        APCanvas.EnqueueArchipelagoNotification("The level editor is disabled while the Archipelago mod is loaded!", 0);
        return false;
    }
}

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

[HarmonyPatch(typeof(MissionManager), "IntToRank")]
// Checks Ranksanity locations on level clear
class RanksanityChecks
{
    private static Dictionary<string, List<long>> LevelNameToLocationIDs = new()
    {
        {"tutorial1",[51623400, 51623401, 51623402, 51623403, 51623404, 51623405, 51623406, 51623407]}, // Basic Training
        {"actualLevel1",[51623408, 51623409, 51623410, 51623411, 51623412, 51623413, 51623414, 51623415]}, // Lock Break
        {"campaign3",[51623416, 51623417, 51623418, 51623419, 51623420, 51623421, 51623422, 51623423]}, // Box Check
        {"campaign4",[51623424, 51623425, 51623426, 51623427, 51623428, 51623429, 51623430, 51623431]}, // Green Skies
        {"campaign5",[51623432, 51623433, 51623434, 51623435, 51623436, 51623437, 51623438, 51623439]}, // Zigzag
        {"campaign6",[51623440, 51623441, 51623442, 51623443, 51623444, 51623445, 51623446, 51623447]}, // Downdrops
        {"campaign7",[51623448, 51623449, 51623450, 51623451, 51623452, 51623453, 51623454, 51623455]}, // Crush Forces
        {"campaign8",[51623456, 51623457, 51623458, 51623459, 51623460, 51623461, 51623462, 51623463]}, // Mount Basins
        {"campaign9",[51623464, 51623465, 51623466, 51623467, 51623468, 51623469, 51623470, 51623471]}, // Blue Sewers
        {"campaign10",[51623472, 51623473, 51623474, 51623475, 51623476, 51623477, 51623478, 51623479]}, // Weird Technology
        {"campaign11",[51623480, 51623481, 51623482, 51623483, 51623484, 51623485, 51623486, 51623487]}, // Foggy Whites
        {"campaign12",[51623488, 51623489, 51623490, 51623491, 51623492, 51623493, 51623494, 51623495]}, // Rooftops
        {"campaign13",[51623496, 51623497, 51623498, 51623499, 51623500, 51623501, 51623502, 51623503]}, // Vanished Forts
        {"campaign14",[51623504, 51623505, 51623506, 51623507, 51623508, 51623509, 51623510, 51623511]}, // Acid Plants
        {"SampleScene",[51623512, 51623513, 51623514, 51623515, 51623516, 51623517, 51623518, 51623519]}, // Trash Containment
        {"beautyLevel",[51623520, 51623521, 51623522, 51623523, 51623524, 51623525, 51623526, 51623527]}, // Belt Dropdown
    };
    static void Prefix(MissionManager __instance, int num)
    {
        if (LevelNameToLocationIDs.TryGetValue(SceneManager.GetActiveScene().name, out List<long> locIDs))
        {
            APClientClass.ChecksToSend.Add(locIDs[0]); // always send level completion
            // take a range of all locations of the achieved rank or below, skipping the completion location because it was already added
            APClientClass.ChecksToSend.AddRange(locIDs.Skip(1).Take(Mathf.Clamp(num + 1, 0, locIDs.Count - 1)));
        }
    }
}