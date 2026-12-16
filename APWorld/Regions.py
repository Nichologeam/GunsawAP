from BaseClasses import Region
from .Types import GunsawLocation
from .Locations import location_table, is_valid_location
from typing import TYPE_CHECKING
from rule_builder.rules import Has, HasAny, HasAnyCount, HasAll, Or, True_, OptionFilter

if TYPE_CHECKING:
    from . import GunsawWorld

def create_regions(world: "GunsawWorld"):
    menu = create_region(world, "Menu")
    basictraining = create_region_and_connect(world, "Basic Training", "Menu -> Basic Training", menu)
    basictrainingunderside = create_region_and_connect(world, "Basic Training Underside", "Basic Training -> Basic Training Underside", basictraining)
    lockbreak = create_region_and_connect(world, "Lock Break", "Menu -> Lock Break", menu)
    boxcheck = create_region_and_connect(world, "Box Check", "Menu -> Box Check", menu)
    greenskies = create_region_and_connect(world, "Green Skies", "Menu -> Green Skies", menu)
    zigzag = create_region_and_connect(world, "Zigzag", "Menu -> Zigzag", menu)
    downdrops = create_region_and_connect(world, "Downdrops", "Menu -> Downdrops", menu)
    crushforces = create_region_and_connect(world, "Crush Forces", "Menu -> Crush Forces", menu)
    mountbasins = create_region_and_connect(world, "Mount Basins", "Menu -> Mount Basins", menu)
    bluesewers = create_region_and_connect(world, "Blue Sewers", "Menu -> Blue Sewers", menu)
    weirdtechnology = create_region_and_connect(world, "Weird Technology", "Menu -> Weird Technology", menu)
    foggywhites = create_region_and_connect(world, "Foggy Whites", "Menu -> Foggy Whites", menu)
    rooftops = create_region_and_connect(world, "Rooftops", "Menu -> Rooftops", menu)
    vanishedforts = create_region_and_connect(world, "Vanished Forts", "Menu -> Vanished Forts", menu)
    acidplants = create_region_and_connect(world, "Acid Plants", "Menu -> Acid Plants", menu)
    trashcontainment = create_region_and_connect(world, "Trash Containment", "Menu -> Trash Containment", menu)
    beltdropdown = create_region_and_connect(world, "Belt Dropdown", "Menu -> Belt Dropdown", menu)
    world.set_rule(menu, True_())

    entrance = next(e for e in menu.exits if e.name == "Menu -> Basic Training")
    world.set_rule(entrance, Has("Basic Training Unlock"))

    entrance = next(e for e in basictraining.exits if e.name == "Basic Training -> Basic Training Underside")
    world.set_rule(entrance, HasAll("Progressive Swap Charge", "Sawian - Experiment"))

    entrance = next(e for e in menu.exits if e.name == "Menu -> Lock Break")
    world.set_rule(entrance, Has("Lock Break Unlock"))

    entrance = next(e for e in menu.exits if e.name == "Menu -> Box Check")
    world.set_rule(entrance, Has("Box Check Unlock"))

    entrance = next(e for e in menu.exits if e.name == "Menu -> Green Skies")
    world.set_rule(entrance, Has("Green Skies Unlock"))

    entrance = next(e for e in menu.exits if e.name == "Menu -> Zigzag")
    world.set_rule(entrance, Has("Zigzag Unlock"))

    entrance = next(e for e in menu.exits if e.name == "Menu -> Downdrops")
    world.set_rule(entrance, Has("Downdrops Unlock"))

    entrance = next(e for e in menu.exits if e.name == "Menu -> Crush Forces")
    world.set_rule(entrance, Has("Crush Forces Unlock"))

    entrance = next(e for e in menu.exits if e.name == "Menu -> Mount Basins")
    world.set_rule(entrance, Has("Mount Basins Unlock"))

    entrance = next(e for e in menu.exits if e.name == "Menu -> Blue Sewers")
    world.set_rule(entrance, Has("Blue Sewers Unlock"))

    entrance = next(e for e in menu.exits if e.name == "Menu -> Weird Technology")
    world.set_rule(entrance, Has("Weird Technology Unlock"))

    entrance = next(e for e in menu.exits if e.name == "Menu -> Foggy Whites")
    world.set_rule(entrance, Has("Foggy Whites Unlock"))

    entrance = next(e for e in menu.exits if e.name == "Menu -> Rooftops")
    world.set_rule(entrance, Has("Rooftops Unlock"))

    entrance = next(e for e in menu.exits if e.name == "Menu -> Vanished Forts")
    world.set_rule(entrance, Has("Vanished Forts Unlock"))

    entrance = next(e for e in menu.exits if e.name == "Menu -> Acid Plants")
    world.set_rule(entrance, Has("Acid Plants Unlock"))

    entrance = next(e for e in menu.exits if e.name == "Menu -> Trash Containment")
    world.set_rule(entrance, Has("Trash Containment Unlock"))

    entrance = next(e for e in menu.exits if e.name == "Menu -> Belt Dropdown")
    world.set_rule(entrance, Has("Belt Dropdown Unlock"))

def create_region(world: "GunsawWorld", name: str) -> Region:
    reg = Region(name, world.player, world.multiworld)

    for (key, data) in location_table.items():
        if data.region != name:
            continue

        if not is_valid_location(world, key):
            continue

        location = GunsawLocation(world.player, key, data.ap_code, reg)
        rule = True_()

        if key in ("Basic Training - Focus Tutorial Experiment", "Basic Training - Health Tutorial Experiment", "Basic Training - Weapon Types Tutorial Experiment", "Basic Training - After Swimming Tutorial Experiment", "Basic Training - Completion", "Basic Training - D-Rank", "Basic Training - C-Rank", "Basic Training - B-Rank", "Basic Training - A-Rank", "Basic Training - U-Rank", "Basic Training - X-Rank"):
            rule = Has("Telekenesis")

        world.set_rule(location, rule)
        reg.locations.append(location)

    world.multiworld.regions.append(reg)
    return reg

def create_region_and_connect(world: "GunsawWorld", name: str, entrancename: str, connected_region: Region) -> Region:
    reg: Region = create_region(world, name)
    connected_region.connect(reg, entrancename)
    return reg