using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using ModTether.Core;

namespace ModTether.Forms
{
    /// <summary>Shows a mod's own installer menu, one page per step.</summary>
    public partial class InstallOptionsForm : Form
    {
        private readonly FomodSession _session;
        private readonly string _folder;
        private readonly List<string> _files;
        private readonly Theme _theme;
        private int _step;

        internal InstallOptionsForm(string modName, FomodSession session, StagedMod staged, Theme theme)
        {
            InitializeComponent();
            AppFonts.ApplyTo(this);
            Text = "Install " + modName;
            _session = session;
            _folder = staged.Folder;
            _files = staged.Files;
            _theme = theme;
            ApplyTheme();
            ShowStep(session.NextStep(-1));
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            ApplyTheme(); // Again now the window exists, for the title bar and scroll bars.
        }

        private void ApplyTheme()
        {
            _theme.Apply(this);
            lblStep.BackColor = _theme.Header;
            lblStep.ForeColor = _theme.HeaderTitle;
            AppFonts.SetHeading(lblStep, 14);
        }

        private void ShowStep(int index)
        {
            _step = index;
            _session.EnterStep(index);
            FomodStep step = _session.Config.Steps[index];
            FomodState state = _session.StateBefore(index);

            lblStep.Text = step.Name == "" ? "Options" : step.Name;
            pnlOptions.SuspendLayout();
            while (pnlOptions.Controls.Count > 0)
                pnlOptions.Controls[0].Dispose();
            foreach (FomodGroup group in step.Groups)
                pnlOptions.Controls.Add(BuildGroup(group, state));
            _theme.Apply(pnlOptions);
            pnlOptions.ResumeLayout();

            FomodOption first = step.Groups.SelectMany(g => g.Options).FirstOrDefault(_session.IsPicked) ?? step.Groups[0].Options[0];
            ShowOption(first);
            UpdateButtons();
        }

        private Control BuildGroup(FomodGroup group, FomodState state)
        {
            var list = new FlowLayoutPanel
            {
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Margin = new Padding(0, 0, 0, 12)
            };
            list.Controls.Add(new Label
            {
                AutoSize = true,
                Font = new Font(Font, FontStyle.Bold),
                MaximumSize = new Size(360, 0),
                Text = group.Name + Hint(group.Type),
                UseMnemonic = false
            });

            bool single = group.Type == FomodGroupType.SelectExactlyOne || group.Type == FomodGroupType.SelectAtMostOne;
            if (group.Type == FomodGroupType.SelectAtMostOne)
            {
                // Radio buttons can't be cleared by clicking, so "none" needs a button of its own.
                list.Controls.Add(new ThemedRadioButton { AutoSize = true, Text = "None", Checked = !group.Options.Any(_session.IsPicked) });
            }

            foreach (FomodOption option in group.Options)
            {
                FomodOptionType type = option.TypeFor(state);
                string text = option.Name + (type == FomodOptionType.Recommended ? "  (recommended)" : "");
                bool locked = type == FomodOptionType.NotUsable || type == FomodOptionType.Required || group.Type == FomodGroupType.SelectAll;
                ButtonBase button = single
                    ? BuildRadio(option, text)
                    : BuildCheck(option, text);
                button.AutoSize = true;
                button.MaximumSize = new Size(360, 0);
                button.UseMnemonic = false;
                button.Enabled = !locked;
                button.MouseEnter += (sender, e) => ShowOption(option);
                button.Enter += (sender, e) => ShowOption(option);
                list.Controls.Add(button);
            }
            return list;
        }

        private ButtonBase BuildRadio(FomodOption option, string text)
        {
            var radio = new ThemedRadioButton { Text = text, Checked = _session.IsPicked(option) };
            radio.CheckedChanged += (sender, e) => Pick(option, radio.Checked);
            return radio;
        }

        private ButtonBase BuildCheck(FomodOption option, string text)
        {
            var check = new ThemedCheckBox { Text = text, Checked = _session.IsPicked(option) };
            check.CheckedChanged += (sender, e) => Pick(option, check.Checked);
            return check;
        }

        private static string Hint(FomodGroupType type)
        {
            switch (type)
            {
                case FomodGroupType.SelectExactlyOne: return "  (choose one)";
                case FomodGroupType.SelectAtMostOne: return "  (choose one or none)";
                case FomodGroupType.SelectAtLeastOne: return "  (choose at least one)";
                case FomodGroupType.SelectAll: return "  (all included)";
                default: return "";
            }
        }

        private void Pick(FomodOption option, bool picked)
        {
            _session.SetPicked(option, picked);
            UpdateButtons();
        }

        private void UpdateButtons()
        {
            btnBack.Enabled = _session.PreviousStep(_step) >= 0;
            btnNext.Text = _session.NextStep(_step) >= 0 ? "Next >" : "Install";
        }

        private void ShowOption(FomodOption option)
        {
            lblOptionName.Text = option.Name;
            txtOption.Text = option.Description.Replace("\r\n", "\n").Replace("\n", Environment.NewLine);

            Image old = picOption.Image;
            picOption.Image = LoadImage(option.Image);
            picOption.Visible = picOption.Image != null;
            if (old != null)
                old.Dispose();
        }

        private Image LoadImage(string relative)
        {
            if (relative == null)
                return null;
            string wanted = _session.Config.Base + relative;
            string file = _files.FirstOrDefault(f => f.Equals(wanted, StringComparison.OrdinalIgnoreCase));
            if (file == null)
                return null;
            try
            {
                // Copied, so the temporary file isn't held open.
                using (var stream = new MemoryStream(File.ReadAllBytes(Path.Combine(_folder, file))))
                using (Image image = Image.FromStream(stream))
                    return new Bitmap(image);
            }
            catch (Exception)
            {
                return null; // Some mods use picture types Windows Forms can't show, such as .dds.
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            ShowStep(_session.PreviousStep(_step));
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            FomodGroup unanswered = _session.FindUnanswered(_step);
            if (unanswered != null)
            {
                ThemedMessage.Show(this, "Please choose an option under \"" + unanswered.Name + "\".", Text,
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int next = _session.NextStep(_step);
            if (next >= 0)
                ShowStep(next);
            else
                DialogResult = DialogResult.OK;
        }
    }
}
