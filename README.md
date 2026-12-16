### Gunsaw Archipelago

This mod is made for the latest public demo of Gunsaw, which can be downloaded from the game's [Itch.io page](https://orsonik.itch.io/gunsaw-demo).

# **Installing The Mod**
1. Download BepInEx v5.4.23.6 from its [Github Page](https://github.com/BepInEx/BepInEx/releases/tag/v5.4.23.6)
2. Extract the zip folder into the game's directory
    - If done correctly, a BepInEx folder should appear
3. Launch Gunsaw once to configure BepInEx
    - If done correctly, a Plugins folder should appear in the BepInEx folder
4. Download and install the client mod by extracting the GunsawAPClientModx.x.x.zip folder into the newly created Plugins folder
	- If done correctly, a GunsawAP folder should appear (not GunsawAPClientModx.x.x)

# **Creating Your .yaml Settings**
There are two ways to edit your .yaml file, and what you pick comes down to convenience.
### **Through Archipelago**
1. Download [Archipelago 0.6.8](https://github.com/ArchipelagoMW/Archipelago/releases/tag/0.6.8) or newer
2. Download the APWorld and place it into the custom_worlds folder of your Archipelago install, restarting the launcher if it was open
     - If you don't know where this is, the Archipelago Launcher comes with a `Browse Files` option
     - Fresh installs of Archipelago also create a desktop shortcut to the Archipelago folder
3. In the Archipelago Launcher, open the `Options Creator`, and select `Gunsaw` on the left side
4. Fill out your desired options. You can hover over the option names for descriptions on what each of them does
5. Once finished, select `Export` in the top right corner. Send that file to the world host, or check the [Archipelago Website](https://archipelago.gg/tutorial/Archipelago/setup_en#hosting-an-archipelago-server) for instructions on how to host yourself

### **Through a Text Editor**
This method is more hands-on, but you don't have to download anything more than the .yaml itself
1. Download the .yaml file from the latest release
2. Open it in the text editor of your choice
3. Fill out your desired settings. The text after the `#` beneath each option describes what it does
4. Once finished, save the file and send it to the world host. You need the Archipelago Launcher to host yourself. Check the [Archipelago Website](https://archipelago.gg/tutorial/Archipelago/setup_en) for more information

# **Connecting To The Multiworld**
1. Get the world's connection information. If you are hosting on archipelago.gg, this is directly above the playerlist, in the format of `/connect archipelago.gg:xxxxx`
2. Open Gunsaw. An Archipelago GUI should show up on the right side
3. Enter the connection info as shown:
      - The top textbox is the server IP, which is that `archipelago.gg:xxxxx` on the connection page. If the server is hosted on your own PC, this is `localhost`
      - The middle textbox is your slot name. This is the name inside your .yaml file
      - The bottom textbox is the server's password
4. Upon connecting, the game's console (assigned to ~ on QWERTY keyboards) can be used as a text client. See the section below for more info
5. If anything goes wrong while playing, please let me know. You can contact me...
	- In the Archipelago Discord in the Gunsaw thread in #custom-games
	- In the Target Planet Discord in the Gunsaw Multiworld Randomizer thread in #art
    - In the Casualties Unknown Modding Community Discord in the Gunsaw Multiworld Randomizer thread in #public-creations
