using HarmonyLib;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

namespace GunsawAP;

[HarmonyPatch(typeof(BodyScript), "Death")]
// Checks an enemy's respective location when they are killed
class EnemysanityBodyDeathPatch
{
    private static Dictionary<string, long> EnemyLocations = new()
    { // SceneName_ObjectParent/GameObjectName, LocationID
        { "tutorial1_Level2/BaseEnemy", 51623000 }, // Basic Training - First Elevator Experiment
        { "tutorial1_Level2/MilkyEnemy", 51623001 }, // Basic Training - Crate Drop Milky
        { "tutorial1_Level2/BaseEnemy (1)", 51623002 }, // Basic Training - Death Tutorial Experiment 1
        { "tutorial1_Level2/BaseEnemy (2)", 51623003 }, // Basic Training - Death Tutorial Experiment 2
        { "tutorial1_Level2/BaseEnemy (3)", 51623004 }, // Basic Training - After Swimming Tutorial Experiment
        { "tutorial1_Level2/BaseEnemy (4)", 51623005 }, // Basic Training - Weapon Types Tutorial Experiment
        { "tutorial1_Level2/BaseEnemy (5)", 51623006 }, // Basic Training - Health Tutorial Experiment
        { "tutorial1_Level2/BaseEnemy (6)", 51623007 }, // Basic Training - Focus Tutorial Experiment
        { "tutorial1_BaseEnemy", 51623009 }, // Basic Training - Beneath Facility Experiment 1
        { "tutorial1_BaseEnemy (1)", 51623010 }, // Basic Training - Beneath Facility Experiment 2
        { "tutorial1_BaseEnemy (2)", 51623011 }, // Basic Training - Beneath Facility Experiment 3
    };
    static void Prefix(BodyScript __instance)
    {
        if (!__instance.isAlive) return; // Death() gets called on every frame after the enemy dies (for some reason?????)
        if (!__instance.isPlayer && !__instance.wasAlly)
        {
            string enemyName = __instance.transform.parent.gameObject.name;
            string enemyParent;
            try
            {
                enemyParent = __instance.transform.parent.transform.parent.gameObject.name; // a bit of a mess honestly, but it works
            }
            catch
            {
                enemyParent = null;
            }
            string sceneName = SceneManager.GetActiveScene().name;
            string enemyIdentity;
            if (enemyParent != null)
            {
                enemyIdentity = $"{sceneName}_{enemyParent}/{enemyName}";
            }
            else
            {
                enemyIdentity = $"{sceneName}_{enemyName}";
            }
            if (EnemyLocations.TryGetValue(enemyIdentity, out long locID))
            {
                APClientClass.ChecksToSend.Add(locID);
            }
            else
            {
                Startup.Logger.LogError($"Enemy with identifier {enemyIdentity} has no assigned Enemysanity location!");
                APCanvas.EnqueueArchipelagoNotification($"Enemy with identifier {enemyIdentity} has no assigned Enemysanity location!", 3);
            }
        }
    }
}
