using System;
using System.Collections.Generic;
using System.Windows.Forms;
using ModTether.Core;

namespace ModTether.Forms
{
    /// <summary>Lists all the categories, to put in order, rename, add to and delete.</summary>
    public partial class CategoriesForm : Form
    {
        private readonly CategoryList _categories;
        private readonly List<ModEntry> _mods;
        private readonly HashSet<ModEntry> _changed;
        private readonly Theme _theme;

        /// <param name="changed">Collects the mods whose category changes, for the main window to save.</param>
        internal CategoriesForm(CategoryList categories, List<ModEntry> mods, HashSet<ModEntry> changed, Theme theme)
        {
            InitializeComponent();
            AppFonts.ApplyTo(this);
            _categories = categories;
            _mods = mods;
            _changed = changed;
            _theme = theme;
            ApplyTheme();
            cardsCategories.Fill(categories, mods);
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            ApplyTheme(); // Again now the window exists, for the title bar and scroll bar.
        }

        private void ApplyTheme()
        {
            _theme.Apply(this);
            lblHelp.ForeColor = _theme.Muted;
            cardsCategories.UseTheme(_theme);
        }

        /// <param name="changed">The mods that were changed, or null if the user cancelled.</param>
        private void Finish(List<ModEntry> changed)
        {
            if (changed == null)
                return;
            _changed.UnionWith(changed);
            cardsCategories.Fill(_categories, _mods);
        }

        private void cardsCategories_RenameClicked(object sender, CategoryEventArgs e)
        {
            Finish(CategoryActions.Rename(this, _categories, e.Name, _mods, _theme));
        }

        private void cardsCategories_AddClicked(object sender, CategoryEventArgs e)
        {
            Finish(CategoryActions.Add(this, _categories, e.Name, _theme));
        }

        private void cardsCategories_DeleteClicked(object sender, CategoryEventArgs e)
        {
            Finish(CategoryActions.Delete(this, _categories, e.Name, _mods));
        }

        private void cardsCategories_Dropped(object sender, CategoryDropEventArgs e)
        {
            if (_categories.Move(e.Name, e.Target, e.Place))
                cardsCategories.Fill(_categories, _mods);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            List<ModEntry> changed = CategoryActions.Add(this, _categories, null, _theme);
            Finish(changed);
            if (changed != null)
                cardsCategories.ScrollToEnd();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            Finish(CategoryActions.Reset(this, _categories, _mods));
        }
    }
}
