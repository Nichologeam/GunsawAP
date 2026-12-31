using Archipelago.MultiClient.Net;
using UnityEngine;

namespace GunsawAP;

public class TrapHandler : MonoBehaviour
{
    public static ArchipelagoSession Client;
    public static TrapHandler instance;
    private static BodyScript tinyBody;
    private bool CanTrapsActivate()
    {
        return APCanvas.InGame && PlayerScript.player.bodyScript != null;
    }
    private void OnEnable()
    {
        instance = this;
        Client = APClientClass.session;
        Startup.Logger.LogMessage("TrapHandler Ready!");
    }
    public void ProcessTraps(string TrapName, string ItemSender)
    {
        switch (TrapName)
        {
            case "K/O Trap":
                if (CanTrapsActivate())
                {
                    PlayerScript.player.bodyScript.stamina = -300;
                }
                break;
            case "Butterfingers Trap":
                if (CanTrapsActivate())
                {
                    float chance = Random.Range(0f, 1f);
                    if (chance <= 0.25f) // 1 in 4
                    {
                        PlayerScript.player.bodyScript.DropAllWeapons();
                    }
                    else
                    {
                        PlayerScript.player.bodyScript.DropWeaponSingle();
                    }
                }
                break;
            case "Abomination Trap":
                if (CanTrapsActivate())
                {// esentially a copy of what the game does normally
                    GameObject abom = (GameObject)Instantiate(Resources.Load("Enemies/Abomination"), PlayerScript.player.bodyScript.mainTorso.transform.position, Quaternion.identity);
                    abom.GetComponentInChildren<BodyScript>().WakeUp();
                    Destroy(Instantiate(Resources.Load("Spawnables/BloodSplashBleed"), PlayerScript.player.bodyScript.mainTorso.transform.position, Quaternion.identity), 30f);
                    BodyScript abomBody = abom.GetComponentInChildren<BodyScript>();
                    GameManager.main.Switch(abomBody.limbs[0]);
                }
                break;
            case "Tiny Trap":
                if (CanTrapsActivate())
                {
                    tinyBody = PlayerScript.player.bodyScript;
                    tinyBody.UpdateScale(0.5f, false);
                    tinyBody.health /= 3f;
                    tinyBody.maxHealth /= 3f;
                    tinyBody.stamina /= 3f;
                    Invoke("Unshrink", 20); // lasts 20 seconds
                }
                break;
            default:
                Startup.Logger.LogError($"Trap item {TrapName} is unhandled!");
                APCanvas.EnqueueArchipelagoNotification($"Trap item {TrapName} is unhandled!",3);
                break;
        }
    }
    private void Unshrink()
    {
        if (CanTrapsActivate() && tinyBody != null) // if tinyBody is null, the player has died and switched bodies while tiny
        {
            tinyBody.UpdateScale(2f, false);
            tinyBody.health *= 3f;
            tinyBody.maxHealth *= 3f;
            tinyBody.stamina *= 3f;
        }
    }
}