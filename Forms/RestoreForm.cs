using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using ModTether.Core.Backups;

namespace ModTether.Forms
{
    /// <summary>Asks which parts of a backup to put back.</summary>
    public partial class RestoreForm : Form
    {
        private readonly Theme _theme;
        private readonly List<ThemedCheckBox> _ticks = new List<ThemedCheckBox>();

        internal RestoreForm(Backup backup, string date, bool isUnknown, IEnumerable<BackupPart> parts, Theme theme)
        {
            InitializeComponent();
            lblQuestion.Text = "What do you want back from " + date + "?";
            lblUnknown.Visible = isUnknown;
            foreach (BackupPart part in parts.Where(p => backup.PartIds.Contains(p.Id)))
            {
                bool known = part.Sources.Any(s => !string.IsNullOrEmpty(s.Folder));
                var tick = new ThemedCheckBox { Text = part.Title + (known ? "" : " (its folder isn't known on this PC)"), Tag = part.Id, Checked = known, Enabled = known, AutoSize = true };
                tick.CheckedChanged += (sender, e) => ShowButtons();
                _ticks.Add(tick);
                pnlParts.Controls.Add(tick);
            }
            AppFonts.ApplyTo(this);
            _theme = theme;
            theme.Apply(this);
            lblNote.ForeColor = theme.Muted;
            lblUnknown.BackColor = theme.NoticeBack;
            lblUnknown.ForeColor = theme.NoticeText;
            ShowButtons();
        }

        internal List<string> GetPartIds()
        {
            return _ticks.Where(t => t.Checked && t.Enabled).Select(t => (string)t.Tag).ToList();
        }

        private void ShowButtons()
        {
            btnNext.Enabled = GetPartIds().Count > 0;
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            _theme.Apply(this); // Again now the window exists, for the title bar.
            lblNote.ForeColor = _theme.Muted;
            lblUnknown.BackColor = _theme.NoticeBack;
            lblUnknown.ForeColor = _theme.NoticeText;
        }
    }
}
