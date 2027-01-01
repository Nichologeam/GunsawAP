using Archipelago.MultiClient.Net;
using Archipelago.MultiClient.Net.Converters;
using Archipelago.MultiClient.Net.Enums;
using Archipelago.MultiClient.Net.Models;
using Archipelago.MultiClient.Net.Packets;
using HarmonyLib;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements.Collections;

namespace GunsawAP;

public class GoalHandler : MonoBehaviour
{
    private static ArchipelagoSession Client;
    public static string GivenLevelReadableName;
    public static Dictionary<string, bool> CompletedLevelsSingle = new Dictionary<string, bool>()
    {
        {"Basic Training", false},
        {"Lock Break", false},
        {"Box Check", false},
        {"Green Skies", false},
        {"Zigzag", false},
        {"Downdrops", false},
        {"Crush Forces", false},
        {"Mount Basins", false},
        {"Blue Sewers", false},
        {"Weird Technology", false},
        {"Foggy Whites", false},
        {"Rooftops", false},
        {"Vanished Forts", false},
        {"Acid Plant", false},
        {"Trash Containment", false},
        {"Belt Dropdown", false}
    }; public static Dictionary<string, bool[]> CompletedLevelsAllSawians = new Dictionary<string, bool[]>()
    {// in order of character select
        {"Basic Training", [false, false, false, false, false, false, false, false, false, false, false, false, false, false]},
        {"Lock Break", [false, false, false, false, false, false, false, false, false, false, false, false, false, false]},
        {"Box Check", [false, false, false, false, false, false, false, false, false, false, false, false, false, false]},
        {"Green Skies", [false, false, false, false, false, false, false, false, false, false, false, false, false, false]},
        {"Zigzag", [false, false, false, false, false, false, false, false, false, false, false, false, false, false]},
        {"Downdrops", [false, false, false, false, false, false, false, false, false, false, false, false, false, false]},
        {"Crush Forces", [false, false, false, false, false, false, false, false, false, false, false, false, false, false]},
        {"Mount Basins", [false, false, false, false, false, false, false, false, false, false, false, false, false, false]},
        {"Blue Sewers", [false, false, false, false, false, false, false, false, false, false, false, false, false, false]},
        {"Weird Technology", [false, false, false, false, false, false, false, false, false, false, false, false, false, false]},
        {"Foggy Whites", [false, false, false, false, false, false, false, false, false, false, false, false, false, false]},
        {"Rooftops", [false, false, false, false, false, false, false, false, false, false, false, false, false, false]},
        {"Vanished Forts", [false, false, false, false, false, false, false, false, false, false, false, false, false, false]},
        {"Acid Plant", [false, false, false, false, false, false, false, false, false, false, false, false, false, false]},
        {"Trash Containment", [false, false, false, false, false, false, false, false, false, false, false, false, false, false]},
        {"Belt Dropdown", [false, false, false, false, false, false, false, false, false, false, false, false, false, false]}
    };
    public static Dictionary<int, string> LevelIDToName = new Dictionary<int, string>()
    {
        {1, "Basic Training"},
        {2, "Lock Break"},
        {3, "Box Check"},
        {4, "Green Skies"},
        {5, "Zigzag"},
        {6, "Downdrops"},
        {7, "Crush Forces"},
        {8, "Mount Basins"},
        {9, "Blue Sewers"},
        {10, "Weird Technology"},
        {11, "Foggy Whites"},
        {12, "Rooftops"},
        {13, "Vanished Forts"},
        {14, "Acid Plant"},
        {15, "Trash Containment"},
        {16, "Belt Dropdown"}
    };
    public static void OnConnect()
    {
        Client = APClientClass.session;
        switch (APClientClass.selectedGoal)
        {
            case 1 or 2 or 3: // no need to sync. goal is a single bool
                Startup.Logger.LogMessage($"GoalHandler: Goal is Single Level, Single Sawian ({APClientClass.selectedGoal})"); // I am nowhere near confident in my networking code, so copious logging it is
                GivenLevelReadableName = LevelIDToName.Get(APClientClass.goalLevel);
                break;
            case 4 or 5 or 6:
                Startup.Logger.LogMessage($"GoalHandler: Goal is Single Level, All Sawians ({APClientClass.selectedGoal})");
                GivenLevelReadableName = LevelIDToName.Get(APClientClass.goalLevel);
                Client.Socket.SendPacket(new GetPacket
                {
                    Keys = [$"Gunsaw{Client.Players.ActivePlayer.Slot}_GoalProgress"]
                });
                break;
            case 7 or 8 or 9:
                Startup.Logger.LogMessage($"GoalHandler: Goal is Main Levels, Single Sawian ({APClientClass.selectedGoal})");
                CompletedLevelsSingle["Trash Containment"] = true; // not used in this goal
                CompletedLevelsSingle["Belt Dropdown"] = true;
                foreach (string level in APClientClass.removedLevels)
                {
                    Startup.Logger.LogMessage($"GoalHandler: {level} was removed. Marking complete.");
                    CompletedLevelsSingle[level] = true;
                }
                Client.Socket.SendPacket(new GetPacket
                {
                    Keys = [$"Gunsaw{Client.Players.ActivePlayer.Slot}_GoalProgress"]
                });
                break;
            case 10 or 11 or 12:
                Startup.Logger.LogMessage($"GoalHandler: Goal is Main Levels, All Sawians ({APClientClass.selectedGoal})");
                Array.Fill(CompletedLevelsAllSawians["Trash Containment"], true); // not used in this goal
                Array.Fill(CompletedLevelsAllSawians["Belt Dropdown"], true);
                foreach (string level in APClientClass.removedLevels)
                {
                    Startup.Logger.LogMessage($"GoalHandler: {level} was removed. Marking complete.");
                    Array.Fill(CompletedLevelsAllSawians[level], true);
                }
                Client.Socket.SendPacket(new GetPacket
                {
                    Keys = [$"Gunsaw{Client.Players.ActivePlayer.Slot}_GoalProgress"]
                });
                break;
            case 13 or 14 or 15:
                Startup.Logger.LogMessage($"GoalHandler: Goal is All Levels, Single Sawian ({APClientClass.selectedGoal})");
                foreach (string level in APClientClass.removedLevels)
                {
                    Startup.Logger.LogMessage($"GoalHandler: {level} was removed. Marking complete.");
                    CompletedLevelsSingle[level] = true;
                }
                Client.Socket.SendPacket(new GetPacket
                {
                    Keys = [$"Gunsaw{Client.Players.ActivePlayer.Slot}_GoalProgress"]
                });
                break;
            case 16 or 17 or 18:
                Startup.Logger.LogMessage($"GoalHandler: Goal is All Levels, All Sawians ({APClientClass.selectedGoal})");
                foreach (string level in APClientClass.removedLevels)
                {
                    Startup.Logger.LogMessage($"GoalHandler: {level} was removed. Marking complete.");
                    Array.Fill(CompletedLevelsAllSawians[level], true);
                }
                Client.Socket.SendPacket(new GetPacket
                {
                    Keys = [$"Gunsaw{Client.Players.ActivePlayer.Slot}_GoalProgress"]
                });
                break;
        }
    }
    public static void OnDisconnect()
    {
        Client = null;
        GivenLevelReadableName = "";
        foreach (string level in CompletedLevelsSingle.Keys.ToArray())
        {
            CompletedLevelsSingle[level] = false;
        }
        foreach (string level in CompletedLevelsAllSawians.Keys.ToArray())
        {
            Array.Clear(CompletedLevelsAllSawians[level], 0, CompletedLevelsAllSawians[level].Length);
        }
    }
    public static void UpdateGoalFromPreviousSession(JToken data)
    {
        if (data == null || data.Type == JTokenType.Null)
        {
            Startup.Logger.LogWarning($"GoalHandler: Received no previous goal data from server. Assuming this is the first connection of this Multiworld.");
            return;
        }
        switch (APClientClass.selectedGoal)
        {
            case 7 or 8 or 9 or 13 or 14 or 15:
                string diagnosticString = $"GoalHandler: Received previous goal data for a Single Sawian goal:";
                CompletedLevelsSingle = data.ToObject<Dictionary<string, bool>>();
                foreach (var entry in CompletedLevelsSingle)
                {
                    if (entry.Value)
                    {
                        diagnosticString += $"\n    {entry.Key} was beaten.";
                    }
                    else
                    {
                        diagnosticString += $"\n    {entry.Key} has not been beaten.";
                    }
                }
                Startup.Logger.LogMessage(diagnosticString);
                break;
            case 4 or 5 or 6 or 10 or 11 or 12 or 16 or 17 or 18:
                string diagnosticString2 = $"GoalHandler: Received previous goal data for an All Sawians goal:";
                CompletedLevelsAllSawians = data.ToObject<Dictionary<string, bool[]>>();
                foreach (var level in CompletedLevelsAllSawians)
                {
                    diagnosticString2 += $"\n  {level.Key}:";
                    foreach (var species in MissionGoalUpdaterPatch.SpeciesNameToID)
                    {
                        diagnosticString2 += $"\n    {species.Key}: {(level.Value[species.Value] ? "Beaten" : "Not beaten")}";
                    }
                }
                Startup.Logger.LogMessage(diagnosticString2);
                break;
        }
    }
    public static void SetGoalStatus()
    {
        Startup.Logger.LogMessage($"GoalHandler: Checking goal progress...");
        switch (APClientClass.selectedGoal)
        {
            case 1 or 2 or 3:
                if (CompletedLevelsSingle[GivenLevelReadableName] == true) // this level has been beaten by any sawian
                {
                    Startup.Logger.LogMessage($"GoalHandler: Completed {GivenLevelReadableName}! Slot goaled!");
                    Client.SetGoalAchieved();
                }
                break;
            case 4 or 5 or 6:
                if (CompletedLevelsAllSawians[GivenLevelReadableName].All(x => x == true)) // all sawians have beat this level
                {
                    Startup.Logger.LogMessage($"GoalHandler: Completed {GivenLevelReadableName} with all Sawians! Slot goaled!");
                    Client.SetGoalAchieved();
                }
                else
                {
                    Startup.Logger.LogMessage($"GoalHandler: Syncing goal progress with DataStorage...");
                    SendSyncPacket(CompletedLevelsAllSawians); // sync goal progress with DataStorage for future sessions
                }
                break;
            case 7 or 8 or 9 or 13 or 14 or 15:
                if (CompletedLevelsSingle.All(x => x.Value == true)) // all levels have been beaten by any sawian
                {
                    Startup.Logger.LogMessage($"GoalHandler: Completed required levels! Slot goaled!");
                    Client.SetGoalAchieved();
                }
                else
                {
                    Startup.Logger.LogMessage($"GoalHandler: Syncing goal progress with DataStorage...");
                    SendSyncPacket(CompletedLevelsSingle); // sync goal progress with DataStorage for future sessions
                }
                break;
            case 10 or 11 or 12 or 16 or 17 or 18:
                if (CompletedLevelsAllSawians.All(x => x.Value.All(x => x == true))) // all sawians have beat all levels
                {
                    Startup.Logger.LogMessage($"GoalHandler: Completed required levels with all Sawians! Slot goaled!");
                    Client.SetGoalAchieved();
                }
                else
                {
                    Startup.Logger.LogMessage($"GoalHandler: Syncing goal progress with DataStorage...");
                    SendSyncPacket(CompletedLevelsAllSawians); // sync goal progress with DataStorage for future sessions
                }
                break;
        }
    }
    private static void SendSyncPacket(object dictToSync)
    {
        Client.Socket.SendPacket(new SetPacket
        {
            Key = $"Gunsaw{Client.Players.ActivePlayer.Slot}_GoalProgress",
            Operations = [
                new OperationSpecification {
                    OperationType = OperationType.Replace,
                    Value = JObject.FromObject(dictToSync)
                }
            ]
        });
        Startup.Logger.LogMessage($"GoalHandler: DataStorage SetPacket sent!");
    }
}

[HarmonyPatch(typeof(MissionManager), "IntToRank")]
// Updates goal progress on mission completion
class MissionGoalUpdaterPatch
{
    public static Dictionary<string, int> SpeciesNameToID = new Dictionary<string, int>()
    {
        {"experiment", 0}, // also covers Abomination and Albino
        {"orange", 1},
        {"milky", 2},
        {"leapy", 3},
        {"chompy", 4},
        {"roza", 5},
        {"voyager", 6},
        {"baron", 7},
        {"chik", 8},
        {"crystal", 9},
        {"velvet", 10},
        {"icke", 11},
        {"shelly", 12},
        {"dune", 13}
    };
    private static Dictionary<string, string> LevelSceneToReadableName = new()
    {
        {"tutorial1", "Basic Training"},
        {"actualLevel1", "Lock Break"},
        {"campaign3", "Box Check"},
        {"campaign4", "Green Skies"},
        {"campaign5", "Zigzag"},
        {"campaign6", "Downdrops"},
        {"campaign7", "Crush Forces"},
        {"campaign8", "Mount Basins"},
        {"campaign9", "Blue Sewers"},
        {"campaign10", "Weird Technology"},
        {"campaign11", "Foggy Whites"},
        {"campaign12", "Rooftops"},
        {"campaign13", "Vanished Forts"},
        {"campaign14", "Acid Plant"},
        {"SampleScene", "Trash Containment"},
        {"beautyLevel", "Belt Dropdown"}
    };
    static void Postfix(MissionManager __instance, ref string __result)
    {
        if (!APCanvas.InGame) return; // this function can get run on the main menu
        string LevelReadableName = LevelSceneToReadableName.Get(SceneManager.GetActiveScene().name);
        Startup.Logger.LogMessage($"GoalHandler: Completion for level {LevelReadableName} detected.");
        switch (APClientClass.selectedGoal)
        {
            case 1 or 7 or 13: // single sawian, any rank
                Startup.Logger.LogMessage($"GoalHandler: Completion meets goal requirements (Single Sawian, Any Rank)");
                GoalHandler.CompletedLevelsSingle[LevelReadableName] = true;
                break;
            case 2 or 8 or 14: // single sawian, U-rank
                if (__result == "U" || __result == "X")
                {
                    Startup.Logger.LogMessage($"GoalHandler: Completion meets goal requirements (Single Sawian, U-Rank)");
                    GoalHandler.CompletedLevelsSingle[LevelReadableName] = true;
                }
                break;
            case 3 or 9 or 15: // single sawian, X-rank
                if (__result == "X")
                {
                    Startup.Logger.LogMessage($"GoalHandler: Completion meets goal requirements (Single Sawian, X-Rank)");
                    GoalHandler.CompletedLevelsSingle[LevelReadableName] = true;
                }
                break;
            case 4 or 10 or 16: // all sawians, any rank
                Startup.Logger.LogMessage($"GoalHandler: Completion meets goal requirements (All Sawians, Any Rank)");
                Startup.Logger.LogMessage($"GoalHandler: Currently playing as {PlayerScript.player.bodyScript.speciesName} / {SpeciesNameToID.Get(PlayerScript.player.bodyScript.speciesName)}");
                GoalHandler.CompletedLevelsAllSawians[LevelReadableName][SpeciesNameToID.Get(PlayerScript.player.bodyScript.speciesName)] = true;
                break;
            case 5 or 11 or 17: // all sawians, U-rank
                if (__result == "U" || __result == "X")
                {
                    Startup.Logger.LogMessage($"GoalHandler: Completion meets goal requirements (All Sawians, U-Rank)");
                    Startup.Logger.LogMessage($"GoalHandler: Currently playing as {PlayerScript.player.bodyScript.speciesName} / {SpeciesNameToID.Get(PlayerScript.player.bodyScript.speciesName)}");
                    GoalHandler.CompletedLevelsAllSawians[LevelReadableName][SpeciesNameToID.Get(PlayerScript.player.bodyScript.speciesName)] = true;
                }
                break;
            case 6 or 12 or 18: // all sawians, X-rank
                if (__result == "X")
                {
                    Startup.Logger.LogMessage($"GoalHandler: Completion meets goal requirements (All Sawians, X-Rank)");
                    Startup.Logger.LogMessage($"GoalHandler: Currently playing as {PlayerScript.player.bodyScript.speciesName} / {SpeciesNameToID.Get(PlayerScript.player.bodyScript.speciesName)}");
                    GoalHandler.CompletedLevelsAllSawians[LevelReadableName][SpeciesNameToID.Get(PlayerScript.player.bodyScript.speciesName)] = true;
                }
                break;
        }
        GoalHandler.SetGoalStatus();
    }
}