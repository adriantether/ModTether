using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using ModTether.Core;

namespace ModTether.Forms
{
    // Importing themes made with the theme designer, and removing them again.
    public partial class MainForm
    {
        private readonly ThemeLibrary _themes = ThemeLibrary.Open();
        private readonly List<ToolStripMenuItem> _importedThemes = new List<ToolStripMenuItem>();

        /// <summary>Reads the imported themes again, and lists them in the Theme menu below the app's own.</summary>
        private void LoadThemes()
        {
            Theme.Imported = _themes.Load().Select(ThemeReader.Read).ToList();
            foreach (ToolStripMenuItem item in _importedThemes)
            {
                menuTheme.DropDownItems.Remove(item);
                item.Dispose();
            }
            _importedThemes.Clear();
            int place = menuTheme.DropDownItems.IndexOf(menuThemeSeparator) + 1;
            foreach (Theme theme in Theme.Imported)
            {
                var item = new ToolStripMenuItem(theme.Name.Replace("&", "&&")) { Tag = theme };
                item.Click += (sender, e) => ChooseTheme(theme);
                menuTheme.DropDownItems.Insert(place + _importedThemes.Count, item);
                _importedThemes.Add(item);
            }
            menuThemeImportSeparator.Visible = _importedThemes.Count > 0;
        }

        /// <summary>Ticks the theme in use, and offers to remove it if it's an imported one.</summary>
        private void MarkImportedTheme()
        {
            foreach (ToolStripMenuItem item in _importedThemes)
                item.Checked = item.Tag == _theme;
            menuThemeRemove.Enabled = _theme.IsImported;
            menuThemeRemove.Text = _theme.IsImported ? "&Remove " + _theme.Name.Replace("&", "&&") + "..." : "&Remove imported theme...";
        }

        private void menuThemeImport_Click(object sender, EventArgs e)
        {
            string path;
            using (var dialog = new OpenFileDialog())
            {
                dialog.Title = "Import a theme";
                dialog.Filter = "Themes (*" + ThemeFile.Extension + ")|*" + ThemeFile.Extension + "|JSON files (*.json)|*.json";
                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;
                path = dialog.FileName;
            }
            ImportTheme(path);
        }

        private void ImportTheme(string path)
        {
            try
            {
                string name = ThemeFile.Load(path).Name;
                if (Theme.All.Any(t => t.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
                    name += " (imported)"; // The app's own themes keep their names.
                if (_themes.Has(name) && ThemedMessage.Show(this, "You already have a theme called " + name + ". Replace it with this one?",
                    "Import theme", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;
                _themes.Import(path, name);
                LoadThemes();
                ChooseTheme(Theme.Find(name));
            }
            catch (InvalidDataException ex)
            {
                ThemedMessage.Show(this, ex.Message, "Import theme", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                ShowError("The theme could not be imported.", ex);
            }
        }

        private void menuThemeRemove_Click(object sender, EventArgs e)
        {
            if (!_theme.IsImported || ThemedMessage.Show(this,
                "Remove " + _theme.Name + " from ModTether?" + Environment.NewLine + Environment.NewLine
                    + "The file you imported it from stays where it is. ModTether goes back to the Scrapyard theme.",
                "Remove theme", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            try
            {
                _themes.Delete(_theme.Name);
                LoadThemes();
                ChooseTheme(Theme.Scrapyard);
            }
            catch (Exception ex)
            {
                ShowError("The theme could not be removed.", ex);
            }
        }
    }
}
