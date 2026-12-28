using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using ModTether.Core;

namespace ModTether.Forms
{
    // The part of the main window that exports and imports modpacks.
    partial class MainForm
    {
        private const string PackFilter = "Fallout 4 modpack (*.f4modpack.zip)|*.f4modpack.zip";

        private void menuModpack_DropDownOpening(object sender, EventArgs e)
        {
            menuImportPack.Enabled = _engine != null;
            menuExportPack.Visible = _pack != null;
            if (_pack != null)
                menuExportPack.Text = "&Export " + _pack.Name.Replace("&", "&&") + "...";
        }

        // Used by the Modpack menu and by a pack's right-click menu.
        private void menuExportPack_Click(object sender, EventArgs e)
        {
            if (_pack != null)
                ExportPack(_pack);
        }

        // ---------------------------------------------------------------- export

        private void ExportPack(Modpack pack)
        {
            SaveNotes();
            if (pack.Mods.Count == 0)
            {
                ShowInfo(pack.Name + " has no mods in it yet, so there is nothing to export.");
                return;
            }

            if (!CheckExportedBefore(pack))
                return;

            string path;
            using (var dialog = new SaveFileDialog())
            {
                dialog.Title = "Export " + pack.Name;
                dialog.Filter = PackFilter;
                dialog.FileName = SafeFileName(pack.Name + " " + pack.Version) + PackFile.Extension;
                dialog.InitialDirectory = CreateModpackFolder();
                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;
                path = dialog.FileName;
            }
            if (!PackFile.IsPackFile(path))
            {
                // Someone typed their own name. Windows only asked about replacing the name they typed.
                path = (path.EndsWith(".zip", StringComparison.OrdinalIgnoreCase) ? path.Substring(0, path.Length - 4) : path) + PackFile.Extension;
                if (File.Exists(path) && ThemedMessage.Show(this, Path.GetFileName(path) + " already exists. Replace it?", "Export modpack",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                    return;
            }

            try
            {
                PackFile.Write(path, _engine.DescribePack(pack));
                // Remembered for next time, and so that the check for duplicates looks in the right place.
                _settings.ModpackFolder = Path.GetDirectoryName(path);
                SaveSettings();
            }
            catch (Exception ex)
            {
                ShowError("The modpack could not be exported.", ex);
                return;
            }

            List<string> noLink = _engine.ModsIn(pack).Where(m => m.NexusId == 0).Select(m => m.Name).ToList();
            ShowInfo(pack.Name + " " + pack.Version + " has been exported to:" + Line + path + Line + Line
                + "It holds the list of mods and a readme with links, not the mods themselves. Your own notes on each mod aren't included."
                + Section("These have no Nexus link, so say where to get them if you share this:", noLink));
        }

        /// <summary>Looks through earlier exports for the same thing. Returns false to stop.</summary>
        private bool CheckExportedBefore(Modpack pack)
        {
            PackFileContents now = _engine.DescribePack(pack);
            Dictionary<string, PackFileContents> before = PackFile.ReadFolder(GetModpackFolder());

            string same = before.Where(p => PackFile.IsSame(p.Value, now)).Select(p => p.Key).FirstOrDefault();
            if (same != null)
            {
                return ThemedMessage.Show(this,
                    "You have already exported " + pack.Name + " " + pack.Version + ", and it hasn't changed since:" + Line + same + Line + Line
                    + "Export it again anyway?",
                    "Already exported", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button2) == DialogResult.Yes;
            }

            string older = before.Where(p => PackFile.IsSameVersion(p.Value, now)).Select(p => p.Key).FirstOrDefault();
            if (older == null)
                return true;
            DialogResult answer = ThemedMessage.Show(this,
                "You have already exported a version " + pack.Version + " of " + pack.Name + ", but the modpack has changed since:" + Line + older + Line + Line
                + "Two different packs with the same version number are easy to mix up." + Line + Line
                + "Yes: give it the next version number, then export it" + Line + "No: export it as " + pack.Version + " anyway",
                "Same version, different contents", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
            if (answer == DialogResult.Yes)
            {
                pack.Changed(new[] { "New version for exporting" });
                SavePack(pack);
                if (pack == _pack)
                    ShowPackAgain();
                FillTree();
            }
            return answer != DialogResult.Cancel;
        }

        private string GetModpackFolder()
        {
            return string.IsNullOrEmpty(_settings.ModpackFolder) ? AppSettings.DefaultModpackFolder() : _settings.ModpackFolder;
        }

        /// <summary>Returns the modpack folder, making it if need be. Falls back on Documents if it can't be made.</summary>
        private string CreateModpackFolder()
        {
            try
            {
                Directory.CreateDirectory(GetModpackFolder());
                return GetModpackFolder();
            }
            catch (Exception)
            {
                return Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            }
        }

        private static string SafeFileName(string name)
        {
            char[] bad = Path.GetInvalidFileNameChars();
            return new string(name.Select(c => bad.Contains(c) ? '-' : c).ToArray()).Trim(' ', '.');
        }

        // ---------------------------------------------------------------- import

        private void menuImportPack_Click(object sender, EventArgs e)
        {
            string path;
            using (var dialog = new OpenFileDialog())
            {
                dialog.Title = "Import a modpack";
                dialog.Filter = PackFilter + "|Zip files (*.zip)|*.zip";
                dialog.InitialDirectory = CreateModpackFolder();
                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;
                path = dialog.FileName;
            }
            ImportPack(path);
        }

        private void ImportPack(string path)
        {
            SaveNotes();
            try
            {
                PackFileContents contents = PackFile.Read(path);
                FillList(); // So that anything just downloaded counts.
                Modpack twin = _engine.Packs.FirstOrDefault(p => PackFile.IsSame(_engine.DescribePack(p), contents));
                if (twin != null)
                {
                    OpenPack(twin);
                    ShowInfo("You already have " + twin.Name + " " + twin.Version + ", with the same mods, so there is nothing to import.");
                    return;
                }
                List<KeyValuePair<PackFileMod, ModEntry>> matches = _engine.MatchPack(contents, HasArchive);
                if (!ConfirmImport(contents, matches))
                    return;

                string name = contents.Name;
                Modpack existing = _engine.Packs.FirstOrDefault(p => p.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
                if (existing != null)
                {
                    DialogResult answer = ThemedMessage.Show(this,
                        "You already have a modpack called " + existing.Name + "." + Line + Line
                        + "Yours:  " + existing.Version + ", " + Count(existing.Mods.Count, "mod") + Line
                        + "Importing:  " + contents.Version + ", " + Count(contents.Mods.Count, "mod") + Line + Line
                        + "Yes: replace yours. Its list, description and history will be lost." + Line + "No: keep both",
                        "Import modpack", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
                    if (answer == DialogResult.Cancel)
                        return;
                    if (answer == DialogResult.No)
                    {
                        existing = null;
                        for (int i = 2; _engine.Packs.Any(p => p.Name.Equals(name, StringComparison.OrdinalIgnoreCase)); i++)
                            name = contents.Name + " (" + i + ")";
                    }
                }

                Modpack pack = _engine.ImportPack(contents, matches, name, existing, ImportCategory);
                OpenPack(pack);
                int missing = matches.Count(m => m.Value == null);
                lblStatus.Text = pack.Name + " imported. " + (missing == 0
                    ? "Choose Install all when you are ready."
                    : "Double-click a mod that isn't in your mod folder to find it on Nexus.");
            }
            catch (ModException ex)
            {
                ShowInfo(ex.Message);
            }
            catch (Exception ex)
            {
                ShowError("The modpack could not be imported.", ex);
            }
        }

        private bool ConfirmImport(PackFileContents contents, List<KeyValuePair<PackFileMod, ModEntry>> matches)
        {
            string game = GameLocator.GameVersion(_engine.GameFolder);
            List<string> different = matches
                .Where(m => m.Value != null && ModNaming.CompareVersions(m.Key.Version, m.Value.Version) != 0)
                .Select(m => m.Key.Name + ":  the pack has " + TextOr(m.Key.Version, "?") + ", yours is " + TextOr(m.Value.Version, "?")).ToList();
            List<string> missing = matches.Where(m => m.Value == null).Select(m => m.Key.Name + "  " + m.Key.Version).ToList();
            string question = "Import " + contents.Name + " " + contents.Version + "?" + Line + Line
                + "It has " + Count(matches.Count, "mod") + ", and you already have " + matches.Count(m => m.Value != null) + " of them."
                + (contents.GameVersion != null && game != null && contents.GameVersion != game
                    ? " It was made with game version " + contents.GameVersion + ", but yours is " + game + "." : "")
                + Section("You have a different version of these. Yours will be used:", different)
                + Section("You don't have these, and will need to download them:", missing)
                + Line + Line + "This only adds the modpack to your list. Nothing is installed yet.";
            return ThemedMessage.Show(this, question, "Import modpack", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }

        /// <summary>The category from the pack if the user has one by that name, otherwise a guess.</summary>
        private string ImportCategory(PackFileMod mod)
        {
            CategoryInfo known = _categories.Find(mod.Category) ?? _categories.Find(ModNaming.GuessCategory(mod.Name));
            return known == null ? CategoryList.Uncategorised : known.Name;
        }
    }
}
