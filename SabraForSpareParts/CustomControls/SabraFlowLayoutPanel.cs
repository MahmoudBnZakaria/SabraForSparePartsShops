using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SabraForSpareParts
{

    public class SabraFlowLayoutPanel : FlowLayoutPanel
    {
        // الحقول (Fields)
        private int borderSize = 0;
        private int borderRadius = 15;
        private Color borderColor = clsTheme.AccentDodger;

        // الخصائص (Properties) اللي هتظهر في الديزاينر
        [Category("Sabra Custom Properties")]
        public int BorderSize
        {
            get { return borderSize; }
            set { borderSize = value; this.Invalidate(); }
        }

        [Category("Sabra Custom Properties")]
        public int BorderRadius
        {
            get { return borderRadius; }
            set { borderRadius = value; this.Invalidate(); }
        }

        [Category("Sabra Custom Properties")]
        public Color BorderColor
        {
            get { return borderColor; }
            set { borderColor = value; this.Invalidate(); }
        }

        // الـ Constructor
        public SabraFlowLayoutPanel()
        {
            this.BorderStyle = BorderStyle.None; // بنلغي البوردر العادي بتاع الويندوز
            this.BackColor = clsTheme.Surface;

            // عشان نمنع الـ Flickering (الرعشة) وقت الرسم
            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.ResizeRedraw, true);
        }

        protected override void OnResize(EventArgs eventargs)
        {
            base.OnResize(eventargs);

            // قبل كده كان بيقص قيمة الانحناء نفسها على ارتفاع اللحظة دي،
            // فبعد أي تصغير الحواف تفضل صغيرة للأبد. دلوقتي القص بيحصل في الرسم بس.
            this.Invalidate();
        }

        /// <summary>نصف قطر الانحناء الفعلي للرسم (من غير ما نغيّر القيمة المحفوظة).</summary>
        private int EffectiveRadius =>
            borderRadius > Height ? Math.Max(0, Height) : borderRadius;

        // --- رسم الشكل الدائري للكونتينر ---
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

        protected override void OnPaint(PaintEventArgs e)
        {
            // OnPaint ممنوع يرمي استثناء: لو الرسم المخصص فشل نسيب الرسم الافتراضي.
            try { PaintCore(e); }
            catch (Exception) { }
        }

        private void PaintCore(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle rectSurface = this.ClientRectangle;
            Rectangle rectBorder = Rectangle.Inflate(rectSurface, -borderSize, -borderSize);
            int smoothSize = 2;
            if (borderSize > 0)
                smoothSize = borderSize;

            int radius = EffectiveRadius;

            if (radius > 2)
            {
                using (GraphicsPath pathSurface = GetFigurePath(rectSurface, radius))
                using (GraphicsPath pathBorder = GetFigurePath(rectBorder, radius - borderSize))
                {
                    Color parentColor = this.Parent != null ? this.Parent.BackColor : this.BackColor;

                    using (Pen penSurface = new Pen(parentColor, smoothSize))
                    using (Pen penBorder = new Pen(borderColor, borderSize))
                    {
                        // قص الحواف عشان تكون دائرية — المنطقة القديمة بتتعمل Dispose
                        // بدل ما تتساب معلّقة مع كل رسم.
                        Region previous = this.Region;
                        this.Region = new Region(pathSurface);
                        previous?.Dispose();

                        // رسم الحواف الخارجية
                        e.Graphics.DrawPath(penSurface, pathSurface);
                        if (borderSize >= 1)
                            e.Graphics.DrawPath(penBorder, pathBorder);
                    }
                }
            }
            else
            {
                this.Region = new Region(rectSurface);
                if (borderSize >= 1)
                {
                    using (Pen penBorder = new Pen(borderColor, borderSize))
                    {
                        penBorder.Alignment = PenAlignment.Inset;
                        e.Graphics.DrawRectangle(penBorder, 0, 0, this.Width - 1, this.Height - 1);
                    }
                }
            }
        }
    }

}
