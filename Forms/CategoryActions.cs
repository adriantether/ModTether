using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using ModTether.Core;

namespace ModTether.Forms
{
    /// <summary>
    /// Asks what is needed and then changes the categories. Used by both the main window and the categories window.
    /// Each returns the mods it changed, or null if the user cancelled.
    /// </summary>
    internal static class CategoryActions
    {
        private static readonly string Line = Environment.NewLine;

        /// <param name="parent">Null for a top-level category.</param>
        public static List<ModEntry> Add(IWin32Window owner, CategoryList categories, string parent, Theme theme)
        {
            string name = AskName(owner, categories, parent == null ? "New category" : "New sub-category in " + parent, null, theme);
            if (name == null)
                return null;
            categories.Add(name, parent);
            return new List<ModEntry>();
        }

        public static List<ModEntry> Rename(IWin32Window owner, CategoryList categories, string category, IEnumerable<ModEntry> mods, Theme theme)
        {
            string name = AskName(owner, categories, "Rename " + category, category, theme);
            return name == null || name == category ? null : categories.Rename(category, name, mods);
        }

        public static List<ModEntry> Delete(IWin32Window owner, CategoryList categories, string category, IList<ModEntry> mods)
        {
            int count = mods.Count(m => string.Equals(m.Category, category, StringComparison.OrdinalIgnoreCase));
            int children = categories.ChildrenOf(category).Count;
            string parent = categories.Find(category).Parent;
            string question = "Delete the category " + category + "?" + Line + Line
                + (count == 0 ? "" : "The " + (count == 1 ? "mod" : count + " mods") + " in it will move to " + (parent ?? CategoryList.Uncategorised) + ". ")
                + (children == 0 ? "" : "Its sub-categories will be kept, and move up a level. ")
                + "No mods will be deleted or uninstalled.";
            return ThemedMessage.Show(owner, question, "Delete category", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes
                ? categories.Delete(category, mods)
                : null;
        }

        public static List<ModEntry> Reset(IWin32Window owner, CategoryList categories, IList<ModEntry> mods)
        {
            List<string> extras = categories.FindExtras();
            int moving = mods.Count(m => extras.Contains(m.Category, StringComparer.OrdinalIgnoreCase));
            string question = "Go back to the standard list of " + CategoryList.Defaults.Length + " categories?" + Line + Line
                + "Any you deleted will come back, and the order and sub-categories will be reset."
                + (extras.Count == 0 ? "" : Line + Line + "These aren't on the standard list, and will go:" + Line
                    + string.Join(Line, extras.Take(12).Select(n => "  -  " + n)) + (extras.Count > 12 ? Line + "  ...and " + (extras.Count - 12) + " more" : ""))
                + (moving == 0 ? "" : Line + Line + (moving == 1 ? "1 mod in them" : moving + " mods in them") + " will be sorted into the standard categories by name.")
                + Line + Line + "No mods will be deleted or uninstalled. This can't be undone.";
            return ThemedMessage.Show(owner, question, "Reset categories", MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2) == DialogResult.Yes
                ? categories.Reset(mods)
                : null;
        }

        private static string AskName(IWin32Window owner, CategoryList categories, string title, string current, Theme theme)
        {
            using (var form = new CategoryNameForm(title, current, name => categories.CheckName(name, current), theme))
                return form.ShowDialog(owner) == DialogResult.OK ? form.GetName() : null;
        }
    }
}
