using System;
using System.Collections.Generic;
using System.Linq;

namespace ModTether.Core.LoadOrder
{
    /// <summary>Why one plugin goes before another. The strongest comes first: a weaker one gives way if they disagree.</summary>
    internal enum OrderReason : byte { Needed, UserRule, Overlap, Kind }

    /// <summary>A plugin that the plan moves, and why.</summary>
    public class PlannedMove
    {
        public PluginEntry Plugin { get; set; }
        /// <summary>Its place in the list, counted from 1.</summary>
        public int From { get; set; }
        public int To { get; set; }
        public string Why { get; set; }
    }

    public class OrderPlan
    {
        public List<PluginEntry> Order { get; set; }
        public List<PlannedMove> Moves { get; } = new List<PlannedMove>();
    }

    /// <summary>
    /// Works out a better order. Everything that is known is written down as "this one goes before that one", strongest reason
    /// first, leaving out any that would contradict what is there already. Then the plugins are put in an order that agrees with
    /// all of it and is otherwise the one the user has: a topological sort.
    /// </summary>
    internal class OrderPlanner
    {
        private readonly List<PluginEntry> _now;
        private readonly SortChoices _rules;
        private readonly PluginOverlaps _overlaps;
        private readonly Func<PluginEntry, PluginKind> _kindOf;
        private readonly Dictionary<PluginEntry, int> _place;
        private readonly Dictionary<string, int> _byName = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        private readonly OrderReason?[,] _reasons; // [a, b] is why a goes before b.
        private readonly ulong[][] _after; // Row a has a bit for each plugin that has to come somewhere after a.

        /// <param name="overlaps">Null to leave out what the plugins change.</param>
        /// <param name="kindOf">Null to leave out what kind of mod they are.</param>
        public OrderPlanner(IEnumerable<PluginEntry> plugins, SortChoices rules, PluginOverlaps overlaps, Func<PluginEntry, PluginKind> kindOf)
        {
            _now = PluginSorter.Group(plugins);
            _rules = rules;
            _overlaps = overlaps;
            _kindOf = kindOf;
            _place = Enumerable.Range(0, _now.Count).ToDictionary(i => _now[i], i => i);
            for (int i = 0; i < _now.Count; i++)
                _byName[_now[i].Name] = i;
            _reasons = new OrderReason?[_now.Count, _now.Count];
            _after = Enumerable.Range(0, _now.Count).Select(i => new ulong[_now.Count / 64 + 1]).ToArray();
        }

        public OrderPlan Plan()
        {
            // Always gone through by name, so that the same plugins give the same answer whatever order they are in now.
            int[] byName = Enumerable.Range(0, _now.Count).OrderBy(i => _now[i].Name, StringComparer.OrdinalIgnoreCase).ToArray();
            foreach (int plugin in byName)
                AddAll(_now[plugin].Header.Masters, plugin, OrderReason.Needed);
            foreach (int plugin in byName)
                AddAll(_rules.For(_now[plugin].Name), plugin, OrderReason.UserRule);
            // The rest is only advice, so it doesn't touch what the user has locked, or what isn't in use.
            int[] free = byName.Where(i => _now[i].IsOn && _now[i].IsThere && !_rules.IsLocked(_now[i].Name)).ToArray();
            if (_overlaps != null)
                AddOverlaps(free);
            if (_kindOf != null)
                AddKinds(free);

            List<int> order = Follow(Enumerable.Range(0, _now.Count), reason => true);
            if (_now.Any(p => _rules.IsLocked(p.Name)))
            {
                order = KeepLocked(order);
                order = Follow(order, reason => reason == OrderReason.Needed || reason == OrderReason.UserRule);
            }
            var plan = new OrderPlan { Order = order.Select(i => _now[i]).ToList() };
            Explain(plan, order);
            return plan;
        }

        // ---------------------------------------------------------------- what goes before what

        private void AddAll(IEnumerable<string> before, int plugin, OrderReason reason)
        {
            foreach (string name in before)
            {
                if (_byName.TryGetValue(name, out int other))
                    Add(other, plugin, reason);
            }
        }

        /// <summary>Of two that change the same things, the one that changes less goes later. Otherwise it would hardly show in the game.</summary>
        private void AddOverlaps(int[] plugins)
        {
            var allowed = new HashSet<int>(plugins);
            foreach (int plugin in plugins)
            {
                int own = _overlaps.Changes(_now[plugin].Name);
                foreach (string name in _overlaps.With(_now[plugin].Name).Keys.OrderBy(n => n, StringComparer.OrdinalIgnoreCase))
                {
                    if (_byName.TryGetValue(name, out int other) && allowed.Contains(other) && own > _overlaps.Changes(name))
                        Add(plugin, other, OrderReason.Overlap);
                }
            }
        }

        private void AddKinds(int[] plugins)
        {
            ILookup<PluginKind, int> kinds = plugins.ToLookup(i => _kindOf(_now[i]));
            foreach (int early in kinds[PluginKind.Early])
            {
                foreach (int other in kinds[PluginKind.Normal].Concat(kinds[PluginKind.Late]))
                    Add(early, other, OrderReason.Kind);
            }
            foreach (int normal in kinds[PluginKind.Normal])
            {
                foreach (int late in kinds[PluginKind.Late])
                    Add(normal, late, OrderReason.Kind);
            }
        }

        private void Add(int first, int second, OrderReason reason)
        {
            // The game keeps masters and ordinary plugins apart by itself.
            if (first == second || _now[first].Header.IsMaster != _now[second].Header.IsMaster || IsAfter(second, first) || _reasons[first, second] != null)
                return;
            _reasons[first, second] = reason;
            if (IsAfter(first, second))
                return;
            ulong[] reach = _after[second];
            for (int i = 0; i < _now.Count; i++)
            {
                if (i != first && !IsAfter(i, first))
                    continue;
                ulong[] row = _after[i];
                for (int w = 0; w < row.Length; w++)
                    row[w] |= reach[w];
                row[second / 64] |= 1UL << (second % 64);
            }
        }

        private bool IsAfter(int first, int second)
        {
            return (_after[first][second / 64] & (1UL << (second % 64))) != 0;
        }

        // ---------------------------------------------------------------- putting them in order

        /// <summary>Keeps the order given, except that whatever has to be before a plugin is put in front of it.</summary>
        private List<int> Follow(IEnumerable<int> plugins, Func<OrderReason, bool> counts)
        {
            List<int> all = plugins.ToList();
            var order = new List<int>();
            var placed = new bool[_now.Count];
            foreach (int start in all)
            {
                // A stack of its own, as a chain of thousands of light plugins would be too deep for the program's.
                var path = new Stack<KeyValuePair<int, int>>();
                path.Push(new KeyValuePair<int, int>(start, 0));
                while (path.Count > 0)
                {
                    KeyValuePair<int, int> step = path.Pop();
                    int plugin = step.Key;
                    if (placed[plugin])
                        continue;
                    int next = step.Value;
                    while (next < all.Count && (placed[all[next]] || _reasons[all[next], plugin] == null || !counts(_reasons[all[next], plugin].Value)))
                        next++;
                    if (next < all.Count)
                    {
                        path.Push(new KeyValuePair<int, int>(plugin, next + 1));
                        path.Push(new KeyValuePair<int, int>(all[next], 0));
                        continue;
                    }
                    placed[plugin] = true;
                    order.Add(plugin);
                }
            }
            return order;
        }

        /// <summary>Locked plugins go back to the number they had, and the others fill the places around them.</summary>
        private List<int> KeepLocked(List<int> order)
        {
            var others = new Queue<int>(order.Where(i => !_rules.IsLocked(_now[i].Name)));
            return Enumerable.Range(0, _now.Count).Select(i => _rules.IsLocked(_now[i].Name) ? i : others.Dequeue()).ToList();
        }

        // ---------------------------------------------------------------- explaining it

        private void Explain(OrderPlan plan, List<int> order)
        {
            var newPlace = new int[_now.Count];
            for (int i = 0; i < order.Count; i++)
                newPlace[order[i]] = i;
            HashSet<int> still = FindUnmoved(order);
            for (int i = 0; i < _now.Count; i++)
            {
                if (still.Contains(i))
                    continue;
                plan.Moves.Add(new PlannedMove { Plugin = _now[i], From = i + 1, To = newPlace[i] + 1, Why = FindReason(i, newPlace, still) });
            }
            plan.Moves.Sort((a, b) => a.To.CompareTo(b.To));
        }

        /// <summary>The most plugins that can be seen as staying where they are while the rest move around them.</summary>
        private static HashSet<int> FindUnmoved(List<int> order)
        {
            // The longest run of plugins that are in the same order as before.
            var ends = new List<int>(); // For each length, the place in "order" of the run that ends lowest.
            var previous = new int[order.Count];
            for (int i = 0; i < order.Count; i++)
            {
                int low = 0;
                int high = ends.Count;
                while (low < high)
                {
                    int middle = (low + high) / 2;
                    if (order[ends[middle]] < order[i])
                        low = middle + 1;
                    else
                        high = middle;
                }
                previous[i] = low == 0 ? -1 : ends[low - 1];
                if (low == ends.Count)
                    ends.Add(i);
                else
                    ends[low] = i;
            }
            var still = new HashSet<int>();
            for (int i = ends.Count == 0 ? -1 : ends[ends.Count - 1]; i >= 0; i = previous[i])
                still.Add(order[i]);
            return still;
        }

        /// <summary>The strongest reason that was broken before and isn't now, in words.</summary>
        private string FindReason(int plugin, int[] newPlace, HashSet<int> still)
        {
            string found = null;
            int best = int.MaxValue;
            for (int other = 0; other < _now.Count; other++)
            {
                bool wasBefore = other < plugin;
                if (other == plugin || wasBefore == newPlace[other] < newPlace[plugin])
                    continue; // Those two are still the same way round.
                OrderReason? reason = wasBefore ? _reasons[plugin, other] : _reasons[other, plugin];
                if (reason == null)
                    continue;
                int rank = (int)reason.Value * 2 + (still.Contains(other) ? 0 : 1);
                if (rank >= best)
                    continue;
                best = rank;
                found = Say(plugin, other, wasBefore, reason.Value);
            }
            return found ?? "Moves along with the others";
        }

        /// <param name="goesUp">True if the plugin goes above the other one now.</param>
        private string Say(int plugin, int other, bool goesUp, OrderReason reason)
        {
            string name = _now[other].Name;
            switch (reason)
            {
                case OrderReason.Needed:
                    return goesUp ? "Above " + name + ", which needs it" : "Below " + name + ", which it needs";
                case OrderReason.UserRule:
                    return goesUp ? "Your rule: " + name + " comes after it" : "Your rule: after " + name;
                case OrderReason.Overlap:
                    int shared = _overlaps.With(_now[plugin].Name)[name];
                    return (goesUp ? "Above " + name + ", which changes less" : "Below " + name + ", which changes more") + " (" + shared.ToString("N0") + (shared == 1 ? " thing" : " things") + " in common)";
                default:
                    PluginKind kind = _kindOf(_now[plugin]);
                    return kind == PluginKind.Early ? "Fixes, frameworks and textures usually go early" : kind == PluginKind.Late ? "Patches usually go late"
                        : goesUp ? "Above " + name + ", as patches usually go late" : "Below " + name + ", as fixes, frameworks and textures usually go early";
            }
        }
    }
}
