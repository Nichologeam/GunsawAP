from Options import OptionError
from BaseClasses import ItemClassification

from .Types import ItemData, GunsawItem, sawian_to_name, sawian_to_weapon, level_type_to_name
from typing import TYPE_CHECKING

if TYPE_CHECKING:
    from . import GunsawWorld

def weapon_items_enabled(world: "GunsawWorld") -> bool:
    return bool(world.options.WeaponUnlocks.value)

def create_item(world: "GunsawWorld", name: str) -> GunsawItem:
    item_data = item_table.get(name)
    if not item_data:
        raise Exception(f"create_item: unknown item '{name}'")
    
    classification = item_data.classification
    
    return GunsawItem(
        name=name,
        classification=classification,
        player=world.player,
        code=item_data.ap_code
    )

def create_itempool(world: "GunsawWorld") -> list["GunsawItem"]:
    pool: list[GunsawItem] = []
    player = world.player

    locations = list(world.multiworld.get_locations(player))
    total_locations = len(locations)

    # --- Levels ---
    for level in levels.keys():
        if level == level_type_to_name[world.options.StartingMission.value]:
            continue # starting mission, don't add again
        pool.append(create_item(world, level))

    # --- Sawians ---
    for sawian_name in sawians.keys():
        if sawian_name == sawian_to_name[world.options.StartingSawian.value]:
            continue # starting sawian, don't add again
        item = create_item(world, sawian_name)
        pool.append(item)

    # --- Abilities ---
    for ability, data in abilities.items():
        for _ in range(data.count):
            pool.append(create_item(world, ability))

    # --- Weapons ---
    if weapon_items_enabled:
        for gun in weapons.keys():
            if gun == sawian_to_weapon[world.options.StartingSawian.value]:
                continue # starting weapon, don't add again
            pool.append(create_item(world, gun))

    if total_locations < len(pool):
        raise OptionError(f"""
        ----- Gunsaw -----
        {world.multiworld.player_name[world.player]} has more progression items than locations!
        Progression Items: {len(pool)}, Locations: {total_locations}.
        Change your settings to reduce items or increase locations.
        """)
    
    # --- Remaining items = filler + traps ---
    num_progression_items = len(pool)
    remaining_count = total_locations - num_progression_items
    if remaining_count > 0:
        # Traps
        trap_count = int(remaining_count * (world.options.TrapPercentage / 100))
        trap_count = max(0, min(trap_count, remaining_count))
        filler_count = remaining_count - trap_count

        trap_names = [name for name, data in item_table.items() if data.classification == ItemClassification.trap]
        trap_weights = [world.options.TrapWeights.get(name, 1) for name in trap_names]
        for _ in range(trap_count):
            chosen = world.random.choices(trap_names, weights=trap_weights, k=1)[0]
            pool.append(create_item(world, chosen))

        filler_names = [name for name, data in item_table.items() if data.classification == ItemClassification.filler]
        filler_weights = [junk_weights.get(name, 1) for name in filler_names]
        for _ in range(filler_count):
            chosen = world.random.choices(filler_names, weights=filler_weights, k=1)[0]
            pool.append(create_item(world, chosen))

    return pool

levels = {
    "Basic Training Unlock": ItemData(51623000, ItemClassification.progression),
    "Lock Break Unlock": ItemData(51623001, ItemClassification.progression),
    "Box Check Unlock": ItemData(51623002, ItemClassification.progression),
    "Green Skies Unlock": ItemData(51623003, ItemClassification.progression),
    "Zigzag Unlock": ItemData(51623004, ItemClassification.progression),
    "Downdrops Unlock": ItemData(51623005, ItemClassification.progression),
    "Crush Forces Unlock": ItemData(51623006, ItemClassification.progression),
    "Mount Basins Unlock": ItemData(51623007, ItemClassification.progression),
    "Blue Sewers Unlock": ItemData(51623008, ItemClassification.progression),
    "Weird Technology Unlock": ItemData(51623009, ItemClassification.progression),
    "Foggy Whites Unlock": ItemData(51623010, ItemClassification.progression),
    "Rooftops Unlock": ItemData(51623011, ItemClassification.progression),
    "Vanished Forts Unlock": ItemData(51623012, ItemClassification.progression),
    "Acid Plant Unlock": ItemData(51623013, ItemClassification.progression),
    "Trash Containment Unlock": ItemData(51623014, ItemClassification.progression),
    "Belt Dropdown Unlock": ItemData(51623015, ItemClassification.progression)
}

sawians = {
    "Sawian - Experiment": ItemData(51623020, ItemClassification.progression),
    "Sawian - Orange": ItemData(51623021, ItemClassification.progression),
    "Sawian - Milky": ItemData(51623022, ItemClassification.progression),
    "Sawian - Leapy": ItemData(51623023, ItemClassification.progression),
    "Sawian - Chompy": ItemData(51623024, ItemClassification.progression),
    "Sawian - Roza": ItemData(51623025, ItemClassification.progression),
    "Sawian - Voyager": ItemData(51623026, ItemClassification.progression),
    "Sawian - Baron": ItemData(51623027, ItemClassification.progression),
    "Sawian - Chik": ItemData(51623028, ItemClassification.progression),
    "Sawian - Crystal": ItemData(51623029, ItemClassification.progression),
    "Sawian - Velvet": ItemData(51623030, ItemClassification.progression),
    "Sawian - Icke": ItemData(51623031, ItemClassification.progression),
    "Sawian - Shelly": ItemData(51623032, ItemClassification.progression),
    "Sawian - Dune": ItemData(51623033, ItemClassification.progression)
}

abilities = {
    "Progressive Swap Charge": ItemData(51623050, ItemClassification.progression, 3), # how many times you can swap characters after death
    "Slowmode": ItemData(51623051, ItemClassification.useful),
    "Telekinesis": ItemData(51623052, ItemClassification.progression)
}

weapons = { # ordered alphabetically by internal name
    "Weapon - Govenor": ItemData(51623100, ItemClassification.progression),
    "Weapon - Assault rifle": ItemData(51623101, ItemClassification.progression),
    "Weapon - Bullpup rifle": ItemData(51623102, ItemClassification.progression),
    "Weapon - Tactical SMG": ItemData(51623103, ItemClassification.progression),
    "Weapon - Heavy Rifle": ItemData(51623104, ItemClassification.progression),
    "Weapon - Derringer": ItemData(51623105, ItemClassification.progression),
    "Weapon - Spec-ops rifle": ItemData(51623106, ItemClassification.progression),
    "Weapon - Carbine": ItemData(51623107, ItemClassification.progression),
    "Weapon - Garrand": ItemData(51623108, ItemClassification.progression),
    "Weapon - Light pistol": ItemData(51623109, ItemClassification.progression),
    "Weapon - Grenade Launcher": ItemData(51623110, ItemClassification.progression),
    "Weapon - Magnum": ItemData(51623111, ItemClassification.progression),
    "Weapon - Prototype": ItemData(51623112, ItemClassification.progression),
    "Weapon - Tactical rifle": ItemData(51623113, ItemClassification.progression),
    "Weapon - Old rifle": ItemData(51623114, ItemClassification.progression),
    "Weapon - Mini SMG": ItemData(51623115, ItemClassification.progression),
    "Weapon - Operator": ItemData(51623116, ItemClassification.progression),
    "Weapon - PDW": ItemData(51623117, ItemClassification.progression),
    "Weapon - Pistol": ItemData(51623118, ItemClassification.progression),
    "Weapon - Papasha": ItemData(51623119, ItemClassification.progression),
    "Weapon - Revolver": ItemData(51623120, ItemClassification.progression),
    "Weapon - Rocket Launcher": ItemData(51623121, ItemClassification.progression),
    "Weapon - Full-auto shotgun": ItemData(51623122, ItemClassification.progression),
    "Weapon - Sawed Off": ItemData(51623123, ItemClassification.progression),
    "Weapon - Semi-auto shotgun": ItemData(51623124, ItemClassification.progression),
    "Weapon - Machine pistol": ItemData(51623125, ItemClassification.progression),
    "Weapon - SMG": ItemData(51623126, ItemClassification.progression),
    "Weapon - Sniper rifle": ItemData(51623127, ItemClassification.progression),
    "Weapon - Rapid-fire revolver": ItemData(51623128, ItemClassification.progression),
    "Weapon - Marksman rifle": ItemData(51623129, ItemClassification.progression),
    "Weapon - Stench Gun": ItemData(51623130, ItemClassification.progression),
    "Weapon - Makeshift rifle": ItemData(51623131, ItemClassification.progression),
    "Weapon - Rectangle Gun": ItemData(51623132, ItemClassification.progression),
    "Weapon - Trench Sweeper": ItemData(51623133, ItemClassification.progression),
    "Weapon - Vitya": ItemData(51623134, ItemClassification.progression)
}

filler_items = { # placeholder names
    "Mini ammo": ItemData(51623200, ItemClassification.filler), # 50
    "Normal ammo": ItemData(51623201, ItemClassification.filler), # 30
    "Heavy ammo": ItemData(51623202, ItemClassification.filler), # 10
    "Dynamite ammo": ItemData(51623203, ItemClassification.filler), # 3
    "Extra Swap Charge": ItemData(51623204, ItemClassification.filler) # caps out at Progressive Swap Charge maximum
}

trap_items = {
    "K/O Trap": ItemData(51623250, ItemClassification.trap), # set health of current character to 1. K/O's immediately, out for a short time
    "Butterfingers Trap": ItemData(51623251, ItemClassification.trap), # drop currently held weapon
    "Abomination Trap": ItemData(51623252, ItemClassification.trap), # become the abomination (might not be possible due to technical limits)
    "Tiny Trap": ItemData(51623253, ItemClassification.trap) # shrinks the player and cuts their health and stamina to 1/3rd
}

junk_weights = {
    "Mini ammo": 10,
    "Normal ammo": 7,
    "Heavy ammo": 4,
    "Dynamite ammo": 2,
    "Extra Swap Charge": 1
}

item_table = {
    **levels,
    **sawians,
    **abilities,
    **weapons,
    **filler_items,
    **trap_items
}