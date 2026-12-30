# ModTether

A mod manager for Fallout 4. Version 1.0 alpha, done by Adrian Tether, 2026.

- Installs, updates and uninstalls mods, and puts back anything they replaced
- Shows what a mod is missing before you start the game
- Modpacks with an install order, versions, and export and import
- **Tinker** changes the game's settings, and suggests the best ones for your PC
- **Rigs** switches between sets of settings, each with its own modpack if you like
- **Load order** shows the order the game loads plugins in, works out a better one, and leaves the last word to you
- **Flashback** is an album of your saved games, with the picture the game took of each. It tells you which mods a save is missing, and shows the pictures you took yourself too
- **Trading Post** looks through the mods on Nexus Mods, by when they were added
- **Downloads** gets mods from there, several at once, and shows how each one is going
- **Workshop** keeps the mods you're making, starts new ones from a copy of a mod you have, and finds and opens the modding tools (just begun)
- **Strongbox** backs up your game, saves and settings, and puts them back if something goes wrong
- Checks the mods you tick for updates on Nexus Mods, with as few requests as it can (being tested)
- Themes, including your own from the theme designer

It is an unofficial, fan-made tool, not connected with Bethesda or Nexus Mods. What is planned next is in `Roadmap.docx`.

**It is an alpha, and has only been tested on one PC so far.** Make a backup before you use it. Downloads are on the [Releases page](https://github.com/adriantether/ModTether/releases).

## What's new since 1.0 alpha

Not in a release yet:

- Strongbox, with regular backups, checksums, and a stop that undoes
- A load order page with its own sorter, locks and rules. Updating a mod now keeps its plugins' place in the order, and a button on the main window says when the order needs a look
- Flashback, an album of your saved games and pictures
- The Settings menu explains why mods' textures and models may not show, and turns them on
- The start of the Workshop, for making mods: projects, a shelf of tools, a look inside a project, `.ba2` archives included, and testing it in the game
- Clicking a mod or modpack in the list closes the open tool and shows it
- Letters with tails, such as g and y, are no longer cut off on the Workbench pages
- Signing in to Nexus Mods and checking the mods you tick for updates, with a count of the requests used and left, for testing. The app has to be registered with Nexus before this can be released

## Running it

ModTether runs from its own folder. Unzip it somewhere other than Program Files and run `ModTether.exe`. The .NET libraries it needs are in the folder. It also needs 7-Zip (7-zip.org) installed, to unpack mods.

1. Choose **Settings > Mod folder** and pick where your downloaded mods are.
2. Steam and 7-Zip are found automatically. If not, set them in the same menu.
3. Choose **Settings > Show mods' textures and models in the game**. Fallout 4 ignores most of those until you do, so a mod can be installed perfectly and still not show. You only need to do it once, and it has a tick when it's on.
4. Make a backup when it offers to, or later with **Workbench > Strongbox**.

The **Workbench** menu has the tools: Tinker, Rigs, Load order, Strongbox, Flashback and Workshop.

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

In `%LOCALAPPDATA%\ModTether`, which every copy of the app on this PC shares:

| File | Holds |
|---|---|
| `strongbox-log.json` | The ID and fingerprint of each backup, to compare with before a restore |
| `Load orders` | The game's plugin list from before each of the last 20 saves on the Load order page, your rules and locks in `choices.json`, and the plugins you've seen in `checked.json` |
| `Workshop\workshop.json` | Where your modding tools are, if you pointed them out, where your projects are kept, and the author name you used last |
| `nexus-requests.txt` | How many requests were sent to Nexus in each minute of the last day |
| `nexus-key.bin` | Your Nexus Mods key, encrypted, if you asked it to remember you |

Backups go in a folder you choose, such as `D:\ModTether backups`.

In your Documents folder:

| Folder | Holds |
|---|---|
| `Fallout 4 Modpacks` | Exported modpacks, unless you choose another folder |
| `Fallout 4 Projects` | The mods you're making, one folder each, unless you choose another place |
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

**Workbench > Tinker (game settings)**, or Ctrl+T, shows the settings in place of the mod's details. Choose it again, or click a mod or modpack in the list, to go back.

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

## Load order

**Workbench > Load order (plugins)**, or Ctrl+L. Two different things decide which mod wins:

- **Files**: when two mods have the same file, the one installed last wins. A mod's **Conflicts** tab shows which. This page doesn't change that.
- **Plugins** (`.esp`, `.esm` and `.esl`): the game loads them from the top of this page down. When two change the same thing, the lower one wins.

Only two rules are always right, so those are the only ones the app applies without asking:

1. Masters come before ordinary plugins. The game does this whatever its list says, so an ordinary plugin can't be moved above one.
2. A plugin comes after everything it is built on, which is written in the plugin's own file.

**Sort** works out a better order, and lists what it would move and why before it moves anything. It doesn't use LOOT or its rules. A weaker reason gives way to a stronger one, and with no reason to move, a plugin stays where it is in relation to the others:

| Strongest first | Where it comes from |
|---|---|
| What a plugin needs | The list of masters in the plugin's own file |
| Your rules | **Rules...** on the page: this one always comes after that one |
| Your locks | **Lock** on the page: the plugin keeps its number, unless something it needs has to go above it |
| What plugins change | Two that change the same things: the one that changes less goes later, so that it isn't hidden by the bigger one |
| What kind of mod it is | Its category. Bug fixes, utilities, modders' resources and textures go early, and patches late |

You can untick the last two in the Sort window. The last one is only a guess, so check it. Sort can't know everything: if a mod's own page says where it goes, follow that and add a rule or a lock.

After a sort, selecting a plugin also shows which others change the same things. That compares what is in the plugins, not the textures and other files in `.ba2` archives.

- The last word is yours: drag plugins, use the buttons, or press Alt+Up and Alt+Down. The box, or the space bar, switches a plugin off without uninstalling it. A mod's own page often says where it should go.
- Nothing is written until you press **Save**, which keeps the old order first. **Undo last save** goes back, up to 20 saves.
- Plugins with a problem are red: in the wrong place, or needing one that is missing or switched off. Select one to see what it needs, and what needs it.
- When new plugins come, **Check load order** shows on the main window until you save the order or press **Mark as checked**. That includes ones added by hand or by another program. It turns red if a plugin is in the wrong place.
- Installing a mod puts its plugins in a place that works. Updating keeps the place you gave them, and leaves switched off what you had switched off.
- The game's own plugins and Creation Club content aren't listed, as the game places those itself.
- Vortex writes the same list, and can replace your order when it deploys. Use one of the two to sort.

### Changing the load order code

Everything is in `Core/LoadOrder`, and uses nothing else from the app. The rest of the app only sees two interfaces, and gets both from `LoadOrderFactory`:

- `ILoadOrder`, for the page. Any error comes out as a `LoadOrderException`, through `LoadOrderGuard`.
- `IPluginPlacer`, for `ModEngine` to place a mod's plugins as it installs it. `ModEngine` works without one, and a problem in there never stops an install.

It asks the app for one thing, an `IPluginFile` to read and write the game's list with. `PluginList` does that.

| To change | Edit |
|---|---|
| Which sorter is used | `LoadOrderFactory.cs`: return your own `ILoadOrder` |
| How Sort decides, and the reasons it gives | `OrderPlanner.cs` |
| Which categories go early or late | `PluginKinds.cs` |
| Reading what a plugin changes | `PluginContents.cs`, and its masters and type in `PluginReader.cs` |
| Your rules, locks and options | `SortChoices.cs` |
| What counts as a problem | `PluginSorter.cs` |
| Where newly installed plugins go | `PluginPlacer.cs` |
| Saving, undo, and which plugins are new | `LoadOrderEngine.cs` |
| What the page knows about each plugin | `LoadOrderModels.cs` |
| When the button on the main window shows | `MainForm.LoadOrder.cs`, in `Forms` |

## Flashback: saved games and pictures

**Workbench > Flashback (saved games and pictures)**, or Ctrl+G. The switch at the top goes between your saved games and the pictures you took while playing.

### Saved games

Your saves as photos in an album, the newest first, with a heading for each day.

- Each photo is the picture the game took when it saved. Under it are the place, time, character, level and how long you had played.
- Red words mean that the save was made with plugins that aren't installed, or are switched off. What came from those is gone if you load it.
- Click a photo, or choose one with the arrow keys and press Enter, for a closer look. There you can see every plugin the save was made with, go to the save before or after it, and keep the picture as a file.
- **Delete** asks first, and puts the save in the Recycle Bin, together with the `.f4se` file that F4SE keeps beside it.
- If there are saves in other folders, such as the ones that Vortex keeps for its profiles, a list at the top lets you look at those too. The game doesn't see them. **Copy to the game** copies all the saves shown, or just one from its own window, to the folder the game uses. The ones you copy stay where they are, and no save in the game is replaced.
- Apart from deleting and copying, it only reads your saves. It never changes one.

### Pictures

- **Pictures** shows the ones you took with Print Screen, which the game puts in its own folder, and with F12 in Steam. It also looks for Fallout 4 pictures in your Videos folder, where the Windows Game Bar puts them.
- Click one to see it large. You can go to the one before or after it, copy it to paste somewhere else, or delete it to the Recycle Bin.
- If Print Screen opens a Windows tool in place of taking a picture, look in Windows Settings > Accessibility > Keyboard, and turn off the Print screen key there.

### Changing the Flashback code

Everything that reads saves is in `Core/SavedGames`, and uses nothing else from the app. The rest of the app only sees `ISavedGames`, and gets it from `SavedGamesFactory`. Any error comes out as a `SavedGamesException`, through `SavedGamesGuard`.

| To change | Edit |
|---|---|
| How saves are read, or where deleted ones go | `SavedGamesFactory.cs` |
| What is read from a save file | `SaveReader.cs` |
| Which folders are looked in, deleting and copying | `SavedGamesEngine.cs` |
| Where pictures are looked for | `ScreenshotFinder.cs`, in `Core/Screenshots`. That is a part of its own too, behind `IScreenshots`, `ScreenshotsFactory` and `ScreenshotsGuard` |
| How the album looks | `PhotoAlbum.cs`, in `Forms` |
| The film headers | `FilmStrip.cs`, in `Forms`. They look the same in every theme, and the rest of the page follows the theme |
| The words on a photo | `SavePhoto.cs` and `ScreenshotPhoto.cs`, in `Forms`. Both are a `Photo`, which is all that the album knows |
| How it knows which plugins are missing | `MainForm.Flashback.cs`, in `Forms` |

## Workshop: making mods

**Workbench > Workshop (make mods)**, or Ctrl+K. It's in progress. So far it has projects, looking inside them, easy edits to weapons and armour, testing them in the game, packing them up, and the tools.

### Help on every page

- The line at the bottom of each page says what to do next. Point at a button to see what it does, and why if it's greyed out.
- **How it works** explains making mods in plain words: the steps for a first mod, which file to change, saving a texture, what to try if you can't see your change, what the words mean, and sharing.
- Files have their kind in plain words. A texture says whether it's the colour, the bumps, the shine or the glow. Click one to see what it is.

### My projects

- **New project** starts from nothing, or from a copy of a mod you have. If that mod has options, you choose them as you would when installing it. The mod and the game stay as they are.
- A copy comes from the mod's download. If that is gone, the files come from the game, and you're told about any that another mod has replaced.
- Each project has a folder of its own in `Documents\Fallout 4 Projects`. **Where they're kept** changes that for the list and for new projects, and doesn't move the ones you have. It can't be inside the game's folder.
- A project started from a mod keeps that mod's name, author and page. Changing a mod for yourself is normally fine. Ask its author before you share it.

| In a project's folder | Holds |
|---|---|
| `Mod files` | What goes in the mod, laid out as in the game folder, so textures go in `Mod files\Data\Textures` |
| `Working files` | Anything that isn't part of the mod, such as Blender or GIMP files |
| `Older versions` | What was there before changes came back from the game, by date and time |
| `project.json` | The name, version, author and description, and the mod it started from |
| `test.json` | Only there while the project is in the game: what was put in, and what was there before |

**Delete** sends a project's whole folder to the Recycle Bin, after asking. It has to be out of the game first. Mods you packed from it stay in your mod folder. It warns you about saved games too: one that you made with the mod in it can crash the game without it, or lose things. Use a save from before, or keep a packed copy of the mod installed.

### Looking inside a project

Double-click a project, or press **Look inside**.

- Lists every file with its kind and size, and also the files inside the mod's `.ba2` archives. Pick a kind, or type part of a name to find one.
- **Open** uses the right tool: textures in Paint.NET or GIMP, models in NifSkope, materials in Material Editor, and scripts and text in Notepad. It never opens programs or anything else that runs by itself.
- A line above the list says what the end of a texture's name means. The ones to paint end in `_d`, and are green in the list. It's the same in **Add from the game**.
- **Live view** shows a texture on the item that it belongs to, in 3D, and again each time you save it in a paint program. See below.
- A file in an archive has to come out before you can change it. **Take out of archive** puts a copy in the project, and the game uses that in place of the one in the archive. The archive isn't changed, and a copy that is there already is never replaced.
- FO4Edit and the Creation Kit only work on plugins that are in the game's own folder. Put the project in the game first, and then plugins open in FO4Edit.
- The list notices changes when you come back from another program.

### Live view: a texture in 3D while you paint it

In **Look inside**, click a colour texture and press **Live view**. Then press **Open in Paint.NET**, change something, and save it there. The window shows the new version a moment later, flat and on the item.

- It finds the items that use the texture by itself, also if it's only on one with some paint or upgrade. If there are more, choose another in the list.
- Turn the item by holding the mouse button down. The wheel zooms. **Keep this window on top** keeps it in front of the paint program.
- It says how to save the texture so that it stays as it was, and tells you if it was saved in a way that the game won't like, such as without mip maps or in another size.
- **Put the old one back** puts it back to how it was when you opened the window.
- It shows colours only. Bumps, shine, glow and see-through badges have to be looked at in the game.

| To change | Edit |
|---|---|
| How textures are read and looked up | `LiveTexturesFactory.cs`: return your own `ILiveTextures` |
| Reading a texture in any format | `DdsFile.cs`, and `Bc7Block.cs` for BC7 |
| Finding the items that a texture is on | `ModelFinder.cs` |
| What it says about how a texture was saved | `LiveTexturesEngine.cs` |
| The window | `LiveTextureForm`, in `Forms` |

All of it is in `Core/LiveTextures`, and it never changes a file. `Core/Looks` draws the item. `MainForm.LiveTextures.cs` lends both of them the game's files, with those of the project in place of them.

### Tools

- Lists tools that people use to make Fallout 4 mods, with what each is for, and looks for them in the usual places. **Get it** opens a tool's own page. ModTether doesn't download or install them.
- If you have a tool somewhere else, press **I have it here** and choose it, or **Search a folder** to look for all the missing ones at once.
- If you have Creation Kit Platform Extended, the Creation Kit opens through it, as newer versions need that.
- A notice shows if your Creation Kit and your game are from different sides of the 2024 update, as their files may not go together.

### Starting from the game's own files

- **Add from the game**, at the bottom of **Look inside**, lists what's in the archives of Fallout 4 and its add-ons. Type part of a name, such as `10mm pistol`, pick a kind, and press **Copy to the project**.
- If a copy keeps its name and folder, your version replaces the game's everywhere it's used.
- It only reads the game's archives, and never replaces a file that the project has already. Creation Club items aren't in the list.
- Share only what you've changed, and check the rules of the site you share it on, above all for files from the add-ons.

To take this part out of ModTether, delete `GameLibrary.cs` and `GameFilesForm`, its two methods in `IWorkshop`, `WorkshopGuard` and `WorkshopEngine`, its entries in `ModTether.csproj`, and `btnFromGame` in `ProjectFilesForm`.

### What's greyed out, and why

- Every page for making mods has a line above the help at the bottom that says which buttons are greyed out, and what to do about it. The words are in each page's `WhyOff`, and `HelpLine.cs` shows them.

### Easy edits: changing weapons and armour, and making your own

- **Easy edits** changes a weapon's name, damage, value and weight in plain boxes. You don't need FO4Edit for it.
- For armour and clothing it changes the name, value and weight, and the protection against damage, energy and radiation. Something without energy or radiation protection can be given it. How much power armour can take before it breaks stays as it is.
- **Make my own version** adds a new weapon or piece of armour that is a copy of one in the game, with your own name, numbers and colour. It's all on one page: the type, what to start from, the name, the numbers and the colour. The original stays as it is, and enemies only get yours if you choose that. It takes the same ammo and parts.
- **Paint it piece by piece, in 3D.** Yours is on the page in 3D, with the original beside it. Turn it around, pick a colour, and click a piece, such as a grip, a hose or a boot. Each can have a colour of its own, or press **Paint all of it**. The folds, scratches and dirt stay.
- **Just this patch** is for what is only painted on, such as a pocket, and isn't a piece of the model. It paints the spot of the same colour that you click.
- **2D options** shows the flat textures, with a main colour and a second one for belts, trim and other smaller bits. ModTether finds those by their colour on the original. On bare metal, such as power armour, the only other colour is rust, so there it comes out in blotches.
- Trim that shines gold or bronze by itself, as on a vault suit, gets a plain shine if you paint it, or the gold would show through.
- It asks before you lose any painting.
- For power armour, tick **Change its colour** first.
- **Weapons work the same.** You see one put together from the parts it has when it's new. The paint is a part of its own, in the slot that the game has for weapon paint, so it stays on when you fit another barrel or scope. Parts with textures of their own come in their normal colours.
- The recoloured textures are copies in the project, in `textures\ModTether` and `materials\ModTether`. Deleting your version deletes those too. They're as large as the game's own, so with the high resolution pack each can be 10 to 20 MB.
- To get your own in the game, make it at a chemistry station, under Utility, or use the console. It's only there while the mod is: take the mod out, and it disappears from saved games.
- **Enemies and loot** lets others have it too. Click one of your own, pick rarely (1 in 10), sometimes (1 in 4) or often (1 in 2), and press **Save this change**. **Explain**, beside it, opens a page with all there is to know. It then turns up wherever the original does: on enemies, in shops and in loot, from the same level. Places you've been to already stay as they are until they start afresh.
- The game has no setting for that on an item. It has lists that it picks from, so ModTether puts yours in the lists that the original is in. What's only for one character or one quest isn't touched, so something like the Deliverer can't have it, and the page says so.
- Only one mod can decide what's in a list, and that's the last one in the load order. Lists that another mod or add-on changed are left alone, unless the project is for that one. If yours never turns up, another mod may have the same list.
- The changes go in a small plugin in the project, with only the weapons you changed in it. The game's files and other people's mods are only read, never changed.
- It starts from the version of a weapon that your game uses now, so what other mods did to it is kept. If that comes from a mod or an add-on, your mod needs that too, and the page says so.
- Lasers, plasma and some others have a second sort of damage, such as energy, with a box of its own.
- The numbers are for the plain weapon. Perks, attachments and legendary effects go on top, and the game may add words to the name.
- The parts on a gun add a percentage to its weight and value. A 10mm with a weight of 3 shows as 3.5 in the game, and with a weight of 1 as 1.1.
- **Grenades, mines and launchers** have three more boxes, for the explosion: its damage, how close you get all of it, and how far it reaches, in metres. The first damage box is only for being hit by the thing itself.
- Some explosions are shared, such as the one of the Nuka Grenade and the Nuke Mine, or of the Missile Launcher and the turrets that fire missiles. Changing the original changes it for all of them, and the page says which. Your own version always gets an explosion of its own.
- Some upgrades make a weapon fire something else, such as the MIRV Launcher on a Fat Man. The page says so, as your numbers don't count with one of those fitted.
- Fire, cold, radiation and other effects of an explosion stay as they are. One that only has those, such as a Pulse Grenade, has no boxes for it.
- **One project, one add-on.** A project can have things from the main game and from one add-on or mod, so nobody needs an add-on that they don't have. The first thing you use from an add-on decides which one it's for. The page says so, and shows what belongs in another project in grey. **Made for**, in the list of projects, says which one each is for.
- The plugin is a light one (ESPFE), so it doesn't use up one of the 254 places for full plugins.

### Creatures: changing their numbers and colours, and making your own

- Click a project and press **Creatures**. It lists the creatures that are in the game already, from Radroaches to Deathclaws, robots and turrets, with their level, health, damage and protection.
- Type over the boxes and press **Save this change**. That goes for every one of these in the game. **Put it back as it was** takes it out again.
- **Change its colours** shows it in 3D. Pick a colour and press **Paint all of it**, or click a piece. Most creatures are one large piece, so tick **Just this patch** to paint only a part of one.
- **Make my own version** adds a new creature with your name and numbers, and later its own colours, and leaves the original alone. It isn't put in the world. To meet it, use the console: `help "My Deathclaw" 4 NPC_` shows its code, and `player.placeatme CODE 1` makes one appear. Save your game first.
- The numbers are the whole of it: a creature's own, plus what its kind has. The game adds a bit for the difficulty and the level.
- **Melee damage** is for claws, teeth and fists. What a creature shoots or spits is a weapon of its own, and stays as it is.
- Many creatures share their numbers, such as an ordinary one and its legendary version. The page says which others change along with it.
- Robots are put together from a lot of separate parts, so those can't be painted. Some others take their looks from another creature, and the page says which one to paint instead. The heads of feral ghouls and super mutants keep their own colour.
- People, companions and characters from quests aren't in the list.
- It goes in a small light plugin of its own, apart from the one for weapons and armour. The rule of one project for one add-on goes for both together. Far Harbor changes the ordinary Deathclaw, for one, so with that installed, a project that changes it is for Far Harbor.

### Testing it in the game

- **Put in the game** installs the project like any other mod, on top of the ones you have. It's in your mod list as **(testing)**. If it's a copy of a mod that is installed too, yours is the one the game uses.
- After changing files in the project, press **Update the test** to put the new ones in.
- **Take out of the game** uninstalls it, puts back whatever it replaced, and leaves the plugins switched on or off as they were. It asks first, as a save that you made with the mod in it can crash the game without it.
- Did you change something in the game's own folder, with FO4Edit or the Creation Kit? Both of those buttons notice, list what was changed or made since, and ask what belongs in the project. New files that you keep move to the project. What the project had before goes in `Older versions`.
- Other mods' files, and what the tools leave behind for themselves, aren't in that list. A new text file or picture is, but isn't ticked, as it's usually not part of the mod.
- The game has to be closed for all of this, and it's best to close FO4Edit and the Creation Kit too. Use a save you don't mind losing for your tests.

### Packing it up

- **Pack it up** makes one `.7z` file of the project in your mod folder, so it's in your mod list and installs like any other mod. It's also the file to share.
- It asks for the version, which becomes part of the file's name. Packing the same version again replaces the last one, but only once the new one is whole.
- A readme goes in beside the `Data` folder, with the name, version, author, description, and the mod it started from. To use your own, put a `Readme.txt` in the project's folder, beside `project.json`.
- Files that are only of use to you are left out, such as Paint.NET, GIMP and Blender ones, and backups.
- Is the project in the game, and did you change something there? Press **Update the test** first, so that it comes along.
- Before you share something, make sure it's yours to share. If it started as a copy of a mod, ask its author.

### Changing the recolouring code

Everything is in `Core/Looks`, and uses nothing else from the app. The rest of the app only sees `ILooks`, and gets it from `LooksFactory`. Any error comes out as a `LooksException`, through `LooksGuard`. The app lends it one thing, an `ILookSource` that reads the game's files. It knows nothing about plugins: `OwnWeaponForm` passes what it needs between this and Easy edits.

| To change | Edit |
|---|---|
| What does the recolouring | `LooksFactory.cs`: return your own `ILooks` |
| How a colour is worked out | `Dye.cs` |
| Telling a texture's two colours apart | `ColourSplit.cs` |
| Following the trail from a model to its textures, and what's left alone | `LooksEngine.cs` |
| Which bits of a model are one piece | `PieceMap.cs` |
| Putting something together that comes in several models, such as a gun | `PartFitter.cs`, with `Pose.cs` |
| Drawing it in 3D | `LookScene.cs`. It's a simple picture with one light, made without a graphics card |
| Turning it with the mouse, and painting by clicking | `PieceCanvas.cs`, in `Forms`. Both the page and the large window, `PiecesForm`, use it |
| The 2D options | `TexturesForm`, in `Forms` |
| Reading models, materials and textures | `ModelReader.cs`, `MaterialFile.cs` and `TextureFile.cs` |
| Where the game's files come from | `GameFileReader.cs`, in `Core/Workshop`, and `MainForm.EasyEdits.cs`, in `Forms` |
| The colours to choose from | `ColourRow.cs` and `OwnWeaponForm`, in `Forms` |

### Changing the Easy edits code

Everything is in `Core/EasyEdits`, and uses nothing else from the app. The rest of the app only sees `IEasyEdits`, and gets it from `EasyEditsFactory`. Any error comes out as an `EasyEditsException`, through `EasyEditsGuard`. The app lends it one thing, an `IGameSource` with where the plugins are and in what order.

| To change | Edit |
|---|---|
| Which editor is used | `EasyEditsFactory.cs`: return your own `IEasyEdits` |
| What can be changed about an item, and where that is in a plugin | `WeaponRecord.cs` and `ArmorRecord.cs`, with what they share in `ItemRecord.cs`. For another type of item, make another one like them |
| Where you make your own | `RecipeRecord.cs`. What it costs is in the item's own class |
| How armour gets its looks: its models, parts and materials | `Core/ArmourLooks`, from `ArmourLooksFactory` |
| How a weapon does | `Core/WeaponLooks`, from `WeaponLooksFactory` |
| Reading what those two have in common: templates, parts and lists of materials | `Core/ItemLooks`. Armour and weapons only meet there, behind `IItemLooks`. For another type of item, make another one of those, and add it to the list in `EasyEditsEngine.cs` |
| The drawings in the header of Make your own version | `BlueprintPictures.cs`, in `Forms` |
| Reading and changing explosions, and which weapons share one | `Core/Explosions`: `ExplosionsFactory.cs`, to return your own `IExplosions`, or `NoExplosions` to leave them out, and `ExplosionsEngine.cs` |
| Letting enemies, shops and loot have the user's items | `Core/Drops`: `DropsFactory.cs`, to return your own `IDrops`, or `NoDrops` to leave it out, `DropsEngine.cs`, and `ListRecord.cs` for how a list is kept in a plugin |
| Finding the version that counts, and keeping the user's plugin | `EasyEditsEngine.cs` |
| Reading and writing plugins | `PluginFile.cs`. The layout is from the source code of FO4Edit |
| The names of items, which the game keeps in files of their own | `TextTable.cs` and `PluginText.cs` |
| The names of the add-ons | `PluginNames.cs` |
| The page | `EasyEditsForm`, and `OwnWeaponForm` for making your own, in `Forms`. The boxes that both have are in `ItemBoxes.cs` |
| Which plugins it's told about | `MainForm.EasyEdits.cs`, in `Forms` |

### Changing the Creatures code

Everything is in `Core/Creatures`. The rest of the app only sees `ICreatures`, and gets it from `CreaturesFactory`. Any error comes out as a `CreaturesException`, through `CreaturesGuard`. It reads and writes plugins with the classes of Easy edits.

| To change | Edit |
|---|---|
| Whether the app has it at all | `IsOn` in `CreaturesFactory.cs`. With `false`, the button is gone |
| What does the work | `Create` in `CreaturesFactory.cs`: return your own `ICreatures` |
| Which creatures are listed, and the kinds | `CreaturesEngine.cs` |
| Where the numbers are in a plugin | `CreatureRecord.cs` |
| How a creature gets its looks | `CreatureSkin.cs` |
| The pages | `CreaturesForm` and `CreatureColourForm`, in `Forms` |
| Which plugins it's told about | `MainForm.Creatures.cs`, in `Forms` |

### Changing the Workshop code

Everything is in `Core/Workshop`, and uses nothing else from the app. The rest of the app only sees `IWorkshop`, and gets it from `WorkshopFactory`. Any error comes out as a `WorkshopException`, through `WorkshopGuard`. The app lends it two things: an `IModSource` with the files of a mod to copy, and an `IModPacker` that makes archives.

| To change | Edit |
|---|---|
| Which Workshop is used | `WorkshopFactory.cs`: return your own `IWorkshop` |
| The list of tools, their links, and where to look for them | `ToolCatalog.cs`; the page fills itself from it |
| How tools are looked for, and the Creation Kit version check | `ToolFinder.cs` |
| What is in a project's folder, and copying a mod into it | `ProjectStore.cs` |
| Which folders it uses | `WorkshopPlaces.cs` |
| Which tool opens which kind of file | `FileKinds.cs` |
| Listing a project's files, and taking them out of archives | `ProjectFiles.cs` |
| Noticing changes made in the game, and bringing them back | `TestBench.cs`; the window for it is `TestChangesForm`, in `Forms` |
| What goes in a packed mod, and its readme | `Packer.cs`; the window for it is `PackForm`, in `Forms` |
| Which of the game's own archives are listed | `GameLibrary.cs`; its window is `GameFilesForm`, in `Forms` |
| Reading `.ba2` archives | `ArchiveReader.cs`, and `TextureHeader.cs` for the start of a texture, which archives leave out |
| Keeping files from other people's mods inside the project | `SafePath.cs` |
| What it remembers | `WorkshopFiles.cs` |
| Opening tools, and putting the parts together | `WorkshopEngine.cs` |
| The words in How it works | `WorkshopGuide.cs`, in `Forms` |
| The line at the bottom of each page | `HelpLine.cs`, in `Forms`. What the buttons do comes from their tooltips, in the designer |
| What each kind of file is, in plain words | `FileKinds.cs` |
| The blueprint headers | `Blueprint.cs`, in `Forms`. They look the same in every theme, and the rest of the page follows the theme |
| Getting a mod's files ready to copy, putting a project in the game, and packing with 7-Zip | `MainForm.Workshop.cs`, in `Forms`. It uses the same `ModEngine` as any other mod |

## Strongbox: backing up and restoring

**Workbench > Strongbox (back up and restore)**, or Ctrl+B. The first time the app runs it offers to open this page.

- Beside the buttons is the size of what is ticked, and the room on the backup drive. Both are red if it can't fit.
- Tick what to back up: saved games and settings, the plugin list, installed mods, the main game folder, rigs and themes, and your downloaded mods. The files that came with the game are left out unless you choose to include them, as Steam can download them again.
- **It asks before everything it does**, and says what will happen first. **Stop** pauses, and then either carries on or undoes what was done.
- Each backup is an ordinary folder, named by its date. Files that haven't changed since the last backup are shared with it (as hard links), so they take no extra room. Drives that can't do that, such as memory sticks, get full copies.
- A folder is a finished backup once it has `backup.json` in it. While it is being made or deleted it has `unfinished.txt` instead, and anything left like that is removed at the next backup. Don't edit `backup.json` or `files.txt`.
- You can look through a backup in File Explorer, and delete one there. The list catches up when you come back to the app.
- **Check it** reads every file in a backup and compares it with its checksum. It finds a missing or damaged file that the list can't show.
- Every copy is read back and checked. Each file's CRC is in the backup's `files.txt`. The SHA-256 fingerprint of that list is kept in a log apart from the backups, in `%LOCALAPPDATA%\ModTether\strongbox-log.json`. A backup with other contents than the log says is refused, even if its ID is the same.
- **Restoring** lets you pick which parts to put back. It checks those files first, and backs up what you have now. The files being replaced are moved aside until everything has worked. If anything goes wrong, all of it goes back, even after a power cut: the app offers to undo it the next time it starts.
- Installed mods and the main game folder go back to exactly how they were, so files added since are taken out. Saved games made since stay.
- **Regular backups** are offered daily, weekly, every two weeks or monthly, while the app is open.
- If you use Vortex, redeploy your mods in it after restoring the installed mods.
- **How many to keep** deletes the oldest after a new one is made. Ones marked to keep don't count, and the first one is marked for you.

### Changing the engine

Everything behind the page is in `Core/Backups`, and none of it knows about the forms. The forms only use `IStrongbox`, and get one from `StrongboxFactory`.

| To change | Edit |
|---|---|
| What can be backed up | `BackupParts.cs`: add a part, and the page and the restore pick it up |
| Which engine is used | `StrongboxFactory.cs`: return your own `IStrongbox` |
| How backups are made and checked | `StrongboxEngine.cs` |
| How files are put back, and undone | `RestoreJob.cs` |
| Copying, checksums and sharing files | `FileCopier.cs` |
| The log | `BackupLog.cs` |
| Pausing and stopping | `WorkControl.cs` |
| What a backup's own files hold | `BackupModels.cs` |

## Trading Post: finding mods

**Workbench > Trading Post**, or Ctrl+P, looks through the Fallout 4 mods on Nexus Mods.

- It opens empty, and asks Nexus for nothing until you choose something.
- **Added in** has All time, 24 Hours, 7 Days, 14 Days, 28 Days and 1 Year. Or fill in one or two dates and press **Go**: with only the first it shows everything since then, and with only the last everything up to then.
- **Show first** chooses which mods are at the top, such as the newest or the most downloaded.
- Click a heading in the list to sort the mods on the page by it, and again to turn it round. That never fetches other mods, so it takes no request. To choose which of all the mods come first, use **Show first**, which takes one.
- Click a mod for its picture and description.
- Mods you already have stand out: the row is coloured, and **On this PC** has a label. Green is **Installed**, and the other colour is **Downloaded** (in your mod folder, not installed yet) or **Downloading**. It goes by the mod's number on Nexus, which is in the name of the file. If you renamed the file, it goes by the name of the mod, and that has to be the same.
- Pictures come from the internet, so on a slow connection they take a bit. The box shows how far it is, and says so if it's slow. It fetches the smaller copy if Nexus has one, and going back to a mod doesn't fetch it again.
- **Download...** shows the files of the mod, to choose from. See Downloads, below. With a free Nexus account it works a little differently, see Free accounts, below. The top of the main window says which kind of account you have, as Nexus told ModTether when you connected. If downloading is off, the line above the buttons says why.
- **Open its Nexus page** opens its files in your browser. Save the download in your mod folder, press F5, and it's in the mod list.
- It shows 50 mods at a time. The bar under the list has **First**, **Previous** and **Next**, and the page you're on. Type another number there and press Enter to jump to it. Each page is one request. Going back to one you've seen takes none, and neither do the pictures. Mods for adults are left out.
- You don't have to be signed in. If you're connected, the requests are your account's, so both numbers under the mod list count them. The page shows them too.

| To change | Edit |
|---|---|
| Where the mods come from | `NexusModsFactory.cs`: return your own `INexusMods` |
| What Nexus is asked, and reading the answer | `NexusModsEngine.cs`, in `Core/NexusMods`. The search is described at https://graphql.nexusmods.com |
| The page | `TradingPostForm`, in `Forms` |
| The sign, the bulbs and the workbench | `TradingPost.cs`, in `Forms` |

Nexus Mods sends its pictures as WebP, even when the name ends in `.png`, and not every Windows can open those. So `Core/Pictures` reads them itself, and leaves the other kinds to Windows. `PictureReaderFactory.cs` decides how: return your own `IPictureReader` there. If a picture can't be shown, the page says why.

Everything behind it is in `Core/NexusMods`, and uses nothing else from the app. The app lends it one thing, an `INexusPass` that puts the key on a request and counts it. `MainForm.TradingPost.cs` gets that from the account. Any error comes out as a `NexusModsException`, through `NexusModsGuard`.

## Downloads

Press **Download...** on the Trading Post, and choose a file. It goes in your mod folder, and in the mod list by itself when it's done, under Not installed yet. The **Downloads** button there shows them all.

- The window to choose a file says how big each one is, and what its author wrote about it. Hold Ctrl to choose more than one.
- If it's over your limit, which is 5 MB at first, you're asked before it starts and can cancel it. The limit is at the bottom of the Downloads page, where you can change it or turn it off.
- Two download at a time, and the rest wait their turn. Each has its own progress, speed and time left. You can carry on with other things. The bottom of the main window shows how it's going, and a click on that opens the page.
- **Cancel** stops the selected ones, and removes what had arrived. **Cancel all** stops the lot.
- If the connection drops, it tries again by itself and carries on from where it was. If it gives up after a while, **Try again** carries on from there too.
- Only `.7z`, `.zip` and `.rar` files are downloaded. What arrives is checked to really be one of those.
- If you close ModTether while something is downloading, it asks first. Unfinished downloads start again from the beginning next time.
- Looking at a mod's files takes one Nexus request, and each download takes one more. If the connection is lost for long, it may take another.

### Free accounts

Nexus lets a free account download too, as long as each download starts on its site:

1. Press **Download...** on the Trading Post. The first time, ModTether asks to be the program for the site's **Mod Manager Download** buttons. Press **Set it up**.
2. Choose a file and press **Get it on Nexus...**. Your browser opens at that file.
3. Press **Slow download** there and wait for the countdown. The browser may ask if it can open ModTether. Say yes, and the file goes in the Downloads page like any other.

- **Test it**, at the bottom of the Downloads page, checks that Windows gives these links to ModTether. Nothing is downloaded. If that works and a button on the site still does nothing, your browser is stopping it, and the message says where to look.
- **Open its Nexus page** also asks once if you want the buttons to come to ModTether, when they go to another program.
- You can also press **Mod Manager Download** on any Fallout 4 mod's page. That works with a Premium account too. If ModTether isn't open, it starts.
- Be logged in to the same account in your browser and in ModTether.
- The button gives a pass for one file, which only works for a while. If it runs out while a download waits its turn, press the button once more and it carries on. **Nexus page** on the Downloads page takes you there.
- Only one program on a PC gets these buttons. If that was Vortex or Mod Organizer, ModTether remembers it. Buttons for other games still go there, and unticking the box at the bottom of the Downloads page gives them all back. If you open that other program later, it may take them again. Tick the box to change it back.

| To change | Edit |
|---|---|
| How the links get here | `SiteLinksFactory.cs`: return your own `ISiteLinks` |
| Which links are accepted | `SiteLink`, in `SiteLinksModels.cs` |
| What is written in the registry | `WindowsRegister`, in `LinkRegister.cs`. It only writes for the current user, under `Software\Classes\nxm` and `Software\ModTether` |

Windows starts a second ModTether for each link. That one hands the link to the one that is open, through `LinkPipe.cs`, and closes. It's all in `Core/SiteLinks`, which knows nothing about downloading. `MainForm.SiteLinks.cs` joins the two. Any web page can make such a link, so one that isn't exactly for a file of a Fallout 4 mod is refused.

### Changing it

| To change | Edit |
|---|---|
| How files are downloaded | `DownloadsFactory.cs`: return your own `IDownloads` |
| How many at once, and when it gives up | `DownloadsEngine.cs`, in `Core/Downloads` |
| Getting one file, and carrying on halfway | `Transfer.cs`, in `Core/Downloads` |
| The pages | `DownloadsForm` and `ChooseFileForm`, in `Forms` |

`Core/Downloads` knows nothing about Nexus or about mods. The app lends it one thing, an `IDownloadSource` that says where a file is. `MainForm.Downloads.cs` gets that from the Nexus account, and puts what arrives in the mod list.

## Nexus Mods account

**Settings > Nexus Mods account** signs in with a personal API key, which you get from your Nexus settings page. Once connected, you can check your mods for updates; see below.

- The key is only ever sent to `api.nexusmods.com`. Nothing is sent until you open that window, press **Connect** under the mod list, or start a download on the Nexus site.
- **Remember me** keeps it in `%LOCALAPPDATA%\ModTether\nexus-key.bin`, encrypted by Windows so that only your login on this PC can read it. The app then logs in by itself when you open the window.
- **Sign out** keeps a remembered key, so **Log in** works without pasting it again. **Forget key** deletes it from this PC. Never put a key in the code.
- Nexus only allows personal keys for testing. Before a version with this in it is released, [the app has to be registered with them](https://help.nexusmods.com/article/114-api-acceptable-use-policy), and `NexusFactory` changed to use their login.
- The code is in `Core/Nexus`. It uses nothing from the rest of the app. The forms only use `INexusAccount`, and get it from `NexusFactory`.
- `NexusGuard` stands in front of it. Any error comes out as a message in the Nexus window, and it does nothing until it is used, so a fault there can't stop the app from starting. `MainForm.Nexus.cs` is the only part of the main window that touches it.

### Checking for updates

- The bar under the mod list shows how many requests Nexus still allows today. Nexus sends that number with every answer, so it's right even if another program uses your account.
- Beside **Open its Nexus page** is how many requests ModTether itself sent in the last 24 hours. Nexus counts by its own day, so the two numbers don't always add up to the limit.
- **Connect** logs in with your saved key. Installed mods with a known Nexus page then have a box beside them. Tick the ones to check: click the box, press the space bar, or right-click several.
- **Tick all** ticks every mod in the list that has a box. Search or filter first to tick just those.
- **Check** uses as few requests as it can, and says how many it took:
  - A mod's first check takes two: one for its files, and one for its author and description. Those only fill in what the mod's own files didn't say, and aren't fetched again.
  - After that, one request gets the list of every Fallout 4 mod with a new file lately, and only mods on that list are asked about, with one request each. The list is used again for half an hour.
  - The list goes back a month, so a mod that wasn't checked for longer takes one request again.
  - After you update to the version it found, the app knows that you're up to date without asking.
- **Stop** keeps what was checked so far.
- A mod with an update says so in the list and above its details. Choose **Update on Nexus** in the box above the list to see only those. Results are kept with the mod's record.
- The app doesn't download the update. Get it from the mod's Nexus page, save it to your mod folder, and press **Update**.
- It first goes by what the author says replaces your file, then by a later file with the same name. Files for another version of the game are left out. If it can't tell, it says so and doesn't guess.
- Only the mods you tick are checked, and only when you press the button, as Nexus's rules ask for.

### Changing the Nexus code

| To change | Edit |
|---|---|
| How the app signs in, such as Nexus's own login page | `NexusFactory.cs`: return your own `INexusAccount` |
| What is asked, and how answers are read | `NexusKeyAccount.cs`, with the shapes of the answers in `NexusModels.cs` |
| How the key is kept | `KeyStore.cs` |
| The 24-hour count | `RequestLog.cs` |
| What counts as an update, and when to save a request | `ModUpdates.cs`, in `Core` |
| The bar, the boxes and the results | `MainForm.Nexus.cs`, in `Forms` |

## Missing requirements

A mod shows in red when something it needs isn't there: a warning sign if it is installed, a red arrow if it isn't installed yet. The app reads this from the mod's files:

- plugins (`.esp`, `.esm`, `.esl`) list the other plugins and DLC they need
- DLLs in `F4SE\Plugins` need F4SE, and often Address Library

It can't see requirements that are only written on the mod's Nexus page.

## Licence and credit

ModTether is free to use, change, share and build on, under the MIT licence in `LICENSE.txt`. All it asks is that you keep the copyright notice and licence, with Adrian Tether's name, in any copy or anything you make from the code.

A line in your own readme or About box, such as "Based on ModTether by Adrian Tether", with a link to https://github.com/adriantether/ModTether, would be very welcome too.

The fonts have their own licence, below. The part that reads WebP pictures (`Core/Pictures/Webp*.cs`) is based on golang.org/x/image, and its licence is in `WebP licence.txt`. Keep that file with it.

## Fonts

Barlow (text) and Saira Stencil One (headings) are in the `Fonts` folder, and are free to use and share under the SIL Open Font License. Keep the two licence files with them.

## Code

- `Forms/MainForm` - the main window (`.Designer.cs` and code-behind)
- `Forms/AppIcon.cs` - the app's icon, `ModTether.ico`
- `Forms/AppFonts.cs` - loads the app's own fonts
- `Forms/HeadingPainter.cs` - draws the headings of lists, which Windows would leave white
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
- `Forms/MainForm.Categories.cs` and `Forms/CategoryActions.cs` - categories in the main window, and the changes both windows can make
- `Forms/CategoryNameForm` - asks for the name of a category or a setup
- `Forms/ModpackForm` - asks for a modpack's name and description
- `Forms/InstallOptionsForm` - shown for mods that have their own installer menu
- `Core/FomodConfig.cs` and `Core/FomodSession.cs` - read that menu, and work out what the choices install
- `Core/SevenZip.cs` and `Core/Crc32.cs` - unpacking with 7-Zip, and the checksum used to recognise files
- `Core/GameLocator.cs` - finds Steam, the game and 7-Zip
- `Core/PluginList.cs` - the game's list of active plugins
- `Core/Models.cs` and `Core/JsonStore.cs` - a mod's record, and reading and writing records
- `Core/ModEngine.cs` - unpack, install, uninstall, upgrade, find installed mods
- `Core/Requirements.cs` - what a mod needs, and what is missing
- `Core/AddOns.cs` - the names of the game's add-ons, and which ones a mod's files are for
- `Core/ReadmeReader.cs` - finds a mod's readme and reads its description, author and version
- `Core/ArchiveLayout.cs` - works out where an archive's files belong
- `Core/CategoryList.cs` - the standard category list, and changing it
- `Forms/MainForm.Tinker.cs` - opens and closes the Workbench tools inside the main window
- `Forms/TinkerForm` - the game settings tool
- `Forms/TinkerForm.History.cs` and `Core/SettingsHistory.cs` - the History page, and the file behind it
- `Forms/SettingRows.cs` and `Forms/SettingSlider.cs` - a page of settings, and its sliders
- `Forms/RigsForm` and `Forms/RigCard.cs` - the list of rigs, and one card in it
- `Forms/MainForm.Rigs.cs`, `Forms/IRigHost.cs` and `Core/PackChange.cs` - swap one modpack for another when the rig changes
- `Forms/StrongboxForm`, `Forms/RestoreForm` and `Forms/OptionRows.cs` - the Strongbox page, what to restore, and its rows of choices
- `Forms/MainForm.Strongbox.cs` and `Forms/IStrongboxHost.cs` - opens Strongbox, and offers a backup when one is due
- `Core/Backups` - the backups themselves; see Changing the engine
- `Forms/LoadOrderForm`, `Forms/SortForm`, `Forms/PluginRulesForm`, `Forms/MainForm.LoadOrder.cs`, `Forms/ILoadOrderHost.cs` and `Core/LoadOrder` - the load order; see Load order
- `Forms/FlashbackForm`, `Forms/FlashbackPhotoForm`, `Forms/PhotoAlbum.cs`, `Forms/ScreenshotForm`, `Forms/Photo.cs`, `Forms/SavePhoto.cs`, `Forms/ScreenshotPhoto.cs`, `Forms/FilmStrip.cs`, `Forms/MainForm.Flashback.cs`, `Forms/IFlashbackHost.cs` and `Core/SavedGames` and `Core/Screenshots` - the album of saved games and pictures; see Flashback
- `Forms/WorkshopForm`, `Forms/NewProjectForm`, `Forms/ProjectFilesForm`, `Forms/TestChangesForm`, `Forms/GameFilesForm`, `Forms/Blueprint.cs`, `Forms/MainForm.Workshop.cs`, `Forms/IWorkshopHost.cs` and `Core/Workshop` - making mods; see Workshop
- `Forms/NexusForm` and `Core/Nexus` - signing in to Nexus Mods, and asking it about mods
- `Forms/MainForm.Nexus.cs` and `Core/ModUpdates.cs` - the boxes and the request count, and working out if there is an update
- `Forms/PcCard.cs` and `Forms/PcPictures.cs` - the row of PC parts, and the drawings
- `Forms/ThemedCheckBox.cs`, `Forms/ThemedComboBox.cs` and `Forms/ThemedTabControl.cs` - controls in the theme's colours; use these in place of the standard ones
- `Core/GameSettings.cs` - every setting in Tinker, with its limits and the four quality sets
- `Core/GameConfig.cs` and `Core/IniFile.cs` - read, change and back up the game's ini files
- `Core/SettingsSetup.cs` - a rig's file, and checking one that is imported
- `Core/PcInfo.cs` - reads the graphics card, memory, processor and screen
- `Core/LooseFiles.cs` - Settings > Show mods' textures and models in the game
- `Core/AppSettings.cs` - the app's own settings
- `Core/ModNaming.cs` - the words used to guess a mod's category
