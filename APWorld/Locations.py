from typing import Dict, TYPE_CHECKING

from .Types import LocData

if TYPE_CHECKING:
    from . import GunsawWorld

def enemysanity_locations_enabled(world: "GunsawWorld") -> bool:
    return bool(world.options.Enemysanity.value)
def vehiclesanity_locations_enabled(world: "GunsawWorld") -> bool:
    return bool(world.options.Vehiclesanity.value)

def get_total_locations(world: "GunsawWorld") -> int:
    total = 0
    for name in location_table:
        if is_valid_location(world, name):
            total += 1
    return total

def get_location_names() -> Dict[str, int]:
    names = {name: data.ap_code for name, data in location_table.items()}
    return names

def is_valid_location(world: "GunsawWorld", name) -> bool:
    if not enemysanity_locations_enabled(world) and name in enemysanity_locations:
        return False
    if not vehiclesanity_locations_enabled(world) and name in vehiclesanity_locations:
        return False
    if name in ranksanity_locations and name.endswith("-Rank"):
        rank = name.rsplit(" - ", 1)[1]
        rank_value = ["D", "C", "B", "A", "S", "U", "X"].index(rank[0]) + 1
        return world.options.Ranksanity.value >= rank_value
    return True

enemysanity_locations = { # usually in the natural order the enemy is encountered per level
    "Basic Training - First Elevator Experiment": LocData(51623000, "Basic Training"),
    "Basic Training - Crate Drop Milky": LocData(51623001, "Basic Training"),
    "Basic Training - Death Tutorial Experiment 1": LocData(51623002, "Basic Training"),
    "Basic Training - Death Tutorial Experiment 2": LocData(51623003, "Basic Training"),
    "Basic Training - After Swimming Tutorial Experiment": LocData(51623004, "Basic Training"),
    "Basic Training - Weapon Types Tutorial Experiment": LocData(51623005, "Basic Training"),
    "Basic Training - Health Tutorial Experiment": LocData(51623006, "Basic Training"),
    "Basic Training - Focus Tutorial Experiment": LocData(51623007, "Basic Training"),
    # "Basic Training - Leftside Albino Experiment": LocData(51623008, "Basic Training"), Unreachable
    "Basic Training - Beneath Facility Experiment 1": LocData(51623009, "Basic Training Underside"),
    "Basic Training - Beneath Facility Experiment 2": LocData(51623010, "Basic Training Underside"),
    "Basic Training - Beneath Facility Experiment 3": LocData(51623011, "Basic Training Underside"),
    "Lock Break - First Experiment": LocData(51623012, "Lock Break"),
    "Lock Break - Large Elevator Experiment": LocData(51623013, "Lock Break"),
    "Lock Break - Large Elevator Top Experiment 1": LocData(51623014, "Lock Break"), # left
    "Lock Break - Large Elevator Top Experiment 2": LocData(51623015, "Lock Break"), # right
    "Lock Break - Crate Drop Experiment": LocData(51623016, "Lock Break"),
    "Lock Break - Zigzag Hallway Experiment 1": LocData(51623017, "Lock Break"),
    "Lock Break - Zigzag Hallway Experiment 2": LocData(51623018, "Lock Break"),
    "Lock Break - Zigzag Hallway Experiment 3": LocData(51623019, "Lock Break"),
    "Lock Break - Zigzag Hallway Experiment 4": LocData(51623020, "Lock Break"),
    "Lock Break - Final Hallway Experiment 1": LocData(51623021, "Lock Break"),
    "Lock Break - Final Hallway Experiment 2": LocData(51623022, "Lock Break"),
    "Lock Break - Lock C Orange": LocData(51623023, "Lock Break"),
    "Box Check - Entryway Experiment 1": LocData(51623024, "Box Check"),
    "Box Check - Entryway Experiment 2": LocData(51623025, "Box Check"),
    "Box Check - First Hallway Orange 1": LocData(51623026, "Box Check"),
    "Box Check - First Hallway Experiment 1": LocData(51623027, "Box Check"),
    "Box Check - First Hallway Experiment 2": LocData(51623028, "Box Check"),
    "Box Check - First Hallway Orange 2": LocData(51623029, "Box Check"), # upper
    "Box Check - First Hallway Orange 3": LocData(51623030, "Box Check"), # right
    "Box Check - Second Hallway Experiment": LocData(51623031, "Box Check"),
    "Box Check - Third Hallway Experiment 1": LocData(51623032, "Box Check"),
    "Box Check - Third Hallway Experiment 2": LocData(51623033, "Box Check"),
    "Box Check - Fourth Hallway Orange": LocData(51623034, "Box Check"),
    "Box Check - Door A Experiment": LocData(51623035, "Box Check"),
    "Box Check - Door A Elevator Experiment": LocData(51623036, "Box Check"),
    "Green Skies - First Outpost Lower Left Experiment 1": LocData(51623037, "Green Skies"),
    "Green Skies - First Outpost Lower Left Orange": LocData(51623038, "Green Skies"),
    "Green Skies - First Outpost Lower Left Experiment 2": LocData(51623039, "Green Skies"),
    "Green Skies - First Outpost Upper Left Experiment": LocData(51623040, "Green Skies"),
    "Green Skies - First Outpost Lower Middle Experiment": LocData(51623041, "Green Skies"),
    "Green Skies - First Outpost Upper Middle Orange": LocData(51623042, "Green Skies"),
    "Green Skies - First Outpost Lower Right Orange": LocData(51623043, "Green Skies"),
    "Green Skies - First Outpost Rooftop Leftside Experiment": LocData(51623044, "Green Skies"),
    "Green Skies - First Outpost Rooftop Rightside Experiment": LocData(51623045, "Green Skies"),
    "Green Skies - Second Outpost Lower Left Orange": LocData(51623046, "Green Skies"),
    "Green Skies - Second Outpost Upper Right Experiment": LocData(51623047, "Green Skies"),
    "Green Skies - Second Outpost Outside Experiment 1": LocData(51623048, "Green Skies"),
    "Green Skies - Second Outpost Outside Orange": LocData(51623049, "Green Skies"),
    "Green Skies - Second Outpost Outside Experiment 2": LocData(51623050, "Green Skies"),
    "Green Skies - Lake Experiment 1": LocData(51623051, "Green Skies"),
    "Green Skies - Lake Orange": LocData(51623052, "Green Skies"),
    "Green Skies - Lake Experiment 2": LocData(51623053, "Green Skies"),
    "Green Skies - Third Outpost Lower Left Orange": LocData(51623054, "Green Skies"),
    "Green Skies - Third Outpost Upper Left Experiment": LocData(51623055, "Green Skies"),
    "Green Skies - Third Outpost Upper Right Experiment": LocData(51623056, "Green Skies"),
    "Green Skies - Third Outpost Lower Right Experiment": LocData(51623057, "Green Skies"),
    "Zigzag - Guard Milky": LocData(51623058, "Zigzag"),
    "Zigzag - Entryway Experiment": LocData(51623059, "Zigzag"),
    "Zigzag - Entryway Orange": LocData(51623060, "Zigzag"),
    "Zigzag - Entryway Elevator Experiment": LocData(51623061, "Zigzag"),
    "Zigzag - Second Floor Experiment 1": LocData(51623062, "Zigzag"),
    "Zigzag - Second Floor Milky": LocData(51623063, "Zigzag"),
    "Zigzag - Second Floor Orange": LocData(51623064, "Zigzag"),
    "Zigzag - Second Floor Experiment 2": LocData(51623065, "Zigzag"),
    "Zigzag - Leftside Experiment": LocData(51623066, "Zigzag"),
    "Zigzag - Leftside Orange": LocData(51623067, "Zigzag"),
    "Zigzag - Leftside Rooftop Experiment 1": LocData(51623068, "Zigzag"),
    "Zigzag - Leftside Rooftop Experiment 2": LocData(51623069, "Zigzag"),
    "Zigzag - Leftside Rooftop Experiment 3": LocData(51623070, "Zigzag"),
    "Zigzag - Cargo Room Experiment": LocData(51623071, "Zigzag"), # far left room on the third floor
    "Zigzag - Big Room Fourth Floor Experiment": LocData(51623072, "Zigzag"),
    "Zigzag - Big Room Rooftop Experiment": LocData(51623073, "Zigzag"),
    "Zigzag - Big Room Rooftop Milky": LocData(51623074, "Zigzag"),
    "Zigzag - Big Room Fourth Floor Orange": LocData(51623075, "Zigzag"),
    "Zigzag - Big Room Third Floor Experiment": LocData(51623076, "Zigzag"),
    "Zigzag - Big Room Third Floor Orange": LocData(51623077, "Zigzag"),
    "Zigzag - Big Room Second Floor Experiment": LocData(51623078, "Zigzag"),
    "Zigzag - Big Room First Floor Experiment 1": LocData(51623079, "Zigzag"),
    "Zigzag - Big Room First Floor Milky": LocData(51623080, "Zigzag"),
    "Zigzag - Big Room Second Floor Orange": LocData(51623081, "Zigzag"),
    "Zigzag - Big Room First Floor Experiment 2": LocData(51623082, "Zigzag"),
}

vehiclesanity_locations = {
    "Basic Training - Beneath Facility Golf Cart 1": LocData(51623300, "Basic Training Underside"),
    "Basic Training - Beneath Facility Golf Cart 2": LocData(51623301, "Basic Training Underside"),
    "Basic Training - Beneath Facility Go-Kart": LocData(51623302, "Basic Training Underside"),
    "Lock Break - Starting Area Golf Cart": LocData(51623303, "Lock Break"),
}
ranksanity_locations = {
    "Basic Training - Completion": LocData(51623400, "Basic Training"),
    "Basic Training - D-Rank": LocData(51623401, "Basic Training"),
    "Basic Training - C-Rank": LocData(51623402, "Basic Training Underside"),
    "Basic Training - B-Rank": LocData(51623403, "Basic Training Underside"),
    "Basic Training - A-Rank": LocData(51623404, "Basic Training Underside"),
    "Basic Training - S-Rank": LocData(51623405, "Basic Training Underside"),
    "Basic Training - U-Rank": LocData(51623406, "Basic Training Underside"),
    "Basic Training - X-Rank": LocData(51623407, "Basic Training Underside"),
    "Lock Break - Completion": LocData(51623408, "Lock Break"),
    "Lock Break - D-Rank": LocData(51623409, "Lock Break"),
    "Lock Break - C-Rank": LocData(51623410, "Lock Break"),
    "Lock Break - B-Rank": LocData(51623411, "Lock Break"),
    "Lock Break - A-Rank": LocData(51623412, "Lock Break"),
    "Lock Break - S-Rank": LocData(51623413, "Lock Break"),
    "Lock Break - U-Rank": LocData(51623414, "Lock Break"),
    "Lock Break - X-Rank": LocData(51623415, "Lock Break"),
    "Box Check - Completion": LocData(51623416, "Box Check"),
    "Box Check - D-Rank": LocData(51623417, "Box Check"),
    "Box Check - C-Rank": LocData(51623418, "Box Check"),
    "Box Check - B-Rank": LocData(51623419, "Box Check"),
    "Box Check - A-Rank": LocData(51623420, "Box Check"),
    "Box Check - S-Rank": LocData(51623421, "Box Check"),
    "Box Check - U-Rank": LocData(51623422, "Box Check"),
    "Box Check - X-Rank": LocData(51623423, "Box Check"),
    "Green Skies - Completion": LocData(51623424, "Green Skies"),
    "Green Skies - D-Rank": LocData(51623425, "Green Skies"),
    "Green Skies - C-Rank": LocData(51623426, "Green Skies"),
    "Green Skies - B-Rank": LocData(51623427, "Green Skies"),
    "Green Skies - A-Rank": LocData(51623428, "Green Skies"),
    "Green Skies - S-Rank": LocData(51623429, "Green Skies"),
    "Green Skies - U-Rank": LocData(51623430, "Green Skies"),
    "Green Skies - X-Rank": LocData(51623431, "Green Skies"),
    "Zigzag - Completion": LocData(51623432, "Zigzag"),
    "Zigzag - D-Rank": LocData(51623433, "Zigzag"),
    "Zigzag - C-Rank": LocData(51623434, "Zigzag"),
    "Zigzag - B-Rank": LocData(51623435, "Zigzag"),
    "Zigzag - A-Rank": LocData(51623436, "Zigzag"),
    "Zigzag - S-Rank": LocData(51623437, "Zigzag"),
    "Zigzag - U-Rank": LocData(51623438, "Zigzag"),
    "Zigzag - X-Rank": LocData(51623439, "Zigzag"),
    "Downdrops - Completion": LocData(51623440, "Downdrops"),
    "Downdrops - D-Rank": LocData(51623441, "Downdrops"),
    "Downdrops - C-Rank": LocData(51623442, "Downdrops"),
    "Downdrops - B-Rank": LocData(51623443, "Downdrops"),
    "Downdrops - A-Rank": LocData(51623444, "Downdrops"),
    "Downdrops - S-Rank": LocData(51623445, "Downdrops"),
    "Downdrops - U-Rank": LocData(51623446, "Downdrops"),
    "Downdrops - X-Rank": LocData(51623447, "Downdrops"),
    "Crush Forces - Completion": LocData(51623448, "Crush Forces"),
    "Crush Forces - D-Rank": LocData(51623449, "Crush Forces"),
    "Crush Forces - C-Rank": LocData(51623450, "Crush Forces"),
    "Crush Forces - B-Rank": LocData(51623451, "Crush Forces"),
    "Crush Forces - A-Rank": LocData(51623452, "Crush Forces"),
    "Crush Forces - S-Rank": LocData(51623453, "Crush Forces"),
    "Crush Forces - U-Rank": LocData(51623454, "Crush Forces"),
    "Crush Forces - X-Rank": LocData(51623455, "Crush Forces"),
    "Mount Basins - Completion": LocData(51623456, "Mount Basins"),
    "Mount Basins - D-Rank": LocData(51623457, "Mount Basins"),
    "Mount Basins - C-Rank": LocData(51623458, "Mount Basins"),
    "Mount Basins - B-Rank": LocData(51623459, "Mount Basins"),
    "Mount Basins - A-Rank": LocData(51623460, "Mount Basins"),
    "Mount Basins - S-Rank": LocData(51623461, "Mount Basins"),
    "Mount Basins - U-Rank": LocData(51623462, "Mount Basins"),
    "Mount Basins - X-Rank": LocData(51623463, "Mount Basins"),
    "Blue Sewers - Completion": LocData(51623464, "Blue Sewers"),
    "Blue Sewers - D-Rank": LocData(51623465, "Blue Sewers"),
    "Blue Sewers - C-Rank": LocData(51623466, "Blue Sewers"),
    "Blue Sewers - B-Rank": LocData(51623467, "Blue Sewers"),
    "Blue Sewers - A-Rank": LocData(51623468, "Blue Sewers"),
    "Blue Sewers - S-Rank": LocData(51623469, "Blue Sewers"),
    "Blue Sewers - U-Rank": LocData(51623470, "Blue Sewers"),
    "Blue Sewers - X-Rank": LocData(51623471, "Blue Sewers"),
    "Weird Technology - Completion": LocData(51623472, "Weird Technology"),
    "Weird Technology - D-Rank": LocData(51623473, "Weird Technology"),
    "Weird Technology - C-Rank": LocData(51623474, "Weird Technology"),
    "Weird Technology - B-Rank": LocData(51623475, "Weird Technology"),
    "Weird Technology - A-Rank": LocData(51623476, "Weird Technology"),
    "Weird Technology - S-Rank": LocData(51623477, "Weird Technology"),
    "Weird Technology - U-Rank": LocData(51623478, "Weird Technology"),
    "Weird Technology - X-Rank": LocData(51623479, "Weird Technology"),
    "Foggy Whites - Completion": LocData(51623480, "Foggy Whites"),
    "Foggy Whites - D-Rank": LocData(51623481, "Foggy Whites"),
    "Foggy Whites - C-Rank": LocData(51623482, "Foggy Whites"),
    "Foggy Whites - B-Rank": LocData(51623483, "Foggy Whites"),
    "Foggy Whites - A-Rank": LocData(51623484, "Foggy Whites"),
    "Foggy Whites - S-Rank": LocData(51623485, "Foggy Whites"),
    "Foggy Whites - U-Rank": LocData(51623486, "Foggy Whites"),
    "Foggy Whites - X-Rank": LocData(51623487, "Foggy Whites"),
    "Rooftops - Completion": LocData(51623488, "Rooftops"),
    "Rooftops - D-Rank": LocData(51623489, "Rooftops"),
    "Rooftops - C-Rank": LocData(51623490, "Rooftops"),
    "Rooftops - B-Rank": LocData(51623491, "Rooftops"),
    "Rooftops - A-Rank": LocData(51623492, "Rooftops"),
    "Rooftops - S-Rank": LocData(51623493, "Rooftops"),
    "Rooftops - U-Rank": LocData(51623494, "Rooftops"),
    "Rooftops - X-Rank": LocData(51623495, "Rooftops"),
    "Vanished Forts - Completion": LocData(51623496, "Vanished Forts"),
    "Vanished Forts - D-Rank": LocData(51623497, "Vanished Forts"),
    "Vanished Forts - C-Rank": LocData(51623498, "Vanished Forts"),
    "Vanished Forts - B-Rank": LocData(51623499, "Vanished Forts"),
    "Vanished Forts - A-Rank": LocData(51623500, "Vanished Forts"),
    "Vanished Forts - S-Rank": LocData(51623501, "Vanished Forts"),
    "Vanished Forts - U-Rank": LocData(51623502, "Vanished Forts"),
    "Vanished Forts - X-Rank": LocData(51623503, "Vanished Forts"),
    "Acid Plants - Completion": LocData(51623504, "Acid Plants"),
    "Acid Plants - D-Rank": LocData(51623505, "Acid Plants"),
    "Acid Plants - C-Rank": LocData(51623506, "Acid Plants"),
    "Acid Plants - B-Rank": LocData(51623507, "Acid Plants"),
    "Acid Plants - A-Rank": LocData(51623508, "Acid Plants"),
    "Acid Plants - S-Rank": LocData(51623509, "Acid Plants"),
    "Acid Plants - U-Rank": LocData(51623510, "Acid Plants"),
    "Acid Plants - X-Rank": LocData(51623511, "Acid Plants"),
    "Trash Containment - Completion": LocData(51623512, "Trash Containment"),
    "Trash Containment - D-Rank": LocData(51623513, "Trash Containment"),
    "Trash Containment - C-Rank": LocData(51623514, "Trash Containment"),
    "Trash Containment - B-Rank": LocData(51623515, "Trash Containment"),
    "Trash Containment - A-Rank": LocData(51623516, "Trash Containment"),
    "Trash Containment - S-Rank": LocData(51623517, "Trash Containment"),
    "Trash Containment - U-Rank": LocData(51623518, "Trash Containment"),
    "Trash Containment - X-Rank": LocData(51623519, "Trash Containment"),
    "Belt Dropdown - Completion": LocData(51623520, "Belt Dropdown"),
    "Belt Dropdown - D-Rank": LocData(51623521, "Belt Dropdown"),
    "Belt Dropdown - C-Rank": LocData(51623522, "Belt Dropdown"),
    "Belt Dropdown - B-Rank": LocData(51623523, "Belt Dropdown"),
    "Belt Dropdown - A-Rank": LocData(51623524, "Belt Dropdown"),
    "Belt Dropdown - S-Rank": LocData(51623525, "Belt Dropdown"),
    "Belt Dropdown - U-Rank": LocData(51623526, "Belt Dropdown"),
    "Belt Dropdown - X-Rank": LocData(51623527, "Belt Dropdown")
}

location_table = {
    **enemysanity_locations,
    **vehiclesanity_locations,
    **ranksanity_locations
}