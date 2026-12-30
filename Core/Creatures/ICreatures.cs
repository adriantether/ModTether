using System.Collections.Generic;
using ModTether.Core.EasyEdits;

namespace ModTether.Core.Creatures
{
    /// <summary>
    /// Changes the numbers and colours of the game's creatures, and makes copies of them. The changes go in a small plugin of their own in the user's
    /// project, apart from the one for weapons and armour. It doesn't put anything in the world. The forms only know this interface and the plain data it
    /// hands out, and get it from CreaturesFactory. Whatever goes wrong comes out as a CreaturesException.
    /// </summary>
    public interface ICreatures
    {
        /// <summary>Every creature with numbers of its own, by name, as it is in the user's game now, with the changes that were made here.</summary>
        List<Creature> Load();

        /// <summary>Plugins that Load could not read. Their changes are missing from the list.</summary>
        List<string> Unread { get; }

        /// <summary>What is wrong with these values, or null.</summary>
        string Check(CreatureValues values);

        /// <summary>Puts a change in the plugin, and makes that if it isn't there yet.</summary>
        void Save(Creature creature, CreatureValues values);

        /// <summary>Makes a new creature that is a copy of another. The one it's copied from stays as it is. It gets the original's colours.</summary>
        Creature MakeOwn(Creature original, CreatureValues values);

        /// <summary>Takes this creature's changes out again, its colours too. One that the user made is deleted. The plugin goes if there's nothing left in it.</summary>
        void Undo(Creature creature);

        /// <summary>Its models, with the materials that the game gives them. If it can't have another colour, the error says why.</summary>
        List<ItemModel> FindModels(Creature creature);

        /// <summary>A name for the files with its colours, that no other creature in the project has.</summary>
        string LookName(Creature creature);

        /// <summary>Gives it other materials, by the names that its models have for them. They take the place of any that it got here before.</summary>
        void SetMaterials(Creature creature, Dictionary<string, ItemMaterial> materials);

        /// <summary>Gives it its own colours back. The numbers stay as they are.</summary>
        void TakeOffMaterials(Creature creature);

        /// <summary>Why a creature can't go in this project, as it's from another add-on, or null if it can.</summary>
        string WhyNotHere(Creature creature);

        /// <summary>The file name of the plugin with the changes, or null if there are none yet.</summary>
        string PluginName { get; }
    }
}
