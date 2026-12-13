using Archipelago.MultiClient.Net;
using UnityEngine;

namespace GunsawAP;

public class TrapHandler : MonoBehaviour
{
    public static ArchipelagoSession Client;
    public static TrapHandler instance;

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
            default:
                Startup.Logger.LogError($"Trap item {TrapName} is unhandled!");
                APCanvas.EnqueueArchipelagoNotification($"Trap item {TrapName} is unhandled!",3);
                break;
        }
    }
}