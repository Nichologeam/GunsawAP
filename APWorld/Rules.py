import dataclasses
import math

from typing import TYPE_CHECKING
from BaseClasses import CollectionState
from rule_builder.rules import Rule, CanReachLocation, CanReachRegion, Has, HasAny, OptionFilter

if TYPE_CHECKING:
    from . import GunsawWorld

def set_rules(world: "GunsawWorld"):
    options = world.options
    
    world.set_completion_rule(CanReachRegion("Acid Plant"))
    return
    if options.GoalRequirement == 1: # Reach Depth: requires reaching the specified depth
        world.set_completion_rule(CanReachLocation(f"Depth Milestone - {options.GoalDepth.value}m"))
    elif options.GoalRequirement == 2: # Escape Overgrown Depths: requires reaching the end of OD
        world.set_completion_rule(CanReachLocation("Depth Milestone - 1500m"))
    elif options.GoalRequirement == 3: # Defeat Elder Thornback: requires killing an elder
        world.set_completion_rule(CanReachLocation("Elder Thornback Defeated!"))
    elif options.GoalRequirement == 4: # Complete the Ascent: requires completing CRIMSON ASCENT
        world.set_completion_rule(CanReachRegion("CRIMSON ASCENT"))
    elif options.GoalRequirement == 5: # Escape Containment: requires completing CRIMSON ASCENT with a firearm and ammo + enough INT to craft them
        world.set_completion_rule(CanReachRegion("CRIMSON ASCENT"))
    elif options.GoalRequirement == 6: # M.E.R.C.: requires completing CRIMSON ASCENT with the M.E.R.C. scarf + enough INT to craft it
        world.set_completion_rule(CanReachRegion("CRIMSON ASCENT"))

LEVEL_ENEMIES = {
    "Basic Training": {
        "BT Bottom Exit Platform": 1,
        "BT Combat Tutorial": 1,
        "BT Focus Tutorial": 1,
        "BT Health Tutorial": 1,
        "BT Ladder": 1,
        "BT Second Ramp": 2,
        "BT Swap Tutorial": 2,
        "BT Weapon Types Tutorial": 1,
        "BT Weapons Tutorial": 1
    },
    "Lock Break": {
        "LB Airlock": 1,
        "LB Cargo Elevator": 1,
        "LB Cargo Room": 2,
        "LB Kick Tutorial": 2,
        "LB Lock C": 1,
        "LB Zigzag": 5
    },
    "Box Check": {
        "BC Door A": 1,
        "BC Entrance": 2,
        "BC Exit": 1,
        "BC Upper Hallway": 1,
        "BC Upper Platform": 1,
        "BC Zigzag": 7
    },
    "Green Skies": {
        "GS First Outpost Lower": 4,
        "GS First Outpost Right Corner": 1,
        "GS First Outpost Roof": 2,
        "GS First Outpost Upper": 2,
        "GS Lake": 3,
        "GS Path to Lake": 3,
        "GS Second Outpost Lower": 1,
        "GS Second Outpost Upper": 1,
        "GS Third Outpost Leftside": 2,
        "GS Third Outpost Rightside": 2
    },
    "Zigzag": {
        "Z Cargo Room": 1,
        "Z Entrance": 3,
        "Z Entry Elevator": 1,
        "Z Leftside Fourth Floor": 2,
        "Z Leftside Roof": 3,
        "Z Leftside Second Floor": 1,
        "Z Leftside Third Floor": 3,
        "Z Raised Platform": 1,
        "Z Rightside First Floor": 3,
        "Z Rightside Fourth Floor": 2,
        "Z Rightside Roof": 2,
        "Z Rightside Second Floor": 1,
        "Z Rightside Third Floor": 2
    },
    "Downdrops": {
        "DD CREATURES": 2,
        "DD Elevator Hallway": 6,
        "DD GARBAGE": 1,
        "DD Junction": 6,
        "DD Large Elevator": 4,
        "DD Lock A": 3
    },
    "Crush Forces": {
        "CF Crushers Lower": 2,
        "CF Crushers Upper": 1,
        "CF Door A": 4,
        "CF Door B": 1,
        "CF Entrance": 1,
        "CF Surface": 1,
        "CF Zigzag Fifth Floor": 4,
        "CF Zigzag First Floor": 4,
        "CF Zigzag Fourth Floor": 2,
        "CF Zigzag Second Floor": 1,
        "CF Zigzag Third Floor": 2
    },
    "Mount Basins": {
        "MB Between Outposts": 5,
        "MB Cave": 2,
        "MB First Outpost": 1,
        "MB Pillars": 5,
        "MB Second Outpost Lower": 5,
        "MB Second Outpost Upper": 1,
        "MB Third Outpost First Floor": 4,
        "MB Third Outpost Second Floor": 4,
        "MB Third Outpost Third Floor": 1,
    },
    "Blue Sewers": {
        "BS Elevator A": 2,
        "BS Entrance": 4,
        "BS Exit": 3,
        "BS Gate One": 1,
        "BS Gate Two": 1,
        "BS Heart Hallway": 4,
        "BS Interlock": 3,
        "BS Pool": 5,
        "BS Pool Dead End": 2,
        "BS Sliding Hallway": 1
    },
    "Weird Technology": {
        "WT Backrooms": 1,
        "WT Cliffside": 2,
        "WT E.O.": 4,
        "WT Lake": 1,
        "WT Low Gravity": 6,
        "WT Sawmill Lower": 3,
        "WT Sawmill Upper": 6,
        "WT Topside Building": 4,
        "WT Underground Corridor": 10,
        "WT Weightless": 1
    },
    "Foggy Whites": {
        "FW Facility Leftside": 6,
        "FW Facility Leftside Roof": 1,
        "FW Facility Rightside Fifth Floor": 2,
        "FW Facility Rightside Fourth Floor": 1,
        "FW Facility Rightside Roof": 3,
        "FW Facility Rightside Second Floor": 1,
        "FW Facility Rightside Sixth Floor": 2,
        "FW Facility Rightside Third Floor": 1,
        "FW Facility Valley": 1,
        "FW Outpost Top": 1,
        "FW Pillars": 4,
        "FW Valley": 6
    },
    "Rooftops": {
        "R Descending Rooftops": 7,
        "R Entrance": 3,
        "R Entrance Lower": 1,
        "R Ramp Elevator First Floor": 2,
        "R Ramp Elevator Second Floor": 2,
        "R Ramp Elevator Third Floor": 2,
        "R Tower Balconies": 2,
        "R Tower Fifth Floor": 4,
        "R Tower First Floor": 1,
        "R Tower Fourth Floor": 4,
        "R Tower Second Floor": 2,
        "R Tower Third Floor Leftside": 1,
        "R Tower Third Floor Rightside": 2
    },
    "Vanished Forts": {
        "VF Beneath Second Fort": 3,
        "VF Entrance": 2,
        "VF First Fort Ice Hallway": 10,
        "VF Ice Hallway Exit Roof": 1,
        "VF Ice Pool": 1,
        "VF Ice Pool Roof": 1,
        "VF Second Fort Fifth Floor": 2,
        "VF Second Fort Fourth Floor": 1,
        "VF Second Fort Roof": 4,
        "VF Second Fort Second Floor": 1,
        "VF Second Fort Third Floor": 1,
        "VF Third Fort First Floor": 3,
        "VF Third Fort Fourth Floor": 3,
        "VF Third Fort Second Floor": 2,
        "VF Third Fort Third Floor": 2,
        "VF Third Fort Underside": 2
    },
    "Acid Plant": {
        "AP Below Balcony": 1,
        "AP Employee Public Acid Bath": 2,
        "AP Employee Public Saw Bath": 5,
        "AP Exit": 1,
        "AP First Exit Elevator": 3,
        "AP Fourth Balcony": 2,
        "AP Garbage Disposal Elevator": 6,
        "AP Hot Plate Corridor": 2,
        "AP Hot Plate Rooftop": 1,
        "AP Large Scale Garbage Disposal": 2,
        "AP Rooftop": 3,
        "AP Saw Waterway": 1,
        "AP Second Balcony": 3,
        "AP Second Exit Elevator": 2,
        "AP Small Scale Garbage Disposal": 2,
        "AP Third Balcony": 2,
        "AP Top Balcony": 2
    },
    "Trash Containment": {
        "TC Ambush Room": 4,
        "TC Descent Bottom": 11,
        "TC Descent Top": 2,
        "TC Dropdown": 2,
        "TC Elevator": 5,
        "TC Entrance": 1,
        "TC Exit": 9,
        "TC Final Room": 3,
        "TC Upper Entryway": 4,
        "TC Upper Hallway": 4
    },
    "Belt Dropdown": {
        "BD First Building": 3,
        "BD First Building Roof": 1,
        "BD Garbage Disposal Ambush": 7,
        "BD Garbage Disposal Catwalk": 3,
        "BD Garbage Disposal Dropoff": 2,
        "BD Garbage Disposal Roof": 5,
        "BD Garbage Disposal Underside": 4,
        "BD Second Building Bottom Floor": 3,
        "BD Second Building Inside": 2,
        "BD Second Building Roof": 1,
        "BD Second Garbage Disposal": 5
    }
}

RANK_REQUIREMENTS = {
    "D": 0.00,
    "C": 0.75,
    "B": 0.85,
    "A": 0.90,
    "S": 0.95,
    "U": 1.00,
    "X": 1.00,
}

@dataclasses.dataclass()
class CanGetRank(Rule["GunsawWorld"], game="Gunsaw"):
    level: str
    rank: str

    def _instantiate(self, world: "GunsawWorld") -> Rule.Resolved:
        enemies = tuple(LEVEL_ENEMIES[self.level].items())

        total_enemies = sum(count for _, count in enemies)
        required_enemies = math.ceil(
            total_enemies * RANK_REQUIREMENTS[self.rank]
        )

        return self.Resolved(
            enemies,
            required_enemies,
            self.rank,
            player=world.player
        )

    class Resolved(Rule.Resolved):
        enemies: tuple
        required_enemies: int
        rank: str

        def _evaluate(self, state: CollectionState) -> bool:
            reachable_enemies = sum(
                count
                for region_name, count in self.enemies
                if state.can_reach_region(region_name, self.player)
            )

            if reachable_enemies < self.required_enemies:
                return False

            if self.rank in ("U", "X"):
                return state.has("Progressive Swap Charge", self.player)

            return True

        def region_dependencies(self) -> dict[str, set[int]]:
            return {
                region_name: {id(self)}
                for region_name, _ in self.enemies
            }