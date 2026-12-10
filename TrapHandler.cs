using Archipelago.MultiClient.Net;
using UnityEngine;

namespace GunsawAP;

public class TrapHandler : MonoBehaviour
{
    public static ArchipelagoSession Client;

    private void OnEnable()
    {
        Client = APClientClass.session;
        Startup.Logger.LogMessage("TrapHandler Ready!");
    }
    public void ProcessTraps(string TrapName, string ItemSender)
    {
        switch (TrapName)
        {
            case "Depression Trap":
                Vitals.happiness -= 20;
                plrcam.DoAlert($"{APLocale.Get("trap", APLocale.APLanguageType.UI)}{ItemSender}{APLocale.Get("depression", APLocale.APLanguageType.UI)}", false);
                break;
            case "Cave Ticks Trap":
                Instantiate(Resources.Load<GameObject>("caveticks"), gameObject.transform.position, Quaternion.identity);
                plrcam.DoAlert($"{APLocale.Get("trap", APLocale.APLanguageType.UI)}{ItemSender}{APLocale.Get("ticks", APLocale.APLanguageType.UI)}", false);
                break;
            case "Mindwipe Trap":
                plrcam.DoAlert($"{APLocale.Get("trap", APLocale.APLanguageType.UI)}{ItemSender}{APLocale.Get("mindwipe", APLocale.APLanguageType.UI)}", false);
                StartCoroutine(Mindwipe());
                break;
            default:
                Startup.Logger.LogError($"Trap item {TrapName} is unhandled!");
                APCanvas.EnqueueArchipelagoNotification($"{APLocale.Get("trap", APLocale.APLanguageType.UI)}{TrapName}{APLocale.Get("trapUnhandled", APLocale.APLanguageType.Errors)}",3);
                break;
        }
    }
}