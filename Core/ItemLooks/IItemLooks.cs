using System.Collections.Generic;
using ModTether.Core.EasyEdits;

namespace ModTether.Core.ItemLooks
{
    /// <summary>
    /// Knows how one type of item gets its looks in a plugin: which models it has, and how to give a copy of it other materials. Armour and weapons do
    /// that in different ways, so each has a class of its own: see ArmourLooks and WeaponLooks. For another type, make another one, and add it to the
    /// list in EasyEditsEngine. What they share for reading plugins is in this folder.
    /// </summary>
    internal interface IItemLooks
    {
        /// <summary>The type of record that this is for, such as ARMO.</summary>
        string Type { get; }

        /// <summary>The other types of record that its looks are in.</summary>
        IReadOnlyList<string> UsedTypes { get; }

        /// <summary>The models of an item from the game or a mod.</summary>
        List<ItemModel> FindModels(ItemPlugins item);

        /// <summary>Gives a copy of that item other materials, by the names that its models have for them.</summary>
        void SetMaterials(ItemPlugins item, OwnItem own, Dictionary<string, ItemMaterial> materials);

        /// <summary>The numbers of the records that were made just for the looks of one that the user made.</summary>
        HashSet<uint> MadeFor(PluginFile mine, PluginRecord own);

        /// <summary>Changes the numbers of other records that have to do with looks, in the item itself or in one of UsedTypes.</summary>
        void Renumber(PluginRecord record, System.Func<uint, uint> change);
    }
}
