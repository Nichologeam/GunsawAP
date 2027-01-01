# Gunsaw Archipelago

## Required Software

- A copy of the latest public demo of Gunsaw, which can be downloaded from the game's [Itch.io page](https://orsonik.itch.io/gunsaw-demo).
- The [latest client mod](https://github.com/Nichologeam/GunsawAP/releases) for GunsawAP

## Configuring your YAML file

### What is a YAML file and why do I need one?

Your YAML file contains a set of configuration options which provide the generator with information about how it should
generate your game. Each player of a multiworld will provide their own YAML file. This setup allows each player to enjoy
an experience customized for their taste, and different players in the same multiworld can all have different options.

### Where do I get a YAML file?

You can customize your options by visiting the [Gunsaw Options Page](/games/Gunsaw/player-options).

### Installing the mod
1. Download BepInEx v5.4.23.6 from its [Github Page](https://github.com/BepInEx/BepInEx/releases/tag/v5.4.23.6)
2. Extract the zip folder into the game's directory
    - If done correctly, a BepInEx folder should appear
3. Launch Gunsaw once to configure BepInEx
    - If done correctly, a Plugins folder should appear in the BepInEx folder
4. Download and install the client mod by extracting the GunsawAPClientModx.x.x.zip folder into the newly created Plugins folder
	- If done correctly, a GunsawAP folder should appear (not GunsawAPClientModx.x.x)

### Connect to an Archipelago Server

1. Get the world's connection information. If you are hosting on archipelago.gg, this is directly above the playerlist, in the format of `/connect archipelago.gg:xxxxx`
2. Open Gunsaw. An Archipelago GUI should show up on the right side
3. Enter the connection info as shown:
      - The top textbox is the server IP, which is that `archipelago.gg:xxxxx` on the connection page. If the server is hosted on your own PC, this is `localhost`
      - The middle textbox is your slot name. This is the name inside your .yaml file
      - The bottom textbox is the server's password
4. If anything goes wrong while playing, please let me know. You can contact me...
	- In the Archipelago Discord in the Gunsaw thread in #custom-games
	- In the Target Planet Discord in the Gunsaw Multiworld Randomizer thread in #art
    - In the Casualties Unknown Modding Community Discord in the Gunsaw Multiworld Randomizer thread in #public-creations
