using System;
using System.Collections.Generic;
using System.Threading;

namespace ModTether.Core.LoadOrder
{
    /// <summary>
    /// Everything the app can ask about the order in which the game loads its plugins. The forms only know this interface and the
    /// plain data it hands out, and get it from LoadOrderFactory. Whatever goes wrong comes out as a LoadOrderException (or a cancel).
    /// </summary>
    public interface ILoadOrder
    {
        /// <summary>Reads everything afresh, in the order the game loads it: masters first, whatever the file says.</summary>
        List<PluginEntry> Load();

        /// <summary>The nearest order to this one that the game would really use, as it always loads masters first.</summary>
        List<PluginEntry> Arrange(IEnumerable<PluginEntry> plugins);

        /// <summary>How much of the game's limit is used by what is switched on, with the game's own plugins.</summary>
        PluginCount Count(IEnumerable<PluginEntry> plugins);

        /// <summary>What is wrong with one plugin where it is in this order. Empty if nothing is.</summary>
        List<PluginProblem> FindProblems(PluginEntry plugin, IList<PluginEntry> order);

        // ---- sorting

        /// <summary>Works out a better order, and why. Changes nothing. The first time can take some seconds.</summary>
        /// <param name="categoryOf">From a plugin's name to the category of its mod, or "".</param>
        /// <param name="progress">Told how many plugins have been read.</param>
        OrderPlan Plan(IList<PluginEntry> plugins, Func<string, string> categoryOf, IProgress<int> progress, CancellationToken stop);

        /// <summary>What the plugins change, if Plan has read it since the last Load. Otherwise null.</summary>
        PluginOverlaps Overlaps { get; }

        /// <summary>The user's rules, locks and options for sorting. SaveChoices keeps any changes.</summary>
        SortChoices Choices { get; }

        void SaveChoices();

        // ---- saving

        /// <summary>Writes the order, after keeping the one that was there. Throws if another program changed it since Load.</summary>
        void Save(IList<PluginEntry> plugins);

        /// <summary>True if another program changed the list since Load or Save.</summary>
        bool IsChangedOutside();

        /// <summary>True if there is an earlier order to go back to.</summary>
        bool CanUndo { get; }

        /// <summary>Puts back the order from before the last save. Plugins that came since keep their place after the one they follow now.</summary>
        void Undo();

        // ---- what the user has seen

        /// <summary>The plugins that weren't there when the user last checked the order. The very first time, none are.</summary>
        List<string> FindNew();

        /// <summary>The user has seen the order as it is now, so nothing in it is new any more.</summary>
        void MarkChecked();
    }
}
