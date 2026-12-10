#nullable enable
using Archipelago.MultiClient.Net;
using Archipelago.MultiClient.Net.BounceFeatures.DeathLink;
using Archipelago.MultiClient.Net.Enums;
using Archipelago.MultiClient.Net.Helpers;
using BepInEx;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEngine.UIElements.Collections;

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

    public static string[]? TryConnect(string address, string slot, string? password)
    {
        if (ThreadingHelper.Instance == null) // V5.0.2 causes BepInEx's bootstrapper to fail creating this, so we'll do it ourselves.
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
            var loginResult = session.TryConnectAndLogin("Gunsaw", slot, ItemsHandlingFlags.AllItems, new Version(0, 6, 7), password: password, requestSlotData: true);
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
        Time.timeScale = 1;
    }

    public static void HasConnected()
    {
        slotdata = session!.DataStorage.GetSlotData(session.Players.ActivePlayer.Slot);
        Startup.Logger.LogMessage("Connnected to Archipelago!");
        dlService = session.CreateDeathLinkService();
        CommandPatch.Console.GetComponent<CommandPatch>().Subscribe();
        if (slotdata != null && session != null)
        {
            if (slotdata.TryGetValue("Goal", out var goal))
            {
                selectedGoal = Convert.ToInt32(goal);
            }
            if (slotdata.TryGetValue("APWorldVersion", out object serverVersion))
            {
                serverVersion = Convert.ToString(serverVersion);
                APCanvas.versionTag.text =
                    $"""
                    Client: {Startup.GunsawAPVersion}
                    Server APWorld: {serverVersion}
                    """;
                if (!serverVersion.Equals(Startup.GunsawAPVersion))
                {
                    string errorMsg = APLocale.Get("verMismatch", APLocale.APLanguageType.Errors);
                    errorMsg = errorMsg.Replace("<cli>", Startup.CUAPVersion);
                    errorMsg = errorMsg.Replace("<ser>", $"{serverVersion}");
                    Startup.Logger.LogWarning($"Server/Client Version Mismatch! Client: {Startup.CUAPVersion}, Server: {serverVersion}!");
                    APCanvas.EnqueueArchipelagoNotification(errorMsg, 3);
                }
            }
        }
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
                string itemColor = CommandPatch.ItemDataToPriorityColor(item.Flags);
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
            if (item.ItemName.EndsWith(" Trap") || item.ItemName == "Fellow Sawian") // Trap item. Send off to the TrapHandler to deal with.
            {
                if (APCanvas.InGame)
                {
                    TrapHandler Traps = Startup.GetPlayerBodyObject().GetComponent<TrapHandler>();
                    Traps.ProcessTraps(item.ItemName, item.Player.Name);
                }
                return;
            }
            if (item.ItemName.EndsWith(" Unlock"))
            {
                LayerUnlockDictionary.Add(item.ItemName);
                processed = true;
            }
            if (!processed)
            {
                switch (item.ItemName) // then put everything else in a switch statement to make it cleaner
                {
                    case "Sawian - Experiment":
                        if (sawUnlocks) SawianUnlocks.UnlockSawian(0);
                        break;
                    case "Sawian - Milky":
                        if (sawUnlocks) SawianUnlocks.UnlockSawian(1);
                        break;
                    case "Sawian - Dune":
                        if (sawUnlocks) SawianUnlocks.UnlockSawian(2);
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
            if (WoundView.view.gameObject.activeInHierarchy) // woundview is open (client covers it)
            {
                APCanvas.ShowMainGUI = false;
                APCanvas.ShowSkillTracker = true;
            }
            else if (GameObject.Find("Main Camera/Canvas").transform.Find("PauseMenu").gameObject.activeSelf) // pause menu is open
            {
                APCanvas.ShowMainGUI = true;
                APCanvas.ShowSkillTracker = false;
            }
            else
            {
                APCanvas.ShowMainGUI = false;
                APCanvas.ShowSkillTracker = false;
            }
            if (WorldGeneration.world.unchippedMode) // player is unchipped
            {
                APCanvas.ShowSkillTracker = false;
            }
        }
        catch
        {
            APCanvas.ShowMainGUI = false; // default false
            APCanvas.ShowSkillTracker = false;
        }
        APCanvas.UpdateGUIDescriptions();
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