# ModTether

A mod manager for Fallout 4. Version 1.0 alpha, done by Adrian Tether, 2026.

- Installs, updates and uninstalls mods, and puts back anything they replaced
- Shows what a mod is missing before you start the game
- Modpacks with an install order, versions, and export and import
- **Tinker** changes the game's settings, and suggests the best ones for your PC
- **Rigs** switches between sets of settings, each with its own modpack if you like

It is an unofficial, fan-made tool, not connected with Bethesda or Nexus Mods. What is planned next is in `Roadmap.docx`.

## Running it

ModTether runs from its own folder. Unzip it somewhere other than Program Files and run `ModTether.exe`. The .NET libraries it needs are in the folder. It also needs 7-Zip (7-zip.org) installed, to unpack mods.

1. Choose **Settings > Mod folder** and pick where your downloaded mods are.
2. Steam and 7-Zip are found automatically. If not, set them in the same menu.

The **Workbench** menu has the tools, Tinker and Rigs.

## Building it

Windows Forms, .NET 9, no NuGet packages. Open `ModTether.sln` in Visual Studio 2022 or later and press F5.

To make the version for players, double-click `Make release.bat`. It needs the internet the first time, to fetch the .NET libraries. It makes:

- `Release\ModTether`, a folder that runs on any 64-bit Windows 10 or 11 PC
- `Release\ModTether.zip`, the same thing zipped, for the Releases page on GitHub

In Visual Studio, **Build > Publish** with the Folder profile makes the first of those. Don't run ModTether from the `Release` folder before sharing it, as your own `appsettings.json` would end up in there. `Make release.bat` starts with a clean folder each time.

To move to a newer .NET, change `net9.0-windows` in `ModTether.csproj` to, for example, `net10.0-windows`. Visual Studio needs that version of the .NET SDK.

## Where things are kept

In the Fallout 4 folder, under `FO4ModManager`:

| Folder | Holds |
|---|---|
| `Mods` | One `.json` file per mod: its details, every file it installed, and a log |
| `Modpacks` | One `.json` file per modpack: its name, version, description, mods and history |
| `Backups` | Files that a mod replaced, put back when you uninstall it |
| `Removed` | Files from uninstalled mods that had no archive |
| `Temp` | Where mods are unpacked before installing; emptied afterwards |

The app was called Fallout 4 Mod Manager to begin with, and these folders keep that name so that everyone's records and backups still work.

Don't delete `Mods` or `Backups` while mods are installed. Without them the app can't put the original files back.

The app's own settings are in `appsettings.json`, in the same folder as `ModTether.exe`: your folders, theme, categories, and the window's size and place. When you run it from Visual Studio, that folder is `bin\Debug\net9.0-windows`.

- Close the app before editing the file by hand, as it saves over the file. If the app can't read it, it keeps a copy as `appsettings.unreadable.json` and starts with fresh settings.
- Settings from earlier versions, in `%APPDATA%\Fallout4ModManager\settings.json`, are carried over the first time. That file is also used if Windows won't let the app write to its own folder, such as under Program Files.
- When you move the app to a new folder, or to a new version, take `appsettings.json` with you, and the `Themes` folder if you've imported any themes.

In your Documents folder:

| Folder | Holds |
|---|---|
| `Fallout 4 Modpacks` | Exported modpacks, unless you choose another folder |
| `Fallout 4 Setups` | Your rigs, one `.f4setup.json` file each |
| `My Games\Fallout4\FO4ModManager backups` | The game's ini files from before each save, an `Original` copy from before you first used Tinker or Rigs, and the history of changes |

## Themes

**Theme > Import theme** adds a `.theme.json` file from the theme designer to the menu and switches to it. The app keeps its own copy in the `Themes` folder next to `ModTether.exe`. Importing one with the same name again offers to replace it. **Theme > Remove** takes out the imported theme that is in use.

What the app takes from the file, where a style without its own colour uses the one in `Default`:

| In the app | In the file |
|---|---|
| Windows and text | `Form`: `backColor`, `foreColor` |
| Lists and boxes | `TextBox`: `backColor` |
| Behind a tab's page | `TabControl`: `backColor` |
| Buttons | `Button`: `backColor`, `foreColor`, `hoverBackColor`, `pressedBackColor` |
| Menu and status bars | `MenuStrip`: `backColor`, `foreColor`, `hoverBackColor` |
| The heading above a mod's details | `Form`: `headerBackColor`, `headerForeColor` |
| Column headings | `ListBox`: `headerBackColor` |
| Highlights, ticks and links | `Default`: `accentColor`, with `PrimaryButton`: `foreColor` for the text on it |
| Lines and faint text | `Default`: `borderColor`, `disabledForeColor` |

Fonts, sizes and rounded corners aren't used. The colours for installed, waiting and missing mods, and for warnings, come from the Light or Dark theme. Text that would be hard to read is made darker or lighter.

## Tinker: the game's settings

**Workbench > Tinker (game settings)**, or Ctrl+T, shows the settings in place of the mod's details. Choose it again to go back.

- It reads `Fallout4.ini`, `Fallout4Prefs.ini` and `Fallout4Custom.ini` from `Documents\My Games\Fallout4` of whoever is logged in to Windows.
- The card at the top shows what this PC has in it, with pictures drawn by the app: green for NVIDIA, red for AMD and blue for Intel. A small window leaves the pictures out.
- Nothing is written until you press **Save**. Changed settings are marked until then. Each one goes in the file the game listens to for it, and nothing else in the file is touched.
- Every save makes a backup first, in `FO4ModManager backups` next to the ini files. **Undo last save** goes back a step at a time, up to 20 saves.
- **Best for this PC** suggests Low, Medium, High or Ultra from your graphics memory, RAM and the game's resolution. It leaves matters of taste alone, such as motion blur.
- **History** lists what changed at each save, and which settings you change the most. **Put this one back** gives a single setting the value it had before. A setting you've changed also has a note under it, with how often and what the last change was.
- Only changes you make by hand are counted. Rigs, quality sets and undo are in the list too, but don't add to the numbers. Changes made by the game or another program aren't seen.
- The history is in `history.json`, in the `FO4ModManager backups` folder. It holds the last 500 entries and never leaves your PC.
- **Saved setups** keeps named sets of settings in `Documents\Fallout 4 Setups`, which you can export and import. A setup holds the settings on Tinker's pages, not other lines you typed on the Text files page. Imported files are checked, and anything the app doesn't know is left out.
- **My original settings** is a full copy of the three files from before you first opened Tinker or Rigs.
- Close the game before saving, as it writes to the same files. If you use Vortex too, leave its `.base` and `.baked` files alone. It picks up changes to the ini files by itself.
- A mod can have an ini file of its own that overrides some settings. Tinker doesn't show those.

To add a setting to Tinker, add a line to `Core\GameSettings.cs`. The page makes the control for it.

## Rigs: switching between settings

**Workbench > Rigs (switch settings)**, or Ctrl+R, lists your saved setups as cards, with a picture of the PC each was made on. They are the same ones as on Tinker's Saved setups page.

- **Switch** changes the game's settings straight away, after making a backup. **Undo last change** goes back. The one in use has a coloured edge.
- A rig from another PC asks before changing the resolution.
- The **...** button updates, renames, exports or deletes a rig.
- To move a rig to another PC, export it here and import it there. If it has a modpack linked, export and import that too.
- **Link** ties a modpack to a rig. The card then shows it, and how many of its mods are installed.
- When you switch, the old rig's modpack is uninstalled and the new rig's is installed. Mods in both stay where they are, and mods that aren't in either are left alone. The app lists what will change and asks first, and you can choose to change only the settings.
- **Unlink** takes the modpack off the rig. If that rig is in use, its mods are uninstalled too, unless you choose to keep them.
- **Undo last change** only puts the settings back, not the mods.
- Saved games can have problems when a mod they were made with is gone, so keep separate saves for rigs with different modpacks.

## Missing requirements

A mod shows in red when something it needs isn't there: a warning sign if it is installed, a red arrow if it isn't installed yet. The app reads this from the mod's files:

- plugins (`.esp`, `.esm`, `.esl`) list the other plugins and DLC they need
- DLLs in `F4SE\Plugins` need F4SE, and often Address Library

It can't see requirements that are only written on the mod's Nexus page.

## Licence and credit

ModTether is free to use, change, share and build on, under the MIT licence in `LICENSE.txt`. All it asks is that you keep the copyright notice and licence, with Adrian Tether's name, in any copy or anything you make from the code.

A line in your own readme or About box, such as "Based on ModTether by Adrian Tether", with a link to https://github.com/adriantether/ModTether, would be very welcome too.

The fonts have their own licence, below.

## Fonts

Barlow (text) and Saira Stencil One (headings) are in the `Fonts` folder, and are free to use and share under the SIL Open Font License. Keep the two licence files with them.

## Code

- `Forms/MainForm` - the main window (`.Designer.cs` and code-behind)
- `Forms/AppIcon.cs` - the app's icon, `ModTether.ico`
- `Forms/AppFonts.cs` - loads the app's own fonts
- `Forms/Theme.cs` - the Scrapyard (default), Blue, Light and Dark colours
- `Core/ThemeFile.cs` - reads and checks a theme designer file, and keeps the imported ones
- `Forms/ThemeReader.cs` - turns one of those files into a theme
- `Forms/MainForm.Themes.cs` - importing and removing themes in the Theme menu
- `Forms/AboutForm` - the About window
- `Forms/ThemedMessage` - the message box; use `ThemedMessage.Show` in place of `MessageBox.Show`
- `Forms/StatusIcons.cs` - draws the icons in the mod list
- `Forms/MainForm.Modpacks.cs` - the main window's modpack code
- `Forms/MainForm.Launch.cs` - the two buttons that start the game
- `Core/SteamClient.cs` - checks that Steam is running and signed in
- `Core/PackFile.cs` - writes and checks exported modpacks
- `Forms/MainForm.Sharing.cs` - the import and export menus
- `Forms/MainForm.Organise.cs` - deleting downloads, and dragging mods between categories
- `Forms/CategoriesForm` and `Forms/CategoryCards.cs` - the categories window and the cards in it
- `Forms/ModpackForm` - asks for a modpack's name and description
- `Forms/InstallOptionsForm` - shown for mods that have their own installer menu
- `Core/ModEngine.cs` - unpack, install, uninstall, upgrade, find installed mods
- `Core/Requirements.cs` - what a mod needs, and what is missing
- `Core/ReadmeReader.cs` - finds a mod's readme and reads its description, author and version
- `Core/ArchiveLayout.cs` - works out where an archive's files belong
- `Core/CategoryList.cs` - the standard category list, and changing it
- `Forms/MainForm.Tinker.cs` - opens and closes the Workbench tools inside the main window
- `Forms/TinkerForm` - the game settings tool
- `Forms/TinkerForm.History.cs` and `Core/SettingsHistory.cs` - the History page, and the file behind it
- `Forms/SettingRows.cs` and `Forms/SettingSlider.cs` - a page of settings, and its sliders
- `Forms/RigsForm` and `Forms/RigCard.cs` - the list of rigs, and one card in it
- `Forms/MainForm.Rigs.cs` and `Core/PackChange.cs` - swap one modpack for another when the rig changes
- `Forms/PcCard.cs` and `Forms/PcPictures.cs` - the row of PC parts, and the drawings
- `Forms/ThemedCheckBox.cs`, `Forms/ThemedComboBox.cs` and `Forms/ThemedTabControl.cs` - controls in the theme's colours; use these in place of the standard ones
- `Core/GameSettings.cs` - every setting in Tinker, with its limits and the four quality sets
- `Core/GameConfig.cs` and `Core/IniFile.cs` - read, change and back up the game's ini files
- `Core/SettingsSetup.cs` - a rig's file, and checking one that is imported
- `Core/PcInfo.cs` - reads the graphics card, memory, processor and screen
- `Core/LooseFiles.cs` - Settings > Turn on loose files in the game
- `Core/AppSettings.cs` - the app's own settings
- `Core/ModNaming.cs` - the words used to guess a mod's category
