from BaseClasses import Region
from .Types import GunsawLocation
from .Locations import location_table, is_valid_location
from typing import TYPE_CHECKING
from rule_builder.rules import Has, HasAny, HasAnyCount, HasAll, True_, OptionFilter, CanReachRegion

if TYPE_CHECKING:
    from . import GunsawWorld

def create_regions(world: "GunsawWorld"):
    menu = create_region(world, "Menu")
    world.set_rule(menu, True_())
    if "Basic Training" not in world.options.RemovedLevels.value: # BT
        basictraining = create_region_and_connect(world, "Basic Training", "Menu -> Basic Training", menu)
        world.set_rule(next(e for e in menu.exits if e.name == "Menu -> Basic Training"), Has("Basic Training Unlock"))
        btOutside = create_region_and_connect(world, "BT Outside", "Basic Training -> BT Outside", basictraining)
        # Going rightward. Leftward will be down below
        btEntrance = create_region_and_connect(world, "BT Entrance", "BT Outside -> BT Entrance", btOutside)
        btFallDamage = create_region_and_connect(world, "BT Fall Damage Tutorial", "BT Entrance -> BT Fall Damage Tutorial", btEntrance)
        btMovement = create_region_and_connect(world, "BT Movement Tutorial", "BT Fall Damage Tutorial -> BT Movement Tutorial", btFallDamage)
        btCombat = create_region_and_connect(world, "BT Combat Tutorial", "BT Movement Tutorial -> BT Combat Tutorial", btMovement)
        # Continuing rightward. Upward exit will be down below
        btWeapons = create_region_and_connect(world, "BT Weapons Tutorial", "BT Combat Tutorial -> BT Weapons Tutorial", btCombat)
        btDeath = create_region_and_connect(world, "BT Death Tutorial", "BT Weapons Tutorial -> BT Death Tutorial", btWeapons)
        btSwap = create_region_and_connect(world, "BT Swap Tutorial", "BT Death Tutorial -> BT Swap Tutorial", btDeath)
        world.set_rule(next(e for e in btDeath.exits if e.name == "BT Death Tutorial -> BT Swap Tutorial"), Has("Progressive Swap Charge"))
        btSwimming = create_region_and_connect(world, "BT Swimming Tutorial", "BT Swap Tutorial -> BT Swimming Tutorial", btSwap)
        btLevitation = create_region_and_connect(world, "BT Telekinesis Tutorial", "BT Swimming Tutorial -> BT Telekinesis Tutorial", btSwimming)
        btLadder = create_region_and_connect(world, "BT Ladder", "BT Telekinesis Tutorial -> BT Ladder", btLevitation)
        world.set_rule(next(e for e in btLevitation.exits if e.name == "BT Telekinesis Tutorial -> BT Ladder"), Has("Telekinesis"))
        btWeaponTypes = create_region_and_connect(world, "BT Weapon Types Tutorial", "BT Ladder -> BT Weapon Types Tutorial", btLadder)
        btHealth = create_region_and_connect(world, "BT Health Tutorial", "BT Weapon Types Tutorial -> BT Health Tutorial", btWeaponTypes)
        btFocus = create_region_and_connect(world, "BT Focus Tutorial", "BT Health Tutorial -> BT Focus Tutorial", btHealth)
        btExit = create_region_and_connect(world, "BT Exit", "BT Focus Tutorial -> BT Exit", btFocus)
        # Upward exit of the Combat Tutorial
        btUpperRoof = create_region_and_connect(world, "BT Upper Roof", "BT Combat Tutorial -> BT Upper Roof", btCombat)
        world.set_rule(next(e for e in btCombat.exits if e.name == "BT Combat Tutorial -> BT Upper Roof"), Has("Telekinesis"))
        btLowerRoof = create_region_and_connect(world, "BT Lower Roof", "BT Upper Roof -> BT Lower Roof", btUpperRoof)
        btLowerRoof.connect(btOutside, "BT Lower Roof -> BT Outside")
        # Leftward at level start
        btParkour = create_region_and_connect(world, "BT Parkour", "BT Outside -> BT Parkour", btOutside)
        world.set_rule(next(e for e in btOutside.exits if e.name == "BT Outside -> BT Parkour"), HasAll("Progressive Swap Charge", "Sawian - Experiment"))
        btUnderwaterTunnel = create_region_and_connect(world, "BT Underwater Tunnel", "BT Parkour -> BT Underwater Tunnel", btParkour)
        btRavine = create_region_and_connect(world, "BT Ravine", "BT Underwater Tunnel -> BT Ravine", btUnderwaterTunnel)
        btBottomEntrance = create_region_and_connect(world, "BT Bottom Entrance", "BT Ravine -> BT Bottom Entrance", btRavine)
        btFirstRamp = create_region_and_connect(world, "BT First Ramp", "BT Bottom Entrance -> BT First Ramp", btBottomEntrance)
        btSaws = create_region_and_connect(world, "BT Saws", "BT First Ramp -> BT Saws", btFirstRamp)
        btOxygenless = create_region_and_connect(world, "BT Oxygenless Area", "BT Saws -> BT Oxygenless Area", btSaws)
        btSecondRamp = create_region_and_connect(world, "BT Second Ramp", "BT Oxygenless Area -> BT Second Ramp", btOxygenless)
        btFinalRamp = create_region_and_connect(world, "BT Final Ramp", "BT Second Ramp -> BT Final Ramp", btSecondRamp)
        btBottomExitPlatform = create_region_and_connect(world, "BT Bottom Exit Platform", "BT Final Ramp -> BT Bottom Exit Platform", btFinalRamp)
        btVents = create_region_and_connect(world, "BT Vents", "BT Bottom Exit Platform -> BT Vents", btBottomExitPlatform)
        btVents.connect(btSwap, "BT Vents -> BT Swap Tutorial")
    if "Lock Break" not in world.options.RemovedLevels.value: # LB
        lockbreak = create_region_and_connect(world, "Lock Break", "Menu -> Lock Break", menu)
        world.set_rule(next(e for e in menu.exits if e.name == "Menu -> Lock Break"), Has("Lock Break Unlock"))
        lbEntrance = create_region_and_connect(world, "LB Entrance", "Lock Break -> LB Entrance", lockbreak)
        lbAirlock = create_region_and_connect(world, "LB Airlock", "LB Entrance -> LB Airlock", lbEntrance)
        lbCargoEle = create_region_and_connect(world, "LB Cargo Elevator", "LB Airlock -> LB Cargo Elevator", lbAirlock)
        lbCargoRm = create_region_and_connect(world, "LB Cargo Room", "LB Cargo Elevator -> LB Cargo Room", lbCargoEle)
        lbZigzag = create_region_and_connect(world, "LB Zigzag", "LB Cargo Room -> LB Zigzag", lbCargoRm)
        lbLockCEle = create_region_and_connect(world, "LB Lock C Elevator", "LB Zigzag -> LB Lock C Elevator", lbZigzag)
        lbLockC = create_region_and_connect(world, "LB Lock C", "LB Lock C Elevator -> LB Lock C", lbLockCEle)
        lbKick = create_region_and_connect(world, "LB Kick Tutorial", "LB Lock C Elevator -> LB Kick Tutorial", lbLockCEle)
        lbExit = create_region_and_connect(world, "LB Exit Corridor", "LB Kick Tutorial -> LB Exit Corridor", lbKick)
        world.set_rule(next(e for e in lbLockCEle.exits if e.name == "LB Lock C Elevator -> LB Lock C"), CanReachRegion("LB Exit Corridor") & Has("Telekinesis"))
    if "Box Check" not in world.options.RemovedLevels.value: # BC
        boxcheck = create_region_and_connect(world, "Box Check", "Menu -> Box Check", menu)
        world.set_rule(next(e for e in menu.exits if e.name == "Menu -> Box Check"), Has("Box Check Unlock"))
        bcEntrance = create_region_and_connect(world, "BC Entrance", "Box Check -> BC Entrance", boxcheck)
        bcUpperHall = create_region_and_connect(world, "BC Upper Hallway", "BC Entrance -> BC Upper Hallway", bcEntrance)
        bcZigzag = create_region_and_connect(world, "BC Zigzag", "BC Upper Hallway -> BC Zigzag", bcUpperHall)
        bcUpperPlatform = create_region_and_connect(world, "BC Upper Platform", "BC Zigzag -> BC Upper Platform", bcZigzag)
        world.set_rule(next(e for e in bcZigzag.exits if e.name == "BC Zigzag -> BC Upper Platform"), Has("Telekinesis"))
        bcDoorA = create_region_and_connect(world, "BC Door A", "BC Zigzag -> BC Door A", bcZigzag)
        bcExit = create_region_and_connect(world, "BC Exit Elevator", "BC Door A -> BC Exit Elevator", bcDoorA)
    if "Green Skies" not in world.options.RemovedLevels.value: # GS
        greenskies = create_region_and_connect(world, "Green Skies", "Menu -> Green Skies", menu)
        world.set_rule(next(e for e in menu.exits if e.name == "Menu -> Green Skies"), Has("Green Skies Unlock"))
        gsOutside = create_region_and_connect(world, "GS Outside", "Green Skies -> GS Outside", greenskies)
        gsFirstLow = create_region_and_connect(world, "GS First Outpost Lower", "GS Outside -> GS First Outpost Lower", gsOutside)
        gsFirstUp = create_region_and_connect(world, "GS First Outpost Upper", "GS First Outpost Lower -> GS First Outpost Upper", gsFirstLow)
        gsFirstRCorner = create_region_and_connect(world, "GS First Outpost Right Corner", "GS First Outpost Upper -> GS First Outpost Right Corner", gsFirstUp)
        gsFirstRoof = create_region_and_connect(world, "GS First Outpost Roof", "GS First Outpost Upper -> GS First Outpost Roof", gsFirstUp)
        gsOutside.connect(gsFirstRoof, "GS Outside -> GS First Outpost Roof")
        world.set_rule(next (e for e in gsOutside.exits if e.name == "GS Outside -> GS First Outpost Roof"), Has("Telekinesis"))
        gsEleToSecond = create_region_and_connect(world, "GS Elevator to Second Outpost", "GS First Outpost Roof -> GS Elevator to Second Outpost", gsFirstRoof)
        gsSecondLow = create_region_and_connect(world, "GS Second Outpost Lower", "GS Elevator to Second Outpost -> GS Second Outpost Lower", gsEleToSecond)
        gsSecondUp = create_region_and_connect(world, "GS Second Outpost Upper", "GS Second Outpost Lower -> GS Second Outpost Upper", gsSecondLow)
        gsToLake = create_region_and_connect(world, "GS Path to Lake", "GS Second Outpost Lower -> GS Path to Lake", gsSecondLow)
        gsLake = create_region_and_connect(world, "GS Lake", "GS Path to Lake -> GS Lake", gsToLake)
        gsThirdLeft = create_region_and_connect(world, "GS Third Outpost Leftside", "GS Lake -> GS Third Outpost Leftside", gsLake)
        gsThirdRight = create_region_and_connect(world, "GS Third Outpost Rightside", "GS Third Outpost Leftside -> GS Third Outpost Rightside", gsThirdLeft)
        gsExit = create_region_and_connect(world, "GS Exit", "GS Third Outpost Rightside -> GS Exit", gsThirdRight)
    if "Zigzag" not in world.options.RemovedLevels.value: # Z
        zigzag = create_region_and_connect(world, "Zigzag", "Menu -> Zigzag", menu)
        world.set_rule(next (e for e in menu.exits if e.name == "Menu -> Zigzag"), Has("Zigzag Unlock"))
        zOutside = create_region_and_connect(world, "Z Outside", "Zigzag -> Z Outside", zigzag)
        zEntrance = create_region_and_connect(world, "Z Entrance", "Z Outside -> Z Entrance", zOutside)
        zEntryEle = create_region_and_connect(world, "Z Entry Elevator", "Z Entrance -> Z Entry Elevator", zEntrance)
        zLSecond = create_region_and_connect(world, "Z Leftside Second Floor", "Z Entry Elevator -> Z Leftside Second Floor", zEntryEle)
        zLThird = create_region_and_connect(world, "Z Leftside Third Floor", "Z Leftside Second Floor -> Z Leftside Third Floor", zLSecond)
        zLFourth = create_region_and_connect(world, "Z Leftside Fourth Floor", "Z Leftside Third Floor -> Z Leftside Fourth Floor", zLThird)
        zLRoof = create_region_and_connect(world, "Z Leftside Roof", "Z Leftside Fourth Floor -> Z Leftside Roof", zLFourth)
        zCargo = create_region_and_connect(world, "Z Cargo Room", "Z Leftside Fourth Floor -> Z Cargo Room", zLFourth)
        world.set_rule(next(e for e in zLFourth.exits if e.name == "Z Leftside Fourth Floor -> Z Cargo Room"), CanReachRegion("Z Leftside Roof"))
        zRFourth = create_region_and_connect(world, "Z Rightside Fourth Floor", "Z Leftside Fourth Floor -> Z Rightside Fourth Floor", zLFourth)
        world.set_rule(next(e for e in zLFourth.exits if e.name == "Z Leftside Fourth Floor -> Z Rightside Fourth Floor"), CanReachRegion("Z Leftside Roof"))
        zRRoof = create_region_and_connect(world, "Z Rightside Roof", "Z Rightside Fourth Floor -> Z Rightside Roof", zOutside)
        zLRoof.connect(zRRoof, "Z Leftside Roof -> Z Rightside Roof")
        world.set_rule(next(e for e in zLRoof.exits if e.name == "Z Leftside Roof -> Z Rightside Roof"), Has("Telekinesis"))
        zRFourth.connect(zRRoof, "Z Rightside Fourth Floor -> Z Rightside Roof")
        world.set_rule(next(e for e in zRFourth.exits if e.name == "Z Rightside Fourth Floor -> Z Rightside Roof"), Has("Telekinesis"))
        zRThird = create_region_and_connect(world, "Z Rightside Third Floor", "Z Rightside Fourth Floor -> Z Rightside Third Floor", zRFourth)
        zRSecond = create_region_and_connect(world, "Z Rightside Second Floor", "Z Rightside Third Floor -> Z Rightside Second Floor", zRThird)
        zRFirst = create_region_and_connect(world, "Z Rightside First Floor", "Z Rightside Second Floor -> Z Rightside First Floor", zRSecond)
        zRaised = create_region_and_connect(world, "Z Raised Platform", "Z Rightside First Floor -> Z Raised Platform", zRFirst)
        world.set_rule(next(e for e in zRFirst.exits if e.name == "Z Rightside First Floor -> Z Raised Platform"), Has("Telekinesis"))
        zExit = create_region_and_connect(world, "Z Exit", "Z Rightside First Floor -> Z Exit", zRFirst)
    if "Downdrops" not in world.options.RemovedLevels.value: # DD
        downdrops = create_region_and_connect(world, "Downdrops", "Menu -> Downdrops", menu)
        world.set_rule(next(e for e in menu.exits if e.name == "Menu -> Downdrops"), Has("Downdrops Unlock"))
        ddEntrance = create_region_and_connect(world, "DD Entrance", "Downdrops -> DD Entrance", downdrops)
        ddTrapdoor = create_region_and_connect(world, "DD Trapdoor", "DD Entrance -> DD Trapdoor", ddEntrance)
        ddLockA = create_region_and_connect(world, "DD Lock A", "DD Trapdoor -> DD Lock A", ddTrapdoor)
        ddJunction = create_region_and_connect(world, "DD Junction", "DD Lock A -> DD Junction", ddLockA)
        ddCREATURES = create_region_and_connect(world, "DD CREATURES", "DD Junction -> DD CREATURES", ddJunction)
        ddGARBAGE = create_region_and_connect(world, "DD GARBAGE", "DD CREATURES -> DD GARBAGE", ddCREATURES)
        ddEleHall = create_region_and_connect(world, "DD Elevator Hallway", "DD CREATURES -> DD Elevator Hallway", ddCREATURES)
        ddLargeEle = create_region_and_connect(world, "DD Large Elevator", "DD Elevator Hallway -> DD Large Elevator", ddEleHall)
        ddTrapdoor = create_region_and_connect(world, "DD Exit", "DD Large Elevator -> DD Exit", ddLargeEle)
    if "Crush Forces" not in world.options.RemovedLevels.value: # CF
        crushforces = create_region_and_connect(world, "Crush Forces", "Menu -> Crush Forces", menu)
        world.set_rule(next(e for e in menu.exits if e.name == "Menu -> Crush Forces"), Has("Crush Forces Unlock"))
    if "Mount Basins" not in world.options.RemovedLevels.value: # MB
        mountbasins = create_region_and_connect(world, "Mount Basins", "Menu -> Mount Basins", menu)
        world.set_rule(next(e for e in menu.exits if e.name == "Menu -> Mount Basins"), Has("Mount Basins Unlock"))
    if "Blue Sewers" not in world.options.RemovedLevels.value: # BS
        bluesewers = create_region_and_connect(world, "Blue Sewers", "Menu -> Blue Sewers", menu)
        world.set_rule(next(e for e in menu.exits if e.name == "Menu -> Blue Sewers"), Has("Blue Sewers Unlock"))
    if "Weird Technology" not in world.options.RemovedLevels.value: # WT
        weirdtechnology = create_region_and_connect(world, "Weird Technology", "Menu -> Weird Technology", menu)
        world.set_rule(next(e for e in menu.exits if e.name == "Menu -> Weird Technology"), Has("Weird Technology Unlock"))
    if "Foggy Whites" not in world.options.RemovedLevels.value: # FW
        foggywhites = create_region_and_connect(world, "Foggy Whites", "Menu -> Foggy Whites", menu)
        world.set_rule(next(e for e in menu.exits if e.name == "Menu -> Foggy Whites"), Has("Foggy Whites Unlock"))
    if "Rooftops" not in world.options.RemovedLevels.value: # R
        rooftops = create_region_and_connect(world, "Rooftops", "Menu -> Rooftops", menu)
        world.set_rule(next(e for e in menu.exits if e.name == "Menu -> Rooftops"), Has("Rooftops Unlock"))
    if "Vanished Forts" not in world.options.RemovedLevels.value: # VF
        vanishedforts = create_region_and_connect(world, "Vanished Forts", "Menu -> Vanished Forts", menu)
        world.set_rule(next(e for e in menu.exits if e.name == "Menu -> Vanished Forts"), Has("Vanished Forts Unlock"))
    if "Acid Plants" not in world.options.RemovedLevels.value: # AP
        acidplants = create_region_and_connect(world, "Acid Plants", "Menu -> Acid Plants", menu)
        world.set_rule(next(e for e in menu.exits if e.name == "Menu -> Acid Plants"), Has("Acid Plants Unlock"))
    if "Trash Containment" not in world.options.RemovedLevels.value: # TC
        trashcontainment = create_region_and_connect(world, "Trash Containment", "Menu -> Trash Containment", menu)
        world.set_rule(next(e for e in menu.exits if e.name == "Menu -> Trash Containment"), Has("Trash Containment Unlock"))
    if "Belt Dropdown" not in world.options.RemovedLevels.value: # BD
        beltdropdown = create_region_and_connect(world, "Belt Dropdown", "Menu -> Belt Dropdown", menu)
        world.set_rule(next(e for e in menu.exits if e.name == "Menu -> Belt Dropdown"), Has("Belt Dropdown Unlock"))

def create_region(world: "GunsawWorld", name: str) -> Region:
    reg = Region(name, world.player, world.multiworld)

    for (key, data) in location_table.items():
        if data.region != name:
            continue

        if not is_valid_location(world, key):
            continue

        location = GunsawLocation(world.player, key, data.ap_code, reg)
        rule = True_()

        if key in ("Basic Training - C-Rank", "Basic Training - B-Rank", "Basic Training - A-Rank", "Basic Training - U-Rank", "Basic Training - X-Rank"):
            rule = CanReachRegion("BT Vents") # can reach and complete the underside

        world.set_rule(location, rule)
        reg.locations.append(location)

    world.multiworld.regions.append(reg)
    return reg

def create_region_and_connect(world: "GunsawWorld", name: str, entrancename: str, connected_region: Region) -> Region:
    reg: Region = create_region(world, name)
    connected_region.connect(reg, entrancename)
    return reg