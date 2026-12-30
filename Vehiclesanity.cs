using HarmonyLib;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine;

namespace GunsawAP;

[HarmonyPatch(typeof(VehicleBase), "EnterVehicle")]
// Checks an vehicle's respective location when it is entered
class VehiclesanityEnterPatch
{
    private static Dictionary<string, long> VehicleLocations = new()
    { // SceneName_ObjectParent/GameObjectName, LocationID
        {"tutorial1_GolfCart", 51623450}, // Basic Training - Beneath Facility Golf Cart 1
        {"tutorial1_GolfCart (1)", 51623451}, // Basic Training - Beneath Facility Golf Cart 2
        {"tutorial1_GoKart", 51623452}, // Basic Training - Beneath Facility Go-Kart
        {"campaign5_GolfCart", 51623454}, // Zigzag - Outside Golf Cart
        {"campaign8_Level/GolfCart", 51623455}, // Mount Basins - Starting Golf Cart
        {"campaign10_GoKart", 51623458}, // Weird Technology - Deep Lake Go-Kart
        {"campaign11_GolfCart", 51623459}, // Foggy Whites - Starting Golf Cart
        {"campaign11_GolfCart (1)", 51623460}, // Foggy Whites - Ending Golf Cart
        {"campaign12_GoKart (1)", 51623461}, // Rooftops - Descending Pillars Go-Kart
        {"campaign13_GolfCart (2)", 51623463}, // Vanished Forts - Starting Golf Cart
        {"campaign13_GolfCart", 51623464}, // Vanished Forts - Ice Pool Golf Cart
        {"campaign13_GolfCart (1)", 51623465}, // Vanished Forts - Ending Golf Cart
    };
    private static float vehicleCheckTime = 1.5f;
    static void Postfix(VehicleBase __instance, BodyScript body)
    {
        if (__instance.occupant == null || !body.inVehicle) return; // the attempt to enter failed
        if (!body.isPlayer) return; // someone entered that wasn't the current player
        string objectName = __instance.gameObject.name;
        string objectParent;
        try
        {
            objectParent = __instance.transform.parent.gameObject.name;
        }
        catch
        {
            objectParent = null;
        }
        string sceneName = SceneManager.GetActiveScene().name;
        string vehicleIdentity;
        if (objectParent != null)
        {
            vehicleIdentity = $"{sceneName}_{objectParent}/{objectName}";
        }
        else
        {
            vehicleIdentity = $"{sceneName}_{objectName}";
        }
        if (vehicleIdentity == "beautyLevel_Level/MilkyEnemy" || vehicleIdentity == "beautyLevel_Level/CarverEnemy")
        {
            vehicleIdentity = $"{vehicleIdentity}_{__instance.transform.parent.GetSiblingIndex()}"; // there are two enemies with this ID. seperate with Sibling Index.
        }
        if (VehicleLocations.TryGetValue(vehicleIdentity, out long locID))
        {
            APClientClass.ChecksToSend.Add(locID);
        }
        else
        {
            Startup.Logger.LogError($"Vehicle with identifier {vehicleIdentity} has no assigned Vehiclesanity location!");
            APCanvas.EnqueueArchipelagoNotification($"Vehicle with identifier {vehicleIdentity} has no assigned Vehiclesanity location!", 3);
        }
    }
    public static void CheckForVehicles()
    {
        vehicleCheckTime -= Time.deltaTime;
        if (vehicleCheckTime < 0)
        {
            switch (SceneManager.GetActiveScene().name)
            {
                case "actualLevel1":
                    if (GameManager.main.IsOnscreen(new Vector2(-180, -45)))
                    {
                        APClientClass.ChecksToSend.Add(51623453); // Lock Break - Starting Area Golf Cart
                    }
                    break;
                case "campaign8":
                    if (GameManager.main.IsOnscreen(new Vector2(-117, 17)))
                    {
                        APClientClass.ChecksToSend.Add(51623456); // Mount Basins - Hunter Golf Cart
                    }
                    if (GameManager.main.IsOnscreen(new Vector2(-110, 17)))
                    {
                        APClientClass.ChecksToSend.Add(51623457); // Mount Basins - Hunter Go-Kart
                    }
                    break;
                default:
                    // not in a level that has non-enterable vehicles
                    break;
            }
            vehicleCheckTime = 1.5f;
        }
    }
}
