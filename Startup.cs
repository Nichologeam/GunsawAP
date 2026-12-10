using BepInEx;
using BepInEx.Logging;

namespace GunsawAP;

[BepInPlugin("nichologeam.gunsawAP", "GunsawAP", "0.0.1")]
public class Startup : BaseUnityPlugin
{
    internal static new ManualLogSource Logger;
    public static string GunsawAPVersion = "v0.0.1";
        
    private void Awake()
    {
        Logger = base.Logger;
        Logger.LogInfo($"GunsawAP {GunsawAPVersion} loaded sucessfully!");
    }
}
