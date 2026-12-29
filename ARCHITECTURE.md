	# ModTether Architecture

## Overview

ModTether is an unofficial Fallout 4 mod manager built with Windows Forms and .NET 9.

Its purpose is to manage the complete mod lifecycle:

- Discovering and tracking mods
- Installing, updating, and uninstalling mods
- Preserving files replaced by mods
- Managing modpacks and load order
- Downloading mods from Nexus Mods
- Editing Fallout 4 settings
- Switching between configuration profiles
- Backing up and restoring game data
- Viewing saved games and screenshots
- Creating and testing Fallout 4 mods
- Applying themes and remembering user preferences

The application is designed to keep the user's game files recoverable. Installation, uninstallation, configuration changes, and restores generally create backups or preserve the previous state before making changes.

## Technology

- Platform: Windows
- UI: Windows Forms
- Target framework: `.NET 9 Windows`
- Project type: Windows desktop executable
- Project style: SDK-style
- External NuGet packages: None
- External tools:
  - Steam
  - 7-Zip
  - Optional Fallout 4 modding tools
  - Nexus Mods services

## Application Startup

`Program.Main` is the application entry point.

Startup performs the following operations:

1. Enables high-DPI support.
2. Enables Windows visual styles.
3. Creates the main `MainForm`.
4. Starts the Windows Forms message loop.

`MainForm` then:

1. Loads application settings.
2. Loads fonts, icons, categories, and themes.
3. Builds the main user interface.
4. Detects Fallout 4 and related folders.
5. Loads the mod database.
6. Starts Strongbox backup checks.
7. Displays the main mod-management interface.

## Main UI Structure

`MainForm` is the application shell. It owns the main mod list, selected mod details, menus, status messages, progress indicators, and the embedded Workbench tools.

The main form is split into two areas:

- Left side:
  - Search and filtering controls
  - Categories
  - Modpacks
  - Installed and waiting mods
  - Nexus update-selection controls
- Right side:
  - Selected mod details
  - Installed files
  - Conflicts
  - Installation log
  - Embedded Workbench pages

`MainForm` is implemented as multiple partial classes. Each partial file handles one feature area, keeping the large form separated by responsibility.

Examples:

- `MainForm.Modpacks.cs`
- `MainForm.LoadOrder.cs`
- `MainForm.Strongbox.cs`
- `MainForm.Workshop.cs`
- `MainForm.TradingPost.cs`
- `MainForm.Downloads.cs`
- `MainForm.Launch.cs`

## Core Architecture

Most substantial features follow the same structure:

1. A core engine contains the feature's business logic.
2. An interface defines the public boundary.
3. A factory creates the implementation.
4. A guard converts low-level failures into feature-specific exceptions.
5. The Windows Forms layer supplies UI-specific services through a host interface.

This keeps most feature logic independent from the forms.

Typical pattern:
