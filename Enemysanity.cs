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
        {"tutorial1_Level2/BaseEnemy", 51623000}, // Basic Training - First Elevator Experiment
        {"tutorial1_Level2/MilkyEnemy", 51623001}, // Basic Training - Crate Drop Milky
        {"tutorial1_Level2/BaseEnemy (1)", 51623002}, // Basic Training - Death Tutorial Experiment 1
        {"tutorial1_Level2/BaseEnemy (2)", 51623003}, // Basic Training - Death Tutorial Experiment 2
        {"tutorial1_Level2/BaseEnemy (3)", 51623004}, // Basic Training - After Swimming Tutorial Experiment
        {"tutorial1_Level2/BaseEnemy (4)", 51623005}, // Basic Training - Weapon Types Tutorial Experiment
        {"tutorial1_Level2/BaseEnemy (5)", 51623006}, // Basic Training - Health Tutorial Experiment
        {"tutorial1_Level2/BaseEnemy (6)", 51623007}, // Basic Training - Focus Tutorial Experiment
        {"tutorial1_BaseEnemy", 51623009}, // Basic Training - Beneath Facility Experiment 1
        {"tutorial1_BaseEnemy (1)", 51623010}, // Basic Training - Beneath Facility Experiment 2
        {"tutorial1_BaseEnemy (2)", 51623011}, // Basic Training - Beneath Facility Experiment 3
        {"actualLevel1_Level2/BaseEnemy", 51623012}, // Lock Break - First Experiment
        {"actualLevel1_Level2/BaseEnemy (1)", 51623013}, // Lock Break - Large Elevator Experiment
        {"actualLevel1_Level2/BaseEnemy (2)", 51623014}, // Lock Break - Large Elevator Top Experiment 1
        {"actualLevel1_Level2/BaseEnemy (3)", 51623015}, // Lock Break - Large Elevator Top Experiment 2
        {"actualLevel1_Level2/BaseEnemy (4)", 51623016}, // Lock Break - Crate Drop Experiment
        {"actualLevel1_Level2/BaseEnemy (8)", 51623017}, // Lock Break - Zigzag Hallway Experiment 1
        {"actualLevel1_Level2/BaseEnemy (7)", 51623018}, // Lock Break - Zigzag Hallway Experiment 2
        {"actualLevel1_Level2/BaseEnemy (6)", 51623019}, // Lock Break - Zigzag Hallway Experiment 3
        {"actualLevel1_Level2/BaseEnemy (5)", 51623020}, // Lock Break - Zigzag Hallway Experiment 4
        {"actualLevel1_Level2/BaseEnemy (10)", 51623021}, // Lock Break - Final Hallway Experiment 1
        {"actualLevel1_Level2/BaseEnemy (11)", 51623022}, // Lock Break - Final Hallway Experiment 2
        {"actualLevel1_Level2/OrangeEnemy", 51623023}, // Lock Break - Lock C Orange
        {"campaign3_Level/BaseEnemy (1)", 51623024}, // Box Check - Entryway Experiment 1
        {"campaign3_Level/BaseEnemy", 51623025}, // Box Check - Entryway Experiment 2
        {"campaign3_OrangeEnemy", 51623026}, // Box Check - First Hallway Orange 1
        {"campaign3_Level/BaseEnemy (3)", 51623027}, // Box Check - First Hallway Experiment 1
        {"campaign3_Level/BaseEnemy (4)", 51623028}, // Box Check - First Hallway Experiment 2
        {"campaign3_Level/OrangeEnemy", 51623029}, // Box Check - First Hallway Orange 2
        {"campaign3_Level/OrangeEnemy (1)", 51623030}, // Box Check - First Hallway Orange 3
        {"campaign3_Level/BaseEnemy (6)", 51623031}, // Box Check - Second Hallway Experiment
        {"campaign3_Level/BaseEnemy (7)", 51623032}, // Box Check - Third Hallway Experiment 1
        {"campaign3_Level/BaseEnemy (8)", 51623033}, // Box Check - Third Hallway Experiment 2
        {"campaign3_OrangeEnemy (2)", 51623034}, // Box Check - Fourth Hallway Orange
        {"campaign3_Level/BaseEnemy (10)", 51623035}, // Box Check - Door A Experiment
        {"campaign3_Level/BaseEnemy (11)", 51623036}, // Box Check - Door A Elevator Experiment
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
