using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using ModTether.Core;

namespace ModTether.Forms
{
    // The part of the main window that starts the game.
    partial class MainForm
    {
        private const string F4seLoader = "f4se_loader.exe";
        private const int SecondsToWait = 90;

        private bool _launching;

        private void MainForm_Activated(object sender, EventArgs e)
        {
            if (IsTinkering)
                _tinker.CatchUp();
            if (menuRigs.Checked)
                _rigs.CatchUp();
            if (menuStrongbox.Checked)
                _strongbox.CatchUp();
            if (menuLoadOrder.Checked)
                _loadOrder.CatchUp();
            if (menuWorkshop.Checked && !_busy)
                _workshop.CatchUp();
            if (menuFlashback.Checked && !_busy)
                _flashback.CatchUp();
            if (menuTradingPost.Checked && !_busy)
                _tradingPost.CatchUp();
            if (!_busy)
                NoticePlugins();
            UpdateLaunchButtons(); // F4SE may have been added or removed while another window was in use.
        }

        private void UpdateLaunchButtons()
        {
            bool hasF4se = HasGameFile(F4seLoader);
            btnPlay.Enabled = !_busy && !_launching && HasGameFile(GameLocator.GameExe);
            btnPlayF4se.Enabled = !_busy && !_launching && hasF4se;
            // Tooltips don't show on a disabled button, so the panel behind it explains why it is grey.
            toolTip.SetToolTip(pnlLaunch, hasF4se || _engine == null ? "" : "F4SE isn't installed: " + F4seLoader + " is not in your game folder");
        }

        private bool HasGameFile(string name)
        {
            return _engine != null && File.Exists(Path.Combine(_engine.GameFolder, name));
        }

        private async void btnPlay_Click(object sender, EventArgs e)
        {
            await LaunchAsync(GameLocator.GameExe);
        }

        private async void btnPlayF4se_Click(object sender, EventArgs e)
        {
            string version = GameLocator.GameVersion(_engine.GameFolder);
            if (version != null && !HasGameFile("f4se_" + version.Replace('.', '_') + ".dll")
                && ThemedMessage.Show(this,
                    "Your F4SE doesn't look like the one for your game version, " + version + ", so the game may not start."
                    + Environment.NewLine + Environment.NewLine + "Try it anyway?",
                    "F4SE", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;
            await LaunchAsync(F4seLoader);
        }

        private async Task LaunchAsync(string exe)
        {
            if (_launching || !SettleTinkering())
                return;
            SaveNotes();
            _launching = true;
            UpdateLaunchButtons();
            try
            {
                if (CanLaunch(exe) && await IsSteamReadyAsync() && CanLaunch(exe))
                    Launch(exe);
            }
            finally
            {
                _launching = false;
                if (!IsDisposed)
                    UpdateLaunchButtons();
            }
        }

        /// <summary>Asked again after waiting for Steam, as a lot can happen in that time.</summary>
        private bool CanLaunch(string exe)
        {
            if (IsDisposed || _busy)
                return false;
            if (!HasGameFile(exe))
            {
                ShowInfo(exe + " is no longer in your game folder.");
                return false;
            }
            if (GameLocator.IsGameRunning())
            {
                ShowInfo("Fallout 4 is already running.");
                return false;
            }
            return true;
        }

        private void Launch(string exe)
        {
            try
            {
                // Both programs look for their files in the folder they are started from.
                Process.Start(new ProcessStartInfo(Path.Combine(_engine.GameFolder, exe))
                {
                    WorkingDirectory = _engine.GameFolder,
                    UseShellExecute = true
                });
                lblStatus.Text = "Starting " + exe + "...";
            }
            catch (Exception ex)
            {
                ShowError(exe + " could not be started.", ex);
            }
        }

        // ---------------------------------------------------------------- Steam

        /// <summary>
        /// Without Steam running, the game and F4SE only open Steam and the game's own launcher. If it isn't running,
        /// this says so and offers to start it. Returns false if the game shouldn't be started.
        /// </summary>
        private async Task<bool> IsSteamReadyAsync()
        {
            if (!SteamClient.IsNeededFor(_engine.GameFolder) || SteamClient.IsSignedIn())
                return true;

            if (!SteamClient.IsRunning())
            {
                string steam = SteamClient.FindExe();
                if (steam == null)
                {
                    ShowInfo("Steam isn't running. Start Steam and sign in, then try again.");
                    return false;
                }
                if (ThemedMessage.Show(this,
                    "Steam isn't running, and Fallout 4 needs it." + Environment.NewLine + Environment.NewLine
                    + "Start Steam now? The game will start by itself once you are signed in.",
                    "Steam", MessageBoxButtons.YesNo, MessageBoxIcon.Information) != DialogResult.Yes)
                    return false;
                try
                {
                    SteamClient.Start(steam);
                }
                catch (Exception ex)
                {
                    ShowError("Steam could not be started.", ex);
                    return false;
                }
            }

            string status = lblStatus.Text;
            lblStatus.Text = "Waiting for Steam. Sign in if it asks you to...";
            for (int i = 0; i < SecondsToWait && !IsDisposed && !_busy; i++)
            {
                await Task.Delay(1000);
                if (!SteamClient.IsSignedIn())
                    continue;
                await Task.Delay(3000); // It needs a moment after signing in before it can start games.
                return true;
            }
            if (IsDisposed)
                return false;
            lblStatus.Text = status;

            // It may be ready without the app being able to tell, so the user has the last word.
            return !_busy && SteamClient.IsRunning() && ThemedMessage.Show(this,
                "Steam is running, but it doesn't seem to be signed in yet." + Environment.NewLine + Environment.NewLine
                + "Start the game anyway?",
                "Steam", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes;
        }

        // ---------------------------------------------------------------- icons

        private void LoadLaunchIcons()
        {
            int size = 28 * Math.Max(15, Font.Height) / 15;
            Image oldPlay = btnPlay.Image;
            Image oldF4se = btnPlayF4se.Image;
            btnPlay.Image = DrawLaunchIcon(size, false);
            btnPlayF4se.Image = DrawLaunchIcon(size, true);
            if (oldPlay != null)
                oldPlay.Dispose();
            if (oldF4se != null)
                oldF4se.Dispose();
        }

        /// <summary>The game's own icon, taken from the user's copy, or a plain play button if it can't be read.</summary>
        private Bitmap DrawLaunchIcon(int size, bool withBadge)
        {
            var bitmap = new Bitmap(size, size);
            using (Graphics g = Graphics.FromImage(bitmap))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                using (Icon icon = ReadGameIcon())
                {
                    if (icon != null)
                    {
                        using (Bitmap picture = icon.ToBitmap())
                            g.DrawImage(picture, 0, 0, size, size);
                    }
                    else
                        DrawPlay(g, size);
                }
                if (withBadge)
                    DrawBadge(g, size);
            }
            return bitmap;
        }

        private Icon ReadGameIcon()
        {
            try
            {
                return HasGameFile(GameLocator.GameExe)
                    ? Icon.ExtractAssociatedIcon(Path.Combine(_engine.GameFolder, GameLocator.GameExe))
                    : null;
            }
            catch (Exception)
            {
                return null; // Only decoration.
            }
        }

        private static void DrawPlay(Graphics g, int size)
        {
            using (var circle = new SolidBrush(Color.FromArgb(40, 110, 185)))
                g.FillEllipse(circle, 1, 1, size - 2, size - 2);
            g.FillPolygon(Brushes.White, new[]
            {
                new PointF(size * 0.38f, size * 0.27f), new PointF(size * 0.76f, size * 0.5f), new PointF(size * 0.38f, size * 0.73f)
            });
        }

        /// <summary>A green plus in the corner: the game, with something added.</summary>
        private static void DrawBadge(Graphics g, int size)
        {
            float d = size * 0.54f;
            float x = size - d;
            using (var edge = new SolidBrush(Color.White))
            using (var fill = new SolidBrush(Color.FromArgb(30, 140, 75)))
            using (var plus = new Pen(Color.White, size * 0.08f))
            {
                g.FillEllipse(edge, x, x, d - 0.5f, d - 0.5f);
                g.FillEllipse(fill, x + 1, x + 1, d - 2.5f, d - 2.5f);
                float middle = x + d / 2 - 0.25f;
                float arm = d * 0.24f;
                g.DrawLine(plus, middle - arm, middle, middle + arm, middle);
                g.DrawLine(plus, middle, middle - arm, middle, middle + arm);
            }
        }
    }
}
