using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using ModTether.Core.LiveTextures;
using ModTether.Core.Looks;
using ModTether.Core.Workshop;

namespace ModTether.Forms
{
    /// <summary>
    /// Shows a texture of a project flat, and in 3D on the item that it belongs to, and shows it again every time that it's saved in another program.
    /// It finds the item by itself. ILiveTextures reads the texture, and ILooks draws the item.
    /// </summary>
    public partial class LiveTextureForm : Form
    {
        private const int PictureSize = 1024;
        private const int MostTries = 40; // Of half a second each. A big one can take a while to save.

        private readonly IWorkshop _workshop;
        private readonly ModProject _project;
        private readonly ProjectFile _file;
        private readonly LiveTools _tools;
        private readonly Theme _theme;
        private readonly HelpLine _help;
        private readonly PieceCanvas _canvas;
        private readonly bool _isColour;
        private readonly string _program; // What it opens in, or null.
        private readonly CancellationTokenSource _closing = new CancellationTokenSource();
        private byte[] _before; // The file as it was at first.
        private LiveTexture _original, _now;
        private string _stamp; // To tell if the file is another one than the last that was read.
        private readonly SemaphoreSlim _oneAtATime = new SemaphoreSlim(1); // Looks can only open one item at once.
        private bool _reading, _finding, _isDifferent;
        private bool _isStale; // It was saved while an item was being opened, so that may have the old one.
        private int _tries, _opening;
        private string _why = "Reading the texture..."; // Why there's nothing in 3D, or null if there is.

        internal LiveTextureForm(IWorkshop workshop, ModProject project, ProjectFile file, LiveTools tools, Theme theme)
        {
            _workshop = workshop;
            _project = project;
            _file = file;
            _tools = tools;
            _theme = theme;
            InitializeComponent();
            AppFonts.ApplyTo(this);
            string stem = Path.GetFileNameWithoutExtension(file.Name).ToLowerInvariant();
            _isColour = !new[] { "_n", "_s", "_g" }.Any(stem.EndsWith);
            lblAbout.Text = Path.GetFileName(file.Name) + ", from " + project.Details.Name;
            _program = FindProgram();
            btnEdit.Text = _program == null ? "Open" : "Open in " + _program;
            _canvas = new PieceCanvas(picView, null, tools.Looks, null, () => null, () => { });
            _help = new HelpLine(this, lblHelp, toolTip, WhatNext, WhyOff, lblOff);
            Disposed += (sender, e) => _closing.Cancel();
            ApplyTheme();
            ShowState();
        }

        private string FindProgram()
        {
            const string start = "Opens in ";
            try
            {
                OpeningPlan plan = _workshop.PlanOpening(_project, _file);
                return plan.CanOpen && plan.Text.StartsWith(start) ? plan.Text.Substring(start.Length).TrimEnd('.') : null;
            }
            catch (WorkshopException)
            {
                return null;
            }
        }

        protected override async void OnShown(EventArgs e)
        {
            base.OnShown(e);
            ApplyTheme(); // Again now the window exists, for the title bar.
            await ReadAsync();
            if (IsDisposed)
                return;
            timFile.Start();
            if (_original != null)
                await FindAsync();
        }

        // ---------------------------------------------------------------- the file

        private string StampOf()
        {
            var info = new FileInfo(_file.Path);
            return info.Exists ? info.LastWriteTimeUtc.Ticks + "|" + info.Length : null;
        }

        /// <summary>Looks twice in a second if it was saved. The programs all do that in their own way, and this works with each of them.</summary>
        private async void timFile_Tick(object sender, EventArgs e)
        {
            if (!_reading && StampOf() is string stamp && stamp != _stamp)
                await ReadAsync();
        }

        private async Task ReadAsync()
        {
            _reading = true;
            string stamp = StampOf(), problem = null;
            byte[] file = null;
            LiveTexture texture = null;
            byte[] simple = null;
            try
            {
                await Task.Run(() =>
                {
                    file = ReadFile(_file.Path);
                    texture = _tools.Textures.Read(file, PictureSize);
                    simple = _tools.Textures.Simplify(texture);
                });
            }
            catch (Exception ex) when (ex is LiveTexturesException || ex is IOException || ex is UnauthorizedAccessException)
            {
                problem = ex.Message;
            }
            if (IsDisposed)
                return;
            _reading = false;
            if (problem != null)
            {
                // Most likely it's still being saved, so it's looked at again until it's right.
                if (++_tries < MostTries && _original != null)
                    return;
                _stamp = stamp;
                _tries = 0;
                _why = _original == null ? "This texture can't be shown." + Environment.NewLine + Environment.NewLine + problem : _why;
                ShowAdvice(_original == null ? null : "The file that was saved can't be shown. " + problem);
                ShowState();
                return;
            }
            _tries = 0;
            if (stamp != StampOf())
                return; // It was saved again in the meantime.
            _stamp = stamp;
            bool isFirst = _original == null;
            _now = texture;
            if (isFirst)
            {
                _original = texture;
                _before = file;
            }
            _isDifferent = !file.SequenceEqual(_before);
            _tools.Put(_file.Name, simple);
            LookPictures.Put(picFlat, new LookPicture { Width = texture.PictureWidth, Height = texture.PictureHeight, Pixels = texture.Pixels });
            if (!isFirst)
            {
                if (_oneAtATime.CurrentCount == 0)
                    _isStale = true;
                else
                    ShowNew();
                lblSaved.Text = "New version shown at " + DateTime.Now.ToString("HH:mm:ss");
            }
            ShowAdvice(isFirst ? null : _tools.Textures.Advise(_original, _now));
            ShowState();
        }

        private void ShowNew()
        {
            _isStale = false;
            _tools.Looks.Refresh();
            _canvas.Redraw();
        }

        private static byte[] ReadFile(string path)
        {
            using (var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
            using (var copy = new MemoryStream())
            {
                stream.CopyTo(copy);
                return copy.ToArray();
            }
        }

        private void ShowAdvice(string advice)
        {
            lblAdvice.Text = advice ?? "";
            lblAdvice.Visible = advice != null;
        }

        // ---------------------------------------------------------------- the item

        /// <summary>A model in the list.</summary>
        private class Choice
        {
            public LiveModel Model;

            public override string ToString()
            {
                return Model.Name.Substring(0, Model.Name.Length - Path.GetExtension(Model.Name).Length).Replace("/", " > ");
            }
        }

        private async Task FindAsync()
        {
            if (!_isColour)
            {
                string stem = Path.GetFileNameWithoutExtension(_file.Name);
                string kind = stem.EndsWith("_n", StringComparison.OrdinalIgnoreCase) ? "bumps" : stem.EndsWith("_s", StringComparison.OrdinalIgnoreCase) ? "shine" : "glow";
                _why = "This texture is only the " + kind + ", and the 3D view only shows colours." + Environment.NewLine + Environment.NewLine + "To paint the item, use its colour texture. That's most likely " + stem.Substring(0, stem.Length - 2) + "_d.dds. If it isn't in your project yet, get it with Add from the game."
                    + Environment.NewLine + Environment.NewLine + "To see a change to this one, put your project in the game.";
                ShowState();
                return;
            }
            _finding = true;
            _why = "Looking for the item that this is on...";
            ShowState();
            List<LiveModel> models = new List<LiveModel>();
            string problem = null;
            var progress = new Progress<int>(p =>
            {
                if (!IsDisposed && _finding)
                    lblNoView.Text = _why + " " + p + "%";
            });
            try
            {
                models = await Task.Run(() => _tools.Textures.FindModels(_file.Name, progress, _closing.Token));
            }
            catch (OperationCanceledException)
            {
                return;
            }
            catch (LiveTexturesException ex)
            {
                problem = ex.Message;
            }
            if (IsDisposed)
                return;
            _finding = false;
            _why = problem ?? (models.Count > 0 ? null : "No item in the game was found that uses this texture, so it's only shown flat. You can still change it. Put your project in the game to see it there.");
            cboModel.Items.AddRange(models.Select(m => (object)new Choice { Model = m }).ToArray());
            if (models.Count > 0)
                cboModel.SelectedIndex = 0; // That shows it.
            ShowState();
        }

        private async void cboModel_SelectedIndexChanged(object sender, EventArgs e)
        {
            LiveModel model = ((Choice)cboModel.SelectedItem).Model;
            int opening = ++_opening;
            _canvas.Show(null, null);
            _why = "Getting it ready...";
            ShowState();
            ItemLook look = null;
            LookScene scene = null;
            string problem = null;
            await _oneAtATime.WaitAsync();
            if (IsDisposed || opening != _opening)
            {
                _oneAtATime.Release();
                return; // Another one was chosen in the meantime.
            }
            try
            {
                await Task.Run(() =>
                {
                    var shown = new LookModel { Name = model.Name, Use = "This", IsSideOn = ("/" + model.Name).Contains("/weapons/") };
                    if (model.SwapFrom != null)
                        shown.Swaps[model.SwapFrom] = new LookMaterial { Name = model.SwapTo };
                    look = _tools.Looks.Find(new[] { shown });
                    if (look.Parts.Any(p => p.IsFrom(_file.Name) && !p.IsBadge) && _tools.Looks.ListScenes(look).Count > 0)
                        scene = _tools.Looks.OpenScene(look, 0);
                });
            }
            catch (LooksException ex)
            {
                problem = ex.Message;
            }
            finally
            {
                _oneAtATime.Release();
            }
            if (IsDisposed || opening != _opening)
                return;
            if (scene == null || scene.Count == 0)
                _why = problem != null ? problem + (cboModel.Items.Count > 1 ? " Try another one in the list." : "") : "This texture is only a small see-through picture on this one, such as a badge, and those can't be shown in 3D here." + (cboModel.Items.Count > 1 ? " Try another one in the list." : "");
            else
            {
                _why = null;
                _canvas.Show(look, scene);
                if (_isStale)
                    ShowNew();
            }
            ShowState();
        }

        // ---------------------------------------------------------------- buttons

        private void btnEdit_Click(object sender, EventArgs e)
        {
            try
            {
                _workshop.OpenFile(_project, _file);
            }
            catch (WorkshopException ex)
            {
                ThemedMessage.Show(this, "It can't be opened." + Environment.NewLine + Environment.NewLine + ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnBack_Click(object sender, EventArgs e)
        {
            if (!ThemedMessage.Confirm(this, "Put the texture back to how it was when you opened this window?" + Environment.NewLine + Environment.NewLine + "What you saved since then will be gone. If it's still open in "
                + (_program ?? "your paint program") + ", close it there without saving, or it comes straight back.", Text, "Put it back", "Keep mine", isCancelFirst: true))
                return;
            string problem = null;
            try
            {
                File.WriteAllBytes(_file.Path, _before);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                problem = ex.Message;
            }
            if (problem != null)
                ThemedMessage.Show(this, "It couldn't be put back." + Environment.NewLine + Environment.NewLine + problem, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            else if (!_reading)
                await ReadAsync();
        }

        private void btnTurn_Click(object sender, EventArgs e)
        {
            _canvas.TurnRound();
        }

        private void chkOnTop_CheckedChanged(object sender, EventArgs e)
        {
            TopMost = chkOnTop.Checked;
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            timFile.Stop();
            _closing.Cancel();
            _canvas.Clear();
            LookPictures.Put(picFlat, null);
            base.OnFormClosed(e);
        }

        // ---------------------------------------------------------------- help and looks

        private void ShowState()
        {
            btnEdit.Enabled = _program != null;
            btnBack.Enabled = _isDifferent;
            btnTurn.Enabled = _why == null;
            pnlModel.Visible = cboModel.Items.Count > 0;
            picView.Visible = _why == null;
            lblNoView.Visible = _why != null;
            lblNoView.Text = _why ?? "";
            if (_now != null)
                lblFlat.Text = "The texture, flat: " + _now.Width.ToString("N0") + " by " + _now.Height.ToString("N0");
            if (lblSaved.Text == "" && _original != null)
                lblSaved.Text = "Waiting for you to save it in " + (_program ?? "a paint program") + ".";
            _help.Show();
        }

        private string WhatNext()
        {
            return _original == null ? "One moment..."
                : _program == null ? "You need a paint program first. Paint.NET is free: see the Tools page of the Workshop."
                : (_isDifferent ? "Carry on painting, and press Ctrl+S in " + _program + " to see it here. " : "Press " + btnEdit.Text + ", change something there, and press Ctrl+S. It shows here right away. ")
                    + "If it asks how to save, " + _tools.Textures.DescribeSaving(_original) + ". Hold the mouse button on the item to turn it. The wheel zooms.";
        }

        private string WhyOff(Control button)
        {
            return button == btnEdit ? "there's no program for textures on this PC yet. Get Paint.NET from the Tools page of the Workshop."
                : button == btnBack ? "you haven't changed the texture since you opened this window." : button == btnTurn ? "there's nothing in 3D to turn." : null;
        }

        private void ApplyTheme()
        {
            _theme.Apply(this);
            _theme.Apply(toolTip);
            _help.UseTheme(_theme);
            Blueprint.ApplyTo(pnlHeader, lblTitle, lblAbout);
            picFlat.BackColor = picView.BackColor = lblNoView.BackColor = _theme.Surface;
            lblAdvice.BackColor = _theme.NoticeBack;
            lblAdvice.ForeColor = _theme.NoticeText;
            lblSaved.ForeColor = _theme.Installed;
        }

        private void pnlHeader_Paint(object sender, PaintEventArgs e)
        {
            Blueprint.DrawHeader(e.Graphics, pnlHeader.ClientRectangle);
        }

        private void pnlHeader_Resize(object sender, EventArgs e)
        {
            pnlHeader.Invalidate();
        }
    }
}
