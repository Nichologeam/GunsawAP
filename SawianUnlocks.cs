using HarmonyLib;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GunsawAP;

public class SawianUnlocks : MonoBehaviour
{
    public static Dictionary<int, int> UnlockedSawians = new Dictionary<int, int>()
    {
        {0,0},
        {1,0},
        {2,0},
        {3,0},
        {4,0},
        {5,0},
        {6,0},
        {7,0},
        {8,0},
        {9,0},
        {10,0},
        {11,0},
        {12,0},
        {13,0},
    };
    public static void SetSwapability(Scene scene = new Scene(), LoadSceneMode mode = LoadSceneMode.Single)
    {
        foreach (BodyScript instance in FindObjectsOfType<BodyScript>())
        {
            if (UnlockedSawians[instance.swapUnlockIndex] == 1 && instance.speciesName != "g4a")
            {
                instance.swappable = true;
            }
            else
            {
                instance.swappable = false;
            }
        }
    }
    public static void UpdatePlayerPrefs() // there's like 10 different basegame functions that change sawian unlocks, so I'll just do this
    {
        for (int i = 0; i < 14; i++)
        {
            int hasChar = PlayerPrefs.GetInt("charUnlocked" + i);
            if (hasChar != UnlockedSawians[i])
            {
                PlayerPrefs.SetInt("charUnlocked" + i, UnlockedSawians[i]);
            }
        }
    }
}