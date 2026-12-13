using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace FarmaDesk.Desktop.UI
{
    public enum ButtonVariant { Primary, Success, Danger, Secondary }
    public enum GridTheme { TealClean, ModernBlue, DarkSlate, EmeraldClean }

    internal static class UiHelper
    {
        // Camino redondeado en coordenadas float (evita el recorte "pixeleado")
        public static GraphicsPath RoundedPath(RectangleF r, float radius)
        {
            var path = new GraphicsPath();
            float d = radius * 2f;
            if (d <= 0.5f)
            {
                path.AddRectangle(r);
                return path;
            }
            d = Math.Min(d, Math.Min(r.Width, r.Height));
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        public static Color ParentColor(Control c)
        {
            var parent = c.Parent;
            while (parent != null)
            {
                if (parent.BackColor != Color.Transparent && parent.BackColor.A > 0)
                    return parent.BackColor;

                parent = parent.Parent;
            }

            return SystemColors.Control;
        }
    }

    // 1. BOTÓN MODERNO (antialiasing, sin Region)
    public class ModernButton : Button
    {
        private ButtonVariant _variant = ButtonVariant.Primary;
        private int _borderRadius = 8;
        private bool _isHovered = false;

        [Category("Apariencia Moderna")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public ButtonVariant Variant
        {
            get => _variant;
            set { _variant = value; ApplyColors(); Invalidate(); }
        }

        public int BorderRadius
        {
            get => _borderRadius;
            set { _borderRadius = Math.Max(0, value); Invalidate(); }
        }

        protected override bool ShowFocusCues => false;

        public ModernButton()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw, true);

            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            FlatAppearance.MouseOverBackColor = Color.Transparent;
            FlatAppearance.MouseDownBackColor = Color.Transparent;
            UseVisualStyleBackColor = false;
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            Cursor = Cursors.Hand;
            Size = new Size(104, 34);
            ApplyColors();
        }

        private void ApplyColors()
        {
            switch (_variant)
            {
                case ButtonVariant.Primary:
                    BackColor = Color.FromArgb(20, 184, 166);
                    ForeColor = Color.White;
                    break;
                case ButtonVariant.Success:
                    BackColor = Color.FromArgb(16, 185, 129);
                    ForeColor = Color.White;
                    break;
                case ButtonVariant.Danger:
                    BackColor = Color.FromArgb(239, 68, 68);
                    ForeColor = Color.White;
                    break;
                case ButtonVariant.Secondary:
                    BackColor = Color.FromArgb(226, 232, 240);
                    ForeColor = Color.FromArgb(30, 41, 59);
                    break;
            }

            FlatAppearance.BorderSize = 0;
            FlatAppearance.BorderColor = BackColor;
        }

        protected override void OnMouseEnter(EventArgs e) { _isHovered = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _isHovered = false; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnPaint(PaintEventArgs pevent)
        {
            var g = pevent.Graphics;

            // 1) Pintar el fondo del padre para que las esquinas se mezclen bien
            g.Clear(UiHelper.ParentColor(this));

            // 2) Dibujar la forma redondeada con antialiasing
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;

            var rect = new RectangleF(0.5f, 0.5f, Width - 2f, Height - 2f);
            Color fill = _isHovered ? ControlPaint.Dark(BackColor, 0.08f) : BackColor;

            using (var path = UiHelper.RoundedPath(rect, _borderRadius))
            using (var brush = new SolidBrush(fill))
            {
                g.FillPath(brush, path);
            }

            // 3) Texto
            TextRenderer.DrawText(g, Text, Font, ClientRectangle, ForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
        }
    }

    // 2. LABEL MODERNO
    public class ModernLabel : Label
    {
        private bool _isTitle = false;

        [Category("Apariencia Moderna")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public bool IsTitle
        {
            get => _isTitle;
            set
            {
                _isTitle = value;
                Font = _isTitle
                    ? new Font("Segoe UI", 12F, FontStyle.Bold)
                    : new Font("Segoe UI", 9.5F, FontStyle.Regular);
                ForeColor = _isTitle
                    ? Color.FromArgb(15, 23, 42)
                    : Color.FromArgb(71, 85, 105);
            }
        }

        public ModernLabel()
        {
            AutoSize = true;
            IsTitle = false;
        }
    }

    // 3. TEXTBOX MODERNO (borde redondeado suave + placeholder nativo)
    public class ModernTextBox : Panel
    {
        private readonly TextBox _inner = new TextBox();
        private readonly Color _borderColor = Color.FromArgb(178, 192, 208);
        private readonly Color _focusColor = Color.FromArgb(20, 184, 166);
        private bool _focused = false;
        private string _placeholder = "";
        private int _borderRadius = 7;

        [Category("Comportamiento")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public bool Multiline
        {
            get => _inner.Multiline;
            set
            {
                _inner.Multiline = value;
                if (value) Padding = new Padding(10, 6, 10, 6);
            }
        }

        [Category("Comportamiento")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public char PasswordChar { get => _inner.PasswordChar; set => _inner.PasswordChar = value; }

        [Category("Comportamiento")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public bool UseSystemPasswordChar { get => _inner.UseSystemPasswordChar; set => _inner.UseSystemPasswordChar = value; }

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, int wParam, [MarshalAs(UnmanagedType.LPWStr)] string lParam);

        [Category("Apariencia Moderna")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public string Placeholder
        {
            get => _placeholder;
            set
            {
                _placeholder = value ?? "";
                if (_inner.IsHandleCreated)
                    SendMessage(_inner.Handle, 0x1501, 1, _placeholder);
            }
        }

        [Category("Apariencia Moderna")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public int BorderRadius
        {
            get => _borderRadius;
            set { _borderRadius = Math.Max(0, value); Invalidate(); }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public override string Text
        {
            get => _inner.Text;
            set => _inner.Text = value ?? string.Empty;
        }

        public ModernTextBox()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);

            BackColor = Color.White;
            Padding = new Padding(10, 5, 10, 5);
            MinimumSize = new Size(0, 32);
            Size = new Size(180, 32);

            _inner.BorderStyle = BorderStyle.None;
            _inner.Dock = DockStyle.Fill;
            _inner.Font = new Font("Segoe UI", 9.5F);
            _inner.BackColor = Color.White;
            _inner.ForeColor = Color.FromArgb(30, 41, 59);
            _inner.HandleCreated += (s, e) =>
            {
                if (!string.IsNullOrEmpty(_placeholder))
                    SendMessage(_inner.Handle, 0x1501, 1, _placeholder);
            };
            _inner.Enter += (s, e) => { _focused = true; Invalidate(); };
            _inner.Leave += (s, e) => { _focused = false; Invalidate(); };
            _inner.TextChanged += (s, e) => OnTextChanged(e);

            // Clic en el borde/padding también enfoca el texto
            Click += (s, e) => _inner.Focus();

            Controls.Add(_inner);
        }

        public void Clear() => _inner.Clear();

        public new bool Focus() => _inner.Focus();

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(UiHelper.ParentColor(this));
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;

            float penWidth = _focused ? 1.6f : 1f;
            var rect = new RectangleF(0.75f, 0.75f, Width - 1.5f, Height - 1.5f);

            using (var path = UiHelper.RoundedPath(rect, _borderRadius))
            using (var fill = new SolidBrush(Color.White))
            using (var pen = new Pen(_focused ? _focusColor : _borderColor, penWidth))
            {
                g.FillPath(fill, path);
                g.DrawPath(pen, path);
            }
        }

    }

    // 4. COMBOBOX LIMPIO
    public class ModernComboBox : ComboBox
    {
        public ModernComboBox()
        {
            FlatStyle = FlatStyle.Flat;
            DropDownStyle = ComboBoxStyle.DropDownList;
            Font = new Font("Segoe UI", 9.5F);
            BackColor = Color.White;
            ForeColor = Color.FromArgb(30, 41, 59);
        }
    }

    // 5. TARJETA / GROUPBOX MODERNO
    public class ModernGroupBox : Panel
    {
        private int _borderRadius = 10;

        [Category("Apariencia Moderna")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public int BorderRadius
        {
            get => _borderRadius;
            set { _borderRadius = Math.Max(0, value); Invalidate(); }
        }

        public ModernGroupBox()
        {
            SetStyle(ControlStyles.UserPaint |
                     ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw, true);
            BackColor = Color.White;
            Padding = new Padding(12);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.Clear(UiHelper.ParentColor(this));

            var rect = new RectangleF(0.5f, 0.5f, Width - 1f, Height - 1f);
            using var path = UiHelper.RoundedPath(rect, _borderRadius);
            using var fill = new SolidBrush(Color.White);
            using var pen = new Pen(Color.FromArgb(226, 232, 240), 1f);
            g.FillPath(fill, path);
            g.DrawPath(pen, path);
        }
    }

    internal sealed class ModernMenuColorTable : ProfessionalColorTable
    {
        private static readonly Color BorderColor = Color.FromArgb(226, 232, 240);
        private static readonly Color HoverColor = Color.FromArgb(241, 245, 249);

        public override Color MenuBorder => BorderColor;
        public override Color MenuItemBorder => Color.Transparent;
        public override Color MenuItemSelected => HoverColor;
        public override Color MenuItemSelectedGradientBegin => HoverColor;
        public override Color MenuItemSelectedGradientEnd => HoverColor;
        public override Color ToolStripBorder => BorderColor;
        public override Color ToolStripDropDownBackground => Color.White;
    }

    public sealed class ModernMenuRenderer : ToolStripProfessionalRenderer
    {
        private static readonly Color HoverBackColor = Color.FromArgb(241, 245, 249);
        private static readonly Color HoverBorderColor = Color.FromArgb(226, 232, 240);

        public ModernMenuRenderer()
            : base(new ModernMenuColorTable())
        {
        }

        protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
        {
            if (!e.Item.Selected)
                return;

            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var rect = e.Item.Bounds;
            rect.Inflate(-2, -2);
            using var path = UiHelper.RoundedPath(rect, 7);
            using var fill = new SolidBrush(HoverBackColor);
            using var pen = new Pen(HoverBorderColor, 1f);
            g.FillPath(fill, path);
            g.DrawPath(pen, path);
        }
    }

    // 6. DATAGRIDVIEW MODERNO (respeta columnas de íconos, botones y eventos)
    public class ModernDataGridView : DataGridView
    {
        private GridTheme _theme = GridTheme.TealClean;

        [Category("Apariencia Moderna")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public GridTheme Theme
        {
            get => _theme;
            set { _theme = value; ApplyTheme(); }
        }

        public ModernDataGridView()
        {
            DoubleBuffered = true;
            AllowUserToAddRows = false;
            AllowUserToDeleteRows = false;
            AllowUserToResizeRows = false;
            ReadOnly = false;
            MultiSelect = false;
            RowHeadersVisible = false;
            BorderStyle = BorderStyle.None;
            CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            EnableHeadersVisualStyles = false;
            ColumnHeadersHeight = 34;
            RowTemplate.Height = 32;
            ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            DefaultCellStyle.Font = new Font("Segoe UI", 9F);

            ApplyTheme();
        }

        protected override void OnColumnAdded(DataGridViewColumnEventArgs e)
        {
            base.OnColumnAdded(e);

            if (e.Column is DataGridViewImageColumn imgCol)
            {
                imgCol.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                if (imgCol.Width > 60) imgCol.Width = 42;
                imgCol.ImageLayout = DataGridViewImageCellLayout.Zoom;
                imgCol.DefaultCellStyle.Padding = new Padding(4);
                imgCol.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                imgCol.ReadOnly = true;
            }
            else if (e.Column is DataGridViewButtonColumn btnCol)
            {
                btnCol.FlatStyle = FlatStyle.Flat;
                btnCol.UseColumnTextForButtonValue = true;
                btnCol.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                if (btnCol.Width < 70) btnCol.Width = 80;
                btnCol.DefaultCellStyle.BackColor = Color.FromArgb(20, 184, 166);
                btnCol.DefaultCellStyle.ForeColor = Color.White;
                btnCol.DefaultCellStyle.SelectionBackColor = Color.FromArgb(13, 148, 136);
                btnCol.DefaultCellStyle.SelectionForeColor = Color.White;
                btnCol.DefaultCellStyle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            }
            else
            {
                e.Column.ReadOnly = true;
            }
        }

        protected override void OnCellMouseEnter(DataGridViewCellEventArgs e)
        {
            base.OnCellMouseEnter(e);
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0 &&
               (Columns[e.ColumnIndex] is DataGridViewButtonColumn || Columns[e.ColumnIndex] is DataGridViewImageColumn))
            {
                Cursor = Cursors.Hand;
            }
        }

        protected override void OnCellMouseLeave(DataGridViewCellEventArgs e)
        {
            base.OnCellMouseLeave(e);
            Cursor = Cursors.Default;
        }

        public void ApplyTheme()
        {
            switch (_theme)
            {
                case GridTheme.TealClean:
                    SetColors(Color.FromArgb(15, 118, 110), Color.White, Color.White, Color.FromArgb(240, 253, 250), Color.FromArgb(40, 40, 40), Color.FromArgb(204, 251, 241), Color.FromArgb(19, 78, 74), Color.FromArgb(226, 232, 240));
                    break;
                case GridTheme.ModernBlue:
                    SetColors(Color.FromArgb(30, 64, 175), Color.White, Color.White, Color.FromArgb(243, 246, 252), Color.FromArgb(50, 50, 50), Color.FromArgb(219, 234, 254), Color.FromArgb(30, 58, 138), Color.FromArgb(226, 232, 240));
                    break;
                case GridTheme.DarkSlate:
                    SetColors(Color.FromArgb(30, 41, 59), Color.FromArgb(248, 250, 252), Color.FromArgb(51, 65, 85), Color.FromArgb(42, 54, 71), Color.FromArgb(241, 245, 249), Color.FromArgb(14, 165, 233), Color.White, Color.FromArgb(71, 85, 105));
                    break;
                case GridTheme.EmeraldClean:
                    SetColors(Color.FromArgb(6, 95, 70), Color.White, Color.White, Color.FromArgb(236, 253, 245), Color.FromArgb(40, 40, 40), Color.FromArgb(167, 243, 208), Color.FromArgb(6, 78, 59), Color.FromArgb(209, 250, 229));
                    break;
            }
        }

        private void SetColors(Color hBg, Color hFg, Color rBg, Color altBg, Color rFg, Color sBg, Color sFg, Color line)
        {
            BackgroundColor = rBg;
            GridColor = line;
            ColumnHeadersDefaultCellStyle.BackColor = hBg;
            ColumnHeadersDefaultCellStyle.ForeColor = hFg;
            ColumnHeadersDefaultCellStyle.SelectionBackColor = hBg;
            DefaultCellStyle.BackColor = rBg;
            DefaultCellStyle.ForeColor = rFg;
            DefaultCellStyle.SelectionBackColor = sBg;
            DefaultCellStyle.SelectionForeColor = sFg;
            AlternatingRowsDefaultCellStyle.BackColor = altBg;
            AlternatingRowsDefaultCellStyle.ForeColor = rFg;
        }
    }
}
