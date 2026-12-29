using System;
using System.Drawing;
using System.Linq;
using System.Media;
using System.Windows.Forms;

namespace ModTether.Forms
{
    /// <summary>
    /// A message box in the app's own colours. Use ThemedMessage.Show just like MessageBox.Show, which can't be themed.
    /// </summary>
    public partial class ThemedMessage : Form
    {
        private const int WidestText = 520;

        private readonly string _message;
        private readonly DialogResult _onClose;

        private ThemedMessage(string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon, MessageBoxDefaultButton defaultButton)
        {
            InitializeComponent();
            AppFonts.ApplyTo(this);
            _message = text;
            Text = caption;
            lblText.Text = text;
            AccessibleRole = AccessibleRole.Alert;
            AccessibleDescription = text; // So that screen readers read the message out.
            picIcon.Image = PickIcon(icon);

            var choices = new[] { btnFirst, btnSecond, btnThird };
            DialogResult[] results = PickResults(buttons);
            for (int i = 0; i < choices.Length; i++)
            {
                choices[i].Visible = i < results.Length;
                if (i >= results.Length)
                    continue;
                choices[i].DialogResult = results[i];
                choices[i].Text = results[i] == DialogResult.OK ? "OK" : "&" + results[i];
            }

            // Escape and the close button never mean yes.
            _onClose = results.Last();
            CancelButton = choices[results.Length - 1];
            int first = defaultButton == MessageBoxDefaultButton.Button3 ? 2 : defaultButton == MessageBoxDefaultButton.Button2 ? 1 : 0;
            AcceptButton = choices[Math.Min(first, results.Length - 1)];
            ActiveControl = choices[Math.Min(first, results.Length - 1)];

            ApplyTheme();
            FitToText();
        }

        public static DialogResult Show(IWin32Window owner, string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon,
            MessageBoxDefaultButton defaultButton = MessageBoxDefaultButton.Button1)
        {
            using (var message = new ThemedMessage(text, caption, buttons, icon, defaultButton))
            {
                if (icon == MessageBoxIcon.Warning)
                    SystemSounds.Exclamation.Play();
                else if (icon == MessageBoxIcon.Information)
                    SystemSounds.Asterisk.Play();
                DialogResult result = message.ShowDialog(owner);
                return message.PickAnswer(result);
            }
        }

        /// <summary>Asks before doing something, with buttons that say what they do. True to go ahead.</summary>
        public static bool Confirm(IWin32Window owner, string text, string caption, string go = "Go ahead", string cancel = "Cancel",
            MessageBoxIcon icon = MessageBoxIcon.Question, bool isCancelFirst = false)
        {
            using (var message = new ThemedMessage(text, caption, MessageBoxButtons.OKCancel, icon, isCancelFirst ? MessageBoxDefaultButton.Button2 : MessageBoxDefaultButton.Button1))
            {
                message.btnFirst.Text = go;
                message.btnSecond.Text = cancel;
                int widest = new[] { message.btnFirst, message.btnSecond }.Max(b => TextRenderer.MeasureText(b.Text, b.Font).Width + 28);
                foreach (Button button in new[] { message.btnFirst, message.btnSecond, message.btnThird })
                    button.Width = Math.Max(button.Width, widest);
                message.FitToText();
                return message.ShowDialog(owner) == DialogResult.OK;
            }
        }

        private DialogResult PickAnswer(DialogResult result)
        {
            return result == DialogResult.Cancel || result == DialogResult.None ? _onClose : result;
        }

        private static DialogResult[] PickResults(MessageBoxButtons buttons)
        {
            switch (buttons)
            {
                case MessageBoxButtons.YesNo: return new[] { DialogResult.Yes, DialogResult.No };
                case MessageBoxButtons.YesNoCancel: return new[] { DialogResult.Yes, DialogResult.No, DialogResult.Cancel };
                case MessageBoxButtons.OKCancel: return new[] { DialogResult.OK, DialogResult.Cancel };
                default: return new[] { DialogResult.OK };
            }
        }

        private static Image PickIcon(MessageBoxIcon icon)
        {
            return (icon == MessageBoxIcon.Warning ? SystemIcons.Warning
                : icon == MessageBoxIcon.Question ? SystemIcons.Question
                : icon == MessageBoxIcon.Error ? SystemIcons.Error
                : SystemIcons.Information).ToBitmap();
        }

        private void ApplyTheme()
        {
            Theme.Current.Apply(this);
            // Outline the button that Enter will press.
            var main = (Button)AcceptButton;
            main.FlatAppearance.BorderColor = Theme.Current.IsDark ? Theme.Current.Installed : Theme.Current.Selection;
            main.FlatAppearance.BorderSize = 2;
        }

        private int PickCount()
        {
            return new[] { btnFirst, btnSecond, btnThird }.Count(b => b.DialogResult != DialogResult.None);
        }

        /// <summary>Grows the window to fit the message. One too long for the screen gets a scroll bar.</summary>
        private void FitToText()
        {
            int scale = Math.Max(15, Font.Height);
            lblText.MaximumSize = new Size(WidestText * scale / 15, 0);
            Size text = lblText.GetPreferredSize(lblText.MaximumSize);
            lblText.Size = text;

            int tallest = Screen.FromPoint(Cursor.Position).WorkingArea.Height * 7 / 10;
            int bar = text.Height > tallest ? SystemInformation.VerticalScrollBarWidth : 0;
            int buttons = pnlButtons.Padding.Horizontal + PickCount() * (btnFirst.Width + btnFirst.Margin.Horizontal);
            int width = Math.Max(pnlText.Left + text.Width + bar + 24 * scale / 15, Math.Max(buttons, 300 * scale / 15));
            int height = Math.Max(picIcon.Height, Math.Min(text.Height, tallest));
            ClientSize = new Size(width, pnlText.Top + height + 18 * scale / 15 + pnlButtons.Height);
            pnlText.Size = new Size(width - pnlText.Left - 12 * scale / 15, height);
            // A single line looks best level with the middle of the icon.
            lblText.Top = text.Height < picIcon.Height ? (picIcon.Height - text.Height) / 2 : 0;
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            ApplyTheme(); // Again now the window exists, for the title bar and scroll bar.
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (!e.Control || e.KeyCode != Keys.C)
                return;
            e.Handled = true;
            try
            {
                Clipboard.SetText(_message); // As in Windows' own message boxes; handy for reporting errors.
            }
            catch (System.Runtime.InteropServices.ExternalException)
            {
                // Another program is using the clipboard.
            }
        }
    }
}
