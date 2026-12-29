using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;
using ModTether.Core.Downloads;
using ModTether.Core.Nexus;
using ModTether.Core.NexusMods;

namespace ModTether.Forms
{
    /// <summary>Shows the files on a mod's page, to choose which ones to download. It says how big they are, and asks first if that's over the user's own limit. The downloading is up to the caller.</summary>
    public partial class ChooseFileForm : Form
    {
        private readonly NexusMod _mod;
        private readonly IDownloadsHost _host;
        private readonly CancellationTokenSource _stop = new CancellationTokenSource();
        private Theme _theme;
        private HelpLine _help;
        private List<NexusFile> _files; // Null until Nexus has answered.
        private bool _isAsking = true;

        internal ChooseFileForm(NexusMod mod, IDownloadsHost host, Theme theme)
        {
            _mod = mod;
            _host = host;
            _theme = theme;
            InitializeComponent();
            AppFonts.ApplyTo(this);
            lblAbout.Text = mod.Name;
            Disposed += (sender, e) => _stop.Cancel();
            ApplyTheme();
            ShowFiles();
        }

        /// <summary>What the user chose, once the window has closed with OK.</summary>
        internal List<NexusFile> GetChosen()
        {
            return listFiles.SelectedItems.Cast<ListViewItem>().Select(r => (NexusFile)r.Tag).ToList();
        }

        protected override async void OnShown(EventArgs e)
        {
            base.OnShown(e);
            ApplyTheme(); // Again now the window exists, for the title bar.
            string problem = null;
            try
            {
                NexusModFiles found = await _host.FindFilesAsync(_mod.Id, _stop.Token);
                _files = found?.Files;
                problem = found == null ? "Nexus doesn't show the files of this mod. Its page may be hidden or gone." : null;
            }
            catch (OperationCanceledException)
            {
                return;
            }
            catch (NexusException ex)
            {
                problem = ex.Message;
            }
            if (IsDisposed)
                return;
            _isAsking = false;
            ShowFiles();
            if (problem != null)
                lblEmpty.Text = problem;
        }

        private void ShowFiles()
        {
            List<NexusFile> all = _files ?? new List<NexusFile>();
            bool hasOld = all.Any(f => !f.IsCurrent), hasCurrent = all.Any(f => f.IsCurrent);
            chkOld.Visible = hasOld && hasCurrent;
            IEnumerable<NexusFile> shown = all.Where(f => f.IsCurrent || chkOld.Checked || !hasCurrent).OrderByDescending(f => f.IsCurrent).ThenByDescending(f => f.IsPrimary).ThenBy(f => Rank(f.Kind)).ThenByDescending(f => f.Uploaded);
            listFiles.BeginUpdate();
            listFiles.Items.Clear();
            foreach (NexusFile file in shown)
            {
                bool isHere = _host.IsHere(file);
                listFiles.Items.Add(new ListViewItem(new[] { file.Name ?? file.FileName, file.Kind, file.Version, file.Size == 0 ? "?" : Amounts.Size(file.Size), file.Uploaded.ToLocalTime().ToString("d MMM yyyy"), isHere ? OwnedMark.Downloaded : "" })
                {
                    Tag = file, ForeColor = isHere ? OwnedMark.ColourOf(OwnedMark.Downloaded, _theme) : file.IsCurrent ? _theme.Text : _theme.Muted
                });
            }
            if (listFiles.Items.Count > 0)
                listFiles.Items[0].Selected = true;
            listFiles.EndUpdate();
            listFiles.Visible = listFiles.Items.Count > 0;
            lblEmpty.Visible = !listFiles.Visible;
            lblEmpty.Text = _isAsking ? "Asking Nexus Mods which files there are..." : "There are no files on the page of this mod.";
            FitColumns();
            ShowChoice();
            if (listFiles.Visible)
                listFiles.Focus();
        }

        private static int Rank(string kind)
        {
            return Array.IndexOf(new[] { "Main", "Update", "Optional", "Miscellaneous", "Old" }, kind);
        }

        private void ShowChoice()
        {
            List<NexusFile> chosen = GetChosen();
            btnDownload.Enabled = chosen.Count > 0 && (chosen.Count == 1 || !_host.NeedsSite);
            btnDownload.Text = _host.NeedsSite ? "Get it on Nexus..." : chosen.Count > 1 ? "Download " + chosen.Count : "Download";
            string about = chosen.Count == 1 ? Plain(chosen[0].Description) : "";
            lblFile.Text = chosen.Count == 0 ? "" : chosen.Count > 1 ? "Selected: " + string.Join(", ", chosen.Select(f => f.Name)) + "." : about == "" ? "The author didn't write anything about this file." : about;
            string warning = Warning(chosen, _host);
            lblSize.Text = chosen.Count == 0 ? "" : warning ?? SizeOf(chosen) + "." + (_host.GuessTime(chosen.Sum(f => f.Size)) is string time ? " That takes about " + time + "." : "");
            lblSize.BackColor = warning == null ? BackColor : _theme.NoticeBack;
            lblSize.ForeColor = warning == null ? _theme.Text : _theme.NoticeText;
            _help?.Show();
        }

        private static string SizeOf(List<NexusFile> files)
        {
            return files.Any(f => f.Size == 0) ? "Nexus doesn't say how big this is" : (files.Count == 1 ? "This is " : "Together they're ") + Amounts.Size(files.Sum(f => f.Size));
        }

        /// <summary>Null if it's not over the limit. If the size isn't known, it might be.</summary>
        private static string Warning(List<NexusFile> files, IDownloadsHost host)
        {
            int? limit = host.WarnAbove;
            long size = files.Sum(f => f.Size);
            if (limit == null || files.Count == 0 || (size <= limit * Amounts.Megabyte && files.All(f => f.Size > 0)))
                return null;
            string time = host.GuessTime(size);
            return SizeOf(files) + (files.Any(f => f.Size == 0) ? ", so it could be" : ", which is") + " over your limit of " + limit.Value.ToString("N0") + " MB."
                + (time == null ? "" : " At the speed of your last download, it takes about " + time + ".");
        }

        /// <summary>The texts on the site can have codes in them.</summary>
        private static string Plain(string text)
        {
            text = Regex.Replace(text ?? "", @"<[^<>]{1,200}>|\[/?[a-zA-Z*]{1,10}(=[^\[\]]{0,200})?\]", " ");
            return Regex.Replace(WebUtility.HtmlDecode(text), @"\s+", " ").Trim();
        }

        private void btnDownload_Click(object sender, EventArgs e)
        {
            List<NexusFile> chosen = GetChosen();
            if (chosen.Count > 0 && IsSure(this, chosen, _host))
                DialogResult = DialogResult.OK;
        }

        /// <summary>Asks first if the user has a file already, or if it's over the limit. True to go ahead.</summary>
        internal static bool IsSure(IWin32Window owner, List<NexusFile> chosen, IDownloadsHost host)
        {
            List<NexusFile> here = chosen.Where(host.IsHere).ToList();
            if (here.Count > 0 && !ThemedMessage.Confirm(owner, "You have this in your mod folder already:" + Environment.NewLine + Environment.NewLine + string.Join(Environment.NewLine, here.Select(f => "    " + f.Name))
                + Environment.NewLine + Environment.NewLine + "Downloading it again replaces that file.", "You have this already", "Download again", "Cancel", MessageBoxIcon.Question, true))
                return false;
            string warning = Warning(chosen, host);
            return warning == null || ThemedMessage.Confirm(owner, warning + Environment.NewLine + Environment.NewLine + "Do you want to download it? You can still cancel it later, on the Downloads page. That's also where you can change your limit.",
                "A big download", "Download", "Cancel", MessageBoxIcon.Warning);
        }

        private void btnPage_Click(object sender, EventArgs e)
        {
            _host.OpenPage(_mod.FilesPage);
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }

        private void chkOld_CheckedChanged(object sender, EventArgs e)
        {
            ShowFiles();
        }

        private void listFiles_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowChoice();
        }

        private void listFiles_ItemActivate(object sender, EventArgs e)
        {
            btnDownload.PerformClick();
        }

        // ---------------------------------------------------------------- looks

        private string WhatNext()
        {
            return _isAsking ? "One moment..." : listFiles.Items.Count == 0 ? "There's nothing to download here. Its Nexus page may say why."
                : _host.NeedsSite ? "Press Get it on Nexus. Your browser opens at this file. Press Slow download there and wait for the countdown, and the file comes here by itself. Most mods only need the Main file."
                : listFiles.Items.Count == 1 ? "Press Download to get this file. It goes in your mod folder, and then it's in your mod list."
                : "Most mods only need the Main file. Optional ones are extras, and Update ones go on top of the main file. Hold Ctrl and click to choose more than one.";
        }

        private void ApplyTheme()
        {
            _theme.Apply(this);
            _theme.Apply(toolTip);
            _help = _help ?? new HelpLine(this, lblHelp, toolTip, WhatNext, c => c != btnDownload ? null : _isAsking ? "Nexus is still being asked." : listFiles.Items.Count == 0 ? "there's no file to download." : listFiles.SelectedItems.Count > 1 ? "with a free account, files have to be got one at a time. Click one of them." : "no file is selected. Click one first.", lblOff);
            _help.Show();
            _help.UseTheme(_theme);
            TradingPost.ApplyTo(pnlHeader, lblTitle, lblAbout);
            lblEmpty.BackColor = _theme.Surface;
            ShowChoice();
        }

        private void list_DrawColumnHeader(object sender, DrawListViewColumnHeaderEventArgs e)
        {
            _theme.DrawHeading(e);
        }

        private void list_DrawSubItem(object sender, DrawListViewSubItemEventArgs e)
        {
            OwnedMark.DrawCell(e, _theme, colHere);
        }

        private void list_Resize(object sender, EventArgs e)
        {
            FitColumns();
        }

        private void FitColumns()
        {
            ColumnWidths.Fit(listFiles, new[] { 220, 90, 76, 80, 92, 104 }, new[] { 60, 8, 14, 6, 6, 6 });
        }

        private void pnlHeader_Paint(object sender, PaintEventArgs e)
        {
            TradingPost.DrawHeader(e.Graphics, pnlHeader.ClientRectangle);
        }

        private void pnlHeader_Resize(object sender, EventArgs e)
        {
            pnlHeader.Invalidate();
        }
    }
}
