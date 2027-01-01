from BaseClasses import MultiWorld, Item, Tutorial
from worlds.AutoWorld import World, CollectionState, WebWorld
from typing import Dict, Optional, Any
from Options import OptionError

from .Locations import get_location_names, get_total_locations
from .Items import create_item, create_itempool, item_table, filler_items, junk_weights
from .Options import GunsawOptions, gunsaw_option_groups
from .Regions import create_regions
from .Types import level_type_to_name, GunsawItem, sawian_to_name, sawian_to_weapon
from .Rules import set_rules

class GunsawWeb(WebWorld):
    theme = "Party"
    
    tutorials = [Tutorial(
        "Multiworld Setup Guide",
        "A guide to setting up Gunsaw for Archipelago."
        "This guide covers single-player, multiworld, and related software.",
        "English",
        "setup_en.md",
        "setup/en",
        ["Nichologeam"]
    )]
    option_groups = gunsaw_option_groups

class GunsawWorld(World):
    """
    Gunsaw is a 2D physics-based shooter with reliance on stealth mechanics.
    Play as a mercenary infiltrating enemy camps and outposts, with the goal of killing every enemy inside.
    Strategy is just as important as skill, especially during firefights.
    """

    game = "Gunsaw"
    item_name_to_id = {name: data.ap_code for name, data in item_table.items()}
    location_name_to_id = get_location_names()
    options_dataclass = GunsawOptions
    web = GunsawWeb()
    # print("🐀🐀🐀🐀🐀🐀🐀🐀🐀🐀🐀🐀🐀🐀")

    def __init__(self, multiworld: "MultiWorld", player: int):
        super().__init__(multiworld, player)

    def generate_early(self):
        self.interpret_slot_data(None)

        available_levels = [
            level_id for level_id, level_name in level_type_to_name.items()
            if level_name.removesuffix(" Unlock") not in self.options.RemovedLevels.value
        ]
        if not available_levels:
            raise OptionError(f"""
                ----- Gunsaw -----
                {self.multiworld.player_name[self.player]} has all of their levels marked as removed!
                Remove some levels from the Removed Levels option!
                """)
        if self.options.GivenLevel.value not in available_levels and self.options.GoalRequirement.value in (1, 2, 3, 4, 5, 6):
            print(f"Gunsaw: {self.multiworld.player_name[self.player]} has their goal level set to a removed level. Re-randomizing goal level...")
            self.options.GivenLevel.value = self.random.choice(available_levels)
        if self.options.StartingMission.value not in available_levels:
            print(f"Gunsaw: {self.multiworld.player_name[self.player]} has their starting level set to a removed level. Re-randomizing starting level...")
            self.options.StartingMission.value = self.random.choice(available_levels)
        starting_level_name = level_type_to_name[self.options.StartingMission.value]
        self.multiworld.push_precollected(create_item(self, starting_level_name))
        self.multiworld.push_precollected(create_item(self, sawian_to_name[self.options.StartingSawian.value]))
        self.multiworld.push_precollected(create_item(self, sawian_to_weapon[self.options.StartingSawian.value]))
    
    def set_rules(self):
        set_rules(self)
    
    def create_regions(self):
        create_regions(self)

    def create_items(self) -> list[Item]:
        self.multiworld.itempool += create_itempool(self)

    def create_item(self, name: str) -> GunsawItem:
        return Items.create_item(self, name)
    
    def get_filler_item_name(self) -> str:
        return self.random.choices(
            population=list(filler_items.keys()),
            weights=list(junk_weights.values()),
            k=1
        )[0]
    
    def fill_slot_data(self) -> Dict[str, object]:
        slot_data: Dict[str, object] = {
            "Goal":                self.options.GoalRequirement.value,
            "GoalLevel":           self.options.GivenLevel.value,
            "StartingMission":     self.options.StartingMission.value,
            "RemovedLevels":       self.options.RemovedLevels.value,
            "Enemysanity":         self.options.Enemysanity.value,
            "Ranksanity":          self.options.Ranksanity.value,
            "Vehiclesanity":       self.options.Vehiclesanity.value,
            "StartingSawian":      self.options.StartingSawian.value,
            "WeaponUnlocks":       self.options.WeaponUnlocks.value,
            "APWorldVersion":      "v0.1.0",

            "Seed": self.multiworld.seed_name,
            "Slot": self.multiworld.player_name[self.player],
            "TotalLocations": get_total_locations(self)
        }
        return slot_data

    #def extend_hint_information(self, hint_data: Dict[int, Dict[int, str]]):
        hint_data[self.player] = {
            22318050: "Overgrown Depths"
        }
    
    def interpret_slot_data(self, slot_data: Optional[Dict[str, Any]]) -> Optional[Dict[str, Any]]: # Universal Tracker integration
        if not slot_data \
            and hasattr(self.multiworld, "re_gen_passthrough") \
            and isinstance(self.multiworld.re_gen_passthrough, dict) \
            and "Gunsaw" in self.multiworld.re_gen_passthrough:
                slot_data = self.multiworld.re_gen_passthrough["Gunsaw"]

        if not slot_data:
            return None
        
        self.options.GoalRequirement.value = slot_data["Goal"]
        self.options.GivenLevel.value = slot_data["GoalLevel"]
        self.options.StartingMission.value = slot_data["StartingMission"]
        self.options.RemovedLevels.value = slot_data["RemovedLevels"]
        self.options.Enemysanity.value = slot_data["Enemysanity"]
        self.options.Ranksanity.value = slot_data["Ranksanity"]
        self.options.Vehiclesanity.value = slot_data["Vehiclesanity"]
        self.options.StartingSawian.value = slot_data["StartingSawian"]
        self.options.WeaponUnlocks.value = slot_data["WeaponUnlocks"]

        return slot_data
    
    def collect(self, state: "CollectionState", item: "Item") -> bool:
        return super().collect(state, item)
    
    def remove(self, state: "CollectionState", item: "Item") -> bool:
        return super().remove(state, item)