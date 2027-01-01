using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using System;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace GunsawAP;

[BepInPlugin("nichologeam.gunsawAP", "GunsawAP", "0.1.0")]
public class Startup : BaseUnityPlugin
{
    internal static new ManualLogSource Logger;
    public static string GunsawAPVersion = "v0.1.0";
    public static string[] CompatableAPWorldVersions = ["v0.1.0"];
    public static AssetBundle apassets;
    private static Harmony apHarmony;
    private static bool settingsExtended = false;
    GameObject Handler;
        
    private void Awake()
    {
        Logger = base.Logger;
        Logger.LogInfo($"GunsawAP {GunsawAPVersion} loaded sucessfully!");
        Handler = new GameObject("Archipelago Handler");
        DontDestroyOnLoad(Handler);
        Handler.AddComponent<TrapHandler>();
        apassets = AssetBundle.LoadFromFile(Path.Combine(BepInEx.Paths.PluginPath, "GunsawAP", "apassets"));
        var UI = Instantiate(apassets.LoadAsset<GameObject>("APCanvas"));
        DontDestroyOnLoad(UI);
        UI.AddComponent<APCanvas>();
        apHarmony = new Harmony("nichologeam.cuap.harmony");
        apHarmony.PatchAll();
        Logger.LogInfo("Harmony patches applied!");
        PlayerPrefs.SetInt("progress", 16); // unlock all levels
        SceneManager.sceneLoaded += SawianUnlocks.SetSwapability;
        SceneManager.sceneLoaded += SettingsMenuExtension;
    }
    private void SettingsMenuExtension(Scene scene = new Scene(), LoadSceneMode mode = LoadSceneMode.Single)
    {
        if (scene.name == "LevelSelect" && !settingsExtended)
        {
            // Find exiting menu GameObjects
            GameObject settingsMenu = GameObject.Find("Canvas/Settings");
            GameObject audioButton = settingsMenu.transform.Find("SettingsSelect").gameObject;
            audioButton.GetComponent<Button>().onClick.Invoke(); // ensure audio tab is selected (should be, but just to be safe)
            GameObject videoButton = settingsMenu.transform.Find("SettingsSelect (1)").gameObject;
            GameObject gameplayButton = settingsMenu.transform.Find("SettingsSelect (2)").gameObject;
            GameObject characterButton = settingsMenu.transform.Find("SettingsSelect (3)").gameObject;
            GameObject controlsButton = settingsMenu.transform.Find("SettingsSelect (4)").gameObject;
            GameObject audioTab = settingsMenu.transform.Find("AudioSettings").gameObject;
            // Create Archipelago Tab
            GameObject apTab = Instantiate(audioTab, settingsMenu.transform); // duplicate the audio tab
            apTab.name = "ArchipelagoSettings";
            apTab.SetActive(false);
            // Add new tab functionality to existing buttons
            audioButton.GetComponent<Button>().onClick.AddListener(() => apTab.SetActive(false)); // this is also how the game does it
            videoButton.GetComponent<Button>().onClick.AddListener(() => apTab.SetActive(false));
            gameplayButton.GetComponent<Button>().onClick.AddListener(() => apTab.SetActive(false));
            characterButton.GetComponent<Button>().onClick.AddListener(() => apTab.SetActive(false));
            controlsButton.GetComponent<Button>().onClick.AddListener(() => apTab.SetActive(false));
            // Create Archipelago button
            GameObject apButton = Instantiate(audioButton, settingsMenu.transform); // duplicate the audio button
            apButton.GetComponent<TMP_Text>().text = "Archipelago";
            Button apButtonAction = apButton.GetComponent<Button>();
            apButtonAction.onClick.AddListener(() => audioTab.SetActive(false)); // again, this is how the game does it
            apButtonAction.onClick.AddListener(() => settingsMenu.transform.Find("VideoSettings").gameObject.SetActive(false));
            apButtonAction.onClick.AddListener(() => settingsMenu.transform.Find("GameplaySettings").gameObject.SetActive(false));
            apButtonAction.onClick.AddListener(() => settingsMenu.transform.Find("CrosshairSettings").gameObject.SetActive(false));
            apButtonAction.onClick.AddListener(() => settingsMenu.transform.Find("ControlSettings").gameObject.SetActive(false));
            apButtonAction.onClick.AddListener(() => apTab.SetActive(true));
            // Move existing buttons to account for Archipelago button (would be easier if the game used a layout group)
            audioButton.transform.localPosition = new Vector3(-600, 407.4805f, 0); // TODO: these probably break on aspect ratios other than 16:9
            videoButton.transform.localPosition = new Vector3(-360, 407.4805f, 0);
            gameplayButton.transform.localPosition = new Vector3(-120, 407.4805f, 0);
            characterButton.transform.localPosition = new Vector3(120, 407.4805f, 0);
            controlsButton.transform.localPosition = new Vector3(360, 407.4805f, 0);
            apButton.transform.localPosition = new Vector3(600, 407.4805f, 0);
            // Edit new tab to be for Archipelago
            apTab.transform.Find("Category").GetComponent<TMP_Text>().text = "Archipelago"; // menu title
            apTab.transform.Find("MainName (1)").GetComponent<TMP_Text>().text = "DeathLink Severity"; // first option name
            apTab.transform.Find("description").GetComponent<TMP_Text>().text = "Left = Disabled, Middle = Die, Right = Die + Lose All Swap Charges"; // first option description
            Slider dlModeSlider = apTab.transform.Find("Slider").GetComponent<Slider>(); // first option value
            dlModeSlider.minValue = 0;
            dlModeSlider.maxValue = 2;
            dlModeSlider.wholeNumbers = true;
            dlModeSlider.onValueChanged.RemoveAllListeners();
            dlModeSlider.onValueChanged.AddListener((value) => DeathLinkHandler.ChangeDLMode(Convert.ToInt32(value)));
            dlModeSlider.SetValueWithoutNotify(DeathLinkHandler.dlSeverity);
            GameObject slotNameTitle = apTab.transform.Find("MainName (3)").gameObject;
            GameObject slotNameDesc = apTab.transform.Find("description (2)").gameObject;
            Toggle slotNameToggle = apTab.transform.Find("WhineToggle").GetComponent<Toggle>();
            slotNameTitle.transform.localPosition = apTab.transform.Find("MainName (2)").localPosition; // moving fourth option up to the position of the second one
            slotNameDesc.transform.localPosition = apTab.transform.Find("description (1)").localPosition;
            slotNameToggle.gameObject.transform.localPosition = apTab.transform.Find("Slider (1)").localPosition; // TODO: offset to the right. minor issue
            slotNameTitle.GetComponent<TMP_Text>().text = "Enemy Slot Names";
            slotNameDesc.GetComponent<TMP_Text>().text = "When enabled, enemies will sometimes have the name of other slots in the Multiworld.";
            slotNameToggle.onValueChanged.RemoveAllListeners();
            slotNameToggle.isOn = true;
            slotNameToggle.onValueChanged.AddListener((value) => SlotAliasNamePatch.addAliases = value);
            // Remove the unused options
            Destroy(apTab.transform.Find("MainName (2)").gameObject);
            Destroy(apTab.transform.Find("Slider (1)").gameObject);
            Destroy(apTab.transform.Find("description (1)").gameObject);
            Destroy(apTab.transform.Find("MainName (5)").gameObject);
            Destroy(apTab.transform.Find("Slider (2)").gameObject);
            Destroy(apTab.transform.Find("description (4)").gameObject);
            // Don't allow access to menu if disconnected
            GameObject.Find("Canvas/Title/Title (2)").GetComponent<Button>().onClick.AddListener(() => EnableButtonIfConnected(apButtonAction));
            settingsExtended = true;
        }
        else if (scene.name != "LevelSelect")
        {
            settingsExtended = false;
        }
    }
    private void EnableButtonIfConnected(Button button)
    {
        if (APClientClass.IsConnected())
        {
            button.interactable = true;
        }
        else
        {
            button.interactable = false;
        }
    }
}
