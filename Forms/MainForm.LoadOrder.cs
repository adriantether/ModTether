using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using ModTether.Core;
using ModTether.Core.LoadOrder;

namespace ModTether.Forms
{
    // The only part of the main window that touches the load order: opening its page, and telling the user when the order needs a look: after new plugins came, or if one is in the wrong place.
    public partial class MainForm : ILoadOrderHost
    {
        private LoadOrderForm _loadOrder;
        private List<string> _newPlugins = new List<string>();

        private void menuLoadOrder_Click(object sender, EventArgs e)
        {
            bool wasOpen = menuLoadOrder.Checked;
            if (!CloseTools() || wasOpen)
                return;
            if (_engine == null)
            {
                ShowInfo(SetupMessage());
                return;
            }
            if (_loadOrder == null)
            {
                _loadOrder = new LoadOrderForm(_theme, this);
                Embed(_loadOrder);
                _loadOrder.UseTheme(_theme);
            }
            OpenTool(menuLoadOrder, _loadOrder);
            _loadOrder.Open(CreateLoadOrder());
        }

        private void btnOrder_Click(object sender, EventArgs e)
        {
            if (!menuLoadOrder.Checked)
                menuLoadOrder_Click(sender, e);
        }

        private static IPluginPlacer CreatePlacer(string gameFolder, PluginList plugins)
        {
            return LoadOrderFactory.CreatePlacer(gameFolder, plugins);
        }

        private ILoadOrder CreateLoadOrder()
        {
            return LoadOrderFactory.Create(_engine.GameFolder, new PluginList(PluginList.DefaultPath()));
        }

        /// <summary>
        /// Looks for plugins that weren't there when the user last checked the order. It goes by what is in the game, so ones that
        /// were added by hand or by another program count too.
        /// </summary>
        private void NoticePlugins()
        {
            _newPlugins = new List<string>();
            int wrong = 0;
            if (_engine != null)
            {
                try
                {
                    ILoadOrder order = CreateLoadOrder();
                    List<PluginEntry> plugins = order.Load();
                    _newPlugins = order.FindNew();
                    wrong = plugins.Count(p => order.FindProblems(p, plugins).Any(t => t.IsOrder));
                }
                catch (LoadOrderException)
                {
                    // Being written by another program, most likely. The next look will do.
                }
            }
            btnOrder.Visible = _newPlugins.Count > 0 || wrong > 0;
            btnOrder.Text = wrong > 0 ? "Load order needs fixing" : "Check load order (" + _newPlugins.Count + " new)";
            btnOrder.BackColor = wrong > 0 ? _theme.ProblemBack : _theme.NoticeBack;
            btnOrder.ForeColor = wrong > 0 ? _theme.ProblemText : _theme.NoticeText;
        }

        // ---------------------------------------------------------------- what the page asks for

        string ILoadOrderHost.ModWith(string plugin)
        {
            return _mods.FirstOrDefault(m => m.IsInstalled() && m.Plugins.Contains(plugin, StringComparer.OrdinalIgnoreCase))?.Name ?? "";
        }

        string ILoadOrderHost.CategoryOf(string plugin)
        {
            return _mods.FirstOrDefault(m => m.IsInstalled() && m.Plugins.Contains(plugin, StringComparer.OrdinalIgnoreCase))?.Category ?? "";
        }

        void ILoadOrderHost.OrderChanged()
        {
            FillTree(); // A mod may be missing something now, or no longer.
        }
    }
}
