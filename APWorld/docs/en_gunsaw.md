# Gunsaw

## Where is the options page?

The [player options page for this game](Gunsaw/player-options) contains all the options you need to configure and export a
config file.

## What does randomization do to this game?

You start with only a single mission and playable Sawian, with others being unlocked through the Multiworld. If enabled in the YAML, you also start with no weapons beside what your starting Sawian starts with.

## Which items can be in another player's world?

- **Level Unlocks** (aka Missions): A level cannot be selected on the main menu without its access item.
- **Sawians**: The player starts with only one Sawian species available to play. If a Sawian is locked, it cannot be swapped to after death. Abomination is excluded from this, but Albino is not (it counts as Experiment).
- **Weapons**: Gives the player the ability to pick up the weapon specified in the item name. Toggleable in YAML.
- **Swap Charges**: The player starts without being able to swap after death. Each `Progressive Swap Charge` item allows for one extra maximum swap per level, max of three. There is also a filler `Extra Swap Charge` which gives an extra swap for the current level regardless of the cap.
- **Telekinesis** (aka Levitation): Objects cannot be levitated without this item.
- **Slowmode**: The Slowmode ability cannot be used without this item. Does not affect the Slowmode tutorial door in Basic Training.
- **Ammo**: Filler item. Gives the ammo type in the item name.

## When the player receives an item, what happens?

A notification is shown in the bottom left corner displaying the item received. If the item directly affects gameplay (ex: `Extra Swap Charge`, ammo filler) it will apply immediately.

## In-game text client

When the game is paused or on the main menu, a text client is present on the middle left of the screen. Players can send messages, use `!` commands, and read sent/received items from the client.

**Note**: Sending messages with Enter/Return currently does not work. The player must manually click the `Send` button beside the text input area.
