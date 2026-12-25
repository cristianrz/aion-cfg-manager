using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace AionCfgManager
{
    /// <summary>Colours, fonts and small controls that give every window the same dark look.</summary>
    public static class Theme
    {
        public static readonly Color Back = Color.FromArgb(22, 25, 32), Side = Color.FromArgb(16, 18, 24), Card = Color.FromArgb(32, 36, 46),
            Hover = Color.FromArgb(44, 50, 63), Line = Color.FromArgb(52, 58, 72), Text = Color.FromArgb(236, 239, 244), Dim = Color.FromArgb(154, 163, 178),
            Accent = Color.FromArgb(76, 141, 255), AccentHover = Color.FromArgb(104, 160, 255),
            Good = Color.FromArgb(84, 200, 130), Warn = Color.FromArgb(240, 180, 80), Bad = Color.FromArgb(255, 120, 120);

        public static readonly Font Body = new Font("Segoe UI", 9.5f), Small = new Font("Segoe UI", 8.5f), Strong = new Font("Segoe UI", 10.5f, FontStyle.Bold),
            Value = new Font("Segoe UI", 13f, FontStyle.Bold), Title = new Font("Segoe UI", 21f, FontStyle.Bold);

        static float scale;

        /// <summary>Converts a size at 96 dpi to the screen's dpi, for things that WinForms does not scale itself.</summary>
        public static int Px(int v)
        {
            if (scale == 0) using (Graphics g = Graphics.FromHwnd(IntPtr.Zero)) scale = g.DpiX / 96f;
            return (int)Math.Round(v * scale);
        }

        public static Padding Pad(int all) { return new Padding(Px(all)); }
        public static Padding Pad(int l, int t, int r, int b) { return new Padding(Px(l), Px(t), Px(r), Px(b)); }

        /// <summary>Sets a window's size and smallest size (at 96 dpi), never larger than the screen's free area.</summary>
        public static void SizeWindow(Form f, int w, int h, int minW, int minH)
        {
            Size free = Screen.PrimaryScreen.WorkingArea.Size;
            f.MinimumSize = new Size(Math.Min(Px(minW), free.Width), Math.Min(Px(minH), free.Height));
            f.ClientSize = new Size(Px(w), Px(h));
            f.Size = new Size(Math.Min(f.Width, free.Width), Math.Min(f.Height, free.Height));
        }

        public static GraphicsPath Round(Rectangle r, int radius)
        {
            int d = radius * 2;
            GraphicsPath p = new GraphicsPath();
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }

        public static void Fill(Graphics g, Rectangle r, int radius, Color c)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath p = Round(r, radius))
            using (SolidBrush b = new SolidBrush(c)) g.FillPath(b, p);
        }

        public static void Input(TextBox t)
        {
            t.BackColor = Card;
            t.ForeColor = Text;
            t.BorderStyle = BorderStyle.FixedSingle;
        }

        public static void List(ListBox l, int rowHeight)
        {
            l.BackColor = Side;
            l.ForeColor = Text;
            l.BorderStyle = BorderStyle.None;
            l.DrawMode = DrawMode.OwnerDrawFixed;
            l.ItemHeight = Px(rowHeight);
            l.DrawItem += delegate(object s, DrawItemEventArgs e)
            {
                if (e.Index < 0) return;
                bool on = (e.State & DrawItemState.Selected) != 0;
                using (SolidBrush b = new SolidBrush(on ? Hover : Side)) e.Graphics.FillRectangle(b, e.Bounds);
                Rectangle r = new Rectangle(e.Bounds.X + Px(14), e.Bounds.Y, e.Bounds.Width - Px(18), e.Bounds.Height);
                TextRenderer.DrawText(e.Graphics, Convert.ToString(l.Items[e.Index]), l.Font, r, on ? Text : Dim, TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
            };
            DarkScroll(l);
        }

        public static void Grid(DataGridView g)
        {
            g.EnableHeadersVisualStyles = false;
            g.ScrollBars = ScrollBars.Vertical;
            g.BackgroundColor = Back;
            g.GridColor = Card;
            g.BorderStyle = BorderStyle.None;
            g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            g.ColumnHeadersHeight = Px(32);
            g.RowTemplate.Height = Px(30);
            g.DefaultCellStyle.BackColor = Back;
            g.DefaultCellStyle.ForeColor = Text;
            g.DefaultCellStyle.SelectionBackColor = Hover;
            g.DefaultCellStyle.SelectionForeColor = Text;
            g.DefaultCellStyle.Padding = Theme.Pad(6, 0, 6, 0);
            g.ColumnHeadersDefaultCellStyle.BackColor = g.ColumnHeadersDefaultCellStyle.SelectionBackColor = Card;
            g.ColumnHeadersDefaultCellStyle.ForeColor = g.ColumnHeadersDefaultCellStyle.SelectionForeColor = Dim;
            g.ColumnHeadersDefaultCellStyle.Padding = Theme.Pad(6, 0, 6, 0);
            foreach (Control c in g.Controls) DarkScroll(c);
        }

        // ---- Windows' own dark title bar and scroll bars. Older versions of Windows ignore or lack these calls. ----

        [DllImport("dwmapi.dll")]
        static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int value, int size);
        [DllImport("uxtheme.dll", CharSet = CharSet.Unicode)]
        static extern int SetWindowTheme(IntPtr hwnd, string app, string ids);

        static void OnHandle(Control c, Action<IntPtr> what)
        {
            if (Environment.OSVersion.Platform != PlatformID.Win32NT) return;
            EventHandler run = delegate
            {
                try { what(c.Handle); }
                catch (DllNotFoundException) { }
                catch (EntryPointNotFoundException) { }
            };
            if (c.IsHandleCreated) run(c, EventArgs.Empty);
            c.HandleCreated += run;
        }

        public static void DarkFrame(Form f) { OnHandle(f, delegate(IntPtr h) { int on = 1; DwmSetWindowAttribute(h, 20, ref on, 4); }); }
        public static void DarkScroll(Control c) { OnHandle(c, delegate(IntPtr h) { SetWindowTheme(h, "DarkMode_Explorer", null); }); }
    }

    /// <summary>Rounded flat button that sizes itself to its text.</summary>
    public class FlatButton : Button
    {
        bool over;
        public bool Primary;

        public FlatButton()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Font = Theme.Body;
            AutoSize = true;
            Margin = Theme.Pad(0, 0, 8, 8);
            Cursor = Cursors.Hand;
        }

        public override Size GetPreferredSize(Size proposed)
        {
            Size t = TextRenderer.MeasureText(Text, Font);
            return new Size(t.Width + Theme.Px(Primary ? 44 : 24), t.Height + Theme.Px(Primary ? 20 : 12));
        }

        protected override void OnMouseEnter(EventArgs e) { over = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { over = false; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.Clear(Parent == null ? Theme.Back : Parent.BackColor);
            Rectangle r = new Rectangle(0, 0, Width - 1, Height - 1);
            Color back = !Enabled ? Theme.Card : Primary ? (over ? Theme.AccentHover : Theme.Accent) : over ? Theme.Hover : Theme.Card;
            Theme.Fill(e.Graphics, r, Theme.Px(6), back);
            using (GraphicsPath p = Theme.Round(r, Theme.Px(6)))
            using (Pen pen = new Pen(Focused && ShowFocusCues ? Theme.Text : Primary && Enabled ? back : Theme.Line)) e.Graphics.DrawPath(pen, p);
            Color text = !Enabled ? Color.FromArgb(100, 108, 122) : Primary ? Color.White : Theme.Text;
            TextRenderer.DrawText(e.Graphics, Text, Font, ClientRectangle, text, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
        }
    }

    /// <summary>Rounded box with a small caption and one value.</summary>
    public class Tile : Control
    {
        string value = "";
        Color dot = Color.Empty;
        readonly bool compact;

        public Tile(string caption, bool compact)
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Text = caption;
            this.compact = compact;
            Dock = DockStyle.Fill;
            Margin = Theme.Pad(0, 0, 10, 0);
        }

        /// <summary>The height that shows both lines in full, whatever the screen's scaling.</summary>
        public static int HeightFor(bool compact)
        {
            return Theme.Px(9) + Theme.Small.Height + Theme.Px(3) + (compact ? Theme.Strong : Theme.Value).Height + Theme.Px(10);
        }

        /// <summary>An empty dot colour draws no dot.</summary>
        public void Show(string value, Color dot) { this.value = value; this.dot = dot; Invalidate(); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Parent.BackColor);
            Theme.Fill(g, new Rectangle(0, 0, Width - 1, Height - 1), Theme.Px(8), Theme.Card);
            int x = Theme.Px(14), top = Theme.Px(9), captionH = Theme.Small.Height, valueTop = top + captionH + Theme.Px(3), valueH = (compact ? Theme.Strong : Theme.Value).Height;
            const TextFormatFlags F = TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding;
            TextRenderer.DrawText(g, Text, Theme.Small, new Rectangle(x, top, Width - 2 * x, captionH), Theme.Dim, F | TextFormatFlags.VerticalCenter);
            int left = x;
            if (dot != Color.Empty)
            {
                int d = Theme.Px(9);
                using (SolidBrush b = new SolidBrush(dot)) g.FillEllipse(b, x, valueTop + (valueH - d) / 2, d, d);
                left += d + Theme.Px(8);
            }
            TextRenderer.DrawText(g, value, compact ? Theme.Strong : Theme.Value, new Rectangle(left, valueTop, Width - left - x, valueH), Theme.Text, F | TextFormatFlags.VerticalCenter);
        }
    }
}
