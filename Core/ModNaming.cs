using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;

namespace ModTether.Core
{
    /// <summary>Works out a mod's name, version, Nexus number and likely category from its file name.</summary>
    public static class ModNaming
    {
        // Place Fallout4 1.11.240 - latest release_9424_1.22.1.1240_2026-08-22T11-55Z_ZqhX1JJXn
        private static readonly Regex NewStyle = new Regex(
            @"^(?<name>.+?)[ _-](?<id>\d+)[ _-](?<ver>[^ _]+)[ _-]\d{4}-\d\d-\d\dT\d\d-\d\dZ[ _-][A-Za-z0-9-]+$");

        // Armorsmith Extended-2228-4-6-1700000000
        private static readonly Regex OldStyle = new Regex(
            @"^(?<name>.+?)-(?<id>\d+)-(?<ver>.+)-\d{9,11}$");

        private static readonly Regex GameVersionInName = new Regex(@"(?<![\d.])1\.(10|11|12)\.\d{1,4}(?![\d.]*\d)");

        // Checked in this order; the first match wins, so the more particular ones come first.
        private static readonly KeyValuePair<string, string>[] Keywords =
        {
            Pair("Sim Settlements 2", @"sim settlements 2|\bss2\b"),
            Pair("Sim Settlements", @"sim settlements"),
            Pair("Transfer Settlement Blueprints", @"blueprint"),
            Pair("Utilities", @"f4se|script extender|mod configuration menu|\bmcm\b|address library|framework|bodyslide|\baaf\b|buffout"),
            Pair("ENB Presets", @"\benb\b"),
            Pair("ReShade Presets", @"reshade"),
            Pair("VR", @"\bvr\b"),
            Pair("Power Armour", @"power ?armou?r"),
            Pair("Pip-Boy", @"pip-?boy"),
            Pair("Bug Fixes", @"unofficial|\bbugs?\b|\bfix(es|ed)?\b"),
            Pair("Patches", @"\bpatch(es)?\b"),
            Pair("Performance", @"performance|\bfps\b|optimi[sz]|previs"),
            Pair("Player Homes", @"player home|\bhomes?\b|\bhouse\b|\bbunker\b"),
            Pair("Player Settlement", @"settle|workshop|place (everywhere|anywhere|fallout ?4)|\bcamp\b|homemaker|scrap"),
            Pair("Buildings", @"building"),
            Pair("Companions", @"companion|follower|dogmeat|\bpiper\b|\bcait\b|\bcurie\b|\bheather\b|\bivy\b|nick valentine"),
            Pair("Tattoos", @"tattoo"),
            Pair("Poses", @"\bposes?\b"),
            Pair("Character Presets", @"\bpresets?\b"),
            Pair("Body, Face, and Hair", @"\bbody\b|\bcbbe\b|\bhair|\bface|\bskin\b|\beyes\b|looksmenu|makeup"),
            Pair("Animation", @"animation|\bidles?\b"),
            Pair("Weather and Lighting", @"weather|\blight(s|ing)?\b|\bsky\b|\bfog\b|storm"),
            Pair("Radio", @"\bradio\b"),
            Pair("Audio - Music", @"music|soundtrack"),
            Pair("Audio - Voice", @"\bvoice"),
            Pair("Audio - SFX", @"\bsfx\b|sound|audio"),
            Pair("Weapons and Armour", @"weapons? (and|&) armou?r"),
            Pair("Ammo", @"\bammo\b|ammunition"),
            Pair("Weapons", @"weapon|rifle|pistol|\bguns?\b|sword|shotgun"),
            Pair("Armour", @"armou?r"),
            Pair("Clothing", @"outfit|cloth|dress|uniform|backpack"),
            Pair("Vehicles", @"vehicle|\bcars?\b|motorcycle|vertibird"),
            Pair("Creatures", @"creature|deathclaw|animal|monster"),
            Pair("Cheats and God items", @"cheat|\bgod\b"),
            Pair("Perks", @"\bperks?\b"),
            Pair("Skills and Leveling", @"\bskills?\b|level(l)?ing|\bxp\b"),
            Pair("Factions", @"faction|brotherhood|minutemen|railroad|\braiders?\b"),
            Pair("NPC - Vendors", @"vendor|merchant"),
            Pair("NPC", @"\bnpcs?\b"),
            Pair("New Lands", @"new lands?\b|worldspace"),
            Pair("Quests and Adventures", @"quest|adventure"),
            Pair("Locations - New", @"location|dungeon|interiors|\bvault\b"),
            Pair("Environment", @"landscape|\btrees?\b|grass|water|foliage|environment"),
            Pair("Models and Textures", @"textur|\bmesh|\bhd\b|\b[248]k\b"),
            Pair("Visuals and Graphics", @"graphic|visual"),
            Pair("User Interface", @"\bui\b|\bhud\b|def_ui|interface|\bmenu\b|\bmap\b|dialogue"),
            Pair("Crafting - Other", @"craft"),
            Pair("Items (Food, Drinks, Chems, etc)", @"\bfood\b|drink|\bchems?\b"),
            Pair("Overhauls", @"overhaul"),
            Pair("Immersion", @"immers|realis"),
            Pair("Gameplay", @"gameplay|difficulty|survival|loot|balance|combat|spawn")
        };

        private static KeyValuePair<string, string> Pair(string category, string pattern)
        {
            return new KeyValuePair<string, string>(category, pattern);
        }

        public static void FillFromFileName(ModEntry entry)
        {
            string stem = Path.GetFileNameWithoutExtension(entry.ArchiveFile);
            Match match = NewStyle.Match(stem);
            bool newStyle = match.Success;
            if (!newStyle)
                match = OldStyle.Match(stem);

            string name = stem;
            int id;
            if (match.Success && int.TryParse(match.Groups["id"].Value, out id))
            {
                name = match.Groups["name"].Value;
                entry.NexusId = id;
                string version = match.Groups["ver"].Value;
                entry.Version = newStyle ? version : version.Replace('-', '.');
            }
            entry.Name = Regex.Replace(name.Replace('_', ' '), @"\s+", " ").Trim(' ', '-');
            entry.Category = GuessCategory(entry.Name);
        }

        public static string GuessCategory(string name)
        {
            foreach (KeyValuePair<string, string> pair in Keywords)
            {
                if (Regex.IsMatch(name, pair.Value, RegexOptions.IgnoreCase))
                    return pair.Key;
            }
            return CategoryList.Uncategorised;
        }

        /// <summary>Compares versions number by number, so 1.10 is newer than 1.9. Above zero if a is newer.</summary>
        public static int CompareVersions(string a, string b)
        {
            List<long> left = Numbers(a);
            List<long> right = Numbers(b);
            for (int i = 0; i < Math.Max(left.Count, right.Count); i++)
            {
                int order = (i < left.Count ? left[i] : 0).CompareTo(i < right.Count ? right[i] : 0);
                if (order != 0)
                    return order;
            }
            return 0;
        }

        private static List<long> Numbers(string version)
        {
            var numbers = new List<long>();
            foreach (Match match in Regex.Matches(version ?? "", @"\d{1,18}"))
                numbers.Add(long.Parse(match.Value));
            return numbers;
        }

        /// <summary>A name without its numbers and punctuation, which often change between versions.</summary>
        public static string Letters(string name)
        {
            return Regex.Replace(name ?? "", @"\bv(?=\d)|[^\p{L}]", "", RegexOptions.IgnoreCase).ToLowerInvariant();
        }

        /// <summary>The game version a mod's name says it was built for, such as 1.11.240, or null.</summary>
        public static string TargetGameVersion(string name)
        {
            Match match = GameVersionInName.Match(name ?? "");
            return match.Success ? match.Value : null;
        }
    }
}
