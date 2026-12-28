using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using ModTether.Core;

namespace ModTether.Forms
{
    // The part of the main window that deals with modpacks, and with picking out several mods at once.
    partial class MainForm
    {
        private const string PackGroup = "Modpacks";
        private const string PackKey = "*packs";

        private readonly HashSet<ModEntry> _picked = new HashSet<ModEntry>();
        private readonly TabPage[] _modPages;
        private TreeNode _pickStart;
        private Modpack _pack;

        private static readonly string Line = Environment.NewLine;

        // ---------------------------------------------------------------- picking several mods

        private static bool IsPicking()
        {
            return (ModifierKeys & (Keys.Control | Keys.Shift)) != 0;
        }

        private void PickOnly(TreeNode node)
        {
            _picked.Clear();
            if (node.Tag is ModEntry mod)
                _picked.Add(mod);
            _pickStart = node;
            treeMods.Invalidate();
        }

        private void treeMods_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            TreeViewHitTestLocations place = treeMods.HitTest(e.Location).Location;
            if (_busy || place == TreeViewHitTestLocations.PlusMinus || place == TreeViewHitTestLocations.Indent)
                return;

            var mod = e.Node.Tag as ModEntry;
            if (place == TreeViewHitTestLocations.StateImage && e.Button == MouseButtons.Left)
            {
                FlipTick(mod);
                return;
            }
            if (e.Button == MouseButtons.Right)
            {
                // A right-click on something outside the group starts afresh with just that.
                if (mod == null || !_picked.Contains(mod))
                {
                    PickOnly(e.Node);
                    treeMods.SelectedNode = e.Node;
                }
                ShowRightClickMenu(e.Node, e.Location);
                return;
            }
            if (e.Button != MouseButtons.Left)
                return;

            if (!IsPicking())
            {
                PickOnly(e.Node);
                LeaveToolsFor(e.Node);
            }
            else if (mod != null && (ModifierKeys & Keys.Shift) != 0 && _pickStart != null && _pickStart.TreeView == treeMods)
                PickRange(_pickStart, e.Node);
            else if (mod != null)
            {
                if (!_picked.Remove(mod))
                    _picked.Add(mod);
                _pickStart = e.Node;
            }
            treeMods.Invalidate();
            if (_picked.Count > 1)
                lblStatus.Text = _picked.Count + " mods selected. Right-click them to make a modpack or add them to one.";
            else
                ShowTotals();
        }

        private void PickRange(TreeNode from, TreeNode to)
        {
            List<TreeNode> nodes = AllNodes(true).ToList();
            int a = nodes.IndexOf(from);
            int b = nodes.IndexOf(to);
            if (a < 0 || b < 0)
                return;
            _picked.Clear();
            foreach (TreeNode node in nodes.Skip(Math.Min(a, b)).Take(Math.Abs(a - b) + 1))
            {
                if (node.Tag is ModEntry mod)
                    _picked.Add(mod);
            }
        }

        /// <summary>The picked mods, in the order they are listed.</summary>
        private List<ModEntry> PickedMods()
        {
            return AllNodes()
                .Select(n => n.Tag as ModEntry).Where(m => m != null && _picked.Contains(m))
                .Distinct().ToList(); // A mod with a ghost is listed twice.
        }

        private void ShowRightClickMenu(TreeNode node, Point location)
        {
            if (node.Tag is Modpack)
            {
                menuPackInstall.Enabled = btnInstall.Enabled;
                menuPackUpdate.Enabled = btnUpdate.Enabled;
                menuPackUninstall.Enabled = btnUninstall.Enabled;
                contextPack.Show(treeMods, location);
                return;
            }

            if (node.Tag == null)
            {
                ShowCategoryMenu(node, location);
                return;
            }

            List<ModEntry> mods = PickedMods();
            if (mods.Count == 0 || _engine == null)
                return;
            string what = mods.Count == 1 ? "" : Count(mods.Count, "mod") + " ";
            menuNewPack.Text = mods.Count == 1 ? "&New modpack with this mod..." : "&New modpack from these " + mods.Count + " mods...";
            menuAddToPack.Text = "&Add " + what + "to modpack";
            menuRemoveFromPack.Text = "&Remove " + what + "from modpack";
            menuAddToPack.DropDownItems.Clear();
            menuRemoveFromPack.DropDownItems.Clear();
            foreach (Modpack pack in SortedPacks())
            {
                int already = mods.Count(pack.Contains);
                string name = pack.Name.Replace("&", "&&");
                var add = new ToolStripMenuItem(already == mods.Count ? name + "  (already in it)" : name) { Enabled = already < mods.Count };
                add.Click += (sender, e) => AddToPack(pack, mods);
                menuAddToPack.DropDownItems.Add(add);
                if (already > 0)
                {
                    var remove = new ToolStripMenuItem(name);
                    remove.Click += (sender, e) => RemoveFromPack(pack, mods);
                    menuRemoveFromPack.DropDownItems.Add(remove);
                }
            }
            menuAddToPack.Enabled = menuAddToPack.DropDownItems.Count > 0;
            menuRemoveFromPack.Enabled = menuRemoveFromPack.DropDownItems.Count > 0;
            menuDeleteMods.Text = "&Delete " + what + "from mod folder...";
            menuDeleteMods.Enabled = mods.Any(HasArchive);
            PrepareTickMenu(mods);
            _theme.Apply(contextMods);
            contextMods.Show(treeMods, location);
        }

        // ---------------------------------------------------------------- the list on the left

        private IEnumerable<Modpack> SortedPacks()
        {
            return _engine == null
                ? Enumerable.Empty<Modpack>()
                : _engine.Packs.OrderBy(p => p.Name, StringComparer.OrdinalIgnoreCase);
        }

        /// <summary>Returns the node of the pack being shown, if it is in the list.</summary>
        private TreeNode AddPackNodes(string search, HashSet<string> closed)
        {
            List<Modpack> packs = SortedPacks()
                .Where(p => p.Name.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
            if (packs.Count == 0 && search != "")
                return null;

            TreeNode selected = null;
            var group = new TreeNode(PackGroup + (packs.Count > 0 ? "  (" + packs.Count + ")" : ""))
            {
                Name = PackKey,
                ImageKey = StatusIcons.Pack,
                SelectedImageKey = StatusIcons.Pack,
                ForeColor = packs.Count > 0 ? _theme.Text : _theme.Muted,
                ToolTipText = "To make a modpack, hold Ctrl or Shift to select several mods, then right-click them."
            };
            foreach (Modpack pack in packs)
            {
                var node = new TreeNode(pack.Name + "  " + pack.Version)
                {
                    Tag = pack,
                    ImageKey = StatusIcons.Pack,
                    SelectedImageKey = StatusIcons.Pack,
                    ForeColor = _theme.Text,
                    ToolTipText = Count(pack.Mods.Count, "mod")
                };
                group.Nodes.Add(node);
                if (pack == _pack)
                    selected = node;
            }
            treeMods.Nodes.Add(group);
            if (!closed.Contains(PackKey))
                group.Expand();
            return selected;
        }

        // ---------------------------------------------------------------- the Modpack tab

        /// <summary>Mods and modpacks have different tabs, so only the ones that apply are shown.</summary>
        private void ShowPages(params TabPage[] pages)
        {
            if (tabsMod.TabPages.Cast<TabPage>().SequenceEqual(pages))
                return;
            tabsMod.TabPages.Clear();
            tabsMod.TabPages.AddRange(pages);
            tabsMod.SelectedIndex = 0;
        }

        private void ShowSelection()
        {
            if (_pack != null)
                ShowPack(_pack);
            else
                ShowMod(_current);
        }

        private void ShowPack(Modpack pack)
        {
            SaveNotes();
            _current = null;
            _pack = pack;
            pnlMod.Visible = !IsAtWorkbench;
            lblEmpty.Visible = false;
            List<ModEntry> mods = _engine.ModsIn(pack);

            _filling = true;
            ShowPages(tabPack);
            lblName.Text = pack.Name;
            lblSummary.Text = "Modpack " + pack.Version + "  -  " + Count(mods.Count, "mod") + ", " + mods.Count(m => m.IsInstalled()) + " installed";
            txtPackVersion.Text = pack.Version;
            txtPackDescription.Text = pack.Description ?? "";
            txtPackHistory.Text = string.Join(Line, pack.History);

            int incomplete = mods.Count(m => m.IsInstalled() && FindMissing(m).Count > 0);
            lblWarnings.MaximumSize = new Size(pnlMod.ClientSize.Width, 0);
            lblWarnings.BackColor = _theme.ProblemBack;
            lblWarnings.ForeColor = _theme.ProblemText;
            lblWarnings.Text = Count(incomplete, "installed mod") + (incomplete == 1 ? " is" : " are") + " missing something. Double-click it below for details.";
            lblWarnings.Visible = incomplete > 0;

            ModEntry kept = SelectedInPack();
            listPack.BeginUpdate();
            listPack.Items.Clear();
            foreach (ModEntry mod in mods)
            {
                bool missing = FindMissing(mod).Count > 0;
                listPack.Items.Add(new ListViewItem(new[] { (listPack.Items.Count + 1).ToString(), mod.Name, TextOr(mod.Version, "-"), PackStatus(mod) })
                {
                    Tag = mod,
                    Selected = mod == kept,
                    ForeColor = missing ? _theme.Missing : mod.IsInstalled() ? _theme.Installed : _theme.Text
                });
            }
            listPack.EndUpdate();
            FitColumns(listPack);
            if (listPack.SelectedIndices.Count > 0)
                listPack.EnsureVisible(listPack.SelectedIndices[0]);
            _filling = false;
            UpdateButtons();
        }

        private static string TextOr(string text, string ifEmpty)
        {
            return string.IsNullOrWhiteSpace(text) ? ifEmpty : text;
        }

        private string PackStatus(ModEntry mod)
        {
            string missing = FindMissing(mod).Count > 0 ? ", missing something" : "";
            if (!mod.IsInstalled())
                return HasArchive(mod) ? "Not installed" + missing : "Not in your mod folder";
            ModEntry update = _engine.FindUpdate(mod, _mods);
            return update == null ? "Installed" + missing : "Update ready: " + update.Version;
        }

        private bool HasArchive(ModEntry mod)
        {
            return mod.ArchiveFile != null && !string.IsNullOrEmpty(_settings.ModFolder)
                && System.IO.File.Exists(System.IO.Path.Combine(_settings.ModFolder, mod.ArchiveFile));
        }

        private void UpdatePackButtons(bool canWork)
        {
            List<ModEntry> mods = _engine == null ? new List<ModEntry>() : _engine.ModsIn(_pack);
            int installed = mods.Count(m => m.IsInstalled());
            int updates = mods.Count(m => _engine.FindUpdate(m, _mods) != null);
            btnInstall.Text = "Install all";
            btnUninstall.Text = "Uninstall all";
            btnUpdate.Text = updates == 0 ? "Update all" : "Update all (" + updates + ")";
            btnUpdate.Width = Math.Max(btnUninstall.Width, TextRenderer.MeasureText(btnUpdate.Text, btnUpdate.Font).Width + 24);
            btnInstall.Enabled = canWork && installed < mods.Count;
            btnUninstall.Enabled = canWork && installed > 0;
            btnUpdate.Enabled = canWork && installed > 0;
            lnkNexus.Visible = false;
            ShowNexusUse();

            int at = listPack.SelectedIndices.Count == 0 ? -1 : listPack.SelectedIndices[0];
            bool one = listPack.SelectedIndices.Count == 1;
            btnPackUp.Enabled = canWork && one && at > 0;
            btnPackDown.Enabled = canWork && one && at < listPack.Items.Count - 1;
            btnPackRemove.Enabled = canWork && at >= 0;
            btnPackRename.Enabled = canWork;
            btnPackDelete.Enabled = canWork;
            txtPackVersion.Enabled = !_busy;
            txtPackDescription.Enabled = !_busy;
        }

        private ModEntry SelectedInPack()
        {
            return listPack.SelectedItems.Count == 0 ? null : (ModEntry)listPack.SelectedItems[0].Tag;
        }

        private void listPack_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_filling && _pack != null)
                UpdateButtons();
        }

        private void listPack_ItemActivate(object sender, EventArgs e)
        {
            ModEntry mod = SelectedInPack();
            if (mod == null || _busy)
                return;
            if (!_mods.Contains(mod))
            {
                string message = mod.Name + (string.IsNullOrEmpty(mod.Version) ? "" : "  " + mod.Version) + " isn't in your mod folder.";
                if (mod.NexusId == 0)
                    ShowInfo(message);
                else if (ThemedMessage.Show(this, message + Line + Line + "Open its Nexus page to download it? Save it to your mod folder, then press F5.",
                    "Modpack", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    Open(PackFile.NexusPage(mod.NexusId) + "?tab=files");
                return;
            }
            SaveNotes();
            _filling = true; // Clear any filter, so the mod is sure to be in the list.
            txtSearch.Text = "";
            cboShow.SelectedIndex = 0;
            _filling = false;
            _pack = null;
            _current = mod;
            _picked.Clear();
            _picked.Add(mod);
            // The list this event came from is about to be hidden, so let the event finish first.
            BeginInvoke(new Action(FillTree));
        }

        private void PackDetails_Leave(object sender, EventArgs e)
        {
            SavePackDetails();
        }

        private void SavePackDetails()
        {
            if (_filling || _busy || _engine == null || _pack == null)
                return;
            string version = txtPackVersion.Text.Trim();
            bool newVersion = version != "" && version != _pack.Version;
            if (!newVersion && txtPackDescription.Text == (_pack.Description ?? ""))
                return;
            _pack.Description = txtPackDescription.Text;
            if (newVersion)
            {
                _pack.Version = version;
                _pack.Note(new[] { "Version set by hand" });
                txtPackHistory.Text = string.Join(Line, _pack.History);
                lblSummary.Text = System.Text.RegularExpressions.Regex.Replace(lblSummary.Text, "^Modpack .*?  -  ", m => "Modpack " + version + "  -  ");
                foreach (TreeNode node in AllNodes().Where(n => n.Tag == _pack))
                    node.Text = _pack.Name + "  " + version;
            }
            SavePack(_pack);
        }

        private void SavePack(Modpack pack)
        {
            try
            {
                _engine.SavePack(pack);
            }
            catch (Exception ex)
            {
                ShowError("The modpack could not be saved.", ex);
            }
        }

        // ---------------------------------------------------------------- making and changing packs

        private void menuNewPack_Click(object sender, EventArgs e)
        {
            // Of several versions of one mod, only the newest goes in.
            List<ModEntry> picked = PickedMods();
            List<ModEntry> mods = picked
                .Where(m => !picked.Any(o => ModEngine.IsSameMod(m, o) && IsBetter(o, m)))
                .ToList();
            using (var form = new ModpackForm("New modpack", "", "", mods.Select(m => m.Name + "  " + m.Version), _engine.Packs.Select(p => p.Name), _theme))
            {
                if (form.ShowDialog(this) != DialogResult.OK)
                    return;
                try
                {
                    SaveNotes();
                    Modpack pack = _engine.CreatePack(form.GetPackName(), form.GetDescription(), mods);
                    OpenPack(pack);
                }
                catch (Exception ex)
                {
                    ShowError("The modpack could not be made.", ex);
                    return;
                }
            }
            if (mods.Count < picked.Count)
                ShowInfo("You had selected more than one version of the same mod, so only the newest went into the modpack.");
        }

        private static bool IsBetter(ModEntry a, ModEntry b)
        {
            int order = ModNaming.CompareVersions(a.Version, b.Version);
            return order > 0 || (order == 0 && string.CompareOrdinal(a.Id, b.Id) < 0);
        }

        private void OpenPack(Modpack pack)
        {
            _current = null;
            _pack = null; // So that nothing on screen is saved into the new pack.
            _picked.Clear();
            _filling = true;
            txtSearch.Text = "";
            cboShow.SelectedIndex = 0;
            _filling = false;
            ShowPack(pack);
            FillTree();
        }

        private void AddToPack(Modpack pack, List<ModEntry> mods)
        {
            SaveNotes();
            int already = mods.Count(pack.Contains);
            var changes = new List<string>();
            var skipped = new List<string>();
            foreach (ModEntry mod in mods.Where(m => !pack.Contains(m)))
            {
                ModEntry other = _engine.ModsIn(pack).FirstOrDefault(m => ModEngine.IsSameMod(m, mod));
                if (other == null)
                {
                    pack.Add(new[] { mod });
                    changes.Add("Added " + mod.Name + " " + mod.Version);
                }
                else if (ThemedMessage.Show(this,
                    pack.Name + " already has another version of " + mod.Name + "." + Line + Line
                    + "In the pack:  " + TextOr(other.Version, "?") + Line + "You selected:  " + TextOr(mod.Version, "?") + Line + Line
                    + "Use the one you selected instead?",
                    "Same mod, different version", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    pack.Swap(other, mod);
                    changes.Add("Changed " + mod.Name + " from " + TextOr(other.Version, "?") + " to " + TextOr(mod.Version, "?"));
                }
                else
                    skipped.Add(mod.Name);
            }
            FinishChange(pack, changes);
            lblStatus.Text = (changes.Count == 0 ? "Nothing was added to " : Count(changes.Count, "mod") + " added to ") + pack.Name + "."
                + (already > 0 ? " " + already + " already in it." : "")
                + (skipped.Count > 0 ? " " + skipped.Count + " left as it was." : "");
        }

        private void RemoveFromPack(Modpack pack, IEnumerable<ModEntry> mods)
        {
            SaveNotes();
            List<ModEntry> removed = pack.Remove(mods);
            FinishChange(pack, removed.Select(m => "Removed " + m.Name + " " + m.Version).ToList());
            lblStatus.Text = Count(removed.Count, "mod") + " removed from " + pack.Name + ". Nothing was uninstalled.";
        }

        private void FinishChange(Modpack pack, List<string> changes)
        {
            if (changes.Count == 0)
                return;
            pack.Changed(changes);
            SavePack(pack);
            if (pack == _pack)
                ShowPackAgain();
            FillTree();
        }

        /// <summary>Shows a pack that has just been changed in code, so its boxes aren't saved back over it.</summary>
        private void ShowPackAgain()
        {
            Modpack pack = _pack;
            _pack = null;
            ShowPack(pack);
        }

        private void btnPackRemove_Click(object sender, EventArgs e)
        {
            RemoveFromPack(_pack, listPack.SelectedItems.Cast<ListViewItem>().Select(i => (ModEntry)i.Tag).ToList());
        }

        private void btnPackUp_Click(object sender, EventArgs e)
        {
            MoveInPack(-1);
        }

        private void btnPackDown_Click(object sender, EventArgs e)
        {
            MoveInPack(1);
        }

        private void MoveInPack(int by)
        {
            ModEntry mod = SelectedInPack();
            List<ModEntry> mods = _engine.ModsIn(_pack);
            int to = mods.IndexOf(mod) + by;
            if (mod == null || to < 0 || to >= mods.Count)
                return;
            int a = _pack.Mods.IndexOf(mod.Id);
            int b = _pack.Mods.IndexOf(mods[to].Id);
            _pack.Mods[a] = mods[to].Id;
            _pack.Mods[b] = mod.Id;
            SavePack(_pack);
            ShowPack(_pack);
            lblStatus.Text = mod.Name + " is now number " + (to + 1) + "."
                + (mods.Any(m => m.IsInstalled()) ? " To use the new order for mods already installed, uninstall the pack and install it again." : "");
        }

        private void btnPackRename_Click(object sender, EventArgs e)
        {
            SaveNotes();
            Modpack pack = _pack;
            using (var form = new ModpackForm("Rename modpack", pack.Name, pack.Description, _engine.ModsIn(pack).Select(m => m.Name + "  " + m.Version),
                _engine.Packs.Where(p => p != pack).Select(p => p.Name), _theme))
            {
                if (form.ShowDialog(this) != DialogResult.OK)
                    return;
                pack.Name = form.GetPackName();
                pack.Description = form.GetDescription();
            }
            SavePack(pack);
            ShowPackAgain();
            FillTree();
        }

        private void btnPackDelete_Click(object sender, EventArgs e)
        {
            Modpack pack = _pack;
            if (ThemedMessage.Show(this,
                "Delete the modpack " + pack.Name + "?" + Line + Line
                + "Only the group is deleted, along with its description and history. The mods in it stay as they are. This can't be undone.",
                "Delete modpack", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                return;
            try
            {
                _pack = null;
                _engine.DeletePack(pack);
            }
            catch (Exception ex)
            {
                ShowError("The modpack could not be deleted.", ex);
            }
            FillTree();
        }

        // ---------------------------------------------------------------- whole packs at once

        private sealed class PackStep
        {
            public ModEntry Mod;
            public ModEntry Replaces;
        }

        private async Task InstallPackAsync(Modpack pack)
        {
            if (!IsReady())
            {
                ShowInfo(SetupMessage());
                return;
            }
            if (GameIsRunning() || !await OfferBackupBeforeInstallAsync())
                return;

            var steps = new List<PackStep>();
            var skipped = new List<string>();
            foreach (ModEntry mod in _engine.ModsIn(pack).Where(m => !m.IsInstalled()))
            {
                ModEntry other = _engine.Mods.FirstOrDefault(m => m.IsInstalled() && ModEngine.IsSameMod(m, mod));
                if (!HasArchive(mod))
                    skipped.Add(mod.Name + ": not in your mod folder");
                else if (other != null && ModNaming.CompareVersions(other.Version, mod.Version) > 0)
                    skipped.Add(mod.Name + ": you have a newer version, " + other.Version);
                else
                    steps.Add(new PackStep { Mod = mod, Replaces = other });
            }
            if (steps.Count == 0)
            {
                ShowInfo("There is nothing to install in " + pack.Name + "." + Section("Left out. Double-click one in the list to find it on Nexus:", skipped));
                return;
            }

            GameState after = _engine.ReadGameState(null);
            after.Include(steps.Select(s => s.Mod));
            List<string> missing = steps.SelectMany(s => Requirements.FindMissing(s.Mod.Needs, after).Select(m => s.Mod.Name + ": " + m)).ToList();
            string question = "Install " + Count(steps.Count, "mod") + " from " + pack.Name + "?"
                + Section("In this order:", steps.Select(s => s.Mod.Name + "  " + s.Mod.Version + (s.Replaces == null ? "" : "  (replaces " + s.Replaces.Version + ")")))
                + Section("Left out:", skipped)
                + Section("Order: these come before a mod they need. You may want to move them down:",
                    ModEngine.FindOrderProblems(steps.Select(s => s.Mod).ToList()).Select(p => p.Key.Name + " needs " + p.Value.Name))
                + Section("These will still be missing something, and the game may crash when it starts:", missing);
            if (ThemedMessage.Show(this, question, "Install modpack", MessageBoxButtons.YesNo,
                missing.Count > 0 ? MessageBoxIcon.Warning : MessageBoxIcon.Question,
                missing.Count > 0 ? MessageBoxDefaultButton.Button2 : MessageBoxDefaultButton.Button1) != DialogResult.Yes)
                return;
            await RunStepsAsync(pack, "Installing", "installed", steps, step => InstallOneAsync(step.Mod, step.Replaces, after));
        }

        private async Task UpdatePackAsync(Modpack pack)
        {
            if (!IsReady())
            {
                ShowInfo(SetupMessage());
                return;
            }
            FillList(); // New versions may have been downloaded since the list was last read.
            List<PackStep> steps = _engine.ModsIn(pack)
                .Select(m => new PackStep { Mod = _engine.FindUpdate(m, _mods), Replaces = m })
                .Where(s => s.Mod != null).ToList();
            if (steps.Count == 0)
            {
                ShowInfo("There are no newer versions of the mods in " + pack.Name + " in your mod folder." + Line + Line
                    + "Download any updates from Nexus into that folder, then press Update all again.");
                return;
            }
            if (GameIsRunning())
                return;

            GameState after = _engine.ReadGameState(null);
            after.Include(steps.Select(s => s.Mod));
            List<string> missing = steps.SelectMany(s => Requirements.FindMissing(s.Mod.Needs, after).Select(m => s.Mod.Name + ": " + m)).ToList();
            string question = "Update " + Count(steps.Count, "mod") + " in " + pack.Name + "?"
                + Section("These will change:", steps.Select(s => s.Replaces.Name + "  " + s.Replaces.Version + "  to  " + s.Mod.Version))
                + Section("These will be missing something, and the game may crash when it starts:", missing)
                + Line + Line + "Any .ini settings you have edited are kept.";
            if (ThemedMessage.Show(this, question, "Update modpack", MessageBoxButtons.YesNo,
                missing.Count > 0 ? MessageBoxIcon.Warning : MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            await RunStepsAsync(pack, "Updating", "updated", steps, step =>
            {
                CarryOver(step.Replaces, step.Mod);
                return InstallOneAsync(step.Mod, step.Replaces, after);
            });
        }

        private async Task UninstallPackAsync(Modpack pack)
        {
            if (GameIsRunning())
                return;
            // Last in, first out: that disturbs the fewest files.
            List<ModEntry> mods = _engine.ModsIn(pack).Where(m => m.IsInstalled()).OrderByDescending(m => m.InstallOrder).ToList();
            if (mods.Count == 0)
                return;

            List<string> otherPacks = _engine.Packs.Where(p => p != pack && mods.Any(p.Contains))
                .Select(p => p.Name + ": " + string.Join(", ", mods.Where(p.Contains).Select(m => m.Name))).ToList();
            List<string> dependents = mods.SelectMany(_engine.FindDependents).Distinct().Where(m => !mods.Contains(m)).Select(m => m.Name).ToList();
            List<string> noArchive = mods.Where(m => !HasArchive(m)).Select(m => m.Name).ToList();
            string question = "Uninstall all " + Count(mods.Count, "mod") + " in " + pack.Name + "?"
                + Section("These will be uninstalled:", mods.Select(m => m.Name + "  " + m.Version))
                + Section("Other modpacks use some of them, and will need installing again:", otherPacks)
                + Section("These other mods need them and will stop working:", dependents)
                + Section("These have no archive in your mod folder to install them from again, so their files will be kept in "
                    + ModEngine.WorkFolderName + "\\Removed in the game folder:", noArchive)
                + Line + Line + "Saved games made with these mods may have problems without them. The modpack itself is kept.";
            if (ThemedMessage.Show(this, question, "Uninstall modpack", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;
            await RunStepsAsync(pack, "Uninstalling", "uninstalled", mods.Select(m => new PackStep { Mod = m }).ToList(), async step =>
            {
                progressMain.Style = ProgressBarStyle.Marquee;
                bool keepCopies = !HasArchive(step.Mod);
                await Task.Run(() => _engine.Uninstall(step.Mod, keepCopies));
                return true;
            });
        }

        /// <summary>Works through the mods one by one. If one goes wrong the rest still go ahead, and it is reported at the end.</summary>
        private async Task RunStepsAsync(Modpack pack, string doing, string done, List<PackStep> steps, Func<PackStep, Task<bool>> work)
        {
            var problems = new List<string>();
            int finished = 0;
            await RunAsync(doing + " " + pack.Name + "...", async () =>
            {
                for (int i = 0; i < steps.Count; i++)
                {
                    PackStep step = steps[i];
                    lblStatus.Text = doing + " " + (i + 1) + " of " + steps.Count + ": " + step.Mod.Name + "...";
                    try
                    {
                        if (await work(step))
                            finished++;
                        else
                            problems.Add(step.Mod.Name + ": you chose not to go ahead");
                    }
                    catch (Exception ex)
                    {
                        problems.Add(step.Mod.Name + ": " + ex.Message);
                    }
                }
                return pack.Name + ": " + Count(finished, "mod") + " " + done + ".";
            });
            if (problems.Count > 0)
                ShowInfo(Count(finished, "mod") + " " + done + "." + Section("These were not " + done + ":", problems));
        }

        /// <summary>A heading and a list for a message box, or nothing if the list is empty. Long lists are cut to fit the screen.</summary>
        private static string Section(string heading, IEnumerable<string> lines)
        {
            const int most = 12;
            List<string> all = lines.ToList();
            if (all.Count == 0)
                return "";
            return Line + Line + heading + Line + string.Join(Line, all.Take(most).Select(l => "  -  " + l))
                + (all.Count > most ? Line + "  ...and " + (all.Count - most) + " more" : "");
        }
    }
}
