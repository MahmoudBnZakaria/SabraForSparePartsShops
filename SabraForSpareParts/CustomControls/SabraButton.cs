using FontAwesome.Sharp;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SabraForSpareParts
{
    public class SabraButton : IconButton
    {
        private int borderSize = 0;
        private int borderRadius = 20;
        private Color borderColor = clsTheme.AccentDodger;
        private Color hoverColor = clsTheme.AccentSoft;
        private Color normalColor = clsTheme.AccentRoyal;

        [Category("Custom Properties")]
        public int BorderSize
        {
            get { return borderSize; }
            set { borderSize = value; this.Invalidate(); }
        }

        [Category("Custom Properties")]
        public int BorderRadius
        {
            get { return borderRadius; }
            set { borderRadius = value; this.Invalidate(); }
        }

        [Category("Custom Properties")]
        public Color BorderColor
        {
            get { return borderColor; }
            set { borderColor = value; this.Invalidate(); }
        }

        [Category("Custom Properties")]
        public Color HoverColor
        {
            get { return hoverColor; }
            set { hoverColor = value; }
        }

        [Category("Custom Properties")]
        public Color NormalColor
        {
            get { return normalColor; }
            set
            {
                normalColor = value;
                this.BackColor = normalColor;
                this.Invalidate();
            }
        }

        public SabraButton()
        {
            this.FlatStyle = FlatStyle.Flat;
            this.FlatAppearance.BorderSize = 0;
            this.Size = new Size(150, 40);
            this.BackColor = normalColor;
            this.ForeColor = clsTheme.Surface;
            this.Font = new Font("Cairo", 10F, FontStyle.Bold, GraphicsUnit.Point);
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            this.BackColor = hoverColor;
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            this.BackColor = normalColor;
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (borderRadius > this.Height)
                borderRadius = this.Height;
            this.Invalidate();
        }

        // --- رسم الشكل الدائري للزرار ---
        private GraphicsPath GetFigurePath(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            if (rect.Width < 2 || rect.Height < 2)
            {
                path.AddRectangle(new Rectangle(rect.X, rect.Y, Math.Max(1, rect.Width), Math.Max(1, rect.Height)));
                return path;
            }
            radius = Math.Max(1, Math.Min(radius, Math.Min(rect.Width, rect.Height) / 2));

            float curveSize = radius * 2F;

            path.StartFigure();
            path.AddArc(rect.X, rect.Y, curveSize, curveSize, 180, 90);
            path.AddArc(rect.Right - curveSize, rect.Y, curveSize, curveSize, 270, 90);
            path.AddArc(rect.Right - curveSize, rect.Bottom - curveSize, curveSize, curveSize, 0, 90);
            path.AddArc(rect.X, rect.Bottom - curveSize, curveSize, curveSize, 90, 90);
            path.CloseFigure();
            return path;
        }

        // مسار الحواف بيتحسب مرة لكل (مقاس + نصف قطر). الكاش ملكنا: ممنوع Dispose له
        // وهو لسه مستخدم، وبنبني الجديد الأول وبعدين نتخلص من القديم.
        private GraphicsPath _cachedPath;
        private Size _cachedPathSize;
        private int _cachedPathRadius;

        private GraphicsPath GetCachedPath(Rectangle rect, int radius)
        {
            if (_cachedPath != null &&
                _cachedPathSize == rect.Size &&
                _cachedPathRadius == radius)
                return _cachedPath;

            GraphicsPath fresh = GetFigurePath(rect, radius);
            if (fresh.PointCount == 0)
            {
                fresh.Dispose();
                return null;
            }

            GraphicsPath old = _cachedPath;
            _cachedPath = fresh;
            _cachedPathSize = rect.Size;
            _cachedPathRadius = radius;
            old?.Dispose();

            return _cachedPath;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _cachedPath?.Dispose();
                _cachedPath = null;
            }
            base.Dispose(disposing);
        }

        private void PaintFallback(Graphics g)
        {
            try
            {
                using (SolidBrush br = new SolidBrush(this.BackColor))
                    g.FillRectangle(br, this.ClientRectangle);
                TextRenderer.DrawText(g, this.Text, this.Font, this.ClientRectangle, this.ForeColor,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
            }
            catch { }
        }

        protected override void OnPaint(PaintEventArgs pevent)
        {
            // OnPaint ممنوع يرمي استثناء أبداً: أي خطأ -> رسم بسيط.
            try
            {
                base.OnPaint(pevent);

                Rectangle rectSurface = this.ClientRectangle;
                if (this.Width < 2 || this.Height < 2)
                {
                    PaintFallback(pevent.Graphics);
                    return;
                }

                pevent.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                Rectangle rectBorder = Rectangle.Inflate(rectSurface, -borderSize, -borderSize);
                int smoothSize = borderSize > 0 ? borderSize : 2;
                int radius = Math.Min(borderRadius, Math.Min(this.Width, this.Height) / 2);

                if (radius > 2 && rectBorder.Width >= 2 && rectBorder.Height >= 2)
                {
                    GraphicsPath pathSurface = GetCachedPath(rectSurface, radius);
                    if (pathSurface == null)
                    {
                        PaintFallback(pevent.Graphics);
                        return;
                    }

                    using (GraphicsPath pathBorder = GetFigurePath(rectBorder, Math.Max(1, radius - borderSize)))
                    {
                        Color parentColor = this.Parent != null ? this.Parent.BackColor : this.BackColor;

                        using (Pen penSurface = new Pen(parentColor, smoothSize))
                        using (Pen penBorder = new Pen(borderColor, Math.Max(1, borderSize)))
                        {
                            Region previous = this.Region;
                            this.Region = new Region(pathSurface);
                            previous?.Dispose();

                            pevent.Graphics.DrawPath(penSurface, pathSurface);
                            if (borderSize >= 1)
                                pevent.Graphics.DrawPath(penBorder, pathBorder);
                        }
                    }
                }
                else
                {
                    Region previous = this.Region;
                    this.Region = new Region(rectSurface);
                    previous?.Dispose();
                    if (borderSize >= 1)
                    {
                        using (Pen penBorder = new Pen(borderColor, borderSize))
                        {
                            penBorder.Alignment = PenAlignment.Inset;
                            pevent.Graphics.DrawRectangle(penBorder, 0, 0, this.Width - 1, this.Height - 1);
                        }
                    }
                }

                if (Focused && ShowFocusCues)
                {
                    Rectangle focusRect = Rectangle.Inflate(rectSurface, -4, -4);
                    if (focusRect.Width > 0 && focusRect.Height > 0)
                        ControlPaint.DrawFocusRectangle(pevent.Graphics, focusRect, ForeColor, BackColor);
                }
            }
            catch (Exception)
            {
                PaintFallback(pevent.Graphics);
            }
        }
    }




    // ملحوظة: افترضت الـ namespace دا (SabraForSpareParts.Controls) لأنه مش موجود في اللي بعتهولي.
    // لو الكلاس عندك في namespace تاني، غيّره هنا بس.

    public enum SabraButtonKind
    {
        Default,
        Primary,
        Success,
        Danger,
        Warning,
    }

    /// <summary>
    /// عمود زرار بيدعم "نوع" (لون) جاهز — Primary لزرار التعديل، Danger لزرار الحذف، إلخ،
    /// بدل ما تكون كل الأزرار في الجدول بنفس اللون زي القديم.
    /// </summary>
    public class SabraButtonColumn : DataGridViewButtonColumn
    {
        public SabraButtonKind Kind { get; set; } = SabraButtonKind.Default;

        /// <summary>حرف أو رمز صغير يتحط قبل نص الزرار، اختياري (مثلاً "✎" أو "×")</summary>
        public string Icon { get; set; }

        public SabraButtonColumn()
        {
            UseColumnTextForButtonValue = true;
        }
    }


}
