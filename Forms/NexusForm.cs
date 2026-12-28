using System;
using System.Diagnostics;
using System.Drawing;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using ModTether.Core.Nexus;

namespace ModTether.Forms
{
    /// <summary>Signs in to Nexus Mods and out again. All the work is done by the INexusAccount it is given.</summary>
    public partial class NexusForm : Form
    {
        private readonly INexusAccount _account;
        private readonly Theme _theme;
        private readonly CancellationTokenSource _closing = new CancellationTokenSource();
        private bool _working;

        internal NexusForm(INexusAccount account, Theme theme)
        {
            _account = account;
            _theme = theme;
            InitializeComponent();
            AppFonts.ApplyTo(this);
            txtKey.UseSystemPasswordChar = true;
            ApplyTheme();
            ShowState();
        }

        protected override async void OnShown(EventArgs e)
        {
            base.OnShown(e);
            ApplyTheme(); // Again now the window exists, for the title bar.
            if (_account.User == null && _account.CanResume)
                await WorkAsync("Signing in with the key you saved...", () => _account.ResumeAsync(_closing.Token));
            if (!IsDisposed && _account.User == null)
                txtKey.Focus();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _closing.Cancel();
            txtKey.Clear();
            base.OnFormClosed(e);
        }

        private async void btnLogIn_Click(object sender, EventArgs e)
        {
            string key = txtKey.Text.Trim();
            bool remember = chkRemember.Checked;
            await WorkAsync("Checking with Nexus Mods...", () => key == "" ? UseSavedKeyAsync(remember) : _account.SignInAsync(key, remember, _closing.Token));
        }

        private async Task<NexusUser> UseSavedKeyAsync(bool remember)
        {
            NexusUser user = await _account.ResumeAsync(_closing.Token);
            if (!remember)
                _account.ForgetKey();
            return user;
        }

        private async Task WorkAsync(string status, Func<Task<NexusUser>> job)
        {
            if (_working)
                return;
            _working = true;
            string problem = null;
            ShowState(status);
            try
            {
                await job();
            }
            catch (NexusException ex)
            {
                problem = ex.Message;
            }
            catch (OperationCanceledException)
            {
                // The window was closed.
            }
            catch (Exception ex)
            {
                problem = "That didn't work. " + ex.Message;
            }
            _working = false;
            if (IsDisposed || _closing.IsCancellationRequested)
                return;
            if (_account.User != null)
                txtKey.Clear(); // It isn't needed in the window any more.
            ShowState(problem, problem != null);
        }

        private void btnSignOut_Click(object sender, EventArgs e)
        {
            try
            {
                _account.SignOut();
                ShowState("You're signed out.");
            }
            catch (NexusException ex)
            {
                ShowState(ex.Message, true);
            }
            (_account.HasSavedKey ? (Control)btnLogIn : txtKey).Focus();
        }

        private void btnForget_Click(object sender, EventArgs e)
        {
            if (!ThemedMessage.Confirm(this, "Remove your saved key from this PC?" + Environment.NewLine + Environment.NewLine
                + "You'll have to paste it in again next time. The key itself isn't cancelled on Nexus.", Text, "Forget it", "Cancel"))
                return;
            try
            {
                _account.ForgetKey();
                chkRemember.Checked = false;
                ShowState("Your key is no longer on this PC.");
            }
            catch (NexusException ex)
            {
                ShowState(ex.Message, true);
            }
        }

        private void ShowState(string message = null, bool isProblem = false)
        {
            NexusUser user = _account.User;
            bool isIn = user != null;
            bool hasKey = _account.HasSavedKey;
            lblIntro.Text = isIn
                ? "Signed in as " + user.Name + (user.IsPremium ? " (Premium)" : "") + "."
                    + (hasKey ? " This PC remembers you." : " Until you close ModTether.")
                    + (_account.Allowance == null ? "" : Environment.NewLine + "Requests: " + _account.Allowance.Describe() + ".")
                : hasKey ? "Your key is saved on this PC. Press Log in to use it, or paste in a different one."
                : "Paste in your personal API key from Nexus Mods. It takes the place of your email and password, so ModTether never needs those.";
            lblKey.Visible = txtKey.Visible = chkShow.Visible = chkRemember.Visible = lnkKeyPage.Visible = btnLogIn.Visible = !isIn;
            btnSignOut.Visible = isIn;
            btnForget.Visible = hasKey;
            btnForget.Enabled = !_working;
            txtKey.Enabled = chkRemember.Enabled = chkShow.Enabled = !_working;
            btnLogIn.Enabled = CanLogIn();
            AcceptButton = isIn ? btnClose : btnLogIn;
            lblStatus.Text = message ?? "";
            lblStatus.ForeColor = isProblem ? _theme.Missing : _theme.Muted;
        }

        private bool CanLogIn()
        {
            return !_working && (txtKey.Text.Trim() != "" || _account.HasSavedKey);
        }

        private void txtKey_TextChanged(object sender, EventArgs e)
        {
            btnLogIn.Enabled = CanLogIn();
        }

        private void chkShow_CheckedChanged(object sender, EventArgs e)
        {
            txtKey.UseSystemPasswordChar = !chkShow.Checked;
        }

        private void lnkKeyPage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            try
            {
                Process.Start(new ProcessStartInfo(NexusFactory.KeyPage) { UseShellExecute = true })?.Dispose();
            }
            catch (Exception)
            {
                ShowState("Your browser could not be opened. The page is " + NexusFactory.KeyPage, true);
            }
        }

        private void ApplyTheme()
        {
            _theme.Apply(this);
            foreach (Control control in new Control[] { pnlHeader, lblTitle })
                control.BackColor = _theme.Header;
            lblTitle.ForeColor = _theme.HeaderTitle;
            AppFonts.SetHeading(lblTitle, 16);
        }

        private void pnlHeader_Paint(object sender, PaintEventArgs e)
        {
            Theme.DrawHeader(e.Graphics, pnlHeader.ClientRectangle);
        }
    }
}
