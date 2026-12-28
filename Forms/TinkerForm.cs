using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using ModTether.Core;

namespace ModTether.Forms
{
    /// <summary>
    /// Changes the game's ini files. It sits inside the main window, in place of the mod's details, while
    /// Workbench > Tinker is ticked. The settings themselves are listed in Core\GameSettings.cs.
    /// </summary>
    public partial class TinkerForm : Form
    {
        private const string YourOwn = "Your own";
        private const string SetupFilter = "Settings setup (*.f4setup.json)|*.f4setup.json";

        private readonly GameConfig _config;
        private readonly SetupLibrary _library;
        private readonly PcInfo _pc;
        private Theme _theme;
        private bool _filling; // True while code, not the user, is changing the controls.
        private bool _textEdited; // The text page has something that isn't in _config yet.
        private bool _problem; // The files couldn't be read, so nothing may be written.

        internal TinkerForm(Theme theme)
        {
            _theme = theme;
            _config = new GameConfig(GameConfig.DefaultFolder());
            _library = new SetupLibrary(SettingsSetup.DefaultFolder());
            _history = new SettingsHistory(_config);
            _pc = PcInfo.Read();
            InitializeComponent();
            AppFonts.ApplyTo(this);

            _filling = true;
            lblFolder.Text = _config.Folder;
            cboQuality.Items.Add(YourOwn);
            cboQuality.Items.AddRange(GameSettings.QualityNames);
            cboFile.Items.AddRange(_config.Files.Select(f => (object)f.Name).ToArray());
            cboFile.SelectedIndex = 1;
            AddScreenSize();
            foreach (KeyValuePair<string, SettingRows> page in Pages())
                page.Value.Fill(GameSettings.All.Where(s => s.Page == page.Key), _config);
            _filling = false;
        }

        private Dictionary<string, SettingRows> Pages()
        {
            return new Dictionary<string, SettingRows>
            {
                { "Screen", rowsScreen }, { "Quality", rowsQuality }, { "Distance", rowsDistance }, { "Game", rowsGame }
            };
        }

        /// <summary>Reads the files afresh. Called each time the form is opened.</summary>
        internal void Open()
        {
            _problem = false;
            Attempt("The game's settings could not be read.", () =>
            {
                _problem = true;
                _config.Reload();
                _problem = false;
            });
            try
            {
                _config.KeepOriginal();
            }
            catch (Exception)
            {
                // Saving tries again, and won't go ahead without it.
            }
            ShowEverything();
        }

        /// <summary>Picks up changes the game or another program made in the meantime, unless there are unsaved ones here.</summary>
        internal void CatchUp()
        {
            if (HasChanges || _problem)
                return;
            try
            {
                if (!_config.ChangedOutside)
                    return;
                _config.Reload();
                ShowEverything();
            }
            catch (IOException)
            {
                // Most likely being written right now. There will be another chance.
            }
            catch (UnauthorizedAccessException)
            {
            }
        }

        private bool HasChanges
        {
            get { return _textEdited || _config.IsChanged; }
        }

        /// <summary>Asks what to do with unsaved changes. False means stay here.</summary>
        internal bool Settle()
        {
            TakeText();
            if (!_config.IsChanged)
                return true;
            DialogResult answer = ThemedMessage.Show(this, "Save the changes you made to the game's settings?", Text,
                MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
            if (answer == DialogResult.Yes)
                return Save();
            if (answer != DialogResult.No)
                return false;
            Forget();
            return true;
        }

        // ---------------------------------------------------------------- showing

        private void ShowEverything()
        {
            foreach (SettingRows page in Pages().Values)
                page.ShowValues();
            ShowText();
            FillSetups();
            ShowHistory();
            ShowState();
        }

        /// <summary>The parts that depend on what has been changed.</summary>
        private void ShowState()
        {
            _filling = true;
            bool usable = _config.Exists && !_problem;
            ShowPc();
            cboQuality.SelectedIndex = GameSettings.QualityOf(_config.Get) + 1;
            cboQuality.Enabled = btnSuggest.Enabled = tabsSettings.Enabled = usable;
            btnSave.Enabled = btnDiscard.Enabled = usable && HasChanges;
            btnUndo.Enabled = usable && _config.LastSave != null;
            lblFile.Text = _config.IsChanged || _textEdited ? "Not saved yet." : "For anything that isn't on the other pages.";

            string notice = "";
            if (_problem)
                notice = "The game's settings files could not be read, so they can't be changed here.";
            else if (!_config.Exists)
                notice = "Fallout 4 hasn't made its settings files yet. Start the game once, then come back.";
            else if (GameLocator.IsGameRunning())
                notice = "Fallout 4 is running. Close it before saving, or it may write over your changes.";
            lblNotice.Text = notice;
            lblNotice.Visible = notice != "";
            _filling = false;
        }

        /// <summary>The card at the top. The game's own resolution is on it too, so it's easy to see if it differs from the screen's.</summary>
        private void ShowPc()
        {
            GameSetting resolution = GameSettings.All.First(s => s.IsResolution);
            GameConfig.TryNumber(_config.Get(resolution.Keys[0]), out double width);
            GameConfig.TryNumber(_config.Get(resolution.Keys[1]), out double height);
            string size = GameSettings.NameOfSize((int)width, (int)height);
            int level = _pc.SuggestQuality((int)width, (int)height);
            string memory = _pc.GraphicsMemory >= 1 && !_pc.IsBuiltIn ? Math.Round(_pc.GraphicsMemory) + " GB" : "";
            string best = level < 0 ? "" : "best on " + GameSettings.QualityNames[level];
            cardPc.Show(_pc, string.Join(", ", new[] { memory, best }.Where(t => t != "")),
                !_config.Exists ? "" : _pc.ScreenWidth == (int)width && _pc.ScreenHeight == (int)height ? "Game matches your screen"
                : "Game at " + (size == "" || size == "ultrawide" ? width + " x " + height : size));
        }

        /// <summary>Makes sure this screen's own size is in the list, and marks it.</summary>
        private void AddScreenSize()
        {
            GameSetting resolution = GameSettings.All.First(s => s.IsResolution);
            var sizes = resolution.Choices.Select(c => new Size(int.Parse(c.Values[0]), int.Parse(c.Values[1]))).ToList();
            var screen = new Size(_pc.ScreenWidth, _pc.ScreenHeight);
            if (screen.Width > 0 && !sizes.Contains(screen))
                sizes.Add(screen);
            resolution.Choices = sizes.OrderBy(s => (long)s.Width * s.Height).Select(s =>
            {
                string name = GameSettings.NameOfSize(s.Width, s.Height);
                string notes = string.Join(", ", new[] { name, s == screen ? "your screen" : "" }.Where(n => n != ""));
                return new SettingChoice(s.Width + " x " + s.Height + (notes == "" ? "" : " (" + notes + ")"), s.Width.ToString(), s.Height.ToString());
            }).ToList();
        }

        private void rows_Edited(object sender, EventArgs e)
        {
            ShowState();
        }

        // ---------------------------------------------------------------- quality sets

        private void cboQuality_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_filling && cboQuality.SelectedIndex > 0)
                UseQuality(cboQuality.SelectedIndex - 1);
        }

        private void UseQuality(int level)
        {
            FillIn(ChangeSource.Quality, GameSettings.QualityNames[level], () =>
            {
                foreach (GameSetting setting in GameSettings.All.Where(s => s.Quality != null))
                    Put(setting, setting.ValuesFor(level));
            });
            ShowEverything();
        }

        private void btnSuggest_Click(object sender, EventArgs e)
        {
            GameSetting resolution = GameSettings.All.First(s => s.IsResolution);
            GameConfig.TryNumber(_config.Get(resolution.Keys[0]), out double width);
            GameConfig.TryNumber(_config.Get(resolution.Keys[1]), out double height);
            int level = _pc.SuggestQuality((int)width, (int)height);
            if (level < 0)
            {
                Tell("The app couldn't tell which graphics card this PC has, so please pick a quality set yourself.");
                return;
            }
            string size = GameSettings.NameOfSize((int)width, (int)height);
            string text = GameSettings.QualityNames[level] + " should suit your " + _pc.GraphicsText() + " at " + width + " x " + height
                + (size == "" ? "" : " (" + size + ")") + ".";
            if (_pc.ScreenWidth > 0 && (_pc.ScreenWidth != (int)width || _pc.ScreenHeight != (int)height))
                text += Lines + "Your screen is " + _pc.ScreenText() + ". You can change the game's resolution on the Screen page, then press this again.";
            text += Lines + "It is only a starting point, as big texture packs change what a PC can handle. Use it?";
            if (Ask(text))
                UseQuality(level);
        }

        private void Put(GameSetting setting, string[] values)
        {
            for (int i = 0; i < setting.Keys.Length; i++)
                _config.Set(setting.Keys[i], values[i]);
        }

        // ---------------------------------------------------------------- saving

        private void btnSave_Click(object sender, EventArgs e)
        {
            Save();
        }

        private bool Save()
        {
            TakeText();
            if (IsGameInTheWay())
                return false;
            bool saved = false;
            Attempt("Your settings could not be saved.", () =>
            {
                string[] others = _config.Files.Where(f => f.ChangedOutside()).Select(f => f.Name).ToArray();
                if (others.Length > 0 && !Ask(string.Join(" and ", others) + " has been changed by the game or another program since you opened this."
                    + Lines + "Save yours over it? The other changes will be lost, but Undo last save can bring them back."))
                    return;
                Dictionary<GameSetting, string[]> before = SettingsHistory.Snapshot(_config);
                Dictionary<GameSetting, (ChangeSource, string)> sources = GameSettings.All.ToDictionary(s => s, SourceOf);
                _config.Save();
                saved = true;
                _history.Record(before, _config, s => sources[s]);
                _filledIn.Clear();
            });
            ShowEverything();
            return saved;
        }

        private void btnDiscard_Click(object sender, EventArgs e)
        {
            if (Ask("Forget the changes you haven't saved?"))
                Forget();
        }

        private void Forget()
        {
            _textEdited = false;
            _filledIn.Clear();
            Attempt("The game's settings could not be read.", _config.Reload);
            ShowEverything();
        }

        private void btnUndo_Click(object sender, EventArgs e)
        {
            DateTime? last = _config.LastSave;
            if (last == null || IsGameInTheWay()
                || !Ask("Put all three files back to how they were just before " + last.Value.ToString("d MMMM, HH:mm:ss") + "?" + LoseChanges()))
                return;
            _textEdited = false;
            Attempt("The files could not be put back.", () => Remember(ChangeSource.Undo, null, _config.UndoLastSave));
            ShowEverything();
        }

        private string LoseChanges()
        {
            return HasChanges ? Lines + "Changes you haven't saved will be lost." : "";
        }

        private bool IsGameInTheWay()
        {
            if (!GameLocator.IsGameRunning())
                return false;
            Tell("Please close Fallout 4 first. It writes to the same files, so your changes could be lost.");
            return true;
        }

        // ---------------------------------------------------------------- text page

        private IniFile CurrentFile
        {
            get { return _config.Files.ElementAt(Math.Max(0, cboFile.SelectedIndex)); }
        }

        private void ShowText()
        {
            _filling = true;
            string text = CurrentFile.Text.Replace("\r\n", "\n").Replace("\n", Environment.NewLine);
            if (txtFile.Text != text)
                txtFile.Text = text;
            _textEdited = false;
            _filling = false;
        }

        private void txtFile_TextChanged(object sender, EventArgs e)
        {
            if (_filling)
                return;
            _textEdited = true;
            if (!btnSave.Enabled)
                ShowState();
        }

        /// <summary>Moves what was typed on the text page into the file's unsaved changes.</summary>
        private void TakeText()
        {
            if (!_textEdited)
                return;
            string text = txtFile.Text.Replace("\r\n", "\n");
            bool plain = CurrentFile.Text.Contains("\n") && !CurrentFile.Text.Contains("\r\n");
            CurrentFile.Text = plain ? text : text.Replace("\n", "\r\n");
            _textEdited = false;
        }

        private int _shownFile = 1;

        private void cboFile_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_filling || cboFile.SelectedIndex == _shownFile)
                return;
            int wanted = cboFile.SelectedIndex;
            _filling = true;
            cboFile.SelectedIndex = _shownFile; // What was typed belongs to the file that was showing.
            TakeText();
            cboFile.SelectedIndex = _shownFile = wanted;
            _filling = false;
            ShowText();
            ShowState();
        }

        private void tabsSettings_Selecting(object sender, TabControlCancelEventArgs e)
        {
            if (_filling || !_textEdited)
                return;
            TakeText();
            ShowEverything();
        }

        private void tabsSettings_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabsSettings.SelectedTab == tabText)
                ShowText(); // The other pages may have changed the file.
            else if (tabsSettings.SelectedTab == tabSetups)
                listSetups.Invalidate(true); // Its headings, if the theme changed while it was out of sight.
            else if (tabsSettings.SelectedTab == tabHistory)
            {
                listMost.Invalidate(true);
                listRecent.Invalidate(true);
            }
        }

        // ---------------------------------------------------------------- setups

        private void FillSetups()
        {
            string selected = listSetups.SelectedItems.Count > 0 ? listSetups.SelectedItems[0].Text : null;
            listSetups.BeginUpdate();
            listSetups.Items.Clear();
            if (_config.HasOriginal)
                listSetups.Items.Add(new ListViewItem(new[] { SettingsSetup.OriginalName, "Always here", "" }) { ToolTipText = "Your files from before you first used Tinker" });
            listSetups.Items.Add(new ListViewItem(new[] { SettingsSetup.StandardName, "Always here", "" })
                { Tag = SettingsSetup.CreateStandard(), ToolTipText = "The game's own settings. Your resolution stays as it is" });
            foreach (SettingsSetup setup in _library.Load())
                listSetups.Items.Add(new ListViewItem(new[] { setup.Name, setup.Saved, setup.Graphics }) { Tag = setup });
            foreach (ListViewItem item in listSetups.Items)
            {
                item.ForeColor = item.Index < PinnedSetups ? _theme.Waiting : _theme.Text;
                item.Selected = item.Text == selected;
            }
            listSetups.EndUpdate();
            ShowSetupButtons();
        }

        private int PinnedSetups
        {
            get { return _config.HasOriginal ? 2 : 1; }
        }

        private ListViewItem PickedItem
        {
            get { return listSetups.SelectedItems.Count > 0 ? listSetups.SelectedItems[0] : null; }
        }

        private void ShowSetupButtons()
        {
            bool own = PickedItem != null && PickedItem.Index >= PinnedSetups;
            btnUse.Enabled = PickedItem != null;
            btnExport.Enabled = btnDelete.Enabled = own;
        }

        private void listSetups_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowSetupButtons();
        }

        private void btnUse_Click(object sender, EventArgs e)
        {
            if (PickedItem == null)
                return;
            if (PickedItem.Tag is SettingsSetup setup)
                UseSetup(setup);
            else
                RestoreOriginal();
        }

        private void RestoreOriginal()
        {
            if (IsGameInTheWay() || !Ask("Put all three files back to exactly how they were before you first used Tinker?" + LoseChanges()
                + Lines + "This happens straight away. Undo last save can bring back what you have now."))
                return;
            _textEdited = false;
            Attempt("The files could not be put back.", () => Remember(ChangeSource.Rig, SettingsSetup.OriginalName, _config.RestoreOriginal));
            ShowEverything();
        }

        private void UseSetup(SettingsSetup setup)
        {
            TakeText();
            bool withScreen = true;
            GameSetting resolution = GameSettings.All.First(s => s.IsResolution);
            string[] size = setup.ValuesFor(resolution);
            if (size != null && !resolution.Matches(size, _config.Get))
            {
                DialogResult answer = ThemedMessage.Show(this, setup.Name + " was made for " + size[0] + " x " + size[1] + ". The game is set to "
                    + _config.Get(resolution.Keys[0]) + " x " + _config.Get(resolution.Keys[1]) + "." + Lines + "Change the resolution as well?",
                    Text, MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
                if (answer != DialogResult.Yes && answer != DialogResult.No)
                    return;
                withScreen = answer == DialogResult.Yes;
            }
            FillIn(ChangeSource.Rig, setup.Name, () => setup.ApplyTo(_config, withScreen));
            ShowEverything();
            Tell(HasChanges ? setup.Name + " is ready. Look it over on the other pages, then press Save to use it in the game."
                : "Your settings are already the same as " + setup.Name + ".");
        }

        private void btnKeep_Click(object sender, EventArgs e)
        {
            TakeText();
            string name = PickedItem != null && PickedItem.Index >= PinnedSetups ? PickedItem.Text : "";
            using (var form = new CategoryNameForm("Save current settings", name, SettingsSetup.CheckName, _theme, "Name, such as Main PC - Ultra"))
            {
                if (form.ShowDialog(this) != DialogResult.OK)
                    return;
                name = SettingsSetup.CleanName(form.GetName());
            }
            if (_library.Has(name) && !Ask("You already have a setup called " + name + ". Replace it?"))
                return;
            Attempt("The setup could not be saved.", () =>
            {
                SettingsSetup setup = SettingsSetup.Create(name, _pc, _config.Get);
                setup.CopyLink(_library.Find(name)); // Replacing a rig's settings doesn't unlink its modpack.
                _library.Save(setup);
            });
            FillSetups();
            Pick(name);
        }

        private void btnImport_Click(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog { Title = "Import a setup", Filter = SetupFilter })
            {
                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;
                string name = null;
                Attempt("That file could not be imported.", () => name = _library.Import(dialog.FileName).Name);
                if (name == null)
                    return;
                FillSetups();
                Pick(name);
            }
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            if (!(PickedItem?.Tag is SettingsSetup setup))
                return;
            using (var dialog = new SaveFileDialog { Title = "Export " + setup.Name, Filter = SetupFilter, FileName = setup.Name + SettingsSetup.Extension })
            {
                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;
                Attempt("The setup could not be exported.", () =>
                {
                    setup.Save(dialog.FileName);
                    Tell("Exported to:" + Lines + dialog.FileName);
                });
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (PickedItem?.Tag is SettingsSetup setup && PickedItem.Index >= PinnedSetups
                && Ask("Delete the setup " + setup.Name + "? This can't be undone. The game's settings stay as they are."))
            {
                Attempt("The setup could not be deleted.", () => _library.Delete(setup));
                FillSetups();
            }
        }

        private void Pick(string name)
        {
            foreach (ListViewItem item in listSetups.Items)
                item.Selected = item.Text == name;
        }

        private void listSetups_DrawColumnHeader(object sender, DrawListViewColumnHeaderEventArgs e)
        {
            _theme.DrawHeading(e);
        }

        private void listSetups_DrawSubItem(object sender, DrawListViewSubItemEventArgs e)
        {
            _theme.DrawCell(e);
        }

        private void listSetups_Resize(object sender, EventArgs e)
        {
            int width = listSetups.Width - SystemInformation.VerticalScrollBarWidth - 4;
            colSetup.Width = Math.Max(150, width - colSetupSaved.Width - colSetupPc.Width);
        }

        // ---------------------------------------------------------------- looks and messages

        internal void UseTheme(Theme theme)
        {
            _theme = theme;
            theme.Apply(this);
            theme.Apply(toolTip);
            foreach (TabPage page in tabsSettings.TabPages)
            {
                page.UseVisualStyleBackColor = false;
                theme.Apply(page); // Pages that haven't been opened yet aren't reached from the form.
            }
            foreach (SettingRows page in Pages().Values)
                page.UseTheme(theme);
            pnlHeader.BackColor = lblTitle.BackColor = lblFolder.BackColor = theme.Header;
            lblTitle.ForeColor = theme.HeaderTitle;
            lblFolder.ForeColor = theme.HeaderText;
            AppFonts.SetHeading(lblTitle, 16);
            cardPc.UseTheme(theme);
            lblSetups.ForeColor = lblFile.ForeColor = lblMost.ForeColor = lblRecent.ForeColor = theme.Muted;
            lblNotice.BackColor = theme.NoticeBack;
            lblNotice.ForeColor = theme.NoticeText;
            FillSetups();
            ShowHistory();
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
            // Anything wider than the window wraps instead of running off the edge.
            if (lblNotice != null)
            {
                lblNotice.MaximumSize = new Size(Math.Max(200, ClientSize.Width - 8), 0);
                cardPc.MakeSmall(ClientSize.Height < 560 * Math.Max(16, Font.Height) / 16);
            }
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

        private void Attempt(string problem, Action action)
        {
            try
            {
                action();
            }
            catch (Exception ex)
            {
                ThemedMessage.Show(this, problem + Lines + ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
