using Archipelago.MultiClient.Net.BounceFeatures.DeathLink;
using BepInEx;
using HarmonyLib;
using UnityEngine;

namespace GunsawAP;

public class DeathLinkHandler : MonoBehaviour
{
    public static bool DeathLinkEnabled = false;
    private static bool loseAllCharges = false;
    public static int dlSeverity;
    private static DeathLinkService dlService;
    public static void ChangeDLMode(int mode)
    {
        if (!APClientClass.IsConnected())
        {
            APCanvas.EnqueueArchipelagoNotification("Attempted to change DeathLink severity when not connected!", 3);
            return;
        }
        if (dlService == null)
        {
            dlService = APClientClass.dlService;
        }
        dlSeverity = mode;
        switch (mode)
        {
            case 0:
                dlService.DisableDeathLink();
                DeathLinkEnabled = false;
                loseAllCharges = false;
                break;
            case 1:
                if (!DeathLinkEnabled)
                {
                    dlService.EnableDeathLink();
                }
                DeathLinkEnabled = true;
                loseAllCharges = false;
                break;
            case 2:
                if (!DeathLinkEnabled)
                {
                    dlService.EnableDeathLink();
                }
                DeathLinkEnabled = true;
                loseAllCharges = true;
                break;
        }
    }
    public static void HandleDeathLink(DeathLink dl)
    {
        if (dlService == null)
        {
            dlService= APClientClass.dlService;
        }
        if (!DeathLinkEnabled)
        {
            Startup.Logger.LogWarning("Received a DeathLink packet while the client thought DeathLink was disabled. Ignoring and turning DeathLink off.");
            dlService.DisableDeathLink();
            return;
        }
        if (!APCanvas.InGame)
        {
            return; // not in-game, can't die
        }
        if (dl.Source == APClientClass.session.Players.ActivePlayer.Alias)
        {
            Startup.Logger.LogWarning("Received a DeathLink from ourselves. Ignoring."); // this should be impossible, but better safe than sorry
            return;
        }
        if (PlayerScript.player.bodyScript != null)
        {
            PlayerScript.player.bodyScript.health = -1;
            APCanvas.EnqueueArchipelagoNotification(CreateDeathLinkMessage(dl), 0);
            if (loseAllCharges)
            {
                GameManager.main.swapAmount = 0;
            }
        }
    }
    public static string CreateDeathLinkMessage(DeathLink dl)
    {
        if (!dl.Cause.IsNullOrWhiteSpace())
        {
            if (dl.Cause.Contains(dl.Source))
            {
                return $"DeathLink: {dl.Cause}";
            }
            return $"DeathLink: {dl.Cause} ({dl.Source})";
        }
        else
        {
            return $"DeathLink: {dl.Source} died";
        }
    }
}

[HarmonyPatch(typeof(PlayerScript), "OnDied")]
// Sends a DeathLink on death if it is enabled
class DeathLinkOnDeathPatch
{
    private static readonly AccessTools.FieldRef<PlayerScript, bool> died = AccessTools.FieldRefAccess<PlayerScript, bool>("died"); // this variable is private normally
    static void Prefix(PlayerScript __instance)
    {
        if (!died(__instance) && DeathLinkHandler.DeathLinkEnabled)
        {
            APClientClass.dlService.SendDeathLink(new DeathLink(APClientClass.session.Players.ActivePlayer.Alias));
        }
    }
}