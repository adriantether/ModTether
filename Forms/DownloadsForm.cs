using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using ModTether.Core.Downloads;

namespace ModTether.Forms
{
    /// <summary>All the downloads, and how each of them is going. IDownloads does the work.</summary>
    public partial class DownloadsForm : Form
    {
        private readonly IDownloads _downloads;
        private readonly IDownloadsHost _host;
        private readonly HelpLine _help;
        private Theme _theme;
        private bool _filling;

        internal DownloadsForm(Theme theme, IDownloadsHost host, IDownloads downloads)
        {
            _theme = theme;
            _host = host;
            _downloads = downloads;
            InitializeComponent();
            AppFonts.ApplyTo(this);
            typeof(Control).GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(listDownloads, true); // Or it flickers, as it changes all the time.
            _filling = true;
            chkWarn.Checked = host.WarnAbove != null;
            txtWarn.Text = (host.WarnAbove ?? 5).ToString();
            _filling = false;
            _help = new HelpLine(this, lblHelp, toolTip, WhatNext, WhyOff, lblOff);
            _downloads.Changed += (sender, e) => ShowDownloads();
            VisibleChanged += (sender, e) =>
            {
                ShowDownloads();
                ShowLinks();
            };
            ShowDownloads();
        }

        private List<Download> Selected
        {
            get { return listDownloads.SelectedItems.Cast<ListViewItem>().Select(r => (Download)r.Tag).ToList(); }
        }

        // ---------------------------------------------------------------- showing

        /// <summary>Only touches what changed, as this happens a few times in a second.</summary>
        private void ShowDownloads()
        {
            if (IsDisposed || _filling)
                return;
            List<Download> all = _downloads.All.Reverse().ToList(); // The newest first.
            if (!all.SequenceEqual(listDownloads.Items.Cast<ListViewItem>().Select(r => (Download)r.Tag)))
                FillList(all);
            foreach (ListViewItem row in listDownloads.Items)
                ShowRow(row, (Download)row.Tag);
            listDownloads.Visible = all.Count > 0;
            lblEmpty.Visible = all.Count == 0;
            ShowState();
        }

        private void FillList(List<Download> all)
        {
            List<Download> selected = Selected;
            _filling = true;
            listDownloads.BeginUpdate();
            listDownloads.Items.Clear();
            foreach (Download download in all)
                listDownloads.Items.Add(new ListViewItem(new[] { download.Request.Title, "", "", "", "" }) { Tag = download, Selected = selected.Contains(download) });
            if (listDownloads.SelectedItems.Count == 0 && listDownloads.Items.Count > 0)
                listDownloads.Items[0].Selected = true;
            listDownloads.EndUpdate();
            _filling = false;
            FitColumns();
        }

        private void ShowRow(ListViewItem row, Download download)
        {
            Put(row, colProgress, download.State == DownloadState.Waiting && download.Received == 0 ? "" : download.Percent == null ? Amounts.Size(download.Received) : download.Percent + "%");
            Put(row, colSize, download.Total == null ? "?" : Amounts.Size(download.Total.Value));
            Put(row, colSpeed, download.Speed > 0 ? Amounts.Size(download.Speed) + "/s" : "");
            Put(row, colState, Describe(download));
            Color colour = download.State == DownloadState.Done ? _theme.Installed : download.State == DownloadState.Failed ? _theme.Missing : download.IsActive ? _theme.Text : _theme.Muted;
            if (row.ForeColor != colour)
                row.ForeColor = colour;
        }

        private static void Put(ListViewItem row, ColumnHeader column, string text)
        {
            if (row.SubItems[column.Index].Text != text)
                row.SubItems[column.Index].Text = text;
        }

        private static string Describe(Download download)
        {
            switch (download.State)
            {
                case DownloadState.Waiting: return "Waiting for its turn";
                case DownloadState.Done: return "In your mod folder";
                case DownloadState.Failed: return "Didn't work";
                case DownloadState.Cancelled: return "Cancelled";
                default: return download.Problem != null ? "Trying again..." : download.TimeLeft == null ? "Starting..." : Amounts.Time(download.TimeLeft.Value) + " left";
            }
        }

        private void ShowState()
        {
            List<Download> selected = Selected;
            btnCancel.Enabled = selected.Any(d => d.IsActive);
            btnRetry.Enabled = selected.Any(d => d.CanRetry);
            btnCancelAll.Enabled = _downloads.All.Any(d => d.IsActive);
            btnPage.Enabled = selected.Count == 1;
            btnClear.Enabled = _downloads.All.Any(d => !d.IsActive);
            Set(lblDetail, selected.Count != 1 ? "" : selected[0].Problem ?? selected[0].Request.FileName + (selected[0].State == DownloadState.Done ? " is in your mod folder, and in the list on the left under Not installed yet." : ""));
            lblDetail.ForeColor = selected.Count == 1 && selected[0].State == DownloadState.Failed ? _theme.Missing : _theme.Text;
            Set(lblTotal, DescribeAll(_downloads.All));
            _help?.Show(); // Null while the page is still being made.
        }

        private static void Set(Label label, string text)
        {
            if (label.Text != text)
                label.Text = text;
        }

        /// <summary>Such as "2 downloading, 1 waiting, 45%, about 3 minutes left". Empty if none is busy.</summary>
        internal static string DescribeAll(IEnumerable<Download> downloads)
        {
            List<Download> active = downloads.Where(d => d.IsActive).ToList();
            if (active.Count == 0)
                return "";
            int running = active.Count(d => d.State == DownloadState.Running), waiting = active.Count - running;
            string text = running + " downloading" + (waiting == 0 ? "" : ", " + waiting + " waiting");
            if (active.Any(d => d.Total == null || d.Total == 0))
                return text; // The rest would be a guess.
            long received = active.Sum(d => d.Received), total = active.Sum(d => d.Total.Value);
            double speed = active.Sum(d => d.Speed);
            return text + ", " + Math.Min(100, received * 100 / total) + "%" + (speed > 0 ? ", about " + Amounts.Time(TimeSpan.FromSeconds(Math.Min(1e6, Math.Max(0, total - received) / speed))) + " left" : "");
        }

        /// <summary>Another program may have taken the links since, so this looks again each time.</summary>
        internal void ShowLinks()
        {
            _filling = true;
            chkLinks.Checked = _host.TakesLinks;
            _filling = false;
            btnTest.Enabled = chkLinks.Checked;
            Set(lblLinks, _host.DescribeLinks());
            _help?.Show();
        }

        // ---------------------------------------------------------------- buttons

        private void chkLinks_CheckedChanged(object sender, EventArgs e)
        {
            if (_filling)
                return;
            _host.TakesLinks = chkLinks.Checked;
            ShowLinks();
        }

        private void btnTest_Click(object sender, EventArgs e)
        {
            _host.TestLinks();
        }

        private void btnPage_Click(object sender, EventArgs e)
        {
            if (Selected.Count == 1)
                _host.OpenModPage(Selected[0].Request.ModId);
        }

        private void listDownloads_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_filling)
                ShowState();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            foreach (Download download in Selected)
                _downloads.Cancel(download);
        }

        private void btnCancelAll_Click(object sender, EventArgs e)
        {
            List<Download> active = _downloads.All.Where(d => d.IsActive).ToList();
            if (active.Count > 1 && !ThemedMessage.Confirm(this, "This stops all " + active.Count + " downloads, and removes what had arrived of them.", "Cancel all", "Cancel them all", "Keep going", MessageBoxIcon.Question, true))
                return;
            foreach (Download download in active)
                _downloads.Cancel(download);
        }

        private void btnRetry_Click(object sender, EventArgs e)
        {
            foreach (Download download in Selected)
                _downloads.Retry(download);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            _downloads.ClearFinished();
        }

        private void btnFolder_Click(object sender, EventArgs e)
        {
            _host.OpenModFolder();
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            _host.OpenTradingPost();
        }

        private void warn_Changed(object sender, EventArgs e)
        {
            if (_filling)
                return;
            txtWarn.Enabled = chkWarn.Checked;
            if (!chkWarn.Checked)
                _host.WarnAbove = null;
            else if (ReadLimit() is int limit)
                _host.WarnAbove = limit;
            txtWarn.ForeColor = ReadLimit() == null ? _theme.Missing : _theme.Text;
            _help.Show();
        }

        private int? ReadLimit()
        {
            return int.TryParse(txtWarn.Text.Trim(), out int limit) && limit > 0 ? limit : (int?)null;
        }

        // ---------------------------------------------------------------- help

        private string WhatNext()
        {
            return chkWarn.Checked && ReadLimit() == null ? "The limit has to be a whole number of megabytes, such as 5. Until then it stays at " + _host.WarnAbove + "."
                : _downloads.All.Count == 0 ? _host.NeedsSite ? "Start here: press Find mods, choose a mod, and press Download there. You can also press Mod Manager Download on any Fallout 4 mod's Nexus page." : "Start here: press Find mods, choose a mod, and press Download there."
                : _downloads.All.Any(d => d.State == DownloadState.Failed) ? "One of them didn't work. Click it to see why, and press Try again."
                : _downloads.All.Any(d => d.IsActive) ? "You can carry on with other things. Two download at a time, and the rest wait their turn. Each mod goes in the list on the left by itself when it's done."
                : "All done. The mods are in the list on the left, under Not installed yet. Click one there to install it.";
        }

        private string WhyOff(Control button)
        {
            if (button == btnTest)
                return "the box beside it isn't ticked, so there's nothing to test.";
            if (_downloads.All.Count == 0)
                return "there are no downloads yet.";
            return button == btnCancelAll ? "nothing is being downloaded." : button == btnClear ? "none of them has finished yet."
                : Selected.Count == 0 ? "no download is selected. Click one first."
                : button == btnPage ? "more than one is selected. Click one of them." : button == btnCancel ? "this one isn't being downloaded any more." : button == btnRetry ? "that's only for one that was cancelled or didn't work." : null;
        }

        // ---------------------------------------------------------------- looks

        internal void UseTheme(Theme theme)
        {
            _theme = theme;
            theme.Apply(this);
            theme.Apply(toolTip);
            _help.UseTheme(theme);
            TradingPost.ApplyTo(pnlHeader, lblTitle, lblAbout);
            lblEmpty.BackColor = theme.Surface;
            lblEmpty.Text = "Nothing is being downloaded." + Environment.NewLine + Environment.NewLine + "Press Find mods to look for some on Nexus Mods.";
            lblLinks.ForeColor = theme.Muted;
            txtWarn.Enabled = chkWarn.Checked;
            ShowDownloads();
            ShowLinks();
        }

        private void list_DrawColumnHeader(object sender, DrawListViewColumnHeaderEventArgs e)
        {
            _theme.DrawHeading(e);
        }

        private void list_DrawSubItem(object sender, DrawListViewSubItemEventArgs e)
        {
            _theme.DrawCell(e);
            var download = (Download)e.Item.Tag;
            if (e.Header != colProgress || download.Percent == null || e.SubItem.Text == "")
                return;
            Rectangle bar = Rectangle.Inflate(e.Bounds, -4, -3);
            using (var back = new SolidBrush(_theme.ButtonBack))
                e.Graphics.FillRectangle(back, bar);
            using (var full = new SolidBrush(download.State == DownloadState.Failed || download.State == DownloadState.Cancelled ? _theme.Border : _theme.Installed))
                e.Graphics.FillRectangle(full, bar.X, bar.Y, bar.Width * download.Percent.Value / 100, bar.Height);
            using (var edge = new Pen(_theme.Border))
                e.Graphics.DrawRectangle(edge, bar.X, bar.Y, bar.Width - 1, bar.Height - 1);
            // The number has to be readable on both halves, so each half is drawn in a colour that shows on it.
            const TextFormatFlags middle = TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.PreserveGraphicsClipping;
            var filled = new Rectangle(bar.X, bar.Y, bar.Width * download.Percent.Value / 100, bar.Height);
            Region before = e.Graphics.Clip;
            e.Graphics.SetClip(filled, System.Drawing.Drawing2D.CombineMode.Intersect);
            TextRenderer.DrawText(e.Graphics, e.SubItem.Text, listDownloads.Font, bar, _theme.Installed.GetBrightness() > 0.5 ? Color.Black : Color.White, middle);
            e.Graphics.Clip = before;
            e.Graphics.SetClip(filled, System.Drawing.Drawing2D.CombineMode.Exclude);
            TextRenderer.DrawText(e.Graphics, e.SubItem.Text, listDownloads.Font, bar, _theme.Text, middle);
            e.Graphics.Clip = before;
            before.Dispose();
        }

        private void list_Resize(object sender, EventArgs e)
        {
            FitColumns();
        }

        private void FitColumns()
        {
            ColumnWidths.Fit(listDownloads, new[] { 220, 130, 80, 90, 170 }, new[] { 50, 20, 5, 5, 20 });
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
