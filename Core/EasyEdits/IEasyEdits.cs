using System;
using System.Collections.Generic;

namespace ModTether.Core.EasyEdits
{
    /// <summary>
    /// Changes simple things about the game's weapons and armour, such as their name and damage, without needing to know how plugins work. The changes go in
    /// a small plugin of the user's own. The forms only know this interface and the plain data it hands out, and get it from EasyEditsFactory.
    /// Whatever goes wrong comes out as an EasyEditsException.
    /// </summary>
    public interface IEasyEdits
    {
        /// <summary>Every weapon and piece of armour with a name, by name, as it is in the user's game now, with the changes that were made here.</summary>
        List<EasyItem> Load();

        /// <summary>Plugins that Load could not read. Their changes are missing from the list.</summary>
        List<string> Unread { get; }

        /// <summary>What is wrong with these values, or null.</summary>
        string Check(ItemValues values);

        /// <summary>Puts a change in the plugin, and makes that if it isn't there yet.</summary>
        void Save(EasyItem item, ItemValues values);

        /// <summary>Makes a new item that is a copy of another, with a recipe for it at the chemistry station. The one it's copied from stays as it is.</summary>
        EasyItem MakeOwn(EasyItem original, ItemValues values);

        /// <summary>The models of an item from the game or a mod. If it can't be given another colour, the error says why.</summary>
        List<ItemModel> FindModels(EasyItem item);

        /// <summary>Gives one that the user made other materials, by the names that its models have for them. The game's own item isn't changed.</summary>
        void SetMaterials(EasyItem own, Dictionary<string, ItemMaterial> materials);

        /// <summary>
        /// The add-on or mod that the project is for, such as Far Harbor, or null if it only has things from the main game so far. A project is for the main
        /// game and one add-on at most, so that players only need that one.
        /// </summary>
        string AddOn { get; }

        /// <summary>Why an item can't go in this project, as it's from another add-on, or null if it can.</summary>
        string WhyNotHere(EasyItem item);

        /// <summary>
        /// In how many of the game's lists an item is, or for one that the user made, the original of it. Those are what enemies, shops and loot get their
        /// things from. With 0, nobody else can have it. Null if this can't be changed at all.
        /// </summary>
        int? PlacesFor(EasyItem item);

        /// <summary>What it takes to make a copy of this one at the chemistry station, in words.</summary>
        string RecipeCost(EasyItem item);

        /// <summary>Takes this item's changes out again. One that the user made is deleted, with its recipe. The plugin goes too if there's nothing left in it.</summary>
        void Undo(EasyItem item);

        /// <summary>The file name of the plugin with the changes, or null if there are none yet.</summary>
        string PluginName { get; }
    }

    /// <summary>What the app lends to this: where to look.</summary>
    public interface IGameSource
    {
        /// <summary>The game's Data folder.</summary>
        string DataFolder { get; }

        /// <summary>The plugins that the game loads, first to last. Leave out ones that are only there for a test.</summary>
        IReadOnlyList<string> Plugins { get; }

        /// <summary>The game's language, as in the names of its files. English is en.</summary>
        string Language { get; }

        /// <summary>One file from a .ba2 archive, or null if it isn't in there.</summary>
        /// <param name="name">Its place in the Data folder, with forward slashes. Capitals don't matter.</param>
        byte[] ReadArchived(string archive, string name);
    }
}
