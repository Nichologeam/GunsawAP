using HarmonyLib;
using UnityEngine;

namespace GunsawAP;

[HarmonyPatch(typeof(LevitatorScript), "TryGrab")]
// Prevents using telekinesis when the player doesn't have the item
class LevitatorPatch
{
    public static bool hasLevitator = false;
    static bool Prefix(LevitatorScript __instance)
    {
        if (!hasLevitator)
        {
            APCanvas.EnqueueArchipelagoNotification("Telekinesis is locked!", 0);
            return false;
        }
        return true;
    }
}

[HarmonyPatch(typeof(PlayerScript), "Update")]
// Disables slowmode when it is used while locked
class SlowmodePatch
{
    public static bool hasSlowmode = false;
    static void Prefix(PlayerScript __instance)
    {
        if (!hasSlowmode && __instance.inSlowmo)
        {
            APCanvas.EnqueueArchipelagoNotification("Slowmo is locked!", 0);
            __instance.inSlowmo = false;
            __instance.slowmoBar += 1f;
            __instance.slowmoSource.Stop();
            __instance.secondarySlowmoBarImage.transform.parent.gameObject.SetActive(false);
            Time.timeScale = 1f;
        }
    }
}