from typing import List, Dict
from dataclasses import dataclass
from worlds.AutoWorld import PerGameCommonOptions
from Options import Choice, OptionGroup, Toggle, Range, ItemDict, OptionError, StartInventoryPool, OptionSet

def create_option_groups() -> List[OptionGroup]:
    option_group_list: List[OptionGroup] = []
    for name, options in gunsaw_option_groups.items():
        option_group_list.append(OptionGroup(name=name, options=options))

    return option_group_list

class ItemWeights(ItemDict):  # Modified from the ULTRAKILL APWorld
    def __init__(self, value: Dict[str, int]):
        if not value:
            raise OptionError("Gunsaw: At least one item weight must be specified!")
        if any(item_count < 0 for item_count in value.values()):
            raise OptionError("Gunsaw: Cannot have negative item weight!")
        if sum(value.values()) == 0:
            raise OptionError("Gunsaw: At least one item weight must be greater than 0!")
        super(ItemDict, self).__init__(value)

class GoalRequirement(Choice):
    """
    What is the end goal?
    
    Complete Given Level: Complete a given level. Any rank counts.
    Perfect Given Level: Complete a given level. Minimum U-rank.
    Brutal Given Level: Complete a given level. X-rank required.
    Given Level All Completion: Complete a given level as all characters. Any rank counts.
    Given Level All Perfection: Complete a given level as all characters. Minimum U-rank.
    Given Level All Brutal: Complete a given level as all characters. X-rank required.

    Complete Main Levels: Complete the main 14 levels. Any rank counts.
    Perfect Main Levels: Complete the main 14 levels. Minimum U-rank.
    Brutal Main Levels: Complete the main 14 levels. X-rank required.
    Main Levels All Completion: Complete the main 14 levels as all characters. Any rank counts.
    Main Levels All Perfection: Complete the main 14 levels as all characters. Minimum U-rank.
    Main Levels All Brutal: Complete the main 14 levels as all characters. X rank-required.

    Complete All Levels: Complete all 16 levels. Any rank counts.
    Perfect All Levels: Complete all 16 levels. Minimum U-rank.
    Brutal All Levels: Complete all 16 levels. X-rank required.
    All Levels All Completion: Complete all 16 levels as all characters. Any rank counts.
    All Levels All Perfection: Complete all 16 levels as all characters. Minimum U-rank.
    All Levels All Brutal: Complete all 16 levels as all characters. X-rank required.
    """
    display_name = "Goal Requirement"
    option_complete_given_level = 1
    option_perfect_given_level = 2
    option_brutal_given_level = 3
    option_given_level_all_completion = 4
    option_given_level_all_perfection = 5
    option_given_level_all_brutal = 6

    option_complete_main_levels = 7
    option_perfect_main_levels = 8
    option_brutal_main_levels = 9
    option_main_levels_all_completion = 10
    option_main_levels_all_perfection = 11
    option_main_levels_all_brutal = 12

    option_complete_all_levels = 13
    option_perfect_all_levels = 14
    option_brutal_all_levels = 15
    option_all_levels_all_completion = 16
    option_all_levels_all_perfection = 17
    option_all_levels_all_brutal = 18
    default = 7

class GivenLevel(Choice):
    """
    If the goal is set to Given Level, which level is it?
    Ignored otherwise.
    """
    display_name = "Given Level"
    option_basic_training = 1
    option_lock_break = 2
    option_box_check = 3
    option_green_skies = 4
    option_zigzag = 5
    option_downdrops = 6
    option_crush_forces = 7
    option_mount_basins = 8
    option_blue_sewers = 9
    option_weird_technology = 10
    option_foggy_whites = 11
    option_rooftops = 12
    option_vanished_forts = 13
    option_acid_plant = 14
    option_trash_containment = 15
    option_belt_dropdown = 16
    default = "random"

class RemovedLevels(OptionSet):
    """
    Levels listed in this option will not be included in the Multiworld.
    You can still receive the level access item, but there will be no locations inside the level.

    Cannot include your goal level if your goal is Given Level.
    If your goal is Main Levels or All Levels, this removes that level from the requirement to goal.
    """
    display_name = "Removed Levels"
    valid_keys = ["Basic Training", "Lock Break", "Box Check", "Green Skies", "Zigzag", "Downdrops", "Crush Forces", "Mount Basins", "Blue Sewers", "Weird Technology", "Foggy Whites", "Rooftops", "Vanished Forts", "Acid Plant", "Trash Containment", "Belt Dropdown"]
    default = set()

class StartingMission(Choice):
    """
    What level should be given to start?
    Cannot be a removed level.
    """
    display_name = "Starting Level"
    option_basic_training = 1
    option_lock_break = 2
    option_box_check = 3
    option_green_skies = 4
    option_zigzag = 5
    option_downdrops = 6
    option_crush_forces = 7
    option_mount_basins = 8
    option_blue_sewers = 9
    option_weird_technology = 10
    option_foggy_whites = 11
    option_rooftops = 12
    option_vanished_forts = 13
    option_acid_plant = 14
    option_trash_containment = 15
    option_belt_dropdown = 16
    default = "random"

class Enemysanity(Toggle):
    """
    Adds a location for killing each enemy in a level. Respects the Removed Levels option.
    It is highly recommended to keep this enabled to avoid restrictive starts and FillErrors.

    Adds 441 locations.
    """
    display_name = "Enemysanity"
    default = True

class Ranksanity(Choice):
    """
    Adds locations for reaching each rank on each level. Respects the Removed Levels option.
    A location will be added to the selected rank and all ranks below for all non-removed levels.

    A rank will be in logic when the amount of enemies to achieve the rank are reachable.
    Logic assumes a weapon accuracy and damage ratio of 50%.

    Adds 16 locations per rank.
    """
    display_name = "Ranksanity"
    option_D_rank = 1
    option_C_rank = 2
    option_B_rank = 3
    option_A_rank = 4
    option_S_rank = 5
    option_U_rank = 6
    option_X_rank = 7
    default = 1

class Vehiclesanity(Toggle):
    """
    Adds locations for finding each vehicle in the game (Golf Carts, Go-Karts, etc.) Respects the Removed Levels option.
    If the vehicle can be entered, the location will be checked by getting in the vehicle.
    Otherwise, having the vehicle onscreen will check its location.

    Adds 15 locations.
    """
    display_name = "Vehiclesanity"

class StartingSawian(Choice):
    """
    Only has an effect if Unlock Sawians is on.
    Which Sawian to start the multiworld with.
    """
    display_name = "Starting Sawian"
    option_experiment = 1
    option_orange = 2
    option_milky = 3
    option_leapy = 4
    option_chompy = 5
    option_roza = 6
    option_voyager = 7
    option_baron = 8
    option_chik = 9
    option_crystal = 10
    option_velvet = 11
    option_icke = 12
    option_shelly = 13
    option_dune = 14
    default = "random"

class WeaponUnlocks(Toggle):
    """
    Start only being able to pick up and use the weapon of your starting Sawian.
    The rest turn into items in the Multiworld.
    *Note: Logic does not account for this.*

    Adds 34 items.
    """
    display_name = "Weapon Unlocks"

class TrapPercentage(Range):
    """
    Globally changes how many filler items are replaced with traps. For specific item weights, see the next option.
    Treat as a percentage, with 100(%) being all filler items are traps. Set to 0(%) to disable traps.
    """
    display_name = "Trap Percentage"
    range_start = 0
    range_end = 100
    default = 0

class TrapWeights(ItemWeights):
    """
    Weights of each trap item. To disable all trap items, see the previous option.
    """
    display_name = "Trap Item Weights"
    valid_keys = ["K/O Trap", "Butterfingers Trap", "Abomination Trap", "Tiny Trap"]
    default = {item: 50 for item in valid_keys}

@dataclass
class GunsawOptions(PerGameCommonOptions):
    GoalRequirement:       GoalRequirement
    GivenLevel:            GivenLevel
    StartingMission:       StartingMission
    RemovedLevels:         RemovedLevels
    Enemysanity:           Enemysanity
    Ranksanity:            Ranksanity
    Vehiclesanity:         Vehiclesanity
    StartingSawian:        StartingSawian
    WeaponUnlocks:         WeaponUnlocks
    TrapPercentage:        TrapPercentage
    TrapWeights:           TrapWeights
    start_inventory_from_pool:StartInventoryPool

gunsaw_option_groups = [
    OptionGroup("Goal", [GoalRequirement, GivenLevel, StartingMission, RemovedLevels]),
    OptionGroup("Locations", [Enemysanity, Ranksanity, Vehiclesanity]),
    OptionGroup("Items", [StartingSawian, WeaponUnlocks]),
    OptionGroup("Traps", [TrapPercentage, TrapWeights])
    #OptionGroup("Cross-Game Interactions", [EnergyLink, SleepLink, Gifting])
]