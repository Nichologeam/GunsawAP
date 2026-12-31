using HarmonyLib;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements.Collections;

namespace GunsawAP;

public class DialogueHandler : MonoBehaviour
{
    public static Chatter currentChatter;
    public static void PlayerSay(string message)
    {
        if (!APCanvas.InGame) return;
        if (currentChatter == null)
        {
            APCanvas.EnqueueArchipelagoNotification("currentChatter is null!",3);
            return;
        }
        currentChatter.Say($"{message}\n\n\n\n", 100, 5); // newlines to offset the text, since it spawns inside the player's chest for some reason
    }
}

[HarmonyPatch(typeof(GameManager), "Switch")]
// Creates the appropriate dialogue box when switching characters (and spawning as one)
class SwitchCharacterDialogueCreator
{
    public static Dictionary<string, GameObject> SpeciesToTextPrefab = new()
    {
        {"experiment",Resources.Load("ExpFont") as GameObject},
        {"baron",Resources.Load("BarFont") as GameObject},
        {"chik",Resources.Load("AvyFont") as GameObject},
        {"chompy",Resources.Load("ChompFont") as GameObject},
        {"crystal",Resources.Load("CryFont") as GameObject},
        {"dune",Resources.Load("IckFont") as GameObject},
        {"icke",Resources.Load("IckFont") as GameObject},
        {"leapy",Resources.Load("LeapFont") as GameObject},
        {"milky",Resources.Load("MilkFont") as GameObject},
        {"orange",Resources.Load("OraFont") as GameObject},
        {"roza",Resources.Load("RozFont") as GameObject},
        {"shelly",Resources.Load("ShelFont") as GameObject},
        {"velvet",Resources.Load("VelFont") as GameObject},
        {"voyager",Resources.Load("CarFont") as GameObject}
    };
    static void Postfix(GameManager __instance)
    {
        GameObject head = PlayerScript.player.bodyScript.gameObject.transform.Find("Limbs/Head").gameObject;
        Chatter chatter = head.AddComponent<Chatter>();
        chatter.TextPrefab = SpeciesToTextPrefab.Get(PlayerScript.player.bodyScript.speciesName);
        DialogueHandler.currentChatter = chatter;
    }
}

[HarmonyPatch(typeof(Chatter), "OnWillRenderObject")]
// Stops reloading and damage lines from playing for the player, as these cause NullReferenceExceptions
class RenderChatterPlayerDisabler
{
    private static readonly AccessTools.FieldRef<Chatter, BodyScript> body = AccessTools.FieldRefAccess<Chatter, BodyScript>("body"); // this variable is private normally
    static bool Prefix(Chatter __instance)
    {
        if (body(__instance).isPlayer)
        {
            return false;
        }
        return true;
    }
}

[HarmonyPatch(typeof(Chatter), "Dismembered")]
// Stops dismemberment lines from playing for the player, as these cause NullReferenceExceptions
class DismemberChatterPlayerDisabler
{
    private static readonly AccessTools.FieldRef<Chatter, BodyScript> body = AccessTools.FieldRefAccess<Chatter, BodyScript>("body"); // this variable is private normally
    static bool Prefix(Chatter __instance)
    {
        if (body(__instance).isPlayer)
        {
            return false;
        }
        return true;
    }
}

[HarmonyPatch(typeof(Chatter), "Died")]
// Stops death lines from playing for the player, as these cause NullReferenceExceptions
class DeathChatterPlayerDisabler
{
    private static readonly AccessTools.FieldRef<Chatter, BodyScript> body = AccessTools.FieldRefAccess<Chatter, BodyScript>("body"); // this variable is private normally
    static bool Prefix(Chatter __instance)
    {
        if (body(__instance).isPlayer)
        {
            return false;
        }
        return true;
    }
}