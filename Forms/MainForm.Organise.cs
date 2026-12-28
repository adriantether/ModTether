using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using ModTether.Core;
using Microsoft.VisualBasic.FileIO;

namespace ModTether.Forms
{
    // The part of the main window for tidying up: deleting downloads, and dragging mods to another category.
    partial class MainForm
    {
        private List<ModEntry> _dragging;
        private TreeNode _dropTarget;

        // ---------------------------------------------------------------- deleting downloads

        private async void menuDeleteMods_Click(object sender, EventArgs e)
        {
            List<ModEntry> mods = PickedMods().Where(HasArchive).ToList();
            if (mods.Count == 0)
                return;
            SaveNotes();

            List<string> packs = SortedPacks().Where(p => mods.Any(p.Contains))
                .Select(p => p.Name + ": " + string.Join(", ", mods.Where(p.Contains).Select(m => m.Name))).ToList();
            List<string> installed = mods.Where(m => m.IsInstalled()).Select(m => m.Name).ToList();
            string question = "Delete " + Count(mods.Count, "mod") + " from your mod folder?"
                + Section("These downloads will be deleted:", mods.Select(m => m.Name + "  " + m.Version))
                + Section("They are in these modpacks, and will be removed from them as well:", packs)
                + Section("These are installed. They will stay in the game, but you won't be able to reinstall them:", installed)
                + Line + Line + "The files go to the Recycle Bin, but Windows may delete very large files, or files on a network drive, for good."
                + Line + Line + "Do you want to carry on?";
            if (ThemedMessage.Show(this, question, "Delete from mod folder", MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                return;

            string folder = _settings.ModFolder;
            var problems = new List<string>();
            await RunAsync("Deleting...", async () =>
            {
                progressMain.Style = ProgressBarStyle.Marquee;
                var deleted = new List<ModEntry>();
                foreach (ModEntry mod in mods)
                {
                    try
                    {
                        string archive = Path.Combine(folder, mod.ArchiveFile);
                        await Task.Run(() => SendToRecycleBin(archive));
                        if (File.Exists(archive))
                            problems.Add(mod.Name + ": Windows did not delete it");
                        else
                            deleted.Add(mod);
                    }
                    catch (Exception ex)
                    {
                        problems.Add(mod.Name + ": " + ex.Message);
                    }
                }
                // Only what has really gone comes out of the packs.
                List<Modpack> changed = _engine.RemoveFromAllPacks(deleted);
                return Count(deleted.Count, "mod") + " deleted"
                    + (changed.Count == 0 ? "." : ", and removed from " + string.Join(", ", changed.Select(p => p.Name)) + ".");
            });
            if (problems.Count > 0)
                ShowInfo("Not everything could be deleted. These are still in your mod folder and modpacks:" + Line + Line + string.Join(Line, problems));
        }

        /// <summary>Deletes a file the way Explorer does, so that it can be got back.</summary>
        private static void SendToRecycleBin(string file)
        {
            FileSystem.DeleteFile(file, UIOption.OnlyErrorDialogs, RecycleOption.SendToRecycleBin);
        }

        // ---------------------------------------------------------------- dragging to another category

        private void treeMods_ItemDrag(object sender, ItemDragEventArgs e)
        {
            var node = e.Item as TreeNode;
            if (_busy || e.Button != MouseButtons.Left || node == null || !(node.Tag is ModEntry mod))
                return;
            if (!_picked.Contains(mod))
            {
                PickOnly(node);
                treeMods.SelectedNode = node;
            }

            _dragging = PickedMods();
            try
            {
                // The mods themselves stay in _dragging; what is dragged only has to be something.
                treeMods.DoDragDrop("Fallout 4 mods", DragDropEffects.Move);
            }
            finally
            {
                _dragging = null;
                SetDropTarget(null);
            }
        }

        private void treeMods_DragOver(object sender, DragEventArgs e)
        {
            Point point = treeMods.PointToClient(new Point(e.X, e.Y));
            ScrollWhileDragging(point);
            TreeNode target = _dragging == null ? null : FindDropTarget(treeMods.GetNodeAt(point));
            SetDropTarget(target);
            e.Effect = target == null ? DragDropEffects.None : DragDropEffects.Move;
        }

        private void treeMods_DragLeave(object sender, EventArgs e)
        {
            SetDropTarget(null);
        }

        private void treeMods_DragDrop(object sender, DragEventArgs e)
        {
            TreeNode target = _dragging == null ? null : _dropTarget; // Whatever was lit up when the user let go.
            List<ModEntry> mods = _dragging;
            SetDropTarget(null);
            if (target == null)
                return;

            // This rebuilds the list, so wait until Windows has finished with the drag.
            if (target.Tag is Modpack pack)
                BeginInvoke(new Action(() => AddToPack(pack, mods)));
            else
            {
                string category = target.Name;
                BeginInvoke(new Action(() => MoveToCategory(mods, category)));
            }
        }

        /// <summary>
        /// A category (or anything inside it), a modpack, or the waiting group for a mod that has a faded copy to
        /// take away. Null where dropping makes no sense.
        /// </summary>
        private TreeNode FindDropTarget(TreeNode node)
        {
            if (node == null || node.Tag is Modpack)
                return node;
            TreeNode category = node.Tag is ModEntry ? node.Parent : node;
            if (category.Name == WaitingKey)
                return _dragging.Any(m => !m.IsInstalled() && m.Placed) ? category : null;
            return category.Name == PackKey ? null : category;
        }

        private void SetDropTarget(TreeNode node)
        {
            if (_dropTarget == node)
                return;
            _dropTarget = node;
            treeMods.Invalidate();
        }

        private void ScrollWhileDragging(Point point)
        {
            TreeNode node = treeMods.GetNodeAt(point);
            if (node == null)
                return;
            TreeNode next = point.Y < treeMods.ItemHeight ? node.PrevVisibleNode
                : point.Y > treeMods.ClientSize.Height - treeMods.ItemHeight ? node.NextVisibleNode
                : null;
            if (next != null)
                next.EnsureVisible();
        }

        private void MoveToCategory(List<ModEntry> mods, string category)
        {
            bool takeBack = category == WaitingKey;
            List<ModEntry> moved = takeBack
                ? mods.Where(m => !m.IsInstalled() && m.Placed).ToList()
                : mods.Where(m => !category.Equals(m.Category, StringComparison.OrdinalIgnoreCase) || (!m.IsInstalled() && !m.Placed)).ToList();
            foreach (ModEntry mod in moved)
            {
                mod.Placed = !takeBack;
                if (takeBack)
                    mod.Category = GuessKnownCategory(mod.Name);
                else
                    mod.Category = category;
                SaveMod(mod);
            }
            FillCategories();
            FillTree();
            if (moved.Count == 0)
                return;

            string name = moved.Count == 1 ? moved[0].Name : Count(moved.Count, "mod");
            if (takeBack)
            {
                lblStatus.Text = name + " taken back out of the category you chose.";
                return;
            }
            TreeNode ghost = FindGhost(moved[0]);
            if (ghost != null)
                ghost.EnsureVisible();
            bool waiting = moved.Any(m => !m.IsInstalled());
            lblStatus.Text = name + " moved to " + category + "." + (waiting ? " Mods are shown faded there until they are installed." : "");
        }

        private string GuessKnownCategory(string name)
        {
            CategoryInfo known = _categories.Find(ModNaming.GuessCategory(name));
            return known == null ? CategoryList.Uncategorised : known.Name;
        }
    }
}
