using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using ModTether.Core;

namespace ModTether.Forms
{
    // The part of the main window that deals with categories.
    partial class MainForm
    {
        private CategoryList _categories;
        private string _menuCategory;
        private Font _ghostFont;

        private void LoadCategories()
        {
            if (_settings.Categories == null || _settings.Categories.Count == 0)
                _settings.Categories = CategoryList.CreateDefaults(_settings.CustomCategories);
            _settings.CustomCategories = new List<string>();
            _categories = new CategoryList(_settings.Categories);
            _ghostFont = new Font(treeMods.Font, FontStyle.Italic);
            menuHideEmpty.Checked = _settings.HideEmptyCategories;
        }

        private List<ModEntry> EveryMod()
        {
            return _engine == null ? new List<ModEntry>() : _engine.Mods;
        }

        /// <summary>Moves mods from the first versions' categories to the matching new ones.</summary>
        private void FixCategories()
        {
            int before = _settings.Categories.Count;
            foreach (ModEntry mod in _categories.FixUnknown(EveryMod()))
                SaveMod(mod);
            if (_settings.Categories.Count != before)
                SaveSettings();
        }

        private void ShowCategoriesAgain(IEnumerable<ModEntry> changed)
        {
            foreach (ModEntry mod in changed)
                SaveMod(mod);
            SaveSettings();
            FillCategories();
            FillTree();
        }

        // ---------------------------------------------------------------- the list on the left

        /// <summary>Every item in the list, top to bottom.</summary>
        private IEnumerable<TreeNode> AllNodes(bool onlyVisible = false)
        {
            return Below(treeMods.Nodes, onlyVisible);
        }

        private static IEnumerable<TreeNode> Below(TreeNodeCollection nodes, bool onlyVisible)
        {
            foreach (TreeNode node in nodes)
            {
                yield return node;
                if (onlyVisible && !node.IsExpanded)
                    continue;
                foreach (TreeNode child in Below(node.Nodes, onlyVisible))
                    yield return child;
            }
        }

        private static TreeNode CreateGroup(string key, string title, string icon)
        {
            return new TreeNode(title) { Name = key, ImageKey = icon, SelectedImageKey = icon };
        }

        /// <summary>Returns the node of the mod being shown, if it is one of these.</summary>
        private TreeNode AddMods(TreeNode group, IEnumerable<ModEntry> mods)
        {
            TreeNode selected = null;
            foreach (ModEntry mod in mods)
            {
                var node = new TreeNode { Tag = mod };
                MarkNode(node);
                group.Nodes.Add(node);
                if (mod == _current)
                    selected = node;
            }
            return selected;
        }

        private const string GhostKey = "*ghost";

        private static bool IsGhost(TreeNode node)
        {
            return node != null && node.Name == GhostKey;
        }

        private TreeNode FindGhost(ModEntry mod)
        {
            return AllNodes().FirstOrDefault(n => n.Tag == mod && IsGhost(n));
        }

        /// <summary>Faded copies, showing where mods will go once they are installed.</summary>
        private void AddGhosts(TreeNode group, IEnumerable<ModEntry> mods)
        {
            foreach (ModEntry mod in mods)
            {
                var node = new TreeNode { Name = GhostKey, Tag = mod, NodeFont = _ghostFont };
                MarkNode(node);
                group.Nodes.Add(node);
            }
        }

        /// <summary>Adds the count to a group's title, greys it out if empty, and opens it unless the user had closed it.</summary>
        private void FinishGroup(TreeNode group, HashSet<string> closed)
        {
            int mods = Below(group.Nodes, false).Count(n => n.Tag is ModEntry && !IsGhost(n));
            if (mods > 0)
                group.Text += "  (" + mods + ")";
            else if (group.Nodes.Count == 0)
                group.ForeColor = _theme.Muted;
            if (!closed.Contains(group.Name))
                group.Expand();
        }

        private TreeNode AddCategoryNodes(TreeNodeCollection nodes, string parent, ILookup<string, ModEntry> mods,
            ILookup<string, ModEntry> ghosts, bool hideEmpty, HashSet<string> closed)
        {
            TreeNode selected = null;
            IEnumerable<string> names = _categories.ChildrenOf(parent).Select(c => c.Name);
            if (parent == null)
                names = names.Concat(new[] { CategoryList.Uncategorised });
            foreach (string name in names)
            {
                TreeNode group = CreateGroup(name, name, StatusIcons.Category);
                if (name != CategoryList.Uncategorised)
                    selected = AddCategoryNodes(group.Nodes, name, mods, ghosts, hideEmpty, closed) ?? selected;
                selected = AddMods(group, mods[name]) ?? selected;
                AddGhosts(group, ghosts[name]);
                if (hideEmpty && group.Nodes.Count == 0)
                    continue;
                FinishGroup(group, closed);
                nodes.Add(group);
            }
            return selected;
        }

        // ---------------------------------------------------------------- menus

        private void ShowCategoryMenu(TreeNode node, Point location)
        {
            if (node.Name == WaitingKey || node.Name == PackKey)
                return;
            _menuCategory = node.Name;
            bool own = _categories.Find(_menuCategory) != null;
            menuCategoryRename.Enabled = own;
            menuCategoryAdd.Enabled = own;
            menuCategoryDelete.Enabled = own;
            contextCategory.Show(treeMods, location);
        }

        private void menuCategories_Click(object sender, EventArgs e)
        {
            SaveNotes();
            var changed = new HashSet<ModEntry>();
            using (var form = new CategoriesForm(_categories, EveryMod(), changed, _theme))
                form.ShowDialog(this);
            ShowCategoriesAgain(changed);
        }

        private void menuHideEmpty_Click(object sender, EventArgs e)
        {
            _settings.HideEmptyCategories = !_settings.HideEmptyCategories;
            menuHideEmpty.Checked = _settings.HideEmptyCategories;
            SaveSettings();
            FillTree();
        }

        private void menuResetCategories_Click(object sender, EventArgs e)
        {
            SaveNotes();
            List<ModEntry> changed = CategoryActions.Reset(this, _categories, EveryMod());
            if (changed != null)
                ShowCategoriesAgain(changed);
        }

        private void menuCategoryRename_Click(object sender, EventArgs e)
        {
            RunCategoryAction(CategoryActions.Rename(this, _categories, _menuCategory, EveryMod(), _theme));
        }

        private void menuCategoryAdd_Click(object sender, EventArgs e)
        {
            RunCategoryAction(CategoryActions.Add(this, _categories, _menuCategory, _theme));
        }

        private void menuCategoryDelete_Click(object sender, EventArgs e)
        {
            RunCategoryAction(CategoryActions.Delete(this, _categories, _menuCategory, EveryMod()));
        }

        /// <param name="changed">The mods that were changed, or null if the user cancelled.</param>
        private void RunCategoryAction(List<ModEntry> changed)
        {
            if (changed != null)
                ShowCategoriesAgain(changed);
        }
    }
}
