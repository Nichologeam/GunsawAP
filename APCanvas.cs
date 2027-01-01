using Archipelago.MultiClient.Net;
using Archipelago.MultiClient.Net.Enums;
using Archipelago.MultiClient.Net.MessageLog.Messages;
using Archipelago.MultiClient.Net.MessageLog.Parts;
using Archipelago.MultiClient.Net.Packets;
using BepInEx;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GunsawAP;

public class APCanvas : MonoBehaviour
{
    public static APCanvas instance;
    public static bool ShowMainGUI = true;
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
    private static bool TextProcessing;
    private static GameObject TextNotif;
    private static TMP_Text Text;
    private static GameObject ItemNotif;
    private static TMP_Text ItemText;
    private static bool ItemProcessing;
    private static GameObject HintNotif;
    private static TMP_Text HintText;
    private static GameObject TextClient;
    private static ScrollRect TextScroll;
    private static TMP_Text TextClientFeed;
    private static TMP_InputField TextClientChat;
    private static Button TextClientSendButton;
    private static bool HintProcessing;
    private static Queue<string> TextQueue = new Queue<string>();
    private static Queue<string> ItemQueue = new Queue<string>();
    private static Queue<string> HintQueue = new Queue<string>();
    public static bool DeathlinkEnabled = false;
    public static TMP_Text Status;
    public static TMP_Text versionTag;
    private string LastGotMessage;
    private ItemSendLogMessage LastGotItemMessage;
    private HintItemSendLogMessage LastGotHintMessage;
    public static bool InGame
    {
        get
        {
            return GameObject.Find("GameManager");
        }
    }

    private void Start()
    {
        instance = this;
        ConnectionBackground = GameObject.Find("APCanvas(Clone)/APCanvas/Disconnected"); // containing object for the disconnected ui
        ConnectedBackground = GameObject.Find("APCanvas(Clone)/APCanvas/Connected"); // containing object for the connected ui
        TextNotif = GameObject.Find("APCanvas(Clone)/APCanvas/Text Notification");
        Text = TextNotif.transform.Find("Message").gameObject.GetComponent<TMP_Text>();
        Ipporttext = ConnectionBackground.transform.Find("Server").GetComponent<TMP_InputField>(); // address and port input
        Slot = ConnectionBackground.transform.Find("Slot Name").GetComponent<TMP_InputField>(); // slot name input
        Password = ConnectionBackground.transform.Find("Password").GetComponent<TMP_InputField>(); // password input
        ConnectButton = ConnectionBackground.transform.Find("Connect").GetComponent<Button>(); // connect to archipelago button
        ConnectButton.onClick.AddListener(OnConnectPressed); // run connect function when button is pressed
        Status = ConnectedBackground.transform.Find("Status").GetComponent<TMP_Text>(); // goal status tracker
        versionTag = GameObject.Find("APCanvas(Clone)/APCanvas/Version Tag").GetComponent<TMP_Text>();
        ItemNotif = GameObject.Find("APCanvas(Clone)/APCanvas/Item Notification");
        ItemText = ItemNotif.transform.Find("Message").gameObject.GetComponent<TMP_Text>();
        HintNotif = GameObject.Find("APCanvas(Clone)/APCanvas/Hint Notification");
        HintText = HintNotif.transform.Find("Message").gameObject.GetComponent<TMP_Text>();
        TextClient = GameObject.Find("APCanvas(Clone)/APCanvas/Text Client");
        TextScroll = TextClient.transform.Find("Text Feed").GetComponent<ScrollRect>();
        TextClientFeed = TextClient.transform.Find("Text Feed/Viewport/Content").gameObject.GetComponent<TMP_Text>();
        TextClientChat = TextClient.transform.Find("Message Input").GetComponent<TMP_InputField>();
        TextClientSendButton = TextClient.transform.Find("Send Message Button").GetComponent<Button>();
        TextClientSendButton.onClick.AddListener(() => SendChatMessage());
        versionTag.text = $"Client: {Startup.GunsawAPVersion}";
        StartCoroutine(CycleAPColors());
        TextClientFeed.text = "";
        if (!File.Exists("ApConnection.txt")) return; // Read saved slot information from file
        var fileText = File.ReadAllText("ApConnection.txt").Replace("\r", "").Split(new char[] { '\n' });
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
            TextClient.SetActive(false);
            APClientClass.Disconnect();
        }
        else
        {
            ConnectedBackground.SetActive(true);
            TextClient.SetActive(true);
            ConnectionBackground.SetActive(false);
        }
        if (!ShowMainGUI)
        {
            ConnectedBackground.SetActive(false);
            ConnectedBackground.SetActive(false);
            TextClient.SetActive(false);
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
            var ipPortSplit = Ipporttext.text.Split(new char[] { ':' });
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
        if (!APClientClass.IsConnected()) return;
        switch (APClientClass.selectedGoal)
        {
            case 1:
                Status.text =
                $"""
                Goal: Complete {GoalHandler.GivenLevelReadableName}
                """;
                break;
            case 2:
                Status.text =
                $"""
                Goal: U-rank {GoalHandler.GivenLevelReadableName}
                """;
                break;
            case 3:
                Status.text =
                $"""
                Goal: X-rank {GoalHandler.GivenLevelReadableName}
                """;
                break;
            case 4:
                int completions4 = GoalHandler.CompletedLevelsAllSawians[GoalHandler.GivenLevelReadableName].Where(x => x == true).Count();
                int saws4 = SawianUnlocks.UnlockedSawians.Where(x => x.Value == 1).Count();
                Status.text =
                $"""
                Goal: Complete {GoalHandler.GivenLevelReadableName} with All Sawians
                Sawians: {saws4}/14
                Completed: {completions4}
                """;
                break;
            case 5:
                int completions5 = GoalHandler.CompletedLevelsAllSawians[GoalHandler.GivenLevelReadableName].Where(x => x == true).Count();
                int saws5 = SawianUnlocks.UnlockedSawians.Where(x => x.Value == 1).Count();
                Status.text =
                $"""
                Goal: U-rank {GoalHandler.GivenLevelReadableName} with All Sawians
                Sawians: {saws5}/14
                Completed: {completions5}
                """;
                break;
            case 6:
                int completions6 = GoalHandler.CompletedLevelsAllSawians[GoalHandler.GivenLevelReadableName].Where(x => x == true).Count();
                int saws6 = SawianUnlocks.UnlockedSawians.Where(x => x.Value == 1).Count();
                Status.text =
                $"""
                Goal: X-rank {GoalHandler.GivenLevelReadableName} with All Sawians
                Sawians: {saws6}/14
                Completed: {completions6}
                """;
                break;
            case 7:
                int completions7 = GoalHandler.CompletedLevelsSingle.Where(x => x.Value == true).Count();
                Status.text =
                $"""
                Goal: Complete levels 1-14
                Completed: {completions7}
                """;
                break;
            case 8:
                int completions8 = GoalHandler.CompletedLevelsSingle.Where(x => x.Value == true).Count();
                Status.text =
                $"""
                Goal: U-rank levels 1-14
                Completed: {completions8}
                """;
                break;
            case 9:
                int completions9 = GoalHandler.CompletedLevelsSingle.Where(x => x.Value == true).Count();
                Status.text =
                $"""
                Goal: X-rank levels 1-14
                Completed: {completions9}
                """;
                break;
            case 10:
                int completions10 = GoalHandler.CompletedLevelsAllSawians.Where(x => x.Value.All(x => x == true)).Count();
                int saws10 = SawianUnlocks.UnlockedSawians.Where(x => x.Value == 1).Count();
                Status.text =
                $"""
                Goal: Complete levels 1-14 with All Sawians
                Sawians: {saws10}/14
                Completed: {completions10}
                """;
                break;
            case 11:
                int completions11 = GoalHandler.CompletedLevelsAllSawians.Where(x => x.Value.All(x => x == true)).Count();
                int saws11 = SawianUnlocks.UnlockedSawians.Where(x => x.Value == 1).Count();
                Status.text =
                $"""
                Goal: U-rank levels 1-14 with All Sawians
                Sawians: {saws11}/14
                Completed: {completions11}
                """;
                break;
            case 12:
                int completions12 = GoalHandler.CompletedLevelsAllSawians.Where(x => x.Value.All(x => x == true)).Count();
                int saws12 = SawianUnlocks.UnlockedSawians.Where(x => x.Value == 1).Count();
                Status.text =
                $"""
                Goal: X-rank levels 1-14 with All Sawians
                Sawians: {saws12}/14
                Completed: {completions12}
                """;
                break;
            case 13:
                int completions13 = GoalHandler.CompletedLevelsSingle.Where(x => x.Value == true).Count();
                Status.text =
                $"""
                Goal: Complete levels 1-16
                Completed: {completions13}
                """;
                break;
            case 14:
                int completions14 = GoalHandler.CompletedLevelsSingle.Where(x => x.Value == true).Count();
                Status.text =
                $"""
                Goal: U-rank levels 1-16
                Completed: {completions14}
                """;
                break;
            case 15:
                int completions15 = GoalHandler.CompletedLevelsSingle.Where(x => x.Value == true).Count();
                Status.text =
                $"""
                Goal: X-rank levels 1-16
                Completed: {completions15}
                """;
                break;
            case 16:
                int completions16 = GoalHandler.CompletedLevelsAllSawians.Where(x => x.Value.All(x => x == true)).Count();
                int saws16 = SawianUnlocks.UnlockedSawians.Where(x => x.Value == 1).Count();
                Status.text =
                $"""
                Goal: Complete levels 1-16 with All Sawians
                Sawians: {saws16}/14
                Completed: {completions16}
                """;
                break;
            case 17:
                int completions17 = GoalHandler.CompletedLevelsAllSawians.Where(x => x.Value.All(x => x == true)).Count();
                int saws17 = SawianUnlocks.UnlockedSawians.Where(x => x.Value == 1).Count();
                Status.text =
                $"""
                Goal: U-rank levels 1-16 with All Sawians
                Sawians: {saws17}/14
                Completed: {completions17}
                """;
                break;
            case 18:
                int completions18 = GoalHandler.CompletedLevelsAllSawians.Where(x => x.Value.All(x => x == true)).Count();
                int saws18 = SawianUnlocks.UnlockedSawians.Where(x => x.Value == 1).Count();
                Status.text =
                $"""
                Goal: X-rank levels 1-16 with All Sawians
                Sawians: {saws18}/14
                Completed: {completions18}
                """;
                break;
            default:
                Startup.Logger.LogError($"Incorrect goal number ({APClientClass.selectedGoal})");
                break;
        }
    }
    public static void EnqueueArchipelagoNotification(string text, int severity)
    {
        if (ThreadingHelper.Instance == null) // should only be an issue in C:U, but it's a good failsafe to have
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
                if (!TextProcessing)
                {
                    TextProcessing = true;
                    ThreadingHelper.Instance.StartSyncInvoke(() => instance.StartCoroutine(ProcessTextNotif()));
                }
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
                Debug.LogError($"GunsawAP Error!\n\n{text}"); // Gunsaw has a custom error handler that will catch this. No need for custom onscreen text displays.
                break;
        }
    }

    private static IEnumerator ProcessTextNotif()
    {
        while (TextQueue.Count > 0)
        {
            Text.text = TextQueue.Dequeue();
            TextNotif.SetActive(true);
            yield return new WaitForSecondsRealtime(5);
            TextNotif.SetActive(false);
            yield return 0; // one frame of downtime to make it clearer that the next notification is a new one
        }
        TextProcessing = false;
    }
    private static IEnumerator ProcessItemQueue()
    {
        while (ItemQueue.Count > 0)
        {
            ItemText.text = ItemQueue.Dequeue();
            ItemNotif.SetActive(true);
            AudioClip sound = Resources.Load("sounds/menuGo") as AudioClip;
            Sound.Play(sound, Vector2.zero, twoDimensional: true);
            yield return new WaitForSecondsRealtime(4);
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
            AudioClip sound = Resources.Load("sounds/buttonClick") as AudioClip;
            Sound.Play(sound, Vector2.zero, twoDimensional: true);
            yield return new WaitForSecondsRealtime(5);
            HintNotif.SetActive(false);
            yield return 0; // one frame of downtime to make it clearer that the next hint is a new one
        }
        HintProcessing = false;
    }

    public void Subscribe()
    {
        ArchipelagoSession Client = APClientClass.session;
        if (Client is not null)
        {
            Client.MessageLog.OnMessageReceived += message =>
            {
                switch (message)
                {
                    case HintItemSendLogMessage hint:
                        PrintHintJSON(hint);
                        break;

                    case ItemSendLogMessage item:
                        PrintItemJSON(item);
                        break;

                    case CountdownLogMessage countdown:
                        if (countdown.RemainingSeconds > 0)
                        {
                            LogToTextClient("Countdown: " + countdown.RemainingSeconds);
                        }
                        else // countdown is 0, which means server just said GO (but the server just sends '0')
                        {
                            LogToTextClient("Countdown: GO!");
                        }
                        break;

                    case JoinLogMessage join:
                        if (join.Player.Game == "Archipelago") // unsure if this will actually trigger at runtime...
                        {
                            EnqueueArchipelagoNotification($"<color=#00FF00>{join.Player.Alias} is now spectating.</color>", 0);
                        }
                        string verb;
                        if (join.Tags.Contains("TextOnly"))
                        {
                            verb = "viewing";
                        }
                        else if (join.Tags.Contains("Tracker") || join.Tags.Contains("PopTracker"))
                        {
                            verb = "tracking";
                        }
                        else if (join.Tags.Contains("HintGame"))
                        {
                            verb = "hinting";
                        }
                        else
                        {
                            verb = "playing";
                        }
                        EnqueueArchipelagoNotification($"<color=#00FF00>{join.Player.Alias} joined</color> {verb} {join.Player.Game}.<br>[{string.Join(", ", join.Tags)}]", 0);
                        break;

                    case LeaveLogMessage leave:
                        EnqueueArchipelagoNotification($"<color=#FF0000>{leave.Player.Alias} left.</color>", 0);
                        break;

                    case GoalLogMessage goal:
                        EnqueueArchipelagoNotification($"{goal.Player.Alias} has goaled!", 0);
                        break;

                    case ChatLogMessage chat:
                        ThreadingHelper.Instance.StartSyncInvoke(() => PrintChatMessage(chat)); // must be on the main thread to prevent race conditons and hard crashes
                        break;

                    default:
                        PrintPlainJSON(message);
                        break;
                }
            };
            Client.Socket.PacketReceived += packet =>
            {
                switch (packet)
                {
                    case RoomUpdatePacket update:
                        PrintRoomUpdate(update);
                        break;
                    case RetrievedPacket retrieved:
                        if (retrieved.Data.Keys.Contains($"Gunsaw{Client.Players.ActivePlayer.Slot}_GoalProgress"))
                        {
                            GoalHandler.UpdateGoalFromPreviousSession(retrieved.Data[$"Gunsaw{Client.Players.ActivePlayer.Slot}_GoalProgress"]);
                        }
                        break;
                }
            };
        }
    }

    private void PrintPlainJSON(LogMessage message)
    {
        if (LastGotMessage == message.ToString()) { return; } // avoids spam
        LogToTextClient(message.ToString());
        EnqueueArchipelagoNotification(message.ToString(), 0);
        LastGotMessage = message.ToString();
    }
    private async void PrintChatMessage(ChatLogMessage message)
    {
        LogToTextClient(message.ToString());
        if (message.Message.StartsWith("!"))
        {
            return; // command. don't bother processing this message at all
        }
        EnqueueArchipelagoNotification(message.ToString(), 0);
    }
    private void PrintItemJSON(ItemSendLogMessage message)
    {
        if (LastGotItemMessage == message) return;
        LastGotItemMessage = message;
        if (message.Item.LocationName == "Cheat Console") return; // cheated in item.
        string constructedMessage = "";
        var itemColor = ItemDataToPriorityColor(message.Item.Flags);
        if (message.Receiver != message.Sender) // not a local item
        {
            if (message.IsSenderTheActivePlayer)
            {
                constructedMessage = $"<color=#EE00EE>You</color> sent <color={itemColor}>{message.Item.ItemName}</color> to <color=#FAFAD2>{message.Receiver}</color> (<color=#00FF7F>{message.Item.LocationName}</color>)";
            }
            else if (message.IsReceiverTheActivePlayer)
            {
                constructedMessage = $"<color=#FAFAD2>{message.Item.Player}</color> sent <color={itemColor}>{message.Item.ItemName}</color> to <color=#EE00EE>You</color> (<color=#00FF7F>{message.Item.LocationName}</color>)";
            }
            else // two unrelated players, neither gunsaw
            {
                constructedMessage = $"<color=#FAFAD2>{message.Item.Player}</color> sent <color={itemColor}>{message.Item.ItemName}</color> to <color=#FAFAD2>{message.Receiver}</color> (<color=#00FF7F>{message.Item.LocationName}</color>)";
            }
        }
        else if (message.Sender == message.Receiver) // player found their own item
        {
            constructedMessage = message.IsReceiverTheActivePlayer
                ? $"<color=#EE00EE>You</color> found your <color={itemColor}>{message.Item.ItemName}</color> (<color=#00FF7F>{message.Item.LocationName}</color>)" // true (it is the gunsaw player)
                : $"<color=#FAFAD2>{message.Receiver}</color> found their <color={itemColor}>{message.Item.ItemName}</color> (<color=#00FF7F>{message.Item.LocationName}</color>)"; // false (it's someone else)
        }
        LogToTextClient(constructedMessage);
    }
    private void PrintHintJSON(HintItemSendLogMessage hint)
    {
        if (LastGotHintMessage == hint || hint.IsFound == true) return; // don't show found hints (less clutter)
        LastGotHintMessage = hint;
        var itemColor = ItemDataToPriorityColor(hint.Item.Flags);
        string constructedMessage = "";
        if (hint.IsReceiverTheActivePlayer)
        {
            if (hint.IsSenderTheActivePlayer) // gunsaw item in gunsaw world (still not barbie)
            {
                constructedMessage = $"<color=#EE00EE>Your</color> <color={itemColor}>{hint.Item.ItemName}</color> is at <color=#00FF7F>{hint.Item.LocationName}</color>";
            }
            else // gunsaw item in other world
            {
                constructedMessage = $"<color=#EE00EE>Your</color> <color={itemColor}>{hint.Item.ItemName}</color> is at <color=#FAFAD2>{hint.Sender}</color>'s <color=#00FF7F>{hint.Item.LocationName}</color>";
            }
        }
        else if (hint.IsSenderTheActivePlayer) // other item in gunsaw world
        {
            constructedMessage = $"<color=#FAFAD2>{hint.Receiver}</color>'s <color={itemColor}>{hint.Item.ItemName}</color> is at <color=#00FF7F>{hint.Item.LocationName}</color>";
        }
        foreach (MessagePart part in hint.Parts)
        {
            if (part is EntranceMessagePart && !part.Text.IsNullOrWhiteSpace())
            {
                constructedMessage = $"{constructedMessage} at <color=#6D8BE8>{part.Text}</color>";
            }
        }
        LogToTextClient(constructedMessage);
        EnqueueArchipelagoNotification(constructedMessage, 2);
    }
    private void PrintRoomUpdate(RoomUpdatePacket update) // RoomUpdate packets only contain the information that was actually changed. The rest is null.
    {
        ArchipelagoSession Client = APClientClass.session;
        if (update.Password is bool password) // Right now, Archipelago doesn't send a RoomUpdate packet if a password is added, so this code will never trigger
        {
            if (password)
            {
                LogToTextClient($"<color=#FFFF00>The Archipelago room you are connected to is now password protected.</color>");
                LogToTextClient($"<color=#FFFF00>For security, the client does not know the password. Ask the host if you don't know what it is.</color>");
            }
            else
            {
                LogToTextClient($"<color=#FF0000>The Archipelago room you are connected to is no longer password protected.</color>");
            }
        }
        if (update.HintCostPercentage is int newCost)
        {
            int currentPoints = Client.RoomState.HintPoints;
            int totalLocationPoints = Client.Locations.AllLocations.Count * Client.RoomState.LocationCheckPoints;
            int hintCost = totalLocationPoints * newCost / 100;
            string affordableHints = hintCost > 0 ? $"{currentPoints / hintCost}" : "infinite";
            LogToTextClient($"<color=#FFFF00>The Archipelago room you are connected to has updated its hint percentage to {newCost}%.</color>");
            LogToTextClient($"<color=#FFFF00>With your current {currentPoints} hint points, you can afford {affordableHints} hints.</color>");
        }
        if (update.LocationCheckPoints is int newPoints)
        {
            int currentPoints = Client.RoomState.HintPoints;
            int totalLocationPoints = Client.Locations.AllLocations.Count * newPoints;
            int hintCost = totalLocationPoints * Client.RoomState.HintCostPercentage / 100;
            string affordableHints = hintCost > 0 ? $"{currentPoints / hintCost}" : "infinite";
            LogToTextClient($"<color=#FFFF00>The Archipelago room you are connected to has updated its hint percentage to {newPoints}%.</color>");
            LogToTextClient($"<color=#FFFF00>With your current {currentPoints} hint points, you can afford {affordableHints} hints.</color>");
        }
    }
    private void LogToTextClient(string message)
    {
        TextClientFeed.text = TextClientFeed.text + message + "\n";
        ThreadingHelper.Instance!.StartSyncInvoke(() => TextScroll.verticalNormalizedPosition = 0);
    }
    private void SendChatMessage()
    {
        if (APClientClass.IsConnected())
        {
            APClientClass.session.Say(TextClientChat.text);
            TextClientChat.text = "";
        }
        else
        {
            EnqueueArchipelagoNotification("Connect to a server to chat!", 0); // should never happen, since the UI isn't there when not connected
        }
    }
    public static string ItemDataToPriorityColor(ItemFlags flags)
    {
        var itemColor = "#00EEEE"; // default to filler color (cyan)
        // a switch statement would be better here, but it would't support items with more than one tag
        if (flags.HasFlag(ItemFlags.Advancement) && flags.HasFlag(ItemFlags.NeverExclude))
        {
            itemColor = "#FFD700"; // gold (proguseful)
            // This color technically isn't an official AP color, but it's common inside other games
        }
        else if (flags.HasFlag(ItemFlags.Trap))
        {
            itemColor = "#FA8072"; // salmon (trap)
        }
        else if (flags.HasFlag(ItemFlags.Advancement))
        {
            itemColor = "#AF99EF"; // plum (progression)
        }
        else if (flags.HasFlag(ItemFlags.NeverExclude))
        {
            itemColor = "#6D8BE8"; // slateblue (useful)
        }
        return itemColor;
    }
}