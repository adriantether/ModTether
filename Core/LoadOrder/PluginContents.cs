using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;

namespace ModTether.Core.LoadOrder
{
    /// <summary>
    /// Finds out which things from its masters a plugin changes. A plugin is a row of records, some of them in groups. Each record
    /// has a number that says which file it first came from, so only those numbers are read, and everything else is skipped.
    /// </summary>
    internal static class PluginContents
    {
        private const int HeaderSize = 24; // The same for a record and a group.

        private static readonly ConcurrentDictionary<string, KeyValuePair<string, HashSet<long>>> Known =
            new ConcurrentDictionary<string, KeyValuePair<string, HashSet<long>>>(StringComparer.OrdinalIgnoreCase);
        private static readonly ConcurrentDictionary<string, int> MasterNumbers = new ConcurrentDictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        /// <summary>The same number stands for the same thing in every plugin. Empty if the file can't be read.</summary>
        public static HashSet<long> ReadChanges(string path, IList<string> masters, CancellationToken stop)
        {
            try
            {
                var file = new FileInfo(path);
                if (!file.Exists)
                    return new HashSet<long>();
                string stamp = file.Length + " " + file.LastWriteTimeUtc.Ticks;
                if (Known.TryGetValue(path, out KeyValuePair<string, HashSet<long>> known) && known.Key == stamp)
                    return known.Value;
                HashSet<long> changes = Read(path, masters.Select(NumberOf).ToArray(), stop);
                Known[path] = new KeyValuePair<string, HashSet<long>>(stamp, changes);
                return changes;
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
            return new HashSet<long>();
        }

        private static int NumberOf(string master)
        {
            return MasterNumbers.GetOrAdd(master, name => Interlocked.Increment(ref _nextNumber));
        }

        private static int _nextNumber;

        private static HashSet<long> Read(string path, int[] masters, CancellationToken stop)
        {
            var changes = new HashSet<long>();
            using (var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite, 1 << 16))
            {
                long length = stream.Length;
                var header = new byte[HeaderSize];
                long at = 0;
                int count = 0;
                while (at + HeaderSize <= length)
                {
                    if (++count % 4096 == 0)
                        stop.ThrowIfCancellationRequested();
                    stream.Position = at;
                    if (!Fill(stream, header))
                        break;
                    string type = Encoding.ASCII.GetString(header, 0, 4);
                    if (type == "GRUP")
                    {
                        at += HeaderSize; // Step inside. What it holds comes straight after, and so does the next group.
                        continue;
                    }
                    if (at == 0 && type != "TES4")
                        break; // It isn't a plugin.
                    uint number = BitConverter.ToUInt32(header, 12);
                    int from = (int)(number >> 24);
                    if (type != "TES4" && from < masters.Length)
                        changes.Add(((long)masters[from] << 32) | (number & 0xFFFFFF));
                    at += HeaderSize + (long)BitConverter.ToUInt32(header, 4);
                }
            }
            return changes;
        }

        private static bool Fill(Stream stream, byte[] buffer)
        {
            int have = 0;
            while (have < buffer.Length)
            {
                int got = stream.Read(buffer, have, buffer.Length - have);
                if (got == 0)
                    return false;
                have += got;
            }
            return true;
        }
    }

    /// <summary>Which plugins change the same things, and how many.</summary>
    public class PluginOverlaps
    {
        private readonly Dictionary<string, int> _changes = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, Dictionary<string, int>> _shared = new Dictionary<string, Dictionary<string, int>>(StringComparer.OrdinalIgnoreCase);

        /// <param name="changes">From each plugin's name to what it changes.</param>
        public PluginOverlaps(IEnumerable<KeyValuePair<string, HashSet<long>>> changes)
        {
            var changedBy = new Dictionary<long, List<string>>();
            foreach (KeyValuePair<string, HashSet<long>> plugin in changes)
            {
                _changes[plugin.Key] = plugin.Value.Count;
                _shared[plugin.Key] = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
                foreach (long thing in plugin.Value)
                {
                    if (!changedBy.TryGetValue(thing, out List<string> others))
                        changedBy[thing] = others = new List<string>(1);
                    foreach (string other in others)
                    {
                        _shared[plugin.Key].TryGetValue(other, out int before);
                        _shared[plugin.Key][other] = _shared[other][plugin.Key] = before + 1;
                    }
                    others.Add(plugin.Key);
                }
            }
        }

        /// <summary>How many things from other plugins this one changes.</summary>
        public int Changes(string plugin)
        {
            return _changes.TryGetValue(plugin, out int count) ? count : 0;
        }

        /// <summary>The plugins that change some of the same things, and how many of them.</summary>
        public IReadOnlyDictionary<string, int> With(string plugin)
        {
            return _shared.TryGetValue(plugin, out Dictionary<string, int> found) ? found : new Dictionary<string, int>();
        }
    }
}
