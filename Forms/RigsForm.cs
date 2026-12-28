using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using ModTether.Core;

namespace ModTether.Forms
{
    /// <summary>
    /// Switches the game between saved sets of settings with one click. It sits inside the main window while
    /// Workbench > Rigs is ticked, and shares its setups with the Saved setups page in Tinker.
    /// </summary>
    public partial class RigsForm : Form
    {
        private const string SetupFilter = "Rig or settings setup (*.f4setup.json)|*.f4setup.json";

        private readonly IRigHost _host;
        private readonly SetupLibrary _library = new SetupLibrary(SettingsSetup.DefaultFolder());
        private readonly PcInfo _pc;
        private readonly GameConfig _config;
        private readonly SettingsHistory _history;
        private Theme _theme;
        private SettingsSetup _current; // The rig in use, or null.
        private SettingsSetup _menuFor; // The rig whose menu is open.
        private string _mods = ""; // The state of the modpacks when the list was last made.
        private bool _problem; // The files couldn't be read, so nothing may be written.

        internal RigsForm(Theme theme, IRigHost host)
        {
            _host = host;
            _theme = theme;
            _config = new GameConfig(GameConfig.DefaultFolder());
            _history = new SettingsHistory(_config);
            _pc = PcInfo.Read();
            InitializeComponent();
            AppFonts.ApplyTo(this);
        }

        /// <summary>Reads the files and rigs afresh. Called each time the form is opened.</summary>
        internal void Open()
        {
            _problem = !Attempt("The game's settings could not be read.", _config.Reload);
            try
            {
                _config.KeepOriginal();
            }
            catch (Exception)
            {
                // Saving tries again, and won't go ahead without it.
            }
            ShowRigs();
        }

        /// <summary>Notices if the game or another program changed the settings in the meantime.</summary>
        internal void CatchUp()
        {
            try
            {
                if (_problem || !_config.ChangedOutside)
                    return;
                _config.Reload();
                ShowRigs();
            }
            catch (IOException)
            {
                // Most likely being written right now. There will be another chance.
            }
            catch (UnauthorizedAccessException)
            {
            }
        }

        /// <summary>Shows the list again if the modpacks, or the mods in them, have changed.</summary>
        internal void NoticeMods(string mods)
        {
            if (mods == _mods)
                return;
            _mods = mods;
            ShowRigs();
        }

        // ---------------------------------------------------------------- showing

        private void ShowRigs()
        {
            bool usable = _config.Exists && !_problem;
            List<SettingsSetup> setups = _library.Load();
            _current = usable ? FindCurrent(setups) : null;
            // The rig switched to last stays the one in use, even if a setting has been changed since.
            bool changed = _current != null && !IsSet(_current);

            // This PC's own rigs first. Those from elsewhere come after them.
            var cards = setups.OrderBy(s => s.IsFrom(_pc) ? 0 : 1).Select(s => MakeCard(s, s == _current, changed)).ToList();
            if (_config.HasOriginal)
            {
                cards.Add(new RigCard(null, SettingsSetup.OriginalName,
                    new[] { "Your files from before you first used Tinker or Rigs", "Always here" }, true, false));
            }
            SettingsSetup standard = SettingsSetup.CreateStandard();
            cards.Add(new RigCard(standard, standard.Name, new[] { "The game's own settings. Your resolution stays as it is", "Always here" },
                true, usable && _current == null && standard.IsInUse(_config, true),
                usable && _current == null && standard.IsInUse(_config, true) ? "In use" : "Switch"));
            foreach (RigCard card in cards)
            {
                card.SwitchClicked += card_SwitchClicked;
                card.LinkClicked += card_LinkClicked;
                card.MoreClicked += card_MoreClicked;
            }
            listRigs.Fill(cards, _theme);
            listRigs.Enabled = btnKeep.Enabled = usable;
            btnUndo.Enabled = usable && _config.LastSave != null;

            string notice = "";
            if (_problem)
                notice = "The game's settings files could not be read, so they can't be changed here.";
            else if (!_config.Exists)
                notice = "Fallout 4 hasn't made its settings files yet. Start the game once, then come back.";
            else if (GameLocator.IsGameRunning())
                notice = "Fallout 4 is running. Close it before switching.";
            else if (setups.Count == 0)
                notice = "You have no rigs yet. Set the game up how you like it in Tinker, then come back and press Save current as a rig.";
            else if (changed)
                notice = "Some settings have changed since you switched to " + _current.Name + ". Put back returns them.";
            else if (_current == null)
                notice = "The settings in use now aren't saved as a rig. Save them first if you want to come back to them.";
            lblNotice.Text = notice;
            lblNotice.Visible = notice != "";
        }

        /// <summary>True if the game has this rig's settings. One from another PC may have been switched to without its resolution.</summary>
        private bool IsSet(SettingsSetup setup)
        {
            return setup.IsInUse(_config, true) || (!setup.IsFrom(_pc) && setup.IsInUse(_config, false));
        }

        /// <summary>
        /// The rig in use. That's the one switched to last, as two rigs can have the same settings and different modpacks. If its
        /// settings have been changed for another rig's in the meantime, and no modpack ties it down, it's that other one.
        /// </summary>
        private SettingsSetup FindCurrent(List<SettingsSetup> setups)
        {
            SettingsSetup last = setups.FirstOrDefault(s => s.Name.Equals(_host.ActiveRig, StringComparison.OrdinalIgnoreCase));
            if (last != null && (IsSet(last) || last.FindPack(_host.Packs) != null))
                return last;
            return setups.FirstOrDefault(s => s.IsInUse(_config, true)) ?? setups.FirstOrDefault(IsSet) ?? last;
        }

        private RigCard MakeCard(SettingsSetup setup, bool inUse, bool changed)
        {
            string packLine = null, action = !inUse ? "Switch" : changed ? "Put back" : "In use";
            bool packReady = false;
            if (setup.HasLink)
            {
                Modpack pack = setup.FindPack(_host.Packs);
                if (pack == null)
                    packLine = "Modpack: " + setup.ModpackName + ", not on this PC";
                else
                {
                    _host.CountMods(pack, out int installed, out int all);
                    packReady = installed == all;
                    packLine = "Modpack: " + pack.Name + " " + pack.Version + ", "
                        + (packReady ? "all " + all + " installed" : installed + " of " + all + " installed");
                    if (inUse && !changed && !packReady)
                        action = "Install";
                }
            }

            PcInfo pc = setup.ToPcInfo();
            GameSetting resolution = GameSettings.All.First(s => s.IsResolution);
            string[] size = setup.ValuesFor(resolution);
            string sizeText = "";
            if (size != null && int.TryParse(size[0], out int width) && int.TryParse(size[1], out int height))
            {
                string name = GameSettings.NameOfSize(width, height);
                sizeText = width + " x " + height + (name == "" ? "" : " (" + name + ")");
            }
            int level = GameSettings.QualityOf(k => setup.Values.TryGetValue(k.Id, out string value) ? value : k.Standard);
            string quality = level < 0 ? "your own quality mix" : GameSettings.QualityNames[level] + " quality";

            string saved = DateTime.TryParseExact(setup.Saved, "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date)
                ? "saved " + date.ToString("d MMMM yyyy") : "";
            string place = setup.IsFrom(_pc) ? "This PC" : pc.Graphics == "" ? "" : "Another PC";
            return new RigCard(setup, setup.Name, new[]
            {
                Join(sizeText, quality),
                Join(pc.ShortGraphicsName, pc.GraphicsMemory >= 1 && !pc.IsBuiltIn ? Math.Round(pc.GraphicsMemory) + " GB" : "", pc.Memory >= 1 ? Math.Round(pc.Memory) + " GB RAM" : "", pc.PlainProcessorName),
                Join(place, saved)
            }, false, inUse, action, packLine, packReady);
        }

        private static string Join(params string[] words)
        {
            string text = string.Join(", ", words.Where(w => !string.IsNullOrEmpty(w)));
            return text == "" ? "" : char.ToUpper(text[0]) + text.Substring(1);
        }

        // ---------------------------------------------------------------- switching

        private void card_SwitchClicked(object sender, EventArgs e)
        {
            SettingsSetup setup = ((RigCard)sender).Setup;
            Later(() => SwitchToAsync(setup));
        }

        /// <summary>
        /// Runs something once the click that asked for it is over, as it will make the list, and so the button that was clicked, again.
        /// </summary>
        private void Later(Func<Task> work)
        {
            BeginInvoke(new Action(async () =>
            {
                try
                {
                    await work();
                }
                catch (Exception ex)
                {
                    ThemedMessage.Show(this, "That didn't work." + Lines + ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                if (!IsDisposed)
                    ShowRigs();
            }));
        }

        /// <param name="setup">Null for the original settings.</param>
        private async Task SwitchToAsync(SettingsSetup setup)
        {
            if (IsGameInTheWay())
                return;
            string name = setup == null ? SettingsSetup.OriginalName : setup.Name;
            bool withResolution = true;
            if (setup == null)
            {
                if (!Ask("Put all three of the game's settings files back to exactly how they were before you first used Tinker or Rigs?"
                    + Lines + "Undo last change can bring back the settings you have now."))
                    return;
            }
            else if (!AskResolution(setup, out withResolution))
                return;

            // The old rig's modpack comes out and the new one's goes in, apart from the mods that are in both.
            bool isSame = setup != null && _current != null && setup.Name == _current.Name;
            Modpack leave = isSame ? null : _current?.FindPack(_host.Packs);
            Modpack join = setup?.FindPack(_host.Packs);
            PackChange change = leave == null && join == null ? null : _host.PlanChange(leave, join);
            bool withMods = change != null && !change.IsEmpty;
            if (withMods)
            {
                DialogResult answer = _host.AskAboutMods(
                    isSame ? "Install the rest of " + join.Name + "?" : "Switch to " + name + ", and change the mods to match?",
                    isSame ? "" : "Yes: change the settings and the mods" + Environment.NewLine + "No: change only the settings",
                    change, isSame ? MessageBoxButtons.YesNo : MessageBoxButtons.YesNoCancel);
                if (answer == DialogResult.Cancel || (isSame && answer != DialogResult.Yes && IsSet(setup)))
                    return;
                withMods = answer == DialogResult.Yes;
            }
            else if (isSame && IsSet(setup) && change != null && change.Skipped.Count > 0)
            {
                Tell("The rest of " + join.Name + " can't be installed:" + Lines + string.Join(Environment.NewLine, change.Skipped.Take(12).Select(l => "  -  " + l)));
                return;
            }

            if (!Attempt("The game could not be switched to " + name + ".", () =>
            {
                _config.Reload(); // Whatever is in the files this moment, so nothing another program wrote is lost.
                Dictionary<GameSetting, string[]> before = SettingsHistory.Snapshot(_config);
                if (setup == null)
                    _config.RestoreOriginal();
                else
                {
                    setup.ApplyTo(_config, withResolution);
                    if (_config.IsChanged)
                        _config.Save();
                }
                _history.Record(before, _config, ChangeSource.Rig, name);
            }))
            {
                Attempt("The game's settings could not be read.", _config.Reload);
                return;
            }
            _host.ActiveRig = setup == null || setup.Name == SettingsSetup.StandardName ? null : setup.Name;
            if (!withMods)
                return;
            string report = await _host.ChangeModsAsync(change);
            ShowRigs();
            Tell((isSame ? "" : "You are now using " + name + "." + Lines) + report);
        }

        /// <summary>
        /// Rigs made on this PC switch straight away. One from another PC may be for a screen this one doesn't have.
        /// False means the user has changed their mind.
        /// </summary>
        private bool AskResolution(SettingsSetup setup, out bool change)
        {
            change = true;
            GameSetting resolution = GameSettings.All.First(s => s.IsResolution);
            string[] size = setup.ValuesFor(resolution);
            if (setup.IsFrom(_pc) || size == null || resolution.Matches(size, _config.Get))
                return true;
            DialogResult answer = ThemedMessage.Show(this, setup.Name + " was made on another PC, for " + size[0] + " x " + size[1] + "."
                + (_pc.ScreenWidth > 0 ? " Your screen is " + _pc.ScreenText() + "." : "") + Lines + "Change the game's resolution as well?",
                Text, MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
            change = answer == DialogResult.Yes;
            return change || answer == DialogResult.No;
        }

        // ---------------------------------------------------------------- linking modpacks

        private void card_LinkClicked(object sender, EventArgs e)
        {
            var card = (RigCard)sender;
            SettingsSetup setup = card.Setup;
            if (setup.HasLink)
            {
                Later(() => UnlinkAsync(setup));
                return;
            }
            List<Modpack> packs = _host.Packs;
            if (packs.Count == 0)
            {
                Tell("You have no modpacks to link yet. To make one, hold Ctrl or Shift to select several mods in the list on the left, then right-click them.");
                return;
            }
            contextPacks.Items.Clear();
            foreach (Modpack pack in packs)
            {
                Modpack chosen = pack;
                contextPacks.Items.Add((pack.Name + "  " + pack.Version).Replace("&", "&&"), null, (o, a) => Later(() => LinkAsync(setup, chosen)));
            }
            _theme.Apply(contextPacks);
            contextPacks.Show(card.LinkButton, new Point(0, card.LinkButton.Height));
        }

        private async Task LinkAsync(SettingsSetup setup, Modpack pack)
        {
            bool inUse = _current != null && setup.Name == _current.Name;
            setup.LinkTo(pack);
            if (!Attempt("The modpack could not be linked.", () => _library.Save(setup)))
                return;
            if (inUse)
                _host.ActiveRig = setup.Name;
            ShowRigs();
            if (!inUse)
                return;
            PackChange change = _host.PlanChange(null, pack);
            if (change.IsEmpty || IsGameInTheWay()
                || _host.AskAboutMods(pack.Name + " is now linked to " + setup.Name + ", which is the rig in use. Install its mods now?", "",
                    change, MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;
            string report = await _host.ChangeModsAsync(change);
            ShowRigs();
            Tell(report);
        }

        private async Task UnlinkAsync(SettingsSetup setup)
        {
            bool inUse = _current != null && setup.Name == _current.Name;
            Modpack pack = setup.FindPack(_host.Packs);
            PackChange change = inUse && pack != null ? _host.PlanChange(pack, null) : null;
            bool withMods = change != null && !change.IsEmpty;
            if (withMods)
            {
                if (IsGameInTheWay())
                    return;
                DialogResult answer = _host.AskAboutMods("Unlink " + pack.Name + " from " + setup.Name + ", and uninstall its mods?",
                    "Yes: unlink it and uninstall the mods" + Environment.NewLine + "No: unlink it and leave the mods installed",
                    change, MessageBoxButtons.YesNoCancel);
                if (answer != DialogResult.Yes && answer != DialogResult.No)
                    return;
                withMods = answer == DialogResult.Yes;
            }
            setup.LinkTo(null);
            if (!Attempt("The modpack could not be unlinked.", () => _library.Save(setup)) || !withMods)
                return;
            string report = await _host.ChangeModsAsync(change);
            ShowRigs();
            Tell(report);
        }

        private void btnUndo_Click(object sender, EventArgs e)
        {
            DateTime? last = _config.LastSave;
            if (last == null || IsGameInTheWay()
                || !Ask("Put the game's settings back to how they were just before " + last.Value.ToString("d MMMM, HH:mm:ss") + "?"
                    + (_current != null && _current.FindPack(_host.Packs) != null ? Lines + "Only the settings go back. Your mods stay as they are." : "")))
                return;
            Attempt("The files could not be put back.", () =>
            {
                Dictionary<GameSetting, string[]> before = SettingsHistory.Snapshot(_config);
                _config.UndoLastSave();
                _history.Record(before, _config, ChangeSource.Undo);
            });
            ShowRigs();
        }

        private bool IsGameInTheWay()
        {
            if (!GameLocator.IsGameRunning())
                return false;
            Tell("Please close Fallout 4 first. It writes to the same files, so the switch could be lost.");
            return true;
        }

        // ---------------------------------------------------------------- looking after rigs

        private void btnKeep_Click(object sender, EventArgs e)
        {
            string name = AskName("Save current as a rig", "");
            if (name == null || (_library.Has(name) && !Ask("You already have a rig called " + name + ". Replace it?")))
                return;
            // It keeps the game as it is now, so a modpack that is linked and installed belongs to the new rig as well.
            if (Keep(name, _current != null && _current.HasLink ? _current : _library.Find(name)))
                _host.ActiveRig = name;
            ShowRigs();
        }

        private bool Keep(string name, SettingsSetup linkFrom)
        {
            return Attempt("The rig could not be saved.", () =>
            {
                _config.Reload();
                SettingsSetup setup = SettingsSetup.Create(name, _pc, _config.Get);
                setup.CopyLink(linkFrom);
                _library.Save(setup);
            });
        }

        private string AskName(string title, string name)
        {
            using (var form = new CategoryNameForm(title, name, SettingsSetup.CheckName, _theme, "Name, such as Main PC - Ultra"))
                return form.ShowDialog(this) == DialogResult.OK ? SettingsSetup.CleanName(form.GetName()) : null;
        }

        private void btnImport_Click(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog { Title = "Import a rig", Filter = SetupFilter })
            {
                if (dialog.ShowDialog(this) == DialogResult.OK)
                    Attempt("That file could not be imported.", () => _library.Import(dialog.FileName));
            }
            ShowRigs();
        }

        private void card_MoreClicked(object sender, EventArgs e)
        {
            var card = (RigCard)sender;
            _menuFor = card.Setup;
            contextRig.Show(card.MoreButton, new Point(0, card.MoreButton.Height));
        }

        private void menuUpdate_Click(object sender, EventArgs e)
        {
            if (Ask("Replace what is saved in " + _menuFor.Name + " with the settings the game has now?"))
            {
                Keep(_menuFor.Name, _menuFor);
                ShowRigs();
            }
        }

        private void menuRename_Click(object sender, EventArgs e)
        {
            string old = _menuFor.Name, name = AskName("Rename rig", old);
            if (name == null || name == old)
                return;
            if (_library.Has(name) && !name.Equals(old, StringComparison.OrdinalIgnoreCase))
            {
                Tell("You already have a rig called " + name + ". Please choose another name.");
                return;
            }
            if (Attempt("The rig could not be renamed.", () => _library.Rename(_menuFor, name)) && old.Equals(_host.ActiveRig, StringComparison.OrdinalIgnoreCase))
                _host.ActiveRig = name;
            ShowRigs();
        }

        private void menuExport_Click(object sender, EventArgs e)
        {
            using (var dialog = new SaveFileDialog { Title = "Export " + _menuFor.Name, Filter = SetupFilter, FileName = _menuFor.Name + SettingsSetup.Extension })
            {
                if (dialog.ShowDialog(this) == DialogResult.OK && Attempt("The rig could not be exported.", () => _menuFor.Save(dialog.FileName)))
                    Tell("Exported to:" + Lines + dialog.FileName);
            }
        }

        private void menuDelete_Click(object sender, EventArgs e)
        {
            if (!Ask("Delete the rig " + _menuFor.Name + "? This can't be undone. The game's settings and mods stay as they are."))
                return;
            Attempt("The rig could not be deleted.", () => _library.Delete(_menuFor));
            ShowRigs();
        }

        // ---------------------------------------------------------------- looks and messages

        internal void UseTheme(Theme theme)
        {
            _theme = theme;
            theme.Apply(this);
            theme.Apply(toolTip);
            theme.Apply(contextRig);
            pnlHeader.BackColor = lblTitle.BackColor = lblAbout.BackColor = theme.Header;
            lblTitle.ForeColor = theme.HeaderTitle;
            lblAbout.ForeColor = theme.HeaderText;
            AppFonts.SetHeading(lblTitle, 16);
            lblNotice.BackColor = theme.NoticeBack;
            lblNotice.ForeColor = theme.NoticeText;
            listRigs.UseTheme(theme);
        }

        private void pnlHeader_Paint(object sender, PaintEventArgs e)
        {
            Theme.DrawHeader(e.Graphics, pnlHeader.ClientRectangle);
        }

        private void pnlHeader_Resize(object sender, EventArgs e)
        {
            pnlHeader.Invalidate(); // The rivets on the right have to move with the edge.
        }

        protected override void OnLayout(LayoutEventArgs levent)
        {
            if (lblNotice != null)
                lblNotice.MaximumSize = new Size(Math.Max(200, ClientSize.Width - 8), 0); // Wraps instead of running off the edge.
            base.OnLayout(levent);
        }

        private static string Lines
        {
            get { return Environment.NewLine + Environment.NewLine; }
        }

        private bool Ask(string text)
        {
            return ThemedMessage.Show(this, text, Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }

        private void Tell(string text)
        {
            ThemedMessage.Show(this, text, Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private bool Attempt(string problem, Action action)
        {
            try
            {
                action();
                return true;
            }
            catch (Exception ex)
            {
                ThemedMessage.Show(this, problem + Lines + ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
    }
}
