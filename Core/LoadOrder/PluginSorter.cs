using System;
using System.Collections.Generic;
using System.Linq;

namespace ModTether.Core.LoadOrder
{
    /// <summary>
    /// The rules of a load order. There are only two that are always right: masters come before ordinary plugins, and a plugin
    /// comes after everything it is built on. The rest is the user's choice, so nothing else is ever moved.
    /// </summary>
    internal static class PluginSorter
    {
        /// <summary>Masters first, as the game does it, and otherwise the same order.</summary>
        public static List<PluginEntry> Group(IEnumerable<PluginEntry> plugins)
        {
            return plugins.OrderBy(p => p.Header.IsMaster ? 0 : 1).ToList(); // OrderBy keeps the order of equals.
        }

        /// <summary>What is wrong with one plugin where it is now, in plain words. Empty if nothing is, or if it's switched off.</summary>
        /// <param name="isInGame">True for one of the game's own plugins that is there.</param>
        public static List<PluginProblem> FindProblems(PluginEntry plugin, IList<PluginEntry> order, Func<string, bool> isInGame)
        {
            var problems = new List<PluginProblem>();
            if (!plugin.IsOn)
                return problems;
            if (!plugin.IsThere)
            {
                problems.Add(new PluginProblem { Text = "Its file isn't in the game folder" });
                return problems;
            }
            int at = order.IndexOf(plugin);
            foreach (string name in plugin.Header.Masters.Where(m => !isInGame(m)))
            {
                int master = IndexOf(order, name);
                if (master < 0 || !order[master].IsThere)
                    problems.Add(new PluginProblem { Text = "Needs " + name + ", which isn't installed" });
                else if (!order[master].IsOn)
                    problems.Add(new PluginProblem { Text = "Needs " + name + ", which is switched off" });
                else if (master > at)
                    problems.Add(new PluginProblem { Text = "Has to come after " + name, IsOrder = true });
            }
            return problems;
        }

        /// <summary>
        /// Finds the right place in the game's list for plugins that were just installed. One that was there before goes back to its
        /// old place, as the user may have chosen it. After that, only the new ones move, and only if they are on the wrong side of
        /// something they need or that needs them.
        /// </summary>
        /// <param name="lines">The list as it is now, one plugin to a line, with a star if it's on.</param>
        /// <param name="before">The names that were in it before the install, in order.</param>
        public static List<string> Settle(IEnumerable<string> lines, IList<string> added, IList<string> before, Func<string, PluginHeader> read)
        {
            List<string> result = lines.ToList();
            foreach (string name in before.Where(b => added.Contains(b, StringComparer.OrdinalIgnoreCase)))
                PutBack(result, name, before);

            Dictionary<string, PluginHeader> headers = result.Select(NameIn).Where(n => n != "").Distinct(StringComparer.OrdinalIgnoreCase)
                .ToDictionary(n => n, read, StringComparer.OrdinalIgnoreCase);
            foreach (string name in added)
            {
                int at = Find(result, name);
                if (at < 0)
                    continue;
                PluginHeader own = headers[NameIn(result[at])];
                int lastNeeded = LastIndex(result, i => headers.TryGetValue(NameIn(result[i]), out PluginHeader h) && h.IsMaster == own.IsMaster && Has(own.Masters, NameIn(result[i])));
                if (lastNeeded > at)
                    at = Move(result, at, lastNeeded + 1);
                int firstUser = result.FindIndex(l => headers.TryGetValue(NameIn(l), out PluginHeader h) && h.IsMaster == own.IsMaster && Has(h.Masters, name));
                if (firstUser >= 0 && firstUser < at)
                    Move(result, at, firstUser);
            }
            return result;
        }

        private static void PutBack(List<string> lines, string name, IList<string> before)
        {
            int at = Find(lines, name);
            if (at < 0)
                return;
            string line = lines[at];
            lines.RemoveAt(at);
            int place = before.ToList().FindIndex(b => b.Equals(name, StringComparison.OrdinalIgnoreCase));
            // Just after the nearest one that came before it and is still there, or else just before the nearest one after it.
            for (int i = place - 1; i >= 0; i--)
            {
                int neighbour = Find(lines, before[i]);
                if (neighbour >= 0)
                {
                    lines.Insert(neighbour + 1, line);
                    return;
                }
            }
            for (int i = place + 1; i < before.Count; i++)
            {
                int neighbour = Find(lines, before[i]);
                if (neighbour >= 0)
                {
                    lines.Insert(neighbour, line);
                    return;
                }
            }
            lines.Insert(at, line);
        }

        /// <param name="to">The index it goes in front of, counted before it is taken out.</param>
        private static int Move(List<string> lines, int from, int to)
        {
            string line = lines[from];
            lines.Insert(to, line);
            lines.RemoveAt(from < to ? from : from + 1);
            return from < to ? to - 1 : to;
        }

        /// <summary>The plugin a line of the game's file is about, or "" for a comment or an empty line.</summary>
        internal static string NameIn(string line)
        {
            string text = line.Trim();
            return text.StartsWith("#") ? "" : text.TrimStart('*').Trim();
        }

        private static int Find(List<string> lines, string name)
        {
            return lines.FindIndex(l => NameIn(l).Equals(name, StringComparison.OrdinalIgnoreCase));
        }

        private static int LastIndex(List<string> lines, Func<int, bool> fits)
        {
            for (int i = lines.Count - 1; i >= 0; i--)
            {
                if (fits(i))
                    return i;
            }
            return -1;
        }

        private static bool Has(List<string> names, string name)
        {
            return names.Contains(name, StringComparer.OrdinalIgnoreCase);
        }

        private static int IndexOf(IList<PluginEntry> order, string name)
        {
            for (int i = 0; i < order.Count; i++)
            {
                if (order[i].Name.Equals(name, StringComparison.OrdinalIgnoreCase))
                    return i;
            }
            return -1;
        }
    }
}
