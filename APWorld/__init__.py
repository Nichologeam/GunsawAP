from BaseClasses import MultiWorld, Item, Tutorial
from worlds.AutoWorld import World, CollectionState, WebWorld
from typing import Dict, Optional, Any
from Options import OptionError

from .Locations import get_location_names, get_total_locations
from .Items import create_item, create_itempool, item_table, filler_items, junk_weights
from .Options import GunsawOptions, gunsaw_option_groups
from .Regions import create_regions
from .Types import LevelType, level_type_to_name, GunsawItem, sawian_to_name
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

        starting_level_name = level_type_to_name[LevelType(self.random.randint(1, 14))]
        self.multiworld.push_precollected(create_item(self, starting_level_name))

        starting_sawian_name = sawian_to_name[self.options.StartingSawian.value]
        self.multiworld.push_precollected(create_item(self, starting_sawian_name))
        # insert switch case to give starting weapon based on starting sawian  
    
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
            "Enemysanity":         self.options.Enemysanity.value,
            "Ranksanity":          self.options.Ranksanity.value,
            "Vehiclesanity":       self.options.Vehiclesanity.value,
            "UnlockSawians":       self.options.UnlockSawians.value,
            "StartingSawian":      self.options.StartingSawian.value,
            "APWorldVersion":      "v0.0.1",

            "Seed": self.multiworld.seed_name,
            "Slot": self.multiworld.player_name[self.player],
            "TotalLocations": get_total_locations(self)
        }
        return slot_data

    def extend_hint_information(self, hint_data: Dict[int, Dict[int, str]]):
        # Most APWorlds have this set to be dynamic based on entrance
        # C:U doesn't have Entrance Randomization, nor would it really ever work for the game
        # I'm fine with just making a list here, especially since there isn't that many anyway
        hint_data[self.player] = {
            22318050: "Overgrown Depths",
            22318363: "Overgrown Depths",
            22318364: "Overgrown Depths",
            22318366: "WHERE WE MUST REACH",
            22319050: "the Training Lab",
            22319051: "the Training Lab",
            22319052: "the Training Lab",
            22319053: "the Training Lab",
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
        self.options.Enemysanity.value = slot_data["Enemysanity"]
        self.options.Ranksanity.value = slot_data["Ranksanity"]
        self.options.Vehiclesanity.value = slot_data["Vehiclesanity"]
        self.options.UnlockSawians.value = slot_data["UnlockSawians"]
        self.options.StartingSawian.value = slot_data["StartingSawian"]

        return slot_data
    
    def collect(self, state: "CollectionState", item: "Item") -> bool:
        return super().collect(state, item)
    
    def remove(self, state: "CollectionState", item: "Item") -> bool:
        return super().remove(state, item)