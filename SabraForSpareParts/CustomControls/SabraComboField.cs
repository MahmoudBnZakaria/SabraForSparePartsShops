using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SabraForSpareParts
{
    /// <summary>
    /// حقل كومبو بإطار حقيقي.
    ///
    /// السبب: SabraComboBox بيورث ComboBox الأصلي، و ComboBox بيرسم نفسه
    /// (owner paint) فـOnPaint بتاعه مش بيتنادى — يعني أي إطار بنرسمه في
    /// الكلاس مش بيظهر. الحل: الكومبو نفسه بيتحط جوه Panel بيرسم إطار
    /// #E2E8F0 مدوّر، والكومبو جواه من غير حدود.
    ///
    /// الكنترول ده بيلف الـComboBox الموجود (نفس الأوبجكت، مش نسخة) —
    /// فكل الأحداث والبيانات المربوطة بالشاشة بتفضل زي ما هي.
    /// </summary>
    public sealed class SabraComboField : Panel
    {
        /// <summary>الكومبو الأصلي اللي جوه الحقل.</summary>
        public ComboBox Combo { get; }

        public SabraComboField(ComboBox combo)
        {
            if (combo == null)
                throw new ArgumentNullException(nameof(combo));

            Combo = combo;

            BackColor = clsTheme.Surface;
            ForeColor = clsTheme.TextBody;
            Margin = Padding.Empty;
            Padding = new Padding(10, 0, 6, 0);
            RightToLeft = RightToLeft.Yes;
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw,
                true);

            combo.Dock = DockStyle.None;
            combo.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            combo.Margin = Padding.Empty;
            combo.BackColor = clsTheme.Surface;
            combo.ForeColor = clsTheme.TextBody;

            Controls.Add(combo);
        }

        /// <summary>نصف قطر الإطار.</summary>
        public int BorderRadius { get; set; } = 8;

        /// <summary>لون الإطار.</summary>
        public Color BorderColor { get; set; } = clsTheme.BorderField;

        protected override void OnLayout(LayoutEventArgs levent)
        {
            base.OnLayout(levent);

            if (Combo == null || Combo.IsDisposed)
                return;

            int height = Math.Min(
                Combo.PreferredHeight,
                Math.Max(20, ClientSize.Height - 8));

            int width = Math.Max(40, ClientSize.Width - Padding.Horizontal);

            Combo.SetBounds(
                Padding.Left,
                Math.Max(2, (ClientSize.Height - height) / 2),
                width,
                height);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;

            g.SmoothingMode = SmoothingMode.AntiAlias;

            var rect = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);

            using (var path = Rounded(rect, BorderRadius))
            using (var pen = new Pen(BorderColor, 1))
            {
                pen.Alignment = PenAlignment.Inset;

                g.DrawPath(pen, path);
            }
        }

        private static GraphicsPath Rounded(RectangleF rect, int radius)
        {
            var path = new GraphicsPath();

            float d = Math.Max(2, radius * 2);

            if (d > rect.Width)
                d = rect.Width;

            if (d > rect.Height)
                d = rect.Height;

            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();

            return path;
        }

        /// <summary>
        /// بيلف أي كومبو في حقل بإطار. أي كنترول تاني بيرجع زي ما هو.
        /// </summary>
        public static Control Wrap(Control field)
        {
            if (field is ComboBox combo && field is not SabraComboField)
                return new SabraComboField(combo);

            return field;
        }
    }
}
