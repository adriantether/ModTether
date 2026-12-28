using System;
using System.Collections.Generic;
using System.Linq;

namespace ModTether.Core
{
    public class CategoryInfo
    {
        public string Name { get; set; }
        /// <summary>The category this one sits inside, or null at the top level.</summary>
        public string Parent { get; set; }
    }

    public enum DropPlace { Before, Inside, After }

    /// <summary>
    /// The user's categories, in order, with sub-categories. Names are unique, ignoring case.
    /// Mods refer to a category by name, so anything here that changes a name takes the mods along with it
    /// and returns the ones it changed, for saving.
    /// </summary>
    public class CategoryList
    {
        /// <summary>Always there, always last, and not stored in the list.</summary>
        public const string Uncategorised = "Uncategorised";

        /// <summary>The list that "Reset categories" goes back to.</summary>
        public static readonly string[] Defaults =
        {
            "Ammo", "Animation", "Armour", "Audio - Misc", "Audio - Music", "Audio - SFX", "Audio - Voice",
            "Body, Face, and Hair", "Bug Fixes", "Buildings", "Character Presets", "Cheats and God items", "Clothing",
            "Collectibles, Treasure Hunts, and Puzzles", "Companions", "Crafting - Equipment", "Crafting - Home/Settlement",
            "Crafting - Other", "Creatures", "ENB Presets", "Environment", "Factions", "Gameplay", "Immersion",
            "Items (Food, Drinks, Chems, etc)", "Locations - New", "Locations - Vanilla", "Miscellaneous",
            "Modders Resources and Tutorials", "Models and Textures", "New Lands", "NPC", "NPC - Vendors", "Overhauls",
            "Patches", "Performance", "Perks", "Pip-Boy", "Player Homes", "Player Settlement", "Poses", "Power Armour",
            "Quests and Adventures", "Radio", "ReShade Presets", "Saved Games", "Sim Settlements", "Sim Settlements 2",
            "Skills and Leveling", "Tattoos", "Transfer Settlement Blueprints", "User Interface", "Utilities", "Vehicles",
            "Videos and Trailers", "Visuals and Graphics", "VR", "Weapons", "Weapons and Armour", "Weather and Lighting"
        };

        // The names used by the first versions of this app.
        private static readonly Dictionary<string, string> OldNames = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "Graphical", "Visuals and Graphics" }, { "Companion", "Companions" }, { "Settlement", "Player Settlement" },
            { "Quests and Locations", "Quests and Adventures" }, { "Characters and Animation", "Animation" },
            { "Audio", "Audio - Misc" }, { "Interface", "User Interface" }, { "Tools and Frameworks", "Utilities" }
        };

        private readonly List<CategoryInfo> _items;

        public CategoryList(List<CategoryInfo> items)
        {
            _items = items;
        }

        public static List<CategoryInfo> CreateDefaults(IEnumerable<string> alsoKeep)
        {
            return Defaults
                .Concat(alsoKeep.Where(c => !OldNames.ContainsKey(c) && !Same(c, Uncategorised)))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .Select(c => new CategoryInfo { Name = c })
                .ToList();
        }

        private static bool Same(string a, string b)
        {
            return string.Equals(a, b, StringComparison.OrdinalIgnoreCase);
        }

        // ---------------------------------------------------------------- looking

        public CategoryInfo Find(string name)
        {
            return _items.FirstOrDefault(c => Same(c.Name, name));
        }

        public List<CategoryInfo> ChildrenOf(string parent)
        {
            // One whose parent has somehow gone is shown at the top level rather than lost.
            return _items.Where(c => parent == null ? c.Parent == null || Find(c.Parent) == null : Same(c.Parent, parent)).ToList();
        }

        /// <summary>Every category with how deep it sits, in the order they are shown.</summary>
        public List<KeyValuePair<CategoryInfo, int>> Flatten()
        {
            var all = new List<KeyValuePair<CategoryInfo, int>>();
            AddBelow(null, 0, all);
            return all;
        }

        private void AddBelow(string parent, int depth, List<KeyValuePair<CategoryInfo, int>> all)
        {
            foreach (CategoryInfo child in ChildrenOf(parent))
            {
                all.Add(new KeyValuePair<CategoryInfo, int>(child, depth));
                AddBelow(child.Name, depth + 1, all);
            }
        }

        /// <summary>All names in the order shown, ending with Uncategorised.</summary>
        public List<string> Names()
        {
            return Flatten().Select(c => c.Key.Name).Concat(new[] { Uncategorised }).ToList();
        }

        /// <summary>True if a category is the other one, or somewhere inside it.</summary>
        public bool IsWithin(string name, string outer)
        {
            for (CategoryInfo at = Find(name); at != null; at = at.Parent == null ? null : Find(at.Parent))
            {
                if (Same(at.Name, outer))
                    return true;
            }
            return false;
        }

        /// <summary>What is wrong with a new name, or null if it can be used.</summary>
        /// <param name="current">The category being renamed, or null for a new one.</param>
        public string CheckName(string name, string current)
        {
            if (string.IsNullOrWhiteSpace(name))
                return "Please type a name for the category.";
            if (name.StartsWith("*"))
                return "A category's name can't start with a star.";
            if (!Same(name, current) && (Find(name) != null || Same(name, Uncategorised)))
                return "There is already a category called " + name + ".";
            return null;
        }

        // ---------------------------------------------------------------- changing

        public void Add(string name, string parent)
        {
            _items.Add(new CategoryInfo { Name = name, Parent = parent });
        }

        public List<ModEntry> Rename(string from, string to, IEnumerable<ModEntry> mods)
        {
            CategoryInfo category = Find(from);
            string old = category.Name;
            foreach (CategoryInfo child in _items.Where(c => Same(c.Parent, old)))
                child.Parent = to;
            category.Name = to;
            return Relabel(mods, m => Same(m.Category, old), m => to);
        }

        /// <summary>Its mods and sub-categories move up to whatever it was in, or to Uncategorised at the top level.</summary>
        public List<ModEntry> Delete(string name, IEnumerable<ModEntry> mods)
        {
            CategoryInfo category = Find(name);
            foreach (CategoryInfo child in _items.Where(c => Same(c.Parent, category.Name)))
                child.Parent = category.Parent;
            _items.Remove(category);
            return Relabel(mods, m => Same(m.Category, category.Name), m => category.Parent ?? Uncategorised);
        }

        /// <summary>Moves a category, with everything inside it. False if it can't go there.</summary>
        public bool Move(string name, string target, DropPlace place)
        {
            CategoryInfo moving = Find(name);
            CategoryInfo to = Find(target);
            if (moving == null || to == null || IsWithin(target, name))
                return false;
            _items.Remove(moving);
            if (place == DropPlace.Inside)
            {
                moving.Parent = to.Name;
                _items.Add(moving);
            }
            else
            {
                moving.Parent = to.Parent;
                _items.Insert(_items.IndexOf(to) + (place == DropPlace.After ? 1 : 0), moving);
            }
            return true;
        }

        /// <summary>The categories that a reset would take away.</summary>
        public List<string> FindExtras()
        {
            return _items.Select(c => c.Name).Where(n => !Defaults.Contains(n, StringComparer.OrdinalIgnoreCase)).ToList();
        }

        /// <summary>Goes back to the standard list. Mods whose category is no longer there are sorted by name again.</summary>
        public List<ModEntry> Reset(IEnumerable<ModEntry> mods)
        {
            _items.Clear();
            _items.AddRange(CreateDefaults(new string[0]));
            List<ModEntry> changed = Relabel(mods, m => Find(m.Category) == null && !Same(m.Category, Uncategorised), m => ModNaming.GuessCategory(m.Name));
            changed.ForEach(m => m.Placed = false); // These are guesses again.
            return changed;
        }

        /// <summary>Deals with mods whose category isn't in the list, so that none can go missing from view.</summary>
        public List<ModEntry> FixUnknown(IEnumerable<ModEntry> mods)
        {
            return Relabel(mods, m => m.Category != Uncategorised && Find(m.Category) == null, m =>
            {
                string renamed;
                string category = OldNames.TryGetValue(m.Category ?? "", out renamed) ? renamed : m.Category;
                if (Find(category) != null)
                    return category;
                if (string.IsNullOrWhiteSpace(category) || Same(category, Uncategorised) || Defaults.Contains(category, StringComparer.OrdinalIgnoreCase))
                    return Uncategorised; // A standard category that the user has renamed or deleted.
                Add(category, null);
                return category;
            });
        }

        private static List<ModEntry> Relabel(IEnumerable<ModEntry> mods, Func<ModEntry, bool> which, Func<ModEntry, string> category)
        {
            var changed = new List<ModEntry>();
            foreach (ModEntry mod in mods)
            {
                if (!which(mod))
                    continue;
                string to = category(mod);
                if (to == mod.Category)
                    continue;
                mod.Category = to;
                if (Same(to, Uncategorised))
                    mod.Placed = false; // The place the user chose has gone.
                changed.Add(mod);
            }
            return changed;
        }
    }
}
