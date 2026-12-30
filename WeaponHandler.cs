using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using UnityEngine;

namespace GunsawAP;

[HarmonyPatch(typeof(BodyWepPickup), "Update")]
// IL edits to the Update function to prevent picking up locked weapons
// this was so much harder than it should have been. big shoutouts to harmony documentation, stack overflow, and random reddit posts from years ago
class WeaponPickupPatch
{
    private static readonly FieldInfo body = AccessTools.Field(typeof(BodyWepPickup), "body");
    private static readonly FieldInfo curDrop =  AccessTools.Field(typeof(BodyWepPickup), "curDrop");
    private static readonly MethodInfo GetKey = AccessTools.Method(typeof(Input), "GetKey", new[] {typeof(KeyCode)});
    private static readonly MethodInfo IsWeaponLockedPtr = AccessTools.Method(typeof(WeaponPickupPatch), "IsWeaponLocked");

    private static bool IsWeaponLocked(BodyScript body, DroppedWeapon weapon)
    {
        if (!APClientClass.weaponUnlocks) return false;
        if (APClientClass.UnlockedWeapons.Contains($"Weapon - {weapon.stats.name}"))
        {
            return false;
        }
        APCanvas.EnqueueArchipelagoNotification("This weapon is locked!", 0);
        return true;
    }

    static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    {// using System.Reflection.Emit.Labels would be easier, but the mscorelib.dll with this version of Harmony just... doesn't have it!
        List<CodeInstruction> codes = instructions.ToList(); // get the IL instructions of BodyWepPickup.Update()
        int walkIndex = codes.FindIndex(i => i.opcode == OpCodes.Ldstr && Equals(i.operand, "Walk"));
        int getKeyIndex = codes.FindIndex(walkIndex + 1, i => i.Calls(GetKey)); // this and the previous line (esentially) equate to `Input.GetKey(PlayerScript.player.keys["Walk"]))`
        CodeInstruction playerBranch = codes[getKeyIndex + 1]; // IL branch instruction if `Input.GetKey(PlayerScript.player.keys["Walk"]))` is false
        codes.InsertRange(getKeyIndex + 1, new[] // injecting new code
        {
            new CodeInstruction(OpCodes.Brtrue_S, playerBranch.operand),
            new CodeInstruction(OpCodes.Ldarg_0),
            new CodeInstruction(OpCodes.Ldfld, body),
            new CodeInstruction(OpCodes.Ldarg_0),
            new CodeInstruction(OpCodes.Ldfld, curDrop),
            new CodeInstruction(OpCodes.Call, IsWeaponLockedPtr)
        });
        // this essentially turns
        // if (this.body.isPlayer && Input.GetKeyDown(PlayerScript.player.keys["PickUp"]) && !Input.GetKey(PlayerScript.player.keys["Walk"]))
        // into
        // if (this.body.isPlayer && Input.GetKeyDown(PlayerScript.player.keys["PickUp"]) && !Input.GetKey(PlayerScript.player.keys["Walk"]) && IsWeaponLocked(this.body, this.curDrop))
        Startup.Logger.LogMessage("Weapon pickup checks successfully injected!");
        return codes;
    }
}

[HarmonyPatch(typeof(PlayerScript), "Start")]
// Drops a starting weapon if it is locked
class StartingWeaponDropPatch
{
    static void Postfix(PlayerScript __instance)
    {
        if (!APClientClass.weaponUnlocks) return;
        if (__instance.bodyScript == null) return; // unsure how this would ever happen, but better safe than sorry
        if (__instance.bodyScript.weapon == null) return;
        if (!APClientClass.UnlockedWeapons.Contains($"Weapon - {__instance.bodyScript.weapon.stats.name}"))
        {
            __instance.bodyScript.DropWeaponSingle();
        }
    }
}