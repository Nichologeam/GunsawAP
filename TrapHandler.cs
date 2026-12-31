using Archipelago.MultiClient.Net;
using UnityEngine;

namespace GunsawAP;

public class TrapHandler : MonoBehaviour
{
    public static ArchipelagoSession Client;
    public static TrapHandler instance;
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
                    BodyScript body = PlayerScript.player.bodyScript;
                    body.UpdateScale(0.5f, false);
                    body.health /= 3f;
                    body.maxHealth /= 3f;
                    body.stamina /= 3f;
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
        if (CanTrapsActivate())
        {
            BodyScript body = PlayerScript.player.bodyScript;
            body.UpdateScale(2f, false);
            body.health *= 3f;
            body.maxHealth *= 3f;
            body.stamina *= 3f;
        }
    }
}