using System;
using System.Windows.Forms;

namespace ModTether.Forms
{
    // The tools in the Workbench menu. Each is a form of its own, shown in place of the mod's details while its menu item is
    // ticked. Only one is open at a time.
    public partial class MainForm
    {
        private TinkerForm _tinker;
        private RigsForm _rigs;

        private bool IsTinkering
        {
            get { return menuTinker.Checked; }
        }

        private bool IsAtWorkbench
        {
            get { return menuTinker.Checked || menuRigs.Checked || menuStrongbox.Checked || menuLoadOrder.Checked || menuWorkshop.Checked || menuFlashback.Checked || menuTradingPost.Checked || _isAtDownloads; }
        }

        private void menuTinker_Click(object sender, EventArgs e)
        {
            bool wasOpen = menuTinker.Checked;
            if (!CloseTools() || wasOpen)
                return;
            if (_tinker == null)
            {
                _tinker = new TinkerForm(_theme);
                Embed(_tinker);
                _tinker.UseTheme(_theme);
            }
            OpenTool(menuTinker, _tinker);
            _tinker.Open();
        }

        private void menuRigs_Click(object sender, EventArgs e)
        {
            bool wasOpen = menuRigs.Checked;
            if (!CloseTools() || wasOpen)
                return;
            if (_rigs == null)
            {
                _rigs = new RigsForm(_theme, this);
                Embed(_rigs);
                _rigs.UseTheme(_theme);
            }
            OpenTool(menuRigs, _rigs);
            _rigs.Open();
        }

        /// <summary>Puts a form inside this window, like any other control.</summary>
        private void Embed(Form tool)
        {
            tool.TopLevel = false;
            tool.Dock = DockStyle.Fill;
            splitMain.Panel2.Controls.Add(tool);
        }

        /// <param name="item">Its place in the menu, or null if it isn't in there.</param>
        private void OpenTool(ToolStripMenuItem item, Form tool)
        {
            SaveNotes();
            if (item != null)
                item.Checked = true;
            ShowSelection(); // Hides the mod's details.
            tool.Show();
            tool.BringToFront();
        }

        /// <summary>Goes back to the mod's details. False if there are unsaved settings that the user wants to carry on with.</summary>
        private bool CloseTools()
        {
            if (!SettleTinkering())
                return false;
            menuTinker.Checked = menuRigs.Checked = menuStrongbox.Checked = menuLoadOrder.Checked = menuWorkshop.Checked = menuFlashback.Checked = menuTradingPost.Checked = false;
            _isAtDownloads = false;
            _tinker?.Hide();
            _rigs?.Hide();
            _strongbox?.Hide();
            _loadOrder?.Hide();
            _workshop?.Hide();
            _flashback?.Hide();
            _tradingPost?.Hide();
            _downloadsPage?.Hide();
            ShowSelection();
            return true;
        }

        /// <summary>Choosing a mod or modpack in the list closes the open tool to show it, unless the user wants to stay for unsaved settings.</summary>
        private void LeaveToolsFor(TreeNode node)
        {
            if (!IsAtWorkbench || node.Tag == null)
                return;
            // Once the list is done with the click, as there may be a question to answer first.
            BeginInvoke(new Action(() =>
            {
                if (!_busy && IsAtWorkbench)
                    CloseTools();
            }));
        }

        /// <summary>Asks about unsaved settings or an unsaved load order, if there are any. False means the user wants to carry on with them.</summary>
        private bool SettleTinkering()
        {
            return (!IsTinkering || _tinker.Settle()) && (!menuLoadOrder.Checked || _loadOrder.Settle());
        }
    }
}
