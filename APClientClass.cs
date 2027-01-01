#nullable enable
using Archipelago.MultiClient.Net;
using Archipelago.MultiClient.Net.BounceFeatures.DeathLink;
using Archipelago.MultiClient.Net.Enums;
using Archipelago.MultiClient.Net.Helpers;
using BepInEx;
using HarmonyLib;
using Newtonsoft.Json.Linq;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GunsawAP;

// heavily modified version of https://github.com/SWCreeperKing/PowerwashSimAP/blob/master/src/ApDirtClient.cs
public class APClientClass
{
    public static List<long> ChecksToSend = [];
    public static Dictionary<string, object> slotdata = [];
    private static double NextSend = 4;
    private static float reconnectCountdown;
    public static ArchipelagoSession? session;
    public static DeathLinkService? dlService;
    public static List<string> UnlockedLevels = new List<string>();
    public static List<string> UnlockedWeapons = new List<string>();
    public static int selectedGoal;
    public static int goalLevel = -1;
    public static List<string> removedLevels = new List<string>();
    public static bool enemysanity = false;
    public static bool weaponUnlocks = false;

    public static string[]? TryConnect(string address, string slot, string? password)
    {
        if (ThreadingHelper.Instance == null)
        {
            Startup.Logger.LogWarning("BepInEx.ThreadingHelper is null. Recreating...");
            var threadingHelperType = typeof(ThreadingHelper);
            var initializeMethod = threadingHelperType.GetMethod("Initialize", BindingFlags.Static | BindingFlags.NonPublic);
            initializeMethod!.Invoke(null, null);
        }
        try
        {
            Startup.Logger.LogMessage($"Attempting to connect to [{address}], with password: [{password}], on slot: [{slot}]");
            if (password.IsNullOrWhiteSpace()) password = null;
            session = ArchipelagoSessionFactory.CreateSession(address);
            session!.Items.ItemReceived += (item) => ThreadingHelper.Instance!.StartSyncInvoke(() => ProcessItem(item)); // this has to be run on main thread or unity will hard crash
            var loginResult = session.TryConnectAndLogin("Gunsaw", slot, ItemsHandlingFlags.AllItems, new Version(0, 6, 8), password: password, requestSlotData: true);
            if (loginResult is LoginFailure failure)
            {
                Disconnect();
                return failure.Errors;
            }
            else if (loginResult is LoginSuccessful)
            {
                HasConnected();
            }
        }
        catch (Exception e)
        {
            Disconnect();
            return [e.Message, e.StackTrace!];
        }

        return null;
    }

    public static void Disconnect()
    {
        session?.Socket.DisconnectAsync();
        session = null;
        APCanvas.versionTag.text = $"Client: {Startup.GunsawAPVersion}";
        selectedGoal = 0;
        goalLevel = -1;
        enemysanity = false;
        UnlockedLevels.Clear();
        GoalHandler.OnDisconnect();
        LevitatorPatch.hasLevitator = false;
        SlowmodePatch.hasSlowmode = false;
        MaxSwapsPatch.maxSwaps = 0;
        foreach (int key in SawianUnlocks.UnlockedSawians.Keys.ToList())
        {
            SawianUnlocks.UnlockedSawians[key] = 0;
        }
        Time.timeScale = 1;
        Application.runInBackground = false;
    }

    public static void HasConnected()
    {
        Application.runInBackground = true;
        slotdata = session!.DataStorage.GetSlotData(session.Players.ActivePlayer.Slot);
        Startup.Logger.LogMessage("Connnected to Archipelago!");
        dlService = session.CreateDeathLinkService();
        dlService.OnDeathLinkReceived += DeathLinkHandler.HandleDeathLink;
        APCanvas.instance.Subscribe();
        if (slotdata != null && session != null)
        {
            if (slotdata.TryGetValue("APWorldVersion", out object serverVer))
            {
                string serverVersion = Convert.ToString(serverVer);
                APCanvas.versionTag.text =
                    $"""
                    Client: {Startup.GunsawAPVersion}
                    Server APWorld: {serverVersion}
                    """;
                if (!Startup.CompatableAPWorldVersions.Contains(serverVersion))
                {
                    Startup.Logger.LogWarning($"Server/Client Version Incompatability! Client: {Startup.GunsawAPVersion}, Server: {serverVersion}!");
                    APCanvas.EnqueueArchipelagoNotification($"Server/Client Version Incompatability! Force disconnecting to prevent issues!\nClient: {Startup.GunsawAPVersion}, Server: {serverVersion}!", 3);
                    Disconnect();
                }
                else if (serverVersion != Startup.GunsawAPVersion)
                {
                    Startup.Logger.LogWarning($"Server/Client Version Incompatability! Client: {Startup.GunsawAPVersion}, Server: {serverVersion}!");
                    APCanvas.EnqueueArchipelagoNotification($"Server/Client Version Mismatch!\nThese versions should be compatable, but issues may occur. It is recommended to switch to the server's version.\nClient: {Startup.GunsawAPVersion}, Server: {serverVersion}!", 0);
                }
            }
            if (slotdata.TryGetValue("Goal", out var goal))
            {
                int goalnum = Convert.ToInt32(goal);
                selectedGoal = goalnum;
                if (goalnum == 1 || goalnum == 2 || goalnum == 3 || goalnum == 4 || goalnum == 5 || goalnum == 6)
                {
                    if (slotdata.TryGetValue("GoalLevel", out var level))
                    {
                        goalLevel = Convert.ToInt32(level);
                    }
                }
            }
            if (slotdata.TryGetValue("Enemysanity", out var enemy))
            {
                enemysanity = Convert.ToBoolean(enemy);
            }
            if (slotdata.TryGetValue("WeaponUnlocks", out var weapon))
            {
                weaponUnlocks = Convert.ToBoolean(weapon);
            }
            if (slotdata.TryGetValue("RemovedLevels", out var removed))
            {
                removedLevels = JArray.FromObject(removed).ToObject<List<string>>()!;
            }
        }
        GoalHandler.OnConnect();
        APCanvas.instance.StartCoroutine(NewConnectionCountdown()); // i need StartCoroutine, so i'll use APCanvas just because it is guarenteed to exist
    }

    private static IEnumerator NewConnectionCountdown()
    {
        reconnectCountdown = 5; // don't display item notifications for the first 5 seconds upon connecting (hides re-receiving every item)
        // this is set to 5 seconds because the client will timeout after 4, so there's no need to wait longer than that, even if it's a 500 item re-recieve
        while (reconnectCountdown > 0)
        {
            yield return new WaitForSecondsRealtime(1);
            reconnectCountdown--;
        }
    }

    private static void ProcessItem(ReceivedItemsHelper helper)
    {
        try
        {
            var item = helper.DequeueItem();
            if (item is null)
            {
                Startup.Logger.LogWarning("ProcessItem called without any items in the queue!");
                return;
            }
            Startup.Logger.LogMessage($"Received {item.ItemName}");
            if (reconnectCountdown <= 0) // countdown has passed
            {
                string itemColor = APCanvas.ItemDataToPriorityColor(item.Flags);
                if (item.Player == session!.Players.ActivePlayer)
                {
                    APCanvas.EnqueueArchipelagoNotification($"<color=#EE00EE>You</color> found your <color={itemColor}>{item.ItemName}</color>!", 1);
                }
                else
                {
                    APCanvas.EnqueueArchipelagoNotification($"Received <color={itemColor}>{item.ItemName}</color> from <color=#FAFAD2>{item.Player.Name}</color>!", 1);
                }
            }
            bool processed = false;
            // Start with item groups
            if (item.ItemName.EndsWith(" Trap")) // Trap item. Send off to the TrapHandler to deal with.
            {
                if (APCanvas.InGame)
                {
                    TrapHandler.instance.ProcessTraps(item.ItemName, item.Player.Name);
                }
                return;
            }
            if (item.ItemName.EndsWith(" Unlock"))
            {
                UnlockedLevels.Add(item.ItemName);
                processed = true;
            }
            if (item.ItemName.StartsWith("Weapon - "))
            {
                UnlockedWeapons.Add(item.ItemName);
                processed = true;
            }
            if (item.ItemName.StartsWith("Sawian - "))
            {
                switch (item.ItemName)
                {
                    case "Sawian - Experiment":
                        SawianUnlocks.UnlockedSawians[0] = 1;
                        break;
                    case "Sawian - Orange":
                        SawianUnlocks.UnlockedSawians[1] = 1;
                        break;
                    case "Sawian - Milky":
                        SawianUnlocks.UnlockedSawians[2] = 1;
                        break;
                    case "Sawian - Leapy":
                        SawianUnlocks.UnlockedSawians[3] = 1;
                        break;
                    case "Sawian - Chompy":
                        SawianUnlocks.UnlockedSawians[4] = 1;
                        break;
                    case "Sawian - Roza":
                        SawianUnlocks.UnlockedSawians[5] = 1;
                        break;
                    case "Sawian - Voyager":
                        SawianUnlocks.UnlockedSawians[6] = 1;
                        break;
                    case "Sawian - Baron":
                        SawianUnlocks.UnlockedSawians[7] = 1;
                        break;
                    case "Sawian - Chik":
                        SawianUnlocks.UnlockedSawians[8] = 1;
                        break;
                    case "Sawian - Crystal":
                        SawianUnlocks.UnlockedSawians[9] = 1;
                        break;
                    case "Sawian - Velvet":
                        SawianUnlocks.UnlockedSawians[10] = 1;
                        break;
                    case "Sawian - Icke":
                        SawianUnlocks.UnlockedSawians[11] = 1;
                        break;
                    case "Sawian - Shelly":
                        SawianUnlocks.UnlockedSawians[12] = 1;
                        break;
                    case "Sawian - Dune":
                        SawianUnlocks.UnlockedSawians[13] = 1;
                        break;
                }
                SawianUnlocks.UpdatePlayerPrefs(true);
                SawianUnlocks.SetSwapability();
                if (SceneManager.GetActiveScene().name == "LevelSelect") // main menu
                {
                    SawianSelectionPatch.Postfix(GameObject.Find("Canvas").GetComponent<MainMenuManager>());
                }
                processed = true;
            }
            if (item.ItemName.EndsWith(" ammo"))
            {
                if (APCanvas.InGame)
                {
                    BodyScript player = PlayerScript.player.bodyScript;
                    switch (item.ItemName)
                    {
                        case "Mini ammo":
                            player.ammoAmount[0] += 50;
                            break;
                        case "Normal ammo":
                            player.ammoAmount[1] += 30;
                            break;
                        case "Heavy ammo":
                            player.ammoAmount[2] += 10;
                            break;
                        case "Dynamite ammo":
                            player.ammoAmount[4] += 3;
                            break;
                    }
                    player.OnAmmoChanged.Invoke();
                }
                return;
            }
            if (!processed)
            {
                switch (item.ItemName) // then put everything else in a switch statement to make it cleaner
                {
                    case "Progressive Swap Charge":
                        MaxSwapsPatch.maxSwaps++;
                        break;
                    case "Extra Swap Charge":
                        if (GameManager.main) GameManager.main.swapAmount++; // TODO: don't let this go above maximum amount of "Progressive Swap Charge" items received
                        break;
                    case "Telekinesis":
                        LevitatorPatch.hasLevitator = true;
                        break;
                    case "Slowmode":
                        SlowmodePatch.hasSlowmode = true;
                        break;
                    default:
                        Startup.Logger.LogWarning($"{item.ItemName} is unhandled!");
                        APCanvas.EnqueueArchipelagoNotification(item.ItemName + " is unhandled!", 3);
                        break;
                }
            }
        }
        catch (Exception ex)
        {
            Startup.Logger.LogError("ProcessItem Error: " + ex.Message + ex.StackTrace);
            APCanvas.EnqueueArchipelagoNotification("ProcessItem Error: " + ex.Message + ex.StackTrace,3);
            return;
        }
    }

    public static bool IsConnected()
    {
        return session is not null && session.Socket.Connected;
    }

    public static void Update()
    {
        try
        {
            if (!APCanvas.InGame)
            {
                AccessTools.FieldRef<MainMenuManager, int> currentScreen = AccessTools.FieldRefAccess<MainMenuManager, int>("currentScreen");
                if (currentScreen(GameObject.Find("Canvas").GetComponent<MainMenuManager>()) == 3) // on character select screen
                {
                    APCanvas.ShowMainGUI = false;
                }
                else
                {
                    APCanvas.ShowMainGUI = true;
                }
            }
            else if (GameObject.Find("GameManager/Canvas").transform.Find("PauseMenu").gameObject.activeSelf) // pause menu is open
            {
                APCanvas.ShowMainGUI = true;
            }
            else
            {
                APCanvas.ShowMainGUI = false;
            }
        }
        catch
        {
            APCanvas.ShowMainGUI = false; // default false
        }
        APCanvas.UpdateGUIDescriptions();
        SawianUnlocks.UpdatePlayerPrefs(false);
        VehiclesanityEnterPatch.CheckForVehicles();
        if (session is null) return;
        if (session?.Socket is null || !session.Socket.Connected) return;
        NextSend -= Time.deltaTime;
        if (ChecksToSend.Any() && NextSend <= 0)
        {
            SendChecks();
        }
    }

    private static async void SendChecks()
    {
        NextSend = 3;
        try
        {
            await session!.Locations.CompleteLocationChecksAsync(ChecksToSend.ToArray());
            ChecksToSend.Clear();
        }
        catch (Exception ex)
        {
            APCanvas.EnqueueArchipelagoNotification("SendChecks Error: " + ex,3);
            Startup.Logger.LogError($"SendChecks failed! {ex}");
            Disconnect();
        }
    }
}