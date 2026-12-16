using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GunsawAP;

[BepInPlugin("nichologeam.gunsawAP", "GunsawAP", "0.0.1")]
public class Startup : BaseUnityPlugin
{
    internal static new ManualLogSource Logger;
    public static string GunsawAPVersion = "v0.0.1";
    public static AssetBundle apassets;
    private static Harmony apHarmony;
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
        apHarmony = new Harmony("nichologeam.cuap.harmony");
        apHarmony.PatchAll();
        Logger.LogInfo("Harmony patches applied!");
        PlayerPrefs.SetInt("progress", 16); // unlock all levels
        SceneManager.sceneLoaded += SawianUnlocks.SetSwapability;
    }
}
