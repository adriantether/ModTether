using System.Collections.Generic;

namespace ModTether.Forms
{
    /// <summary>The words in the "How it works" window. A line that starts with # is a heading. To add a page, or change one, do it here.</summary>
    internal static class WorkshopGuide
    {
        public const string Words = "What the words mean";
        public const string Weapons = "Changing a weapon";
        public const string Armour = "Changing armour and clothes";
        public const string World = "Enemies and loot";
        public const string Creatures = "Changing creatures";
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
Back in Look inside, click the file and press Live view, and there Open in Paint.NET. Each time you save it, the Live view shows it on the item in 3D. If you don't have Paint.NET yet, it's on the Tools page, and it's free.
In Paint.NET, Adjustments > Invert Colors is a quick way to make a change you can't miss. Save it as a .dds with the same name in the same place. See Saving a texture.

# 4. Try it
Press Put in the game, start Fallout 4, and go and look. Use a save you don't mind losing.

# 5. Take it out, or change it some more
Close the game first. Take out of the game puts everything back as it was, apart from your saved games. A save that you made with the mod in it can crash the game without it, or lose things, so go back to one from before. If you'd rather change something, do that and press Update the test.

# 6. Finish it
Press Pack it up. That makes one file that installs like any other mod, and it's the one to share."),

            Page(Files, @"
# Look at the Kind column
Most things in the game are a model with a few textures on it. The end of a texture's name says what it does, and ModTether puts that in plain words.

# Texture: colour  (the name ends in _d)
What you see. To make something pink, change this one.

# Texture: bumps  (the name ends in _n)
Dents, scratches and creases. It looks strange, mostly a yellowish green, and it's meant to.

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

            Page(Weapons, @"
# What you can change
On the Workshop page, press Easy edits. Click a weapon, type over its name, damage, value or weight, and press Save this change. Then put the project in the game to try it.

# Change it, or make your own?
Save this change alters the weapon itself, so everybody in the game has the new one, enemies too.
Make my own version leaves that one alone, and adds a new weapon beside it with your name and numbers. Only you have it. It opens a page of its own, where you can pick another one to start from too.

# How do I get my own weapon in the game?
Make it at a chemistry station, under Utility. It takes a bit of scrap.
For a quick test, use the console, with the key under Esc. Type help, the name between quotes, 4 and WEAP, as in: help ""Pocket Cannon"" 4 WEAP. It shows a code. Then type player.additem CODE 1, with that in place of CODE.

# Can enemies use it, and can I find it?
Yes, if you want. Pick how often at Enemies and loot. There's a page about that in the list on the left.

# If I take my mod out
A weapon you only changed goes back to normal. One you made disappears, from your saved games too, as the game doesn't know what it is any more. If you share a mod with your own weapon in it, tell people that.

# Where does the change go?
In a small plugin in your project. The game's own files and other people's mods are only read, and never changed. Take your project out, and the weapon is as it was.

# Can my own weapon look different?
Yes. On the page Make your own version it's there in 3D, put together from its parts, with the original beside it. The original keeps its own colours.
- Pick a colour, and click a piece, such as the grip, the barrel or a screw. Each can have its own. Or press Paint all of it first, and click the pieces that should be different after that.
- Hold the mouse button down and move to turn it. The wheel zooms. For the small pieces, press Paint it bigger.
- Is something only painted on, such as a label, and not a piece of its own? Tick Just this patch, and click its middle.
- The list under the original has the gun as you see it yourself while you hold it, and as others see it. Most of the time those share their textures.
It works the same as for armour. The page Changing armour and clothes has more about painting.

# What if I put other parts on my painted gun?
You see the gun with the parts that it has when it's new. Your paint is on the gun itself, so it stays on when you fit a scope or another barrel at a workbench. A new part that has textures of its own comes in its normal colours.
If a workbench has paint or another material for that weapon, such as for a baseball bat, using that takes yours off.

# Finding a weapon
The game's names are short. The 10mm pistol is just 10mm, laser guns are just Laser, and pipe guns are just Pipe. The game adds the rest from the parts that are on the gun.

# Why does the game show another number?
What you type is for the plain weapon. Perks, legendary effects and the parts on a gun go on top of that, and the Pip-Boy shows what comes out at the end.

# Making something lighter or cheaper
The parts on a gun add a percentage to its weight and value, not a set amount. So if you make the gun lighter or cheaper, its parts get lighter and cheaper with it.
Take a 10mm pistol with its ordinary parts:
- With a weight of 3, the game shows 3.5. With a weight of 1, it shows 1.1.
- With a value of 45, the game shows 50. With a value of 180, it shows 200.
Better parts add more, so the same gun with a scope and a big magazine weighs more than a plain one. To end up at a certain number, type one that's a little lower.

# Why does the name have more words in it?
The game puts words in front or behind for the parts on a gun, such as Automatic, Scoped or Pistol. It does that with your name too.

# Two sorts of damage
Bullets and blows are one sort. Lasers have energy damage instead, and plasma guns have both. Others have poison or radiation. Enemies resist each sort separately.

# Grenades, mines and launchers
Most of their damage is from the explosion. These have three more boxes for it:
- Explosion damage is what it does to everything close to it.
- Full damage within says how close that is, in metres. Farther away, it does less and less.
- Reaches says where it stops. You can get hurt by your own, so be careful with a big one.
The first damage box is only for being hit by the grenade or missile itself.
Some explosions are shared, such as the one of the Nuka Grenade and the Nuke Mine. If you change the original, it changes for all of them, and the page says which. Your own version always has an explosion of its own.
Fire, cold and radiation come on top of that, and stay as they are. A Molotov does most of its harm that way. Some grenades, such as Pulse Grenades, only have an effect like that, so they don't have these boxes.
The flash and smoke that you see may stay the same size when you make it reach farther.

# Does it work on weapons I already have?
Yes. It changes every one of that weapon in the game, and enemies use it too, so be careful with a gun that they can fire back at you.

# One project, one add-on
A project can have things from the main game, and from one add-on, such as Far Harbor. For Nuka-World, make another project. That way nobody needs an add-on that they don't have, just to use a part of your mod.
The first thing you use from an add-on decides which one the project is for. The page says so, and shows what belongs in another project in grey. On the Workshop page, Made for says which one each of your projects is for. In the game, all your mods work together.

# Does another mod change the same weapon?
Easy edits starts from the version that your game uses now, so that mod's changes are kept. Your mod then needs that one to work, and the page tells you so."),

            Page(Armour, @"
# It works like weapons
On the Workshop page, press Easy edits, and choose Armour and clothing at the top. Click something, type over the boxes, and press Save this change. Or press Make my own version, for a new one beside it. The page Changing a weapon explains the difference.

# Paint yours, piece by piece
On the page Make your own version, yours is there in 3D, with the original beside it. The original in the game keeps its own colours.
- Pick a colour, and click a piece, such as a tank, a hose or a sleeve. Each can have its own, as many as you like. Or press Paint all of it, and click the pieces that should be different after that.
- Hold the mouse button down and move to turn it. The wheel zooms. For the small pieces, press Paint it bigger.
- Is something only painted on, such as a pocket or a badge, and not a piece of its own? Tick Just this patch, and click it. It paints what has the same colour around there, so it works best on something that stands out.
- Undo last takes back one thing, and Undo all takes everything off again, after asking you.
- The folds, scratches and dirt stay, in the new colour.

# Things to know about painting
- Sometimes two pieces light up together, such as a left and a right sleeve. They use the same bit of the texture, so they can't be different.
- The version for men and the one for women can have textures of their own. If there's a list under the original, check the others in it too.
- Some trim shines in a colour of its own, such as the gold on a vault suit. Paint it, and it gets a plain shine, so your colour shows. Leave it, and it stays gold.
- The game cuts its models up in its own way, so what looks like one piece can be several, or the other way round.
- For another colour later, make another one, and delete the first.
- If you put a better material on it at a workbench, the game may use the colour of that.
- With the high resolution pack, each texture is large, so a mod with a few of these can be 100 MB.

# 2D options
You can do without these. They show the flat textures, and split the colours of a whole texture in two: a main colour, and a second one for the smaller bits, such as belts, trim and boots. ModTether finds those by their colour on the original. As it is keeps the original's colour, so a red vault suit can keep its yellow trim.
If something has more than one texture, you can also choose what each one gets.

# Why is the second colour patchy?
Because of rust. ModTether can only see the colours in the texture, not what they are. On a vault suit those are blue cloth and yellow trim, so it comes out neat. Power armour is bare metal, and the only other colour on it is rust. So make a chest piece red and orange, and the orange goes wherever the rust was, in blotches.
The same goes for anything that's worn: dirt, scratches and faded paint are colours too. It can look good on something for a raider. For clean edges, click the pieces in 3D instead.

# Three sorts of protection
- Damage is for bullets and blows.
- Energy is for lasers, plasma and fire.
- Radiation keeps out rads.
Something that has none of a sort can be given it, so you can make a dress that keeps out radiation.

# It adds up
The Pip-Boy adds together all that you're wearing. Armour comes in pieces: chest, arms, legs and head. To make a whole set better, change each piece.

# What goes over what
Under armour is for things such as vault suits, that you can wear pieces of armour over. An outfit covers those places itself, so you can't. A copy keeps what the original does.

# Why does the game show another number?
What you type is for the plain piece. Perks, legendary effects and parts, such as a better material or lining, go on top of that.

# Power armour
You can change each piece, and make your own. How much it can take before it breaks stays as it is for now.
To give yours a colour, tick Change its colour first. Each piece is an item of its own, so for a whole suit in one colour, make each piece in that colour. A paint from a power armour station can change it again.

# How do I get my own in the game?
Make it at a chemistry station, under Utility. It takes a bit of cloth, leather and adhesive, or steel for power armour.
In the console it's the same as for a weapon, but with ARMO in place of WEAP, as in: help ""Battle Dress"" 4 ARMO.

# Do enemies get it too?
If you change a piece, yes, everybody who wears it does. If you make your own, only you have it, unless you pick how often others get it at Enemies and loot. There's a page about that in the list on the left."),

            Page(World, @"
# What this does
A weapon or armour that you made is only yours at first. With this, enemies can carry it, shops can sell it, and you can find it in boxes and on bodies.

# How to use it
In Easy edits, click one that you made. Pick how often at Enemies and loot, and press Save this change. Then close the page, and press Put in the game, or Update the test. For one of the game's own, press Make my own version first.

# Where does it turn up?
Wherever the one you copied does. A copy of the 10mm turns up with raiders and in weapon shops, and a copy of a leather chest piece on people who wear leather. If the original only comes at a higher level, so does yours.

# What does 1 in 4 mean?
One in every four times that the game would have picked the original, it picks yours. It isn't one in every four enemies, as most of them carry something else. For a rare weapon, even Often can take a while to see.

# Be careful with a very strong one
Enemies really use it. A gun that kills everything in one shot does that to you too.

# I can't find it
Try a place you haven't been yet. Enemies, shops and boxes that are there already keep what they have, until the area starts afresh after some days in the game.
Look at your load order too. If another mod changes the same lists, the last one wins, so move yours further down.
If a list is changed by an add-on or mod that your project isn't for, ModTether leaves that list alone, so that it doesn't undo what the other one did.

# Why is it greyed out?
Some things aren't in any list that enemies and loot get their things from. They belong to one character or one quest, such as the Deliverer or a wedding ring. A copy of those can only be yours.

# Taking it out again
Pick Never, only you, and press Save this change. Then press Update the test. What's already in your saved game stays there. If you take the whole mod out, it's gone from there too."),

            Page(Creatures, @"
# What this does
Click a project on the Workshop page and press Creatures. You can change the numbers and colours of the creatures that are in the game already, and make copies of them. It doesn't put anything new in the world.

# Change one that's in the game
Click it in the list, type over the boxes, and press Save this change. That goes for every one of these in the game. Put it back as it was takes your changes out again.

# Make my own version
This adds a new creature with what's in the boxes, and leaves the original alone. It starts with the original's colours, and you can then give it a name and colours of its own.

# See your own version in the game
Save your game first. Open the console with the key left of the 1, and type help ""My Deathclaw"" 4 NPC_ with the name you gave it. That shows its code. Then type player.placeatme CODE 1 with that in place of CODE, and it appears in front of you.

# Health
How much damage it can take. A Radroach has 3 and a Deathclaw 510. The difficulty you play on changes how hard it is to bring down.

# Melee damage
What a hit with its claws, teeth or fists does. What it shoots or spits is a weapon of its own, and stays as it is. For turrets and some robots there's nothing to change here.

# Protection
Damage protection is against bullets and blows, and energy protection is against lasers. In the list, those are the two numbers under Protection.

# Level
A higher level gives more experience. If there's a + behind it in the list, it goes up along with yours, and the number is the lowest it can be.

# Colours
Change its colours shows it in 3D. Pick a colour and press Paint all of it. Most creatures are one large piece, so to paint only a part, tick Just this patch and click there. Parts that glow in the game keep their glow, and the heads of feral ghouls and super mutants keep their own colour.

# Why can't some have other colours?
Robots are put together from a lot of separate parts, which can't be painted here. Others take their looks from another creature. The words on the right then say which one, and if you paint that one, all of them get those colours.

# Why does it say Far Harbor for a Deathclaw?
Add-ons can change things from the main game, and Far Harbor does that to the ordinary Deathclaw. The page starts from the version that your game uses, so a project with that Deathclaw needs Far Harbor, and so does anybody who uses your mod.

# Nothing changed in the game
Creatures that you've met already can keep their old numbers until the area starts afresh, which takes some days in the game. Try it somewhere you haven't been, or with the console."),

            Page("Live view", @"
# What it's for
It shows a texture in 3D on the item that it belongs to, and shows it again every time you save it in Paint.NET. So you can see where your paint ends up, without starting the game each time.

# How to use it
In Look inside, click a file that says Texture: colour, and press Live view. It looks for the item by itself, which can take a moment. Press Open in Paint.NET, change something, and press Ctrl+S there. Tick Keep this window on top to see both at once.

# Looking around
Hold the mouse button on the item and move to turn it. The wheel zooms. If the texture is on several items, choose another in the list.

# If I spoil it
Put the old one back undoes everything since you opened the window. After you close it, that's gone.

# A yellow line shows up
Then something about how it was saved isn't right for the game. It says what, and what to choose instead.

# What it can't show
Bumps, shine, glow, and small see-through pictures such as badges. For those, put your project in the game. The light is simpler here too, so things look a bit different in the game."),

            Page("Saving a texture", @"
# Keep the name and the folder
The game finds a file by its name and place. Keep both the same, and your version is used everywhere the game uses its own. Change either, and nothing happens.

# In Paint.NET
Press Save. It asks for a format. The best one is what the texture had already, and the Live view tells you which that is. If you don't know:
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
