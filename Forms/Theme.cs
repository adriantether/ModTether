using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace ModTether.Forms
{
    /// <summary>A set of colours, and the code that puts them on a window.</summary>
    internal sealed class Theme
    {
        public string Name;
        public bool IsDark;
        public bool HasRivets;
        /// <summary>True for one that was imported, and so can be removed again.</summary>
        public bool IsImported;
        /// <summary>The menu and status bars, and the page behind a tab. Left empty, they are the same as Window.</summary>
        public Color Bar, Panel;
        /// <summary>The faint plates and cogs in empty areas of the Scrapyard theme.</summary>
        public Color Plate;
        /// <summary>The names of settings in Tinker, and the ones that have been changed. Left empty, they are Text and Waiting.</summary>
        public Color SettingName, Changed;
        /// <summary>
        /// For imported themes, where the menu bar and buttons can be quite different from the rest. Left empty, the text is Text, a
        /// button under the mouse is Hover, one held down is Border, and the column headings are ButtonBack.
        /// </summary>
        public Color BarText, ButtonText, ButtonHover, ButtonPressed, ListHeading;
        public Color Window, Text, Muted, Surface, ButtonBack, Border, Hover, Link;
        public Color Header, HeaderTitle, HeaderText;
        public Color Selection, SelectionText;
        public Color Installed, Waiting, Missing;
        public Color NoticeBack, NoticeText, ProblemBack, ProblemText;

        /// <summary>A scrapyard crossed with steampunk: iron, leather, brass and rust, with verdigris for what's installed.</summary>
        public static readonly Theme Scrapyard = new Theme
        {
            Name = "Scrapyard", IsDark = true, HasRivets = true,
            // Steel for the frame, leather for what sits in it.
            Bar = Rgb(0x1C1F21), Window = Rgb(0x2D3133), Panel = Rgb(0x3B2F26), Surface = Rgb(0x261E19),
            Text = Rgb(0xF0E2C8), Muted = Rgb(0xB5A489), Plate = Rgb(0x373C3F),
            SettingName = Rgb(0xD9B679), Changed = Rgb(0x78CBAE),
            ButtonBack = Rgb(0x5F4331), Border = Rgb(0x94703C), Hover = Rgb(0x74523A), Link = Rgb(0xEDB84F),
            Header = Rgb(0x15110E), HeaderTitle = Rgb(0xE8AE45), HeaderText = Rgb(0xD0BC98),
            Selection = Rgb(0xA04E28), SelectionText = Color.White,
            Installed = Rgb(0x78CBAE), Waiting = Rgb(0xE6B765), Missing = Rgb(0xFF8B6E),
            NoticeBack = Rgb(0x4C3A17), NoticeText = Rgb(0xFFE3A0), ProblemBack = Rgb(0x5A241A), ProblemText = Rgb(0xFFD2C4)
        };

        public static readonly Theme Blue = new Theme
        {
            Name = "Blue",
            Window = Rgb(0xD6E4F5), Text = Rgb(0x10243D), Muted = Rgb(0x6C819B), Surface = Rgb(0xF4F9FF),
            ButtonBack = Rgb(0xBCD4F0), Border = Rgb(0x86A9D1), Hover = Rgb(0xA5C6EA), Link = Rgb(0x0B4FA8),
            Header = Rgb(0x0B3C78), HeaderTitle = Rgb(0xFFD54A), HeaderText = Rgb(0xD3E3F7),
            Selection = Rgb(0x1F5FA8), SelectionText = Color.White,
            Installed = Rgb(0x0F6B3A), Waiting = Rgb(0x1E5FAA), Missing = Rgb(0xB3261E),
            NoticeBack = Rgb(0xFFF1C2), NoticeText = Rgb(0x5C4400), ProblemBack = Rgb(0xFBDAD7), ProblemText = Rgb(0x8C1914)
        };

        public static readonly Theme Light = new Theme
        {
            Name = "Light",
            Window = Rgb(0xF5F5F3), Text = Rgb(0x1E1E1E), Muted = Rgb(0x757575), Surface = Color.White,
            ButtonBack = Rgb(0xE6E6E3), Border = Rgb(0xBDBDB8), Hover = Rgb(0xD8E6DD), Link = Rgb(0x0B5CAD),
            Header = Rgb(0x182620), HeaderTitle = Rgb(0x8CF0AA), HeaderText = Rgb(0xC8D7CD),
            Selection = Rgb(0x1F6B45), SelectionText = Color.White,
            Installed = Rgb(0x146E3C), Waiting = Rgb(0x1E5FAA), Missing = Rgb(0xBE2823),
            NoticeBack = Rgb(0xFFF3CD), NoticeText = Rgb(0x5C4400), ProblemBack = Rgb(0xFDE2E0), ProblemText = Rgb(0x8C1914)
        };

        public static readonly Theme Dark = new Theme
        {
            Name = "Dark", IsDark = true,
            Window = Rgb(0x202322), Text = Rgb(0xE4E8E5), Muted = Rgb(0x8E9893), Surface = Rgb(0x2A2E2C),
            ButtonBack = Rgb(0x3A403D), Border = Rgb(0x565E5A), Hover = Rgb(0x465049), Link = Rgb(0x7DB8F5),
            Header = Rgb(0x121513), HeaderTitle = Rgb(0x8CF0AA), HeaderText = Rgb(0xB9C6BE),
            Selection = Rgb(0x2F6B4A), SelectionText = Color.White,
            Installed = Rgb(0x74D79A), Waiting = Rgb(0x82BDF7), Missing = Rgb(0xFF8A80),
            NoticeBack = Rgb(0x4A3F1C), NoticeText = Rgb(0xFFE9A8), ProblemBack = Rgb(0x552725), ProblemText = Rgb(0xFFD0CB)
        };

        /// <summary>The theme in use, for windows that aren't told which one, such as messages.</summary>
        public static Theme Current = Scrapyard;

        public static readonly Theme[] All = { Scrapyard, Blue, Light, Dark };

        /// <summary>The ones that were imported, by name.</summary>
        public static List<Theme> Imported = new List<Theme>();

        public static Theme Find(string name)
        {
            return All.Concat(Imported).FirstOrDefault(t => t.Name == name) ?? Scrapyard;
        }

        internal Color BarColor
        {
            get { return Bar.IsEmpty ? Window : Bar; }
        }

        internal Color BarTextColor
        {
            get { return BarText.IsEmpty ? Text : BarText; }
        }

        internal Color ButtonTextColor
        {
            get { return ButtonText.IsEmpty ? Text : ButtonText; }
        }

        internal Color ButtonHoverColor
        {
            get { return ButtonHover.IsEmpty ? Hover : ButtonHover; }
        }

        /// <summary>The tick in a box filled with Selection.</summary>
        internal Color TickColor
        {
            get { return IsDark && !IsImported ? Text : SelectionText; }
        }

        internal Color SettingNameColor
        {
            get { return SettingName.IsEmpty ? Text : SettingName; }
        }

        internal Color ChangedColor
        {
            get { return Changed.IsEmpty ? Waiting : Changed; }
        }

        internal Color PanelColor
        {
            get { return Panel.IsEmpty ? Window : Panel; }
        }

        private static Color Rgb(int value)
        {
            return Color.FromArgb((value >> 16) & 255, (value >> 8) & 255, value & 255);
        }

        // ---------------------------------------------------------------- applying

        /// <summary>Colours a control and everything inside it.</summary>
        public void Apply(Control control)
        {
            bool onPage = false;
            for (Control at = control; at != null && !onPage; at = at.Parent)
                onPage = at is TabPage;
            Color back = onPage ? PanelColor : control is ToolStrip ? BarColor : Window;
            control.ForeColor = Text;
            control.BackColor = back;

            if (control is Button button)
            {
                button.UseVisualStyleBackColor = false;
                button.FlatStyle = FlatStyle.Flat;
                button.BackColor = ButtonBack;
                button.ForeColor = ButtonTextColor;
                button.FlatAppearance.BorderColor = Border;
                button.FlatAppearance.MouseOverBackColor = ButtonHoverColor;
                button.FlatAppearance.MouseDownBackColor = ButtonPressed.IsEmpty ? Border : ButtonPressed;
            }
            else if (control is TextBox box)
            {
                // Boxes without a border are meant to blend in with the window.
                if (box.BorderStyle != BorderStyle.None)
                {
                    box.BackColor = Surface;
                    box.BorderStyle = BorderStyle.FixedSingle;
                }
            }
            else if (control is ComboBox combo)
            {
                combo.BackColor = Surface;
                combo.FlatStyle = FlatStyle.Flat;
            }
            else if (control is TreeView tree)
            {
                tree.BackColor = Surface;
                tree.LineColor = Muted;
                tree.BorderStyle = BorderStyle.FixedSingle;
            }
            else if (control is ListView list)
            {
                list.BackColor = Surface;
                list.BorderStyle = BorderStyle.None;
            }
            else if (control is LinkLabel link)
            {
                link.LinkColor = Link;
                link.ActiveLinkColor = Link;
                link.VisitedLinkColor = Link;
            }
            else if (control is ThemedTabControl tabs)
            {
                tabs.UseTheme(this);
            }
            else if (control is ToolStrip strip)
            {
                strip.Renderer = new MenuRenderer(this);
                strip.Font = AppFonts.Menu ?? strip.Font;
                foreach (ToolStripItem item in strip.Items)
                    ApplyToItem(item, strip.Renderer);
            }

            foreach (Control child in control.Controls)
                Apply(child);
            ApplyToWindows(control);
        }

        private void ApplyToItem(ToolStripItem item, ToolStripRenderer renderer)
        {
            item.ForeColor = Text;
            if (item is ToolStripStatusLabel label)
                label.LinkColor = label.ActiveLinkColor = label.VisitedLinkColor = Link;
            if (!(item is ToolStripMenuItem menu))
                return;
            menu.DropDown.Renderer = renderer;
            menu.DropDown.BackColor = Surface;
            menu.DropDown.Font = AppFonts.Menu ?? menu.DropDown.Font;
            foreach (ToolStripItem child in menu.DropDownItems)
                ApplyToItem(child, renderer);
        }

        /// <summary>Title bars and scroll bars are drawn by Windows, which has to be asked for its dark ones.</summary>
        private void ApplyToWindows(Control control)
        {
            // Pages that haven't been opened yet have no window to ask, and some changes give a control a new one. Do it when they get it.
            control.HandleCreated -= HandleCreated;
            control.HandleCreated += HandleCreated;
            if (!control.IsHandleCreated)
                return;
            try
            {
                if (control is Form)
                {
                    int dark = IsDark ? 1 : 0;
                    DwmSetWindowAttribute(control.Handle, 20, ref dark, sizeof(int));
                    // Windows 11 can also colour the title bar to match. Windows 10 ignores these two.
                    int back = ColorTranslator.ToWin32(Window);
                    int text = ColorTranslator.ToWin32(Text);
                    DwmSetWindowAttribute(control.Handle, 35, ref back, sizeof(int));
                    DwmSetWindowAttribute(control.Handle, 36, ref text, sizeof(int));
                }
                else if (control is TreeView || control is ListView || control is TextBox || control is ScrollableControl)
                    SetWindowTheme(control.Handle, IsDark ? "DarkMode_Explorer" : "Explorer", null);

                if (control is ListView list && list.OwnerDraw)
                    HeadingPainter.Attach(list, this);
                if (control is TreeView)
                {
                    IntPtr tips = SendMessage(control.Handle, GetTreeToolTips, IntPtr.Zero, IntPtr.Zero);
                    if (tips != IntPtr.Zero)
                        SetWindowTheme(tips, IsDark ? "DarkMode_Explorer" : "Explorer", null);
                }
            }
            catch (DllNotFoundException) { }        // Older versions of Windows just keep
            catch (EntryPointNotFoundException) { } // their normal title bar and scroll bars.
        }

        private void HandleCreated(object sender, EventArgs e)
        {
            ApplyToWindows((Control)sender);
        }

        /// <summary>Colours the small pop-up hints.</summary>
        public void Apply(ToolTip toolTip)
        {
            toolTip.BackColor = Surface;
            toolTip.ForeColor = Text;
            toolTip.OwnerDraw = true;
            toolTip.Draw -= DrawToolTip;
            toolTip.Draw += DrawToolTip;
        }

        private static void DrawToolTip(object sender, DrawToolTipEventArgs e)
        {
            e.DrawBackground();
            using (var border = new Pen(Current.Border))
                e.Graphics.DrawRectangle(border, 0, 0, e.Bounds.Width - 1, e.Bounds.Height - 1);
            e.DrawText(TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter | TextFormatFlags.NoPrefix);
        }

        private const int GetTreeToolTips = 0x1119; // TVM_GETTOOLTIPS

        [DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "SendMessageW")]
        private static extern IntPtr SendMessage(IntPtr window, int message, IntPtr wParam, IntPtr lParam);

        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr window, int attribute, ref int value, int size);

        [DllImport("uxtheme.dll", CharSet = CharSet.Unicode)]
        private static extern int SetWindowTheme(IntPtr window, string application, string idList);

        // ---------------------------------------------------------------- headers

        /// <summary>Finishes off a header panel. In the Scrapyard theme that's a brass edge and a rivet in each corner.</summary>
        public static void DrawHeader(Graphics g, Rectangle bounds)
        {
            Theme theme = Current;
            if (!theme.HasRivets)
                return;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using (var brass = new SolidBrush(theme.Border))
            using (var shine = new SolidBrush(theme.HeaderTitle))
            {
                g.FillRectangle(brass, bounds.Left, bounds.Bottom - 2, bounds.Width, 2);
                foreach (int x in new[] { bounds.Left + 3, bounds.Right - 9 })
                {
                    foreach (int y in new[] { bounds.Top + 3, bounds.Bottom - 11 })
                    {
                        g.FillEllipse(brass, x, y, 6, 6);
                        g.FillEllipse(shine, x + 1, y + 1, 2.5f, 2.5f);
                    }
                }
            }
        }

        /// <summary>The strip behind the launch buttons: steel fading down from the menu bar, with a brass edge.</summary>
        public static void DrawLaunchBar(Graphics g, Rectangle bounds)
        {
            Theme theme = Current;
            if (!theme.HasRivets || bounds.Width <= 0 || bounds.Height <= 0)
                return;
            using (var fade = new System.Drawing.Drawing2D.LinearGradientBrush(bounds, theme.BarColor, theme.Window, 90f))
                g.FillRectangle(fade, bounds);
            using (var line = new Pen(Color.FromArgb(120, theme.Border)))
                g.DrawLine(line, bounds.Left, bounds.Bottom - 1, bounds.Right, bounds.Bottom - 1);
        }

        /// <summary>Riveted plates and a pair of cogs, to break up the big space when nothing is selected.</summary>
        public static void DrawEmptyArea(Graphics g, Rectangle bounds)
        {
            Theme theme = Current;
            if (!theme.HasRivets || bounds.Width < 200 || bounds.Height < 200)
                return;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            float size = Math.Min(bounds.Width, bounds.Height);
            float seamX = bounds.Left + bounds.Width * 0.3f;
            float seamY = bounds.Top + bounds.Height * 0.24f;
            using (var seam = new Pen(theme.Plate, 2))
            using (var rivet = new SolidBrush(theme.Plate))
            {
                g.DrawLine(seam, bounds.Left, seamY, bounds.Right, seamY);
                g.DrawLine(seam, seamX, bounds.Top, seamX, seamY);
                for (float x = bounds.Left + 16; x < bounds.Right; x += 44)
                {
                    g.FillEllipse(rivet, x, seamY - 14, 6, 6);
                    g.FillEllipse(rivet, x, seamY + 9, 6, 6);
                }
            }
            DrawCog(g, bounds.Right - size * 0.2f, bounds.Bottom - size * 0.17f, size * 0.27f, 14, 0, theme.Plate, theme.Window);
            DrawCog(g, bounds.Right - size * 0.57f, bounds.Bottom - size * 0.05f, size * 0.14f, 9, 12, theme.Plate, theme.Window);
        }

        internal static void DrawCog(Graphics g, float x, float y, float radius, int teeth, float turn, Color color, Color hole)
        {
            using (var metal = new SolidBrush(color))
            using (var gap = new SolidBrush(hole))
            {
                System.Drawing.Drawing2D.GraphicsState state = g.Save();
                g.TranslateTransform(x, y);
                g.RotateTransform(turn);
                float tooth = radius * 0.17f;
                for (int i = 0; i < teeth; i++)
                {
                    float half = (float)(Math.PI * radius / teeth * 0.52);
                    g.FillPolygon(metal, new[]
                    {
                        new PointF(-half, -radius + 2), new PointF(-half * 0.65f, -radius - tooth),
                        new PointF(half * 0.65f, -radius - tooth), new PointF(half, -radius + 2)
                    });
                    g.RotateTransform(360f / teeth);
                }
                g.FillEllipse(metal, -radius, -radius, radius * 2, radius * 2);
                float inner = radius * 0.74f;
                g.FillEllipse(gap, -inner, -inner, inner * 2, inner * 2);
                for (int i = 0; i < 5; i++)
                {
                    g.FillRectangle(metal, -radius * 0.07f, 0, radius * 0.14f, inner + 1);
                    g.RotateTransform(72);
                }
                float hub = radius * 0.27f;
                g.FillEllipse(metal, -hub, -hub, hub * 2, hub * 2);
                g.FillEllipse(gap, -hub * 0.45f, -hub * 0.45f, hub * 0.9f, hub * 0.9f);
                g.Restore(state);
            }
        }

        // ---------------------------------------------------------------- lists

        /// <summary>Draws a list's column headings, which otherwise stay light in the dark theme. HeadingPainter gets there first on Windows.</summary>
        public void DrawHeading(DrawListViewColumnHeaderEventArgs e)
        {
            DrawHeading(e.Graphics, e.Bounds, e.Header, e.Font);
        }

        /// <param name="column">Null for the empty part after the last one. If its Tag is a SortOrder, it gets a small arrow.</param>
        internal void DrawHeading(Graphics g, Rectangle bounds, ColumnHeader column, Font font)
        {
            using (var back = new SolidBrush(ListHeading.IsEmpty ? ButtonBack : ListHeading))
                g.FillRectangle(back, bounds);
            using (var line = new Pen(Border))
                g.DrawLine(line, bounds.Left, bounds.Bottom - 1, bounds.Right, bounds.Bottom - 1);
            if (column == null)
                return;
            TextFormatFlags side = column.TextAlign == HorizontalAlignment.Right ? TextFormatFlags.Right : TextFormatFlags.Left;
            Rectangle words = Rectangle.Inflate(bounds, -4, 0);
            if (column.Tag is SortOrder order && order != SortOrder.None)
            {
                const int half = 4, height = 5;
                words.Width -= half * 2 + 6;
                int x = Math.Min(words.Right, words.Left + TextRenderer.MeasureText(g, column.Text, font).Width) + half + 1, y = bounds.Top + (bounds.Height - height) / 2;
                int tip = order == SortOrder.Ascending ? y : y + height, wide = order == SortOrder.Ascending ? y + height : y;
                using (var arrow = new SolidBrush(Link))
                    g.FillPolygon(arrow, new[] { new Point(x, tip), new Point(x + half, wide), new Point(x - half, wide) });
            }
            TextRenderer.DrawText(g, column.Text, font, words, Text,
                side | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }

        /// <summary>Draws one cell, so that a selected row stays readable even when the list isn't in use.</summary>
        /// <param name="tint">Behind the text, if it isn't the usual colour.</param>
        public void DrawCell(DrawListViewSubItemEventArgs e, Color? tint = null)
        {
            bool selected = e.Item.Selected;
            using (var back = new SolidBrush(selected ? Selection : tint ?? Surface))
                e.Graphics.FillRectangle(back, e.Bounds);
            TextFormatFlags side = e.Header.TextAlign == HorizontalAlignment.Right ? TextFormatFlags.Right : TextFormatFlags.Left;
            TextRenderer.DrawText(e.Graphics, e.SubItem.Text, e.Item.ListView.Font, Rectangle.Inflate(e.Bounds, -4, 0),
                selected ? SelectionText : e.Item.ForeColor,
                side | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        }

        private sealed class MenuRenderer : ToolStripProfessionalRenderer
        {
            private readonly Theme _theme;

            public MenuRenderer(Theme theme) : base(new MenuColors(theme))
            {
                _theme = theme;
                RoundedEdges = false;
            }

            protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
            {
                if (!IsLit(e.Item))
                    return;
                using (var back = new SolidBrush(IsOpen(e.Item) ? _theme.Surface : _theme.Hover))
                    e.Graphics.FillRectangle(back, new Rectangle(Point.Empty, e.Item.Size));
            }

            protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
            {
                // On the menu bar itself, which can have its own text colour. An open or lit item has the menus' colours.
                if (e.Item.Enabled && !e.Item.IsOnDropDown && !IsLit(e.Item))
                    e.TextColor = _theme.BarTextColor;
                base.OnRenderItemText(e);
            }

            private static bool IsOpen(ToolStripItem item)
            {
                return item is ToolStripMenuItem menu && !item.IsOnDropDown && menu.DropDown.Visible;
            }

            private static bool IsLit(ToolStripItem item)
            {
                return item is ToolStripMenuItem && item.Enabled && (item.Selected || item.Pressed || IsOpen(item));
            }

            protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
            {
                // The status bar's own border is a white line, whatever the colours.
                if (!(e.ToolStrip is StatusStrip))
                    base.OnRenderToolStripBorder(e);
            }
        }

        private sealed class MenuColors : ProfessionalColorTable
        {
            private readonly Theme _theme;

            public MenuColors(Theme theme)
            {
                _theme = theme;
                UseSystemColors = false;
            }

            public override Color MenuStripGradientBegin { get { return _theme.BarColor; } }
            public override Color MenuStripGradientEnd { get { return _theme.BarColor; } }
            public override Color StatusStripGradientBegin { get { return _theme.BarColor; } }
            public override Color StatusStripGradientEnd { get { return _theme.BarColor; } }
            public override Color ToolStripBorder { get { return _theme.BarColor; } }
            public override Color ToolStripDropDownBackground { get { return _theme.Surface; } }
            public override Color ImageMarginGradientBegin { get { return _theme.Surface; } }
            public override Color ImageMarginGradientMiddle { get { return _theme.Surface; } }
            public override Color ImageMarginGradientEnd { get { return _theme.Surface; } }
            public override Color MenuBorder { get { return _theme.Border; } }
            public override Color MenuItemBorder { get { return _theme.Border; } }
            public override Color MenuItemSelected { get { return _theme.Hover; } }
            public override Color MenuItemSelectedGradientBegin { get { return _theme.Hover; } }
            public override Color MenuItemSelectedGradientEnd { get { return _theme.Hover; } }
            public override Color MenuItemPressedGradientBegin { get { return _theme.Surface; } }
            public override Color MenuItemPressedGradientMiddle { get { return _theme.Surface; } }
            public override Color MenuItemPressedGradientEnd { get { return _theme.Surface; } }
            public override Color CheckBackground { get { return Tick; } }
            public override Color CheckSelectedBackground { get { return Tick; } }
            public override Color CheckPressedBackground { get { return Tick; } }
            public override Color ButtonSelectedBorder { get { return _theme.Border; } }
            private Color Tick { get { return _theme.IsDark ? _theme.Installed : _theme.Hover; } } // The tick itself is always black.
            public override Color SeparatorDark { get { return _theme.Border; } }
            public override Color SeparatorLight { get { return _theme.Surface; } }
        }
    }
}
