using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using ModTether.Core;
using ModTether.Core.Nexus;

namespace ModTether.Forms
{
    // The Nexus Mods account, and checking for updates. This is the only place where the main window touches Nexus. Nothing is
    // sent until the user opens the account window or presses a button, as Nexus's rules ask for. A fault in it ends in a message
    // here, and the rest of the app carries on.
    public partial class MainForm
    {
        private const string NexusTitle = "Nexus Mods";
        private const int LongestList = 15;

        private readonly INexusAccount _nexus = NexusFactory.Create();
        private readonly HashSet<ModEntry> _ticked = new HashSet<ModEntry>();
        private CancellationTokenSource _nexusStop; // Not null while checking for updates.
        private bool _connecting;
        private NexusUpdatedList _updated; // Used again for half an hour, to save asking for it twice.
        private int _spent; // Requests used by the check that is running.

        private bool IsConnected
        {
            get { return _nexus?.User != null; }
        }

        private void menuNexus_Click(object sender, EventArgs e)
        {
            try
            {
                using (var form = new NexusForm(_nexus, _theme))
                    form.ShowDialog(this);
            }
            catch (Exception ex)
            {
                ThemedMessage.Show(this, "The Nexus Mods window had a problem and was closed. The rest of the app isn't affected."
                    + Environment.NewLine + Environment.NewLine + ex.Message, "Nexus Mods account", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            ShowConnection();
        }

        // ---------------------------------------------------------------- the bar under the list

        private void ShowNexusBar()
        {
            ShowNexusUse();
            ShowAccount();
            if (!IsConnected)
                _ticked.Clear();
            _ticked.RemoveWhere(m => !CanTick(m) || !_mods.Contains(m));
            pnlNexus.Visible = IsConnected || (_nexus?.HasSavedKey ?? false);
            NexusAllowance left = _nexus?.Allowance;
            lblNexus.Text = "Nexus: " + (_connecting ? "connecting..." : !IsConnected ? "not connected yet" : left == null ? "requests left not known" : left.Describe());
            List<ModEntry> tickable = TickableInList();
            btnTickAll.Text = tickable.Count > 0 && tickable.All(_ticked.Contains) ? "Untick all" : "Tick all";
            btnTickAll.Enabled = IsConnected && !_busy && tickable.Count > 0;
            lblNexus.ForeColor = IsConnected && left != null && left.LeftNow < 50 ? _theme.Missing : _theme.Text;

            if (_nexusStop != null)
            {
                btnNexus.Text = _nexusStop.IsCancellationRequested ? "Stopping..." : "Stop";
                btnNexus.Enabled = !_nexusStop.IsCancellationRequested;
                return;
            }
            btnNexus.Text = !IsConnected ? "Connect" : _ticked.Count == 0 ? "Check ticked" : "Check " + Count(_ticked.Count, "mod");
            btnNexus.Enabled = !_busy && !_connecting && (!IsConnected || _ticked.Count > 0);
            toolTip.SetToolTip(btnNexus, !IsConnected ? "Logs in to Nexus Mods with your saved key"
                : _ticked.Count == 0 ? "Tick the mods you want to check for updates"
                : DescribeCost(_ticked));
        }

        /// <summary>At the top of the window: which kind of account it is, as that decides if mods can be downloaded here. Nexus says so when the user connects.</summary>
        private void ShowAccount()
        {
            bool isPremium = IsConnected && _nexus.User.IsPremium;
            lnkAccount.Text = "Nexus: " + (_connecting ? "connecting..." : !IsConnected ? "not connected" : isPremium ? "Premium account" : "free account");
            lnkAccount.LinkColor = lnkAccount.VisitedLinkColor = isPremium ? _theme.Installed : _theme.Text;
            lnkAccount.BackColor = System.Drawing.Color.Transparent; // The bar behind it has a pattern in some themes.
            toolTip.SetToolTip(lnkAccount, (!IsConnected ? "You're not connected to Nexus Mods, so mods can't be downloaded in ModTether yet." : isPremium ? "You can download mods in ModTether, from the Trading Post."
                : "You can download mods from the Trading Post. With a free account, each download starts on the Nexus page, and then comes here by itself.") + " Click to open your Nexus account.");
        }

        private void lnkAccount_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (!_busy && !_connecting)
                menuNexus.PerformClick();
        }

        /// <summary>What was used in the last 24 hours, beside the link to a mod's Nexus page.</summary>
        private void ShowNexusUse()
        {
            int used = _nexus?.UsedLastDay ?? 0;
            lblNexusUse.Text = used.ToString("N0") + " Nexus request" + (used == 1 ? "" : "s") + " in 24 hours";
            lblNexusUse.Visible = _pack == null && _current != null && _current.NexusId > 0 && (used > 0 || IsConnected || (_nexus?.HasSavedKey ?? false));
        }

        /// <summary>After logging in or out, as the boxes beside the mods come and go with it.</summary>
        private void ShowConnection()
        {
            ShowNexusBar();
            foreach (TreeNode node in AllNodes().Where(n => n.Tag is ModEntry && !IsGhost(n)))
                ShowTick(node);
            _tradingPost?.CatchUp();
        }

        private async void btnNexus_Click(object sender, EventArgs e)
        {
            if (_nexusStop != null)
            {
                _nexusStop.Cancel();
                ShowNexusBar();
            }
            else if (_busy || _connecting)
                return;
            else if (!IsConnected)
                await ConnectAsync();
            else if (_ticked.Count > 0)
                await CheckForUpdatesAsync();
        }

        private async Task ConnectAsync()
        {
            string problem = null;
            _connecting = true;
            ShowNexusBar();
            try
            {
                await _nexus.ResumeAsync(CancellationToken.None);
            }
            catch (Exception ex)
            {
                problem = ex.Message;
            }
            _connecting = false;
            if (IsDisposed)
                return;
            ShowConnection();
            if (problem != null)
                ShowInfo(problem);
        }

        // ---------------------------------------------------------------- the boxes beside the mods

        private void FillTicks()
        {
            treeMods.StateImageList = null; // Windows keeps a copy, so the list has to be handed over again.
            StatusIcons.FillTicks(iconsTicks, 16 * Math.Max(96, DeviceDpi) / 96, _theme);
            treeMods.StateImageList = iconsTicks;
        }

        private static bool CanTick(ModEntry mod)
        {
            return mod != null && mod.IsInstalled() && mod.NexusId > 0;
        }

        private void ShowTick(TreeNode node)
        {
            var mod = node.Tag as ModEntry;
            int box = !IsConnected || !CanTick(mod) ? -1 : _ticked.Contains(mod) ? 1 : 0;
            if (node.StateImageIndex != box)
                node.StateImageIndex = box;
        }

        private void SetTicks(IEnumerable<ModEntry> mods, bool on)
        {
            foreach (ModEntry mod in mods.Where(CanTick))
            {
                if (on)
                    _ticked.Add(mod);
                else
                    _ticked.Remove(mod);
            }
            ShowConnection();
        }

        private void FlipTick(ModEntry mod)
        {
            if (IsConnected && !_busy && CanTick(mod))
                SetTicks(new[] { mod }, !_ticked.Contains(mod));
        }

        /// <summary>Only what is in the list at the moment, so that a search or a filter counts.</summary>
        private List<ModEntry> TickableInList()
        {
            return AllNodes().Where(n => !IsGhost(n)).Select(n => n.Tag as ModEntry).Where(CanTick).Distinct().ToList();
        }

        private void btnTickAll_Click(object sender, EventArgs e)
        {
            List<ModEntry> mods = TickableInList();
            SetTicks(mods, !mods.All(_ticked.Contains));
        }

        /// <summary>The space bar ticks the selected mods, for anyone who doesn't use a mouse.</summary>
        private void treeMods_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Space || !IsConnected || _busy)
                return;
            List<ModEntry> mods = PickedMods().Where(CanTick).ToList();
            if (mods.Count == 0)
                return;
            SetTicks(mods, !mods.All(_ticked.Contains));
            e.Handled = e.SuppressKeyPress = true;
        }

        private void PrepareTickMenu(List<ModEntry> mods)
        {
            List<ModEntry> able = mods.Where(CanTick).ToList();
            menuTickMods.Visible = IsConnected;
            menuTickMods.Enabled = able.Count > 0;
            menuTickMods.Text = able.Count > 0 && able.All(_ticked.Contains) ? "Un&tick for the update check" : "&Tick for an update check";
        }

        private void menuTickMods_Click(object sender, EventArgs e)
        {
            List<ModEntry> mods = PickedMods().Where(CanTick).ToList();
            SetTicks(mods, !mods.All(_ticked.Contains));
        }

        // ---------------------------------------------------------------- checking

        /// <summary>Mods from the same page share its requests.</summary>
        private static List<IGrouping<int, ModEntry>> PagesOf(IEnumerable<ModEntry> mods)
        {
            return mods.OrderBy(m => m.Name, StringComparer.OrdinalIgnoreCase).GroupBy(m => m.NexusId).ToList();
        }

        private static bool NeedsInfo(ModEntry mod)
        {
            return mod.LastCheck == null || !mod.LastCheck.HasInfo;
        }

        /// <summary>One for the page's files, and one more for the author and description if they haven't been fetched before.</summary>
        private static int RequestsFor(IGrouping<int, ModEntry> page)
        {
            return page.Any(NeedsInfo) ? 2 : 1;
        }

        private static bool IsKnown(IGrouping<int, ModEntry> page, string game)
        {
            return page.All(m => ModUpdates.IsKnown(m, game, DateTime.Now));
        }

        private bool HasFreshList()
        {
            return _updated != null && _updated.Fetched > DateTime.UtcNow.AddMinutes(-30) && _updated.Fetched <= DateTime.UtcNow;
        }

        /// <summary>The list of recent updates takes a request itself, so for a single mod it's just as cheap to ask about that.</summary>
        private static bool IsListWorthIt(List<IGrouping<int, ModEntry>> known)
        {
            return known.Count > 1;
        }

        private string DescribeCost(IEnumerable<ModEntry> mods)
        {
            string game = _engine == null ? null : GameLocator.GameVersion(_engine.GameFolder);
            List<IGrouping<int, ModEntry>> pages = PagesOf(mods);
            List<IGrouping<int, ModEntry>> known = pages.Where(p => IsKnown(p, game)).ToList();
            int sure = pages.Except(known).Sum(RequestsFor);
            if (HasFreshList() || IsListWorthIt(known))
                return "Uses " + Count(sure + (HasFreshList() ? 0 : 1), "request") + (known.Count == 0 ? "" : ", and one for each mod that has changed since its last check");
            return "Uses " + Count(sure + known.Count, "request");
        }

        private async Task CheckForUpdatesAsync()
        {
            List<ModEntry> mods = _ticked.Where(_mods.Contains).ToList();
            var done = new List<ModEntry>();
            string problem = null;
            _spent = 0;
            using (var stop = new CancellationTokenSource())
            {
                _nexusStop = stop;
                await RunAsync("Checking Nexus Mods for updates...", async () =>
                {
                    string game = GameLocator.GameVersion(_engine.GameFolder);
                    try
                    {
                        List<IGrouping<int, ModEntry>> pages = PagesOf(mods);
                        List<IGrouping<int, ModEntry>> unchanged = await FindUnchangedAsync(pages, game, stop.Token);
                        foreach (ModEntry mod in unchanged.SelectMany(p => p))
                        {
                            ModUpdates.Confirm(mod, _updated);
                            _engine.Save(mod);
                            done.Add(mod);
                        }
                        pages = pages.Except(unchanged).ToList();
                        for (int i = 0; i < pages.Count; i++)
                        {
                            lblStatus.Text = "Checking " + pages[i].First().Name + "...  (" + (i + 1) + " of " + pages.Count + ")";
                            progressMain.Value = i * 100 / pages.Count;
                            await CheckPageAsync(pages[i], game, stop.Token);
                            done.AddRange(pages[i]);
                            ShowNexusBar();
                        }
                    }
                    catch (OperationCanceledException) { } // What was checked before Stop still counts.
                    catch (NexusException ex)
                    {
                        problem = ex.Message;
                    }
                    _nexusStop = null;
                    _ticked.ExceptWith(done);
                    return "Checked " + Count(done.Count, "mod") + " on Nexus with " + Count(_spent, "request") + ": " + Count(done.Count(HasNexusUpdate), "update") + " found.";
                });
                _nexusStop = null;
            }
            ShowNexusBar();
            ShowResults(done, mods.Count, problem);
        }

        /// <summary>The pages that have had no new file since they were last checked, so that nothing has to be asked about them.</summary>
        private async Task<List<IGrouping<int, ModEntry>>> FindUnchangedAsync(List<IGrouping<int, ModEntry>> pages, string game, CancellationToken stop)
        {
            List<IGrouping<int, ModEntry>> known = pages.Where(p => IsKnown(p, game)).ToList();
            if (HasFreshList())
            {
                List<IGrouping<int, ModEntry>> settled = known.Where(p => p.All(m => ModUpdates.IsUnchanged(m, _updated))).ToList();
                // What is left may only need a list that goes further back.
                List<IGrouping<int, ModEntry>> older = known.Where(p => p.Any(m => m.LastCheck.When.ToUniversalTime().AddHours(-1) < _updated.Since)).ToList();
                if (!IsListWorthIt(older))
                    return settled;
            }
            else if (!IsListWorthIt(known))
                return new List<IGrouping<int, ModEntry>>();

            Spend(1);
            _updated = await _nexus.GetUpdatedAsync(ModUpdates.PeriodFor(known.SelectMany(p => p), DateTime.Now), stop);
            return _updated == null ? new List<IGrouping<int, ModEntry>>() : known.Where(p => p.All(m => ModUpdates.IsUnchanged(m, _updated))).ToList();
        }

        private async Task CheckPageAsync(IGrouping<int, ModEntry> page, string game, CancellationToken stop)
        {
            Spend(RequestsFor(page));
            NexusModFiles files = await _nexus.GetFilesAsync(page.Key, stop);
            bool wantsInfo = files != null && page.Any(NeedsInfo);
            NexusModInfo info = wantsInfo ? await _nexus.GetModAsync(page.Key, stop) : null;
            if (files == null && RequestsFor(page) == 2)
                _spent--; // There was no page to get the rest from.
            foreach (ModEntry mod in page)
            {
                UpdateCheck check = ModUpdates.Compare(mod, files, game);
                if (wantsInfo)
                    ModUpdates.AddInfo(mod, check, info);
                mod.LastCheck = check;
                _engine.Save(mod);
            }
        }

        /// <summary>Counts requests that are about to be sent, and stops before going over what Nexus allows.</summary>
        private void Spend(int requests)
        {
            NexusAllowance left = _nexus.Allowance;
            if (left != null && left.LeftNow < requests)
                throw new NexusException("Nexus doesn't allow any more requests for now. Try again later.");
            _spent += requests;
        }

        private void ShowResults(List<ModEntry> done, int asked, string problem)
        {
            var parts = new List<string>();
            if (problem != null)
                parts.Add(problem + (done.Count > 0 ? "" : " Nothing was checked."));
            if (done.Count < asked && done.Count > 0)
                parts.Add(Count(done.Count, "mod") + " of " + asked + " checked. The rest are still ticked.");
            AddResults(parts, "Updates on Nexus:", done.Where(HasNexusUpdate).Select(m => m.Name + "  " + m.Version + "  >  " + m.LastCheck.Version));
            AddResults(parts, "Have a look at these yourself:", done.Where(m => m.LastCheck.State == UpdateState.Unsure || m.LastCheck.State == UpdateState.NotOnNexus).Select(m => m.Name));
            int fine = done.Count(m => m.LastCheck.State == UpdateState.UpToDate);
            if (fine > 0)
                parts.Add(Count(fine, "mod") + (fine == 1 ? " is" : " are") + " up to date.");
            if (done.Count > 0)
                parts.Add("That took " + Count(_spent, "request") + ".");
            if (parts.Count > 0)
                ShowInfo(string.Join(Line + Line, parts));
        }

        private static void AddResults(List<string> parts, string heading, IEnumerable<string> names)
        {
            List<string> all = names.ToList();
            if (all.Count > 0)
                parts.Add(heading + Line + string.Join(Line, all.Take(LongestList).Select(n => "    " + n))
                    + (all.Count > LongestList ? Line + "    and " + (all.Count - LongestList) + " more" : ""));
        }

        // ---------------------------------------------------------------- what was found

        private static bool HasNexusUpdate(ModEntry mod)
        {
            return mod.IsInstalled() && mod.LastCheck != null && mod.LastCheck.State == UpdateState.UpdateFound;
        }

        private static string NexusSummary(ModEntry mod)
        {
            if (mod.LastCheck == null)
                return "";
            string when = mod.LastCheck.When.ToString("d MMMM");
            return mod.LastCheck.State == UpdateState.UpToDate ? "  -  up to date on " + when : "  -  checked on " + when;
        }

        /// <summary>The line above an installed mod's details, or null if there is nothing to say.</summary>
        private static string NexusNotice(ModEntry mod)
        {
            if (!mod.IsInstalled() || mod.LastCheck == null)
                return null;
            if (!HasNexusUpdate(mod))
                return mod.LastCheck.Note;
            return "Version " + mod.LastCheck.Version + " is on Nexus"
                + (mod.LastCheck.Uploaded == null ? "" : ", from " + mod.LastCheck.Uploaded.Value.ToString("d MMMM yyyy")) + "."
                + (string.IsNullOrEmpty(mod.Version) ? "" : " You have " + mod.Version + ".")
                + " Download it from its Nexus page to your mod folder, then press Update.";
        }
    }
}
