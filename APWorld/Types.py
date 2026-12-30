from enum import IntEnum
from typing import NamedTuple, Optional
from BaseClasses import Location, Item, ItemClassification

rule_cache = {}

class GunsawLocation(Location):
    game = "Gunsaw"

class GunsawItem(Item):
    game = "Gunsaw"

class LevelType(IntEnum):
    BasicTraining = 1
    LockBreak = 2
    BoxCheck = 3
    GreenSkies = 4
    Zigzag = 5
    Downdrops = 6
    CrushForces = 7
    MountBasins = 8
    BlueSewers = 9
    WeirdTechnology = 10
    FoggyWhites = 11
    Rooftops = 12
    VanishedForts = 13
    AcidPlant = 14
    TrashContainment = 15
    BeltDropdown = 16

level_type_to_name = {
    LevelType.BasicTraining:            "Basic Training Unlock",
    LevelType.LockBreak:                "Lock Break Unlock",
    LevelType.BoxCheck:                 "Box Check Unlock",
    LevelType.GreenSkies:               "Green Skies Unlock",
    LevelType.Zigzag:                   "Zigzag Unlock",
    LevelType.Downdrops:                "Downdrops Unlock",
    LevelType.CrushForces:              "Crush Forces Unlock",
    LevelType.MountBasins:              "Mount Basins Unlock",
    LevelType.BlueSewers:               "Blue Sewers Unlock",
    LevelType.WeirdTechnology:          "Weird Technology Unlock",
    LevelType.FoggyWhites:              "Foggy Whites Unlock",
    LevelType.Rooftops:                 "Rooftops Unlock",
    LevelType.VanishedForts:            "Vanished Forts Unlock",
    LevelType.AcidPlant:                "Acid Plant Unlock",
    LevelType.TrashContainment:         "Trash Containment Unlock",
    LevelType.BeltDropdown:             "Belt Dropdown Unlock"
}

sawian_to_name = {
    1: "Sawian - Experiment",
    2: "Sawian - Orange",
    3: "Sawian - Milky",
    4: "Sawian - Leapy",
    5: "Sawian - Chompy",
    6: "Sawian - Roza",
    7: "Sawian - Voyager",
    8: "Sawian - Baron",
    9: "Sawian - Chik",
    10: "Sawian - Crystal",
    11: "Sawian - Velvet",
    12: "Sawian - Icke",
    13: "Sawian - Shelly",
    14: "Sawian - Dune"
}

sawian_to_weapon = {
    1: "Weapon - Pistol",
    2: "Weapon - Sawed Off",
    3: "Weapon - Revolver",
    4: "Weapon - Derringer",
    5: "Weapon - Machine pistol",
    6: "Weapon - Light pistol",
    7: "Weapon - Governor",
    8: "Weapon - Sawed Off",
    9: "Weapon - Mini SMG",
    10: "Weapon - Sawed Off",
    11: "Weapon - SMG",
    12: "Weapon - Rapid-fire revolver",
    13: "Weapon - Machine pistol",
    14: "Weapon - Rapid-fire revolver"
}

class ItemData(NamedTuple):
    ap_code: Optional[int]
    classification: ItemClassification
    count: Optional[int] = 1

class LocData(NamedTuple):
    ap_code: Optional[int]
    region: Optional[str]