using System.Collections.Generic;

namespace ModTether.Forms
{
    /// <summary>The words in the "How it works" window. A line that starts with # is a heading. To add a page, or change one, do it here.</summary>
    internal static class WorkshopGuide
    {
        public const string Words = "What the words mean";
        public const string Files = "Which file do I change?";

        public static readonly List<KeyValuePair<string, string>> Pages = new List<KeyValuePair<string, string>>
        {
            Page("Your first mod", @"
# What you're going to do
Copy one of the game's pictures, change its colours, and see it in the game. It's the quickest way to learn how mods work. Nothing here changes the game's own files, so you can't break it.

# 1. Make a project
On the Workshop page, press New project. Give it a name, and leave it on Start from nothing. A project is only a folder for your work. Nothing goes in the game yet.

# 2. Find something to change
Press Look inside, then Add from the game. Type what you're looking for, such as bloatfly. Pick a file that says Texture: colour, and press Copy to the project.

# 3. Change it
Back in Look inside, click the file and press Open. It opens in Paint.NET or GIMP. If you don't have those yet, the Tools page has them, and both are free.
In Paint.NET, Adjustments > Invert Colors is a quick way to make a change you can't miss. Save it as a .dds with the same name in the same place. See Saving a texture.

# 4. Try it
Press Put in the game, start Fallout 4, and go and look. Use a save you don't mind losing.

# 5. Take it out, or change it some more
Close the game first. Take out of the game puts everything back as it was. If you'd rather change something, do that and press Update the test.

# 6. Finish it
Press Pack it up. That makes one file that installs like any other mod, and it's the one to share."),

            Page(Files, @"
# Look at the Kind column
Most things in the game are a model with a few textures on it. The end of a texture's name says what it does, and ModTether puts that in plain words.

# Texture: colour  (the name ends in _d)
What you see. To make something pink, change this one.

# Texture: bumps  (the name ends in _n)
Dents, scratches and creases. It looks mostly blue and green, and it's meant to.

# Texture: shine  (the name ends in _s)
Which parts are shiny and which are dull. Painting this one doesn't change the colour.

# Texture: glow  (the name ends in _g)
Which parts light up in the dark.

# Model
The shape of it. NifSkope opens these. Changing a shape is a lot harder than changing a picture, so it isn't the place to start.

# Material
Which textures a model uses. If your new texture doesn't show, a material may point the model to a different one.

# Plugin
Not a look but a fact, such as an item's name, or how much damage a gun does. FO4Edit opens these."),

            Page("Saving a texture", @"
# Keep the name and the folder
The game finds a file by its name and place. Keep both the same, and your version is used everywhere the game uses its own. Change either, and nothing happens.

# In Paint.NET
Press Save. It asks for a format:
- For a colour texture, choose BC3 (DXT5).
- For bumps or shine, choose BC5.
- Leave Generate Mip Maps ticked.

# What are mip maps?
Smaller copies of the picture, for when something is far away. Without them, things in the distance shimmer.

# See-through parts
Leaves, wings and hair have see-through gaps in the picture. The paint bucket fills those in, and they turn into solid blocks. Use the Adjustments menu to change colours, as that leaves the gaps alone.

# Layers
If you use layers, also save a copy as .pdn or .xcf in the project's Working files folder. That keeps them for next time. Those files are never packed with the mod."),

            Page("I can't see my change", @"
# Is it in the game?
The project should say Testing in the list. If you changed the file after putting it in, press Update the test.

# Was the game running?
It reads most files when it starts. Close it and start it again.

# Are mods' textures switched on?
Fallout 4 only uses single files if it's told to. In the main window, tick Settings > Show mods' textures and models in the game.

# Did you change the right one?
Look for Texture: colour. The bumps and shine ones don't change the colour.

# Are you close enough?
Trees and buildings that are far away use other, simpler pictures. Walk up to one.

# Does another mod change it too?
Some mods bring their own trees, creatures or guns, with their own textures under other names. Your picture then belongs to something that isn't in your game any more. Start from a copy of that mod instead: New project > Start from a copy of.

# Did the name or folder change?
They have to be exactly what they were."),

            Page(Words, @"
# Project
A folder with your mod in it, while you're making it. It's yours, and the game doesn't know about it until you put it in.

# Texture
A picture that is wrapped around a model. Its file ends in .dds.

# Model
The shape of something, also called a mesh. Its file ends in .nif.

# Plugin
A small file that tells the game what's new or different: items, names, damage, places. It ends in .esp, .esm or .esl.

# Archive
One big file with many others packed inside. The game's own end in .ba2. You can't change a file while it's in there, so a copy has to come out first.

# Loose file
A file that isn't in an archive. The game uses it in place of the one in the archive.

# Load order
The order in which the game reads plugins. If two change the same thing, the last one wins.

# Testing
Your project is in the game for now, so that you can try it. Take it out and the game is as it was.

# Packing
Putting your whole mod in one .7z file, to install or share.

# Data
The folder in the game where mods go. In your project it's Mod files, then Data."),

            Page("Sharing your mod", @"
# Yours to share
Anything you made yourself.

# Ask first
Anything that came from another mod, even if you changed it. Read the permissions on its page, and ask its author if you're not sure. ModTether puts their name in the readme, but that isn't the same as asking.

# The game's own files
A texture or model you changed is what most mods are made of. Don't share the game's files as they are, and don't share files from the add-ons with people who may not have them. The site you use has its own rules, so check those.

# Before you share it
Take the test out, pack it up, and install the packed one from your mod list. That's what other people get. Look at it in the game once more.

# The next version
Give it a higher version number each time, such as 1.1 after 1.0, so that people can tell which one they have.")
        };

        private static KeyValuePair<string, string> Page(string title, string text)
        {
            return new KeyValuePair<string, string>(title, text.Replace("\r\n", "\n").Trim());
        }
    }
}
