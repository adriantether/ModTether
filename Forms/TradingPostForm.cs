using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using ModTether.Core.NexusMods;
using ModTether.Core.Pictures;

namespace ModTether.Forms
{
    /// <summary>Looks through the mods on Nexus Mods. It starts out empty, and only asks Nexus for something when the user chose it. INexusMods does the asking.</summary>
    public partial class TradingPostForm : Form
    {
        private static readonly KeyValuePair<string, TimeSpan?>[] Times =
        {
            Choice("All time", null), Choice("24 Hours", 1), Choice("7 Days", 7), Choice("14 Days", 14), Choice("28 Days", 28), Choice("1 Year", 365)
        };

        private static readonly Order[] Orders =
        {
            new Order("The newest", ModSort.Added, false), new Order("The oldest", ModSort.Added, true), new Order("Last updated", ModSort.Updated, false),
            new Order("Most downloaded", ModSort.Downloads, false), new Order("Least downloaded", ModSort.Downloads, true), new Order("Most endorsed", ModSort.Endorsements, false),
            new Order("Least endorsed", ModSort.Endorsements, true), new Order("Name, A to Z", ModSort.Name, true), new Order("Name, Z to A", ModSort.Name, false)
        };

        /// <summary>A way to sort that Nexus knows.</summary>
        private class Order
        {
            public readonly string Name;
            public readonly ModSort Sort;
            public readonly bool IsUpwards;

            public Order(string name, ModSort sort, bool isUpwards)
            {
                Name = name;
                Sort = sort;
                IsUpwards = isUpwards;
            }
        }

        private const int MostPictureFiles = 100;

        private readonly ITradingPostHost _host;
        private readonly INexusMods _nexus;
        private readonly IPictureReader _pictures;
        private readonly HelpLine _help;
        private Theme _theme;
        private ModSearch _search; // Null until something was chosen.
        private string _when; // That in words, such as added in the last 7 days.
        private ModPage _page; // Null while there's none to show.
        private readonly Dictionary<int, ModPage> _seen = new Dictionary<int, ModPage>(); // The pages of this search so far, so that going back doesn't ask again.
        private readonly Dictionary<int, byte[]> _pictureFiles = new Dictionary<int, byte[]>(); // By the number of the mod, so that going back to one doesn't fetch it again. Null if it has none.
        private CancellationTokenSource _asking, _picturing;
        private ColumnHeader _pageColumn; // The heading that the mods on this page are sorted by. Null if it's as Nexus sent it.
        private bool _isPageUpwards;
        private bool _filling;

        private static KeyValuePair<string, TimeSpan?> Choice(string name, int? days)
        {
            return new KeyValuePair<string, TimeSpan?>(name, days == null ? (TimeSpan?)null : TimeSpan.FromDays(days.Value));
        }

        internal TradingPostForm(Theme theme, ITradingPostHost host, INexusMods nexus, IPictureReader pictures)
        {
            _theme = theme;
            _host = host;
            _nexus = nexus;
            _pictures = pictures;
            InitializeComponent();
            AppFonts.ApplyTo(this);
            _filling = true;
            cboTime.Items.AddRange(Times.Select(t => (object)t.Key).ToArray());
            cboSort.Items.AddRange(Orders.Select(s => (object)s.Name).ToArray());
            cboSort.SelectedIndex = 0;
            _filling = false;
            _help = new HelpLine(this, lblHelp, toolTip, WhatNext, WhyOff, lblOff);
            Disposed += (sender, e) => { _asking?.Cancel(); _picturing?.Cancel(); };
            ShowPage();
        }

        private NexusMod Selected
        {
            get { return listMods.SelectedItems.Count == 0 ? null : (NexusMod)listMods.SelectedItems[0].Tag; }
        }

        /// <summary>Mods may have been installed or deleted in the meantime.</summary>
        internal void CatchUp()
        {
            foreach (ListViewItem row in listMods.Items)
                ShowPlace(row);
            ShowOwned();
            ShowState();
        }

        private void ShowOwned()
        {
            string owned = Selected == null ? null : _host.DescribeOwned(Selected);
            lblOwned.Text = owned ?? "";
            lblOwned.ForeColor = Selected == null ? _theme.Text : OwnedMark.ColourOf(_host.WhereIs(Selected), _theme);
        }

        private void ShowPlace(ListViewItem row)
        {
            string place = _host.WhereIs((NexusMod)row.Tag);
            if (row.SubItems[colHere.Index].Text != place)
                row.SubItems[colHere.Index].Text = place;
            row.ForeColor = OwnedMark.ColourOf(place, _theme);
        }

        // ---------------------------------------------------------------- choosing

        private void cboTime_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_filling || cboTime.SelectedIndex < 0)
                return;
            _filling = true;
            txtFrom.Text = txtTo.Text = ""; // It's one or the other.
            _filling = false;
            KeyValuePair<string, TimeSpan?> time = Times[cboTime.SelectedIndex];
            Start(time.Value == null ? (DateTime?)null : DateTime.UtcNow - time.Value.Value, null, time.Value == null ? "of all time" : "added in the last " + time.Key.ToLower());
        }

        private void cboSort_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_filling)
                UseOrder();
        }

        /// <summary>For the columns that Nexus can sort by too.</summary>
        private ModSort? SortOf(ColumnHeader column)
        {
            return column == colMod ? ModSort.Name : column == colDownloads ? ModSort.Downloads : column == colLiked ? ModSort.Endorsements : column == colAdded ? ModSort.Added : (ModSort?)null;
        }

        /// <summary>Sorts the mods on this page by a column, and the other way round if they were already. It never fetches others: that's what Show first is for.</summary>
        private void listMods_ColumnClick(object sender, ColumnClickEventArgs e)
        {
            if (_page == null)
                return;
            ColumnHeader column = listMods.Columns[e.Column];
            Order now = Orders[cboSort.SelectedIndex];
            _isPageUpwards = _pageColumn == column ? !_isPageUpwards : _pageColumn == null && SortOf(column) == now.Sort ? !now.IsUpwards
                : column == colMod || column == colCategory || column == colAuthor; // Names from A, and the rest with the highest, the newest or the ones that the user has first.
            _pageColumn = column;
            NexusMod selected = Selected;
            ShowPage();
            ListViewItem row = listMods.Items.Cast<ListViewItem>().FirstOrDefault(r => r.Tag == selected);
            if (row == null)
                return;
            row.Selected = row.Focused = true;
            row.EnsureVisible();
        }

        private void UseOrder()
        {
            _pageColumn = null;
            if (_search == null)
                return;
            if (_page == null || _page.Total > ModSearch.PageSize)
            {
                Start(_search.From, _search.To, _when);
                return;
            }
            // They're all here, so there's no need to ask Nexus again.
            Order order = Orders[cboSort.SelectedIndex];
            _search.Sort = order.Sort;
            _search.IsUpwards = order.IsUpwards;
            List<NexusMod> mods = SortBy(_page.Mods, m => KeyOf(m, order.Sort), order.IsUpwards);
            _page.Mods.Clear();
            _page.Mods.AddRange(mods);
            ShowPage();
        }

        private static IComparable KeyOf(NexusMod mod, ModSort sort)
        {
            return sort == ModSort.Name ? mod.Name : sort == ModSort.Downloads ? mod.Downloads : sort == ModSort.Endorsements ? mod.Endorsements
                : (IComparable)((sort == ModSort.Updated ? mod.Updated : mod.Added) ?? DateTime.MinValue);
        }

        private static List<NexusMod> SortBy(IEnumerable<NexusMod> mods, Func<NexusMod, IComparable> key, bool isUpwards)
        {
            var compare = Comparer<IComparable>.Create((a, b) => a is string first && b is string second ? string.Compare(first, second, StringComparison.CurrentCultureIgnoreCase) : a.CompareTo(b));
            return (isUpwards ? mods.OrderBy(key, compare) : mods.OrderByDescending(key, compare)).ToList();
        }

        /// <summary>This page's mods, in the order that they're shown in.</summary>
        private List<NexusMod> ModsToShow()
        {
            List<NexusMod> mods = _page?.Mods ?? new List<NexusMod>();
            return _pageColumn == null ? mods : SortBy(mods, m => SortOf(_pageColumn) is ModSort sort ? KeyOf(m, sort) : _pageColumn == colCategory ? m.Category : _pageColumn == colAuthor ? m.Author : _host.WhereIs(m), _isPageUpwards);
        }

        /// <summary>The arrow in the heading of the column that it's sorted by.</summary>
        private void ShowArrow()
        {
            Order order = Orders[cboSort.SelectedIndex];
            foreach (ColumnHeader column in listMods.Columns)
            {
                bool isIt = _pageColumn == null ? SortOf(column) == order.Sort : _pageColumn == column;
                column.Tag = !isIt ? SortOrder.None : (_pageColumn == null ? order.IsUpwards : _isPageUpwards) ? SortOrder.Ascending : SortOrder.Descending;
            }
            HeadingPainter.Refresh(listMods);
        }

        private void btnGo_Click(object sender, EventArgs e)
        {
            if (WrongDates() != null)
                return;
            DateTime? from = ReadDate(txtFrom.Text), to = ReadDate(txtTo.Text);
            _filling = true;
            cboTime.SelectedIndex = -1;
            _filling = false;
            // The days are the user's own, so they start at midnight here.
            Start(from?.ToUniversalTime(), to?.AddDays(1).AddSeconds(-1).ToUniversalTime(), from == null ? "added up to " + Write(to.Value) : to == null ? "added since " + Write(from.Value)
                : from == to ? "added on " + Write(from.Value) : "added from " + Write(from.Value) + " to " + Write(to.Value));
        }

        private static string Write(DateTime day)
        {
            return day.ToString("d MMMM yyyy");
        }

        private static DateTime? ReadDate(string text)
        {
            return DateTime.TryParse(text.Trim(), CultureInfo.CurrentCulture, DateTimeStyles.AssumeLocal, out DateTime day) ? day.Date : (DateTime?)null;
        }

        /// <summary>Why the dates can't be used, or null if they can.</summary>
        private string WrongDates()
        {
            string from = txtFrom.Text.Trim(), to = txtTo.Text.Trim();
            return from == "" && to == "" ? "there are no dates yet. Fill in one or both, or choose a time on the left."
                : (from != "" && ReadDate(from) == null) || (to != "" && ReadDate(to) == null) ? "that isn't a date. Type it like " + DateTime.Today.ToShortDateString() + ", or press Pick."
                : from != "" && to != "" && ReadDate(from) > ReadDate(to) ? "the first day is after the last one." : null;
        }

        private void date_TextChanged(object sender, EventArgs e)
        {
            if (!_filling)
                ShowState();
        }

        private void date_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter)
                return;
            e.Handled = e.SuppressKeyPress = true; // Or it beeps.
            btnGo.PerformClick();
        }

        private void btnFrom_Click(object sender, EventArgs e)
        {
            PickDate(txtFrom, btnFrom);
        }

        private void btnTo_Click(object sender, EventArgs e)
        {
            PickDate(txtTo, btnTo);
        }

        private static void PickDate(TextBox box, Control under)
        {
            var calendar = new MonthCalendar { MaxSelectionCount = 1, MaxDate = DateTime.Today, SelectionStart = ReadDate(box.Text) is DateTime day && day <= DateTime.Today && day.Year > 1990 ? day : DateTime.Today };
            var popup = new ToolStripDropDown { Padding = Padding.Empty };
            popup.Items.Add(new ToolStripControlHost(calendar) { Margin = Padding.Empty, Padding = Padding.Empty });
            calendar.DateSelected += (sender, e) =>
            {
                box.Text = e.Start.ToShortDateString();
                popup.Close();
            };
            popup.Closed += (sender, e) => under.BeginInvoke(new Action(popup.Dispose)); // Not while it's still busy closing.
            popup.Show(under, 0, under.Height);
            calendar.Focus();
        }

        // ---------------------------------------------------------------- asking

        private void Start(DateTime? from, DateTime? to, string when)
        {
            Order order = Orders[cboSort.SelectedIndex];
            _search = new ModSearch { From = from, To = to, Sort = order.Sort, IsUpwards = order.IsUpwards };
            _when = when;
            _seen.Clear();
            _page = null;
            Ask(0);
        }

        private async void Ask(int skip)
        {
            _asking?.Cancel();
            ModPage before = _page;
            int beforeSkip = _search.Skip;
            _search.Skip = skip;
            if (_seen.TryGetValue(skip, out ModPage seen))
            {
                _asking = null;
                _page = seen;
                ShowPage();
                return;
            }
            var stop = _asking = new CancellationTokenSource();
            _page = null;
            ShowPage();
            string problem = null;
            try
            {
                ModPage page = await _nexus.FindAsync(_search, stop.Token);
                if (stop != _asking || IsDisposed)
                    return; // Something else was chosen in the meantime.
                _seen[skip] = _page = page;
            }
            catch (OperationCanceledException)
            {
                return;
            }
            catch (NexusModsException ex)
            {
                if (stop != _asking || IsDisposed)
                    return;
                problem = ex.Message;
            }
            _asking = null;
            _host.ShowUse();
            if (problem != null && before != null)
            {
                _page = before; // Better than losing the place in a long list.
                _search.Skip = beforeSkip;
                ShowPage();
                ThemedMessage.Show(this, "Page " + (skip / ModSearch.PageSize + 1).ToString("N0") + " couldn't be shown, so you're still on page " + PageNumber.ToString("N0") + "." + Environment.NewLine + Environment.NewLine + problem, "Trading Post", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            ShowPage();
            if (problem == null)
                return;
            lblEmpty.Text = problem;
            _filling = true;
            cboTime.SelectedIndex = -1; // Or choosing the same one again would do nothing.
            _filling = false;
        }

        /// <summary>From 1.</summary>
        private int PageNumber
        {
            get { return (_search?.Skip ?? 0) / ModSearch.PageSize + 1; }
        }

        /// <summary>How many mods this search has on all its pages. While the next page is on its way, it's known from the ones before.</summary>
        private int Total
        {
            get { return (_page ?? _seen.Values.FirstOrDefault())?.Total ?? 0; }
        }

        private int PageCount
        {
            get { return Math.Max(1, (Total + ModSearch.PageSize - 1) / ModSearch.PageSize); }
        }

        private int? ReadPage()
        {
            return int.TryParse(txtPage.Text.Trim(), NumberStyles.AllowThousands, CultureInfo.CurrentCulture, out int page) && page >= 1 && page <= PageCount ? page : (int?)null;
        }

        private void txtPage_TextChanged(object sender, EventArgs e)
        {
            txtPage.ForeColor = ReadPage() == null ? _theme.Missing : _theme.Text;
            _help?.Show(); // Null while the page is still being made.
        }

        private void txtPage_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter)
                return;
            e.Handled = e.SuppressKeyPress = true; // Or it beeps.
            if (_page != null && ReadPage() is int page && page != PageNumber)
                Ask((page - 1) * ModSearch.PageSize);
        }

        private void txtPage_Leave(object sender, EventArgs e)
        {
            txtPage.Text = PageNumber.ToString("N0"); // Whatever was typed and not used.
        }

        private void btnFirst_Click(object sender, EventArgs e)
        {
            Ask(0);
        }

        private void btnPrevious_Click(object sender, EventArgs e)
        {
            Ask(Math.Max(0, _search.Skip - ModSearch.PageSize));
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            Ask(_search.Skip + ModSearch.PageSize);
        }

        // ---------------------------------------------------------------- showing

        private void ShowPage()
        {
            listMods.BeginUpdate();
            listMods.Items.Clear();
            foreach (NexusMod mod in ModsToShow())
            {
                var row = new ListViewItem(new[] { mod.Name, mod.Category, mod.Author, mod.Downloads.ToString("N0"), mod.Endorsements.ToString("N0"), mod.Added?.ToLocalTime().ToString("d MMM yyyy") ?? "", "" }) { Tag = mod };
                ShowPlace(row);
                listMods.Items.Add(row);
            }
            if (listMods.Items.Count > 0)
                listMods.Items[0].Selected = true;
            listMods.EndUpdate();
            ShowArrow();
            txtPage.Text = PageNumber.ToString("N0");
            bool hasMods = listMods.Items.Count > 0;
            listMods.Visible = hasMods;
            lblEmpty.Visible = !hasMods;
            lblEmpty.Text = _asking != null ? "Asking Nexus Mods..." : _search == null ? "Choose a time at the top, such as 7 Days, to see the mods that were added." : "No mods were " + _when + ".";
            FitColumns();
            ShowMod();
        }

        private void ShowMod()
        {
            NexusMod mod = Selected;
            pnlMod.Visible = mod != null;
            lblMod.Text = mod == null ? "" : mod.Name + (mod.Version == "" ? "" : "  " + mod.Version);
            lblSummary.Text = mod == null ? "" : "By " + mod.Author + (mod.Updated == null ? "" : ", last updated on " + mod.Updated.Value.ToLocalTime().ToString("d MMMM yyyy")) + Environment.NewLine + Environment.NewLine + mod.Summary;
            ShowOwned();
            ShowPicture(mod);
            ShowState();
        }

        private async void ShowPicture(NexusMod mod)
        {
            const int pause = 250;
            _picturing?.Cancel();
            PutPicture(null);
            if (mod == null)
                return;
            var stop = _picturing = new CancellationTokenSource();
            var wait = new PictureWait(lblPicture);
            try
            {
                if (!_pictureFiles.TryGetValue(mod.Id, out byte[] file))
                {
                    await Task.Delay(pause, stop.Token); // Someone going down the list doesn't want them all.
                    file = await _nexus.GetPictureAsync(mod, wait, stop.Token);
                    if (_pictureFiles.Count >= MostPictureFiles)
                        _pictureFiles.Clear();
                    _pictureFiles[mod.Id] = file;
                }
                Bitmap picture = file == null ? null : await OpenPictureAsync(file, picMod.Size);
                if (stop.IsCancellationRequested || IsDisposed)
                    picture?.Dispose();
                else if (picture == null)
                    wait.Finish("This mod has no picture.");
                else
                    PutPicture(picture);
            }
            catch (OperationCanceledException) { }
            catch (Exception ex) when (ex is NexusModsException || ex is PictureException)
            {
                if (!stop.IsCancellationRequested && !IsDisposed)
                    wait.Finish(ex.Message);
            }
            finally
            {
                wait.Dispose();
            }
        }

        /// <summary>Not on the window's own thread, as a big one takes a moment.</summary>
        private Task<Bitmap> OpenPictureAsync(byte[] file, Size box)
        {
            return Task.Run(() =>
            {
                using (Bitmap picture = _pictures.Read(file))
                    return new Bitmap(picture, FitIn(picture.Size, box));
            });
        }

        /// <summary>The originals can be huge.</summary>
        private static Size FitIn(Size picture, Size box)
        {
            float scale = Math.Min(1, Math.Min(box.Width * 2f / picture.Width, box.Height * 2f / picture.Height));
            return new Size(Math.Max(1, (int)(picture.Width * scale)), Math.Max(1, (int)(picture.Height * scale)));
        }

        private void PutPicture(Image picture)
        {
            Image old = picMod.Image;
            picMod.Image = picture;
            lblPicture.Visible = picture == null;
            old?.Dispose();
        }

        /// <summary>True if only the mods on this page are sorted by what the user clicked.</summary>
        private bool IsOnlyPage
        {
            get { return _pageColumn != null && _page != null && _page.Total > ModSearch.PageSize; }
        }

        private string Describe(ColumnHeader column)
        {
            return column == colMod ? "name" : column == colDownloads ? "downloads" : column == colLiked ? "endorsements" : column == colAdded ? "date added" : column == colCategory ? "category" : column == colAuthor ? "author" : "what you have";
        }

        private void ShowState()
        {
            int first = _search?.Skip ?? 0, total = Total, last = Math.Min(total, first + ModSearch.PageSize);
            btnGo.Enabled = WrongDates() == null;
            pnlPaging.Visible = total > ModSearch.PageSize; // With only one page there's nowhere to go.
            lblOf.Text = "of " + PageCount.ToString("N0");
            txtPage.Enabled = _page != null;
            btnFirst.Enabled = btnPrevious.Enabled = _page != null && first > 0;
            btnNext.Enabled = _page != null && last < total;
            btnOpen.Enabled = Selected != null;
            string why = _host.WhyNoDownload();
            btnDownload.Enabled = Selected != null && why == null;
            string note = why != null ? "Download is off because " + why : _host.DownloadNote();
            lblNoDownload.Visible = note != null;
            lblNoDownload.Text = note ?? "";
            lblNoDownload.MaximumSize = new Size(Math.Max(200, pnlPages.ClientSize.Width - pnlPages.Padding.Horizontal), 0); // So that it wraps.
            lblPage.Text = total == 0 ? "" : (first + 1).ToString("N0") + " to " + last.ToString("N0") + " of " + total.ToString("N0") + " mods " + _when + (IsOnlyPage ? ", this page by " + Describe(_pageColumn) : "");
            lblUse.Text = _host.DescribeUse();
            _help.Show();
        }

        private void listMods_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Moving from one to another first says that nothing is selected.
            if (listMods.SelectedItems.Count > 0)
                ShowMod();
        }

        private void listMods_ItemActivate(object sender, EventArgs e)
        {
            (btnDownload.Enabled ? btnDownload : btnOpen).PerformClick();
        }

        private void btnDownload_Click(object sender, EventArgs e)
        {
            if (Selected != null)
                _host.ChooseDownload(Selected);
        }

        private void btnDownloads_Click(object sender, EventArgs e)
        {
            _host.OpenDownloads();
        }

        private void btnOpen_Click(object sender, EventArgs e)
        {
            if (Selected != null)
                _host.OpenPage(Selected.FilesPage);
        }

        // ---------------------------------------------------------------- help

        private string WhatNext()
        {
            return _asking != null ? "One moment..."
                : _search == null ? "Start here: choose a time, or two dates and Go. Nothing is asked of Nexus until you do."
                : _page == null ? "That didn't work this time. Choose a time again to try once more."
                : _page.Mods.Count == 0 ? "There's nothing here. Choose a longer time."
                : txtPage.Focused && ReadPage() == null ? "There's no such page. Type a number from 1 to " + PageCount.ToString("N0") + ", and press Enter."
                : txtPage.Focused && ReadPage() != PageNumber ? "Press Enter to go to page " + txtPage.Text.Trim() + "."
                : IsOnlyPage ? "A heading only sorts the mods on this page, now by " + Describe(_pageColumn) + ". To choose which of all the mods come first, use Show first at the top."
                : "Coloured rows are mods you already have. Click a mod to see what it is, or a heading to sort this page by it. To get one, press " + (_host.WhyNoDownload() == null ? "Download, and choose its file." : "Open its Nexus page, and save the download in your mod folder.") + " Mods for adults aren't in this list.";
        }

        private string WhyOff(Control button)
        {
            if (button == btnGo)
                return WrongDates();
            if (_asking != null)
                return "Nexus is still being asked.";
            if (_page == null || _page.Mods.Count == 0)
                return "there are no mods here yet. Choose a time first.";
            if (button == btnDownload && _host.WhyNoDownload() != null)
                return null; // That's next to the button already.
            return button == btnOpen || button == btnDownload ? "no mod is selected. Click one first." : !btnPrevious.Enabled && !btnNext.Enabled ? "these are all of them." : button == btnPrevious || button == btnFirst ? "this is the first page." : "this is the last page.";
        }

        // ---------------------------------------------------------------- looks

        internal void UseTheme(Theme theme)
        {
            _theme = theme;
            theme.Apply(this);
            theme.Apply(toolTip);
            _help.UseTheme(theme);
            TradingPost.ApplyTo(pnlHeader, lblTitle, lblAbout);
            lblEmpty.BackColor = picMod.BackColor = lblPicture.BackColor = theme.Surface;
            lblPicture.ForeColor = theme.Text;
            lblEmpty.ForeColor = theme.Text;
            lblPage.ForeColor = theme.Text;
            lblUse.ForeColor = theme.Muted;
            lblNoDownload.BackColor = theme.NoticeBack;
            lblNoDownload.ForeColor = theme.NoticeText;
            lblMod.Font = new Font(Font.FontFamily, 12, FontStyle.Bold);
            lblOwned.Font = new Font(Font, FontStyle.Bold);
            CatchUp();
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
            ColumnWidths.Fit(listMods, new[] { 170, 126, 96, 100, 90, 92, 104 }, new[] { 36, 20, 16, 7, 7, 7, 7 });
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
