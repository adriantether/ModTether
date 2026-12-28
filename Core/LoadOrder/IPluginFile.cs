using System.Collections.Generic;

namespace ModTether.Core.LoadOrder
{
    /// <summary>The game's own list of plugins, a line for each, with a star if it's on. The app hands one over, so nothing in here writes the file itself.</summary>
    public interface IPluginFile
    {
        List<string> ReadLines();
        void WriteLines(List<string> lines);
    }
}
