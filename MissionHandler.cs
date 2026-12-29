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
        {"tutorial1",[51623600, 51623601, 51623602, 51623603, 51623604, 51623605, 51623606, 51623607]}, // Basic Training
        {"actualLevel1",[51623608, 51623609, 51623610, 51623611, 51623612, 51623613, 51623614, 51623615]}, // Lock Break
        {"campaign3",[51623616, 51623617, 51623618, 51623619, 51623620, 51623621, 51623622, 51623623]}, // Box Check
        {"campaign4",[51623624, 51623625, 51623626, 51623627, 51623628, 51623629, 51623630, 51623631]}, // Green Skies
        {"campaign5",[51623632, 51623633, 51623634, 51623635, 51623636, 51623637, 51623638, 51623639]}, // Zigzag
        {"campaign6",[51623640, 51623641, 51623642, 51623643, 51623644, 51623645, 51623646, 51623647]}, // Downdrops
        {"campaign7",[51623648, 51623649, 51623650, 51623651, 51623652, 51623653, 51623654, 51623655]}, // Crush Forces
        {"campaign8",[51623656, 51623657, 51623658, 51623659, 51623660, 51623661, 51623662, 51623663]}, // Mount Basins
        {"campaign9",[51623664, 51623665, 51623666, 51623667, 51623668, 51623669, 51623670, 51623671]}, // Blue Sewers
        {"campaign10",[51623672, 51623673, 51623674, 51623675, 51623676, 51623677, 51623678, 51623679]}, // Weird Technology
        {"campaign11",[51623680, 51623681, 51623682, 51623683, 51623684, 51623685, 51623686, 51623687]}, // Foggy Whites
        {"campaign12",[51623688, 51623689, 51623690, 51623691, 51623692, 51623693, 51623694, 51623695]}, // Rooftops
        {"campaign13",[51623696, 51623697, 51623698, 51623699, 51623700, 51623701, 51623702, 51623703]}, // Vanished Forts
        {"campaign14",[51623704, 51623705, 51623706, 51623707, 51623708, 51623709, 51623710, 51623711]}, // Acid Plants
        {"SampleScene",[51623712, 51623713, 51623714, 51623715, 51623716, 51623717, 51623718, 51623719]}, // Trash Containment
        {"beautyLevel",[51623720, 51623721, 51623722, 51623723, 51623724, 51623725, 51623726, 51623727]}, // Belt Dropdown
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