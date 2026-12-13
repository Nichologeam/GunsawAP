from typing import TYPE_CHECKING
from rule_builder.rules import CanReachLocation, CanReachRegion, Has, HasAny, OptionFilter

if TYPE_CHECKING:
    from . import GunsawWorld

def set_rules(world: "GunsawWorld"):
    options = world.options
    
    world.set_completion_rule(CanReachRegion("Acid Plants"))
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