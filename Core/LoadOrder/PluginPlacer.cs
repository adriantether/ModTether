using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace ModTether.Core.LoadOrder
{
    /// <summary>
    /// Puts a mod's plugins where they belong as it is installed. An update keeps the place that the old version had, and stays
    /// switched off if the user had switched it off.
    /// </summary>
    internal class PluginPlacer : IPluginPlacer
    {
        private readonly string _data;
        private readonly IPluginFile _file;
        private List<string> _before = new List<string>();

        public PluginPlacer(string dataFolder, IPluginFile file)
        {
            _data = dataFolder;
            _file = file;
        }

        public void Remember()
        {
            try
            {
                _before = _file.ReadLines();
            }
            catch (Exception)
            {
                _before = new List<string>(); // Then they are placed as if they were new.
            }
        }

        public void Place(IList<string> plugins, bool isUpdate)
        {
            try
            {
                List<string> now = _file.ReadLines();
                List<string> names = _before.Select(PluginSorter.NameIn).Where(n => n != "").ToList();
                List<string> placed = PluginSorter.Settle(now, plugins, names, n => PluginReader.Read(Path.Combine(_data, n)));
                if (isUpdate)
                    KeepSwitchedOff(placed, plugins);
                if (!placed.SequenceEqual(now))
                    _file.WriteLines(placed);
            }
            catch (Exception)
            {
                // They are in the list already, at the end. The load order page shows it if that is the wrong place.
            }
        }

        private void KeepSwitchedOff(List<string> lines, IList<string> plugins)
        {
            foreach (string name in _before.Where(l => !l.Trim().StartsWith("*")).Select(PluginSorter.NameIn).Where(n => plugins.Contains(n, StringComparer.OrdinalIgnoreCase)))
            {
                int at = lines.FindIndex(l => PluginSorter.NameIn(l).Equals(name, StringComparison.OrdinalIgnoreCase));
                if (at >= 0)
                    lines[at] = PluginSorter.NameIn(lines[at]);
            }
        }
    }
}
