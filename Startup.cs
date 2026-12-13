using BepInEx;
using BepInEx.Logging;
using System.IO;
using UnityEngine;

namespace GunsawAP;

[BepInPlugin("nichologeam.gunsawAP", "GunsawAP", "0.0.1")]
public class Startup : BaseUnityPlugin
{
    internal static new ManualLogSource Logger;
    public static string GunsawAPVersion = "v0.0.1";
    public static AssetBundle apassets;
    GameObject Handler;
        
    private void Awake()
    {
        Logger = base.Logger;
        Logger.LogInfo($"GunsawAP {GunsawAPVersion} loaded sucessfully!");
        Handler = new GameObject("Archipelago Handler");
        DontDestroyOnLoad(Handler);
        apassets = AssetBundle.LoadFromFile(Path.Combine(BepInEx.Paths.PluginPath, "GunsawAP", "apassets"));
        var UI = Instantiate(apassets.LoadAsset<GameObject>("APCanvas"));
        DontDestroyOnLoad(UI);
        UI.AddComponent<APCanvas>();
    }
}
