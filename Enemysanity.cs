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
        {"campaign4_BaseEnemy", 51623037}, // Green Skies - First Outpost Lower Left Experiment 1
        {"campaign4_OrangeEnemy", 51623038}, // Green Skies - First Outpost Lower Left Orange
        {"campaign4_BaseEnemy (1)", 51623039}, // Green Skies - First Outpost Lower Left Experiment 2
        {"campaign4_BaseEnemy (3)", 51623040}, // Green Skies - First Outpost Upper Left Experiment
        {"campaign4_BaseEnemy (2)", 51623041}, // Green Skies - First Outpost Lower Middle Experiment
        {"campaign4_OrangeEnemy (2)", 51623042}, // Green Skies - First Outpost Upper Middle Orange
        {"campaign4_OrangeEnemy (1)", 51623043}, // Green Skies - First Outpost Lower Right Orange
        {"campaign4_BaseEnemy (4)", 51623044}, // Green Skies - First Outpost Rooftop Leftside Experiment
        {"campaign4_BaseEnemy (5)", 51623045}, // Green Skies - First Outpost Rooftop Rightside Experiment
        {"campaign4_OrangeEnemy (3)", 51623046}, // Green Skies - Second Outpost Lower Left Orange
        {"campaign4_BaseEnemy (6)", 51623047}, // Green Skies - Second Outpost Upper Right Experiment
        {"campaign4_BaseEnemy (7)", 51623048}, // Green Skies - Second Outpost Outside Experiment 1
        {"campaign4_OrangeEnemy (4)", 51623049}, // Green Skies - Second Outpost Outside Orange
        {"campaign4_BaseEnemy (8)", 51623050}, // Green Skies - Second Outpost Outside Experiment 2
        {"campaign4_BaseEnemy (9)", 51623051}, // Green Skies - Lake Experiment 1
        {"campaign4_OrangeEnemy (5)", 51623052}, // Green Skies - Lake Orange
        {"campaign4_BaseEnemy (10)", 51623053}, // Green Skies - Lake Experiment 2
        {"campaign4_OrangeEnemy (6)", 51623054}, // Green Skies - Third Outpost Lower Left Orange
        {"campaign4_BaseEnemy (11)", 51623055}, // Green Skies - Third Outpost Upper Left Experiment
        {"campaign4_BaseEnemy (12)", 51623056}, // Green Skies - Third Outpost Upper Right Experiment
        {"campaign4_BaseEnemy (13)", 51623057}, // Green Skies - Third Outpost Lower Right Experiment
        {"campaign5_MilkyEnemy", 51623058}, // Zigzag - Guard Milky
        {"campaign5_BaseEnemy", 51623059}, // Zigzag - Entryway Experiment
        {"campaign5_OrangeEnemy", 51623060}, // Zigzag - Entryway Orange
        {"campaign5_BaseEnemy (1)", 51623061}, // Zigzag - Entryway Elevator Experiment
        {"campaign5_BaseEnemy (2)", 51623062}, // Zigzag - Second Floor Experiment 1
        {"campaign5_MilkyEnemy (1)", 51623063}, // Zigzag - Second Floor Milky
        {"campaign5_OrangeEnemy (1)", 51623064}, // Zigzag - Second Floor Orange
        {"campaign5_BaseEnemy (3)", 51623065}, // Zigzag - Second Floor Experiment 2
        {"campaign5_BaseEnemy (4)", 51623066}, // Zigzag - Leftside Experiment
        {"campaign5_OrangeEnemy (2)", 51623067}, // Zigzag - Leftside Orange
        {"campaign5_BaseEnemy (6)", 51623068}, // Zigzag - Leftside Rooftop Experiment 1
        {"campaign5_BaseEnemy (7)", 51623069}, // Zigzag - Leftside Rooftop Experiment 2
        {"campaign5_BaseEnemy (8)", 51623070}, // Zigzag - Leftside Rooftop Experiment 3
        {"campaign5_BaseEnemy (5)", 51623071}, // Zigzag - Cargo Room Experiment
        {"campaign5_BaseEnemy (10)", 51623072}, // Zigzag - Big Room Fourth Floor Experiment
        {"campaign5_BaseEnemy (9)", 51623073}, // Zigzag - Big Room Rooftop Experiment
        {"campaign5_MilkyEnemy (2)", 51623074}, // Zigzag - Big Room Rooftop Milky
        {"campaign5_OrangeEnemy (3)", 51623075}, // Zigzag - Big Room Fourth Floor Orange
        {"campaign5_BaseEnemy (11)", 51623076}, // Zigzag - Big Room Third Floor Experiment
        {"campaign5_OrangeEnemy (4)", 51623077}, // Zigzag - Big Room Third Floor Orange
        {"campaign5_BaseEnemy (12)", 51623078}, // Zigzag - Big Room Second Floor Experiment
        {"campaign5_BaseEnemy (13)", 51623079}, // Zigzag - Big Room First Floor Experiment 1
        {"campaign5_MilkyEnemy (3)", 51623080}, // Zigzag - Big Room First Floor Milky
        {"campaign5_OrangeEnemy (5)", 51623081}, // Zigzag - Big Room Second Floor Orange
        {"campaign5_BasicEnemy (14)", 51623082}, // Zigzag - Big Room First Floor Experiment 2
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
