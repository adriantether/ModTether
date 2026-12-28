using System.Collections.Generic;

namespace ModTether.Core
{
    /// <summary>
    /// Finds the right place in the load order for a mod's plugins as it is installed. ModEngine only knows this, and works
    /// without one: the plugins are then simply added at the end.
    /// </summary>
    public interface IPluginPlacer
    {
        /// <summary>Called before anything is changed. Never throws.</summary>
        void Remember();

        /// <summary>Called when the plugins are in the list. Never throws: a mod isn't taken out again for want of a better place.</summary>
        /// <param name="isUpdate">True if they take over from an older version of the mod.</param>
        void Place(IList<string> plugins, bool isUpdate);
    }
}
