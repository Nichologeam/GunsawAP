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
    "Basic Training - Leftside Albino Experiment": LocData(51623008, "Basic Training"),
    "Basic Training - Beneath Facility Experiment 1": LocData(51623009, "Basic Training"),
    "Basic Training - Beneath Facility Experiment 2": LocData(51623010, "Basic Training"),
    "Basic Training - Beneath Facility Experiment 3": LocData(51623011, "Basic Training"),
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
    "Basic Training - Beneath Facility Golf Cart 1": LocData(51623300, "Basic Training"),
    "Basic Training - Beneath Facility Golf Cart 2": LocData(51623301, "Basic Training"),
    "Basic Training - Beneath Facility Go-Kart": LocData(51623302, "Basic Training"),
    "Lock Break - Starting Area Golf Cart": LocData(51623303, "Lock Break"),
}

location_table = {
    **enemysanity_locations,
    **vehiclesanity_locations
}