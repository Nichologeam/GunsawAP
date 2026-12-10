using BepInEx;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using UnityEngine;
using UnityEngine.UI;

namespace GunsawAP;

public class APCanvas : MonoBehaviour
{
    public static APCanvas instance;
    public static bool ShowMainGUI = true;
    public static bool ShowSkillTracker = false;
    public static bool skillsanityEnabled = false;
    public static string coloredAPText = "Archipelago";
    private readonly Color[] APTextColors = new Color[] // stores the Archipelago logo colors as Color32
    {// (too lazy to do proper conversion, so it's just the raw hex from the TMP <color> tags)
        new Color32(0xc9, 0x76, 0x82, 255), // top circle color
        new Color32(0x75, 0xc2, 0x75, 255), // top right
        new Color32(0xca, 0x94, 0xc2, 255), // bottom right
        new Color32(0xd9, 0xa0, 0x7d, 255), // bottom
        new Color32(0x76, 0x7e, 0xbd, 255), // bottom left
        new Color32(0xee, 0xe3, 0x91, 255), // top left
    };
    public GameObject ConnectionBackground;
    public GameObject ConnectedBackground;
    public TMP_InputField Ipporttext;
    public TMP_InputField Password;
    public TMP_InputField Slot;
    public Button ConnectButton;
    private static GameObject TextNotif1;
    private static TMP_Text Text1;
    private static GameObject TextNotif2;
    private static TMP_Text Text2;
    private static GameObject TextNotif3;
    private static TMP_Text Text3;
    private static GameObject ItemNotif;
    private static TMP_Text ItemText;
    private static bool ItemProcessing;
    private static GameObject HintNotif;
    private static TMP_Text HintText;
    private static bool HintProcessing;
    private static GameObject ErrorNotif;
    private static TMP_Text ErrorText;
    public static TMP_Text versionTag;
    private static bool ErrorProcessing;
    private static Queue<string> TextQueue = new Queue<string>();
    private static Queue<string> ItemQueue = new Queue<string>();
    private static Queue<string> HintQueue = new Queue<string>();
    private static Queue<string> ErrorQueue = new Queue<string>();
    public static bool DeathlinkEnabled = false;
    public static TMP_Text Status;
    public static bool InGame
    {
        get
        {
            var camera = GameObject.Find("Main Camera");
            return camera != null && camera.GetComponent<PlayerCamera>() != null;
        }
    }

    private void Start()
    {
        instance = this;
        ConnectionBackground = GameObject.Find("APCanvas(Clone)/APCanvas/Connection Background"); // containing object for the connection ui
        ConnectedBackground = GameObject.Find("APCanvas(Clone)/APCanvas/Connected Background"); // containing object for the connected ui
        TextNotif1 = GameObject.Find("APCanvas(Clone)/APCanvas/PrintJSON Notification 1");
        Text1 = TextNotif1.transform.Find("Message").gameObject.GetComponent<TMP_Text>();
        TextNotif2 = GameObject.Find("APCanvas(Clone)/APCanvas/PrintJSON Notification 2");
        Text2 = TextNotif2.transform.Find("Message").gameObject.GetComponent<TMP_Text>();
        TextNotif3 = GameObject.Find("APCanvas(Clone)/APCanvas/PrintJSON Notification 3");
        Text3 = TextNotif3.transform.Find("Message").gameObject.GetComponent<TMP_Text>();
        Ipporttext = GameObject.Find("APCanvas(Clone)/APCanvas/Connection Background/IPandPort").GetComponent<TMP_InputField>(); // address and port input
        Slot = GameObject.Find("APCanvas(Clone)/APCanvas/Connection Background/Slot").GetComponent<TMP_InputField>(); // slot name input
        Password = GameObject.Find("APCanvas(Clone)/APCanvas/Connection Background/Password").GetComponent<TMP_InputField>(); // password input
        ConnectButton = GameObject.Find("APCanvas(Clone)/APCanvas/Connection Background/Connect").GetComponent<Button>(); // connect to archipelago button
        Status = GameObject.Find("APCanvas(Clone)/APCanvas/Connected Background/Status").GetComponent<TMP_Text>(); // goal status tracker
        versionTag = GameObject.Find("APCanvas(Clone)/APCanvas/Version Tag").GetComponent<TMP_Text>();
        ConnectButton.onClick.AddListener(OnConnectPressed); // run connect function when button is pressed
        ItemNotif = GameObject.Find("APCanvas(Clone)/APCanvas/Item Notification");
        ItemText = GameObject.Find("APCanvas(Clone)/APCanvas/Item Notification/Notification Message").GetComponent<TMP_Text>();
        HintNotif = GameObject.Find("APCanvas(Clone)/APCanvas/Hint Notification");
        HintText = GameObject.Find("APCanvas(Clone)/APCanvas/Hint Notification/Notification Message").GetComponent<TMP_Text>();
        ErrorNotif = GameObject.Find("APCanvas(Clone)/APCanvas/Error Notification");
        ErrorText = GameObject.Find("APCanvas(Clone)/APCanvas/Error Notification/Notification Message").GetComponent<TMP_Text>();
        UpdateSkillsanityValues(0, 60);
        UpdateSkillsanityValues(1, 60);
        UpdateSkillsanityValues(2, 60);
        versionTag.text = $"Client: {Startup.GunsawAPVersion}";
        StartCoroutine(CycleAPColors());
        ConnectionBackground.transform.Find("Title").gameObject.GetComponent<TMP_Text>().text = APLocale.Get("disconnected", APLocale.APLanguageType.UI);
        ConnectedBackground.transform.Find("Title").gameObject.GetComponent<TMP_Text>().text = APLocale.Get("connected", APLocale.APLanguageType.UI);
        ItemNotif.transform.Find("greentext").gameObject.GetComponent<TMP_Text>().text = APLocale.Get("received", APLocale.APLanguageType.UI);
        HintNotif.transform.Find("yellowtext").gameObject.GetComponent<TMP_Text>().text = APLocale.Get("hint", APLocale.APLanguageType.UI);
        ErrorNotif.transform.Find("redtext").gameObject.GetComponent<TMP_Text>().text = APLocale.Get("error", APLocale.APLanguageType.UI);
        if (!File.Exists("ApConnection.txt")) return; // Read saved slot information from file
        var fileText = File.ReadAllText("ApConnection.txt").Replace("\r", "").Split('\n');
        Ipporttext.text = fileText[0];
        Password.text = fileText[1];
        Slot.text = fileText[2];
    }

    private void OnGUI()
    {
        if (Ipporttext is null) // some race condition nonsense can make Start fail to find input fields. just rerun Start if it happens.
        {
            Start();
            return;
        }
        if (!APClientClass.IsConnected())
        {
            ConnectionBackground.SetActive(true);
            ConnectedBackground.SetActive(false);
            APClientClass.Disconnect();
        }
        else
        {
            ConnectedBackground.SetActive(true);
            ConnectionBackground.SetActive(false);
        }
        if (!ShowMainGUI)
        {
            ConnectedBackground.SetActive(false);
            ConnectedBackground.SetActive(false);
        }
    }

    public void OnConnectPressed()
    {
        if (!Ipporttext.text.Equals("localhost"))
        {
            if (!Ipporttext.text.Contains(":"))
            {
                EnqueueArchipelagoNotification("Connection error: No server port was given.", 3);
                Startup.Logger.LogError("Connection error: No server port was given.");
                return;
            }
            var ipPortSplit = Ipporttext.text.Split(':');
            if (!int.TryParse(ipPortSplit[1], out var port))
            {
                EnqueueArchipelagoNotification($"Connection error: {ipPortSplit[1]} is not a valid port.", 3);
                Startup.Logger.LogError($"Connection error: {ipPortSplit[1]} is not a valid port.");
                return;
            }
        }
        var error = APClientClass.TryConnect(Ipporttext.text, Slot.text, Password.text);
        if (error is not null)
        {
            EnqueueArchipelagoNotification("Connection error: " + string.Join("\n", error), 3);
            Startup.Logger.LogError("Connection error: " + string.Join("\n", error));
            return;
        }
        File.WriteAllText("ApConnection.txt", $"{Ipporttext.text}\n{Password.text}\n{Slot.text}");
    }

    private void Update() => APClientClass.Update();

    private IEnumerator CycleAPColors()
    {
        int offset = 0;
        while (true)
        {
            var sb = new System.Text.StringBuilder();
            var baseText = "Archipelago";
            for (int i = 0; i < baseText.Length; i++) // "Archipelago" is 11 characters long
            {
                var color = APTextColors[(i - offset + APTextColors.Length) % APTextColors.Length];
                string hex = ColorUtility.ToHtmlStringRGB(color);
                sb.Append($"<color=#{hex}>{baseText[i]}");
            }
            sb.Append("<color=#FFFFFF>");
            coloredAPText = sb.ToString();
            offset = (offset + 1) % APTextColors.Length;
            yield return new WaitForSecondsRealtime(0.5f);
        }
    }

    public static void UpdateGUIDescriptions()
    {
        if (!InGame) return; // you can't see this on the main menu anyway
        switch (APClientClass.selectedGoal)
        {
            case 1:
                var maxDepth = (300 * APClientClass.DepthExtendersRecieved) + 300;
                Status.text =
                    $"""
                {APLocale.Get("reachDepth1", APLocale.APLanguageType.UI)}
                {APLocale.Get("reachDepth2", APLocale.APLanguageType.UI)}
                {APLocale.Get("reachDepth3", APLocale.APLanguageType.UI)}
                """;
                Status.text = Status.text.Replace("<gd>", $"{DepthChecks.instance.GoalDepth}m"); // gd for Goal Depth
                Status.text = Status.text.Replace("<de>", APClientClass.DepthExtendersRecieved.ToString()); // de for Depth Extenders
                Status.text = Status.text.Replace("<md>", $"{maxDepth}m"); // md for Max Depth
                break;
            case 2:
                Status.text =
                $"""
                {APLocale.Get("escapeOvergrown1", APLocale.APLanguageType.UI)}
                {APLocale.Get("escapeOvergrown2", APLocale.APLanguageType.UI)}
                {APLocale.Get("escapeOvergrown3", APLocale.APLanguageType.UI)}
                """;
                Status.text = Status.text.Replace("<lu>", APClientClass.DepthExtendersRecieved.ToString()); // lu for Layer Unlocks
                Status.text = Status.text.Replace("<dl>", LayerLocker.LayerIDToName[APClientClass.DepthExtendersRecieved]).Replace(" Unlock", ""); // dl for Deepest Layer
                break;
            case 3:
                Status.text =
                $"""
                {APLocale.Get("defeatElder1", APLocale.APLanguageType.UI)}
                {APLocale.Get("defeatElder2", APLocale.APLanguageType.UI)}
                """;
                Status.text = Status.text.Replace("<ou>", APClientClass.LayerUnlockDictionary.Contains("Overgrown Depths Unlock") ? "Unlocked" : "Locked"); // ou for Overgrown Unlocked
                break;
            case 4:
                Status.text =
                $"""
                {APLocale.Get("completeAscent", APLocale.APLanguageType.UI)}
                {APLocale.Get("escapeOvergrown2", APLocale.APLanguageType.UI)}
                {APLocale.Get("escapeOvergrown3", APLocale.APLanguageType.UI)}
                """;
                Status.text = Status.text.Replace("<lu>", APClientClass.DepthExtendersRecieved.ToString()); // lu for Layer Unlocks
                Status.text = Status.text.Replace("<dl>", LayerLocker.LayerIDToName[APClientClass.DepthExtendersRecieved]).Replace(" Unlock", ""); // dl for Deepest Layer
                break;
            case 5:
                Status.text =
                $"""
                {APLocale.Get("escapeContainment", APLocale.APLanguageType.UI)}
                {APLocale.Get("escapeOvergrown2", APLocale.APLanguageType.UI)}
                {APLocale.Get("escapeOvergrown3", APLocale.APLanguageType.UI)}
                """;
                Status.text = Status.text.Replace("<lu>", APClientClass.DepthExtendersRecieved.ToString()); // lu for Layer Unlocks
                Status.text = Status.text.Replace("<dl>", LayerLocker.LayerIDToName[APClientClass.DepthExtendersRecieved]).Replace(" Unlock", ""); // dl for Deepest Layer
                break;
            case 6:
                Status.text =
                $"""
                {APLocale.Get("M.E.R.C.", APLocale.APLanguageType.UI)}
                {APLocale.Get("escapeOvergrown2", APLocale.APLanguageType.UI)}
                {APLocale.Get("escapeOvergrown3", APLocale.APLanguageType.UI)}
                """;
                Status.text = Status.text.Replace("<lu>", APClientClass.DepthExtendersRecieved.ToString()); // lu for Layer Unlocks
                Status.text = Status.text.Replace("<dl>", LayerLocker.LayerIDToName[APClientClass.DepthExtendersRecieved]).Replace(" Unlock", ""); // dl for Deepest Layer
                break;
            default:
                Startup.Logger.LogError($"Incorrect goal number ({APClientClass.selectedGoal})");
                break;
        }
    }
    public static void EnqueueArchipelagoNotification(string text, int severity)
    {
        if (ThreadingHelper.Instance == null) // V5.0.2 causes BepInEx's bootstrapper to fail creating this, so we'll do it ourselves.
        {
            Startup.Logger.LogWarning("BepInEx.ThreadingHelper is null. Recreating...");
            var threadingHelperType = typeof(ThreadingHelper);
            var initializeMethod = threadingHelperType.GetMethod("Initialize", BindingFlags.Static | BindingFlags.NonPublic);
            initializeMethod!.Invoke(null, null);
        }
        switch (severity)
        {
            case 0:
                TextQueue.Enqueue(text);
                ThreadingHelper.Instance.StartSyncInvoke(() => instance.StartCoroutine(ProcessTextNotif()));
                break;
            case 1:
                ItemQueue.Enqueue(text);
                if (!ItemProcessing)
                {
                    ItemProcessing = true;
                    ThreadingHelper.Instance.StartSyncInvoke(() => instance.StartCoroutine(ProcessItemQueue()));
                }
                break;
            case 2:
                HintQueue.Enqueue(text);
                if (!HintProcessing)
                {
                    HintProcessing = true;
                    ThreadingHelper.Instance.StartSyncInvoke(() => instance.StartCoroutine(ProcessHintQueue()));
                }
                break;
            case 3:
                ErrorQueue.Enqueue(text);
                if (!ErrorProcessing)
                {
                    ErrorProcessing = true;
                    ThreadingHelper.Instance.StartSyncInvoke(() => instance.StartCoroutine(ProcessErrorQueue()));
                }
                break;
        }
    }

    private static IEnumerator ProcessTextNotif()
    {
        while (TextQueue.Count > 0)
        {
            if (!TextNotif1.activeSelf)
            {
                TextNotif1.SetActive(true);
                Text1.text = TextQueue.Dequeue();
                yield return new WaitForSecondsRealtime(5);
                TextNotif1.SetActive(false);
                yield return 0; // one frame of downtime to make it clearer that the next notification is a new one
            }
            else if (!TextNotif2.activeSelf)
            {
                TextNotif2.SetActive(true);
                Text2.text = TextQueue.Dequeue();
                yield return new WaitForSecondsRealtime(5);
                TextNotif2.SetActive(false);
                yield return 0; // one frame of downtime to make it clearer that the next notification is a new one
            }
            else if (!TextNotif3.activeSelf)
            {
                TextNotif3.SetActive(true);
                Text3.text = TextQueue.Dequeue();
                yield return new WaitForSecondsRealtime(5);
                TextNotif3.SetActive(false);
                yield return 0; // one frame of downtime to make it clearer that the next notification is a new one
            }
            yield return null;
        }
    }
    private static IEnumerator ProcessItemQueue()
    {
        while (ItemQueue.Count > 0)
        {
            ItemText.text = ItemQueue.Dequeue();
            ItemNotif.SetActive(true);
            Sound.Play("warning", Vector2.zero, true, false, null, 1.2f, 1f, false, false);
            yield return new WaitForSecondsRealtime(3);
            ItemNotif.SetActive(false);
            yield return 0; // one frame of downtime to make it clearer that the next item is a new one
        }
        ItemProcessing = false;
    }
    private static IEnumerator ProcessHintQueue()
    {
        while (HintQueue.Count > 0)
        {
            HintText.text = HintQueue.Dequeue();
            HintNotif.SetActive(true);
            Sound.Play("shuttleNotice", Vector2.zero, true, false, null, 0.6f, 1f, false, false);
            yield return new WaitForSecondsRealtime(5);
            HintNotif.SetActive(false);
            yield return 0; // one frame of downtime to make it clearer that the next hint is a new one
        }
        HintProcessing = false;
    }
    private static IEnumerator ProcessErrorQueue()
    {
        while (ErrorQueue.Count > 0)
        {
            ErrorText.text = ErrorQueue.Dequeue();
            ErrorNotif.SetActive(true);
            yield return new WaitForSecondsRealtime(10);
            ErrorNotif.SetActive(false);
            yield return 0; // one frame of downtime to make it clearer that the next error is a new one
        }
        ErrorProcessing = false;
    }

    public static void ChangeLanguage()
    {
        if (instance == null)
        {
            return;
        }
        instance.ConnectionBackground.transform.Find("Title").gameObject.GetComponent<TMP_Text>().text = APLocale.Get("disconnected", APLocale.APLanguageType.UI);
        instance.ConnectedBackground.transform.Find("Title").gameObject.GetComponent<TMP_Text>().text = APLocale.Get("connected", APLocale.APLanguageType.UI);
        ItemNotif.transform.Find("greentext").gameObject.GetComponent<TMP_Text>().text = APLocale.Get("received", APLocale.APLanguageType.UI);
        HintNotif.transform.Find("yellowtext").gameObject.GetComponent<TMP_Text>().text = APLocale.Get("hint", APLocale.APLanguageType.UI);
        ErrorNotif.transform.Find("redtext").gameObject.GetComponent<TMP_Text>().text = APLocale.Get("error", APLocale.APLanguageType.UI);
    }
}