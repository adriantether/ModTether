using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using ModTether.Core.LoadOrder;

namespace ModTether.Forms
{
    /// <summary>The user's own rules for one plugin: what it always has to come after. They are kept as soon as they are made.</summary>
    public partial class PluginRulesForm : Form
    {
        private readonly ILoadOrder _order;
        private readonly PluginEntry _plugin;
        private readonly List<PluginEntry> _plugins;
        private readonly Theme _theme;

        internal PluginRulesForm(ILoadOrder order, PluginEntry plugin, List<PluginEntry> plugins, Theme theme)
        {
            _order = order;
            _plugin = plugin;
            _plugins = plugins;
            _theme = theme;
            InitializeComponent();
            AppFonts.ApplyTo(this);
            lblPlugin.Text = "Always load " + plugin.Name + " after:";
            cboAfter.Items.AddRange(plugins.Where(p => p != plugin && p.Header.IsMaster == plugin.Header.IsMaster)
                .Select(p => p.Name).OrderBy(n => n, StringComparer.OrdinalIgnoreCase).ToArray<object>());
            if (cboAfter.Items.Count > 0)
                cboAfter.SelectedIndex = 0;
            btnAdd.Enabled = cboAfter.Items.Count > 0;
            theme.Apply(this);
            ShowRules();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            _theme.Apply(this); // Again now the window exists, for the title bar.
        }

        private void ShowRules(string problem = null)
        {
            listRules.Items.Clear();
            listRules.Items.AddRange(_order.Choices.For(_plugin.Name).Select(a => new ListViewItem(a) { ForeColor = _theme.Text }).ToArray());
            btnRemove.Enabled = false;
            lblProblem.Text = problem ?? "";
            lblProblem.ForeColor = _theme.Missing;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            PluginEntry after = _plugins.First(p => p.Name == (string)cboAfter.SelectedItem);
            string problem = _order.Choices.Add(_plugin, after, _plugins);
            ShowRules(problem ?? Keep());
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (listRules.SelectedItems.Count == 0)
                return;
            _order.Choices.Remove(_plugin.Name, listRules.SelectedItems[0].Text);
            ShowRules(Keep());
        }

        /// <summary>Returns what went wrong, or null.</summary>
        private string Keep()
        {
            try
            {
                _order.SaveChoices();
                return null;
            }
            catch (LoadOrderException ex)
            {
                return "The rules could not be saved. " + ex.Message;
            }
        }

        private void listRules_SelectedIndexChanged(object sender, EventArgs e)
        {
            btnRemove.Enabled = listRules.SelectedItems.Count > 0;
        }

        private void listRules_DrawColumnHeader(object sender, DrawListViewColumnHeaderEventArgs e)
        {
            _theme.DrawHeading(e);
        }

        private void listRules_DrawSubItem(object sender, DrawListViewSubItemEventArgs e)
        {
            _theme.DrawCell(e);
        }

        private void listRules_Resize(object sender, EventArgs e)
        {
            colAfter.Width = Math.Max(100, listRules.Width - SystemInformation.VerticalScrollBarWidth - 4);
        }
    }
}
