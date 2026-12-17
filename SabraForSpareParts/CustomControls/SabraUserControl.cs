using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SabraForSpareParts
{

    public class SabraUserControl : UserControl
    {
        // آخر انحناء/حجم اتبنت ليهم المنطقة، عشان ما نعيدش بناءها في كل رسم.
        private int _appliedRegionRadius = -1;
        private Size _appliedRegionSize = Size.Empty;

        #region Fields

        private int borderRadius = 0;
        private int borderSize = 0;
        private Color borderColor = Color.Transparent;

        #endregion

        #region Properties

        [Category("Sabra Appearance")]
        [DefaultValue(0)]
        public int BorderRadius
        {
            get => borderRadius;
            set
            {
                borderRadius = value;
                Invalidate();
            }
        }

        [Category("Sabra Appearance")]
        [DefaultValue(0)]
        public int BorderSize
        {
            get => borderSize;
            set
            {
                borderSize = value;
                Invalidate();
            }
        }

        [Category("Sabra Appearance")]
        public Color BorderColor
        {
            get => borderColor;
            set
            {
                borderColor = value;
                Invalidate();
            }
        }

        #endregion

        #region Constructor

        public SabraUserControl()
        {
            // أداة تشخيص التخطيط: بتشتغل بس مع SABRA_LAYOUT_DIAG=1 وبتكتب تقرير
            // لكل شاشة (كنترول خارج الحدود أو نص مقصوص).
            clsLayoutDiag.Attach(this);

            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw |
                ControlStyles.SupportsTransparentBackColor,
                true);

            DoubleBuffered = true;

            Font = clsTheme.Font(10F, FontStyle.Regular);

            BackColor = clsTheme.SurfaceSoft;
            ForeColor = clsTheme.TextBodySoft;

            Margin = new Padding(0);
            // التخطيط الداخلي (clsScreenLayout) بيضيف ٢٨ من كل ناحية، فكان الإجمالي ٣٨.
            Padding = new Padding(0);

            //Dock = DockStyle.Fill;

            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout();

            AutoScaleMode = AutoScaleMode.Dpi;

            // السكرول على الشاشة نفسها: لو المحتوى مش داخل، بيتسكرول بدل ما يتزنق.
            AutoScroll = true;

            // كان بيجبر كل شاشة على لوحة سكرول 1502×1000، فكان كل شاشة بتطلع
            // فيها سكرول أفقي ورأسي على أي لابتوب 1366×768 حتى لو المحتوى أصغر.
            // سايبينه فاضي عشان منطقة السكرول تتحدد من حجم الكنترولز الفعلي.
            AutoScrollMinSize = Size.Empty;
            // كان ٩٠٠×٦٠٠ وده اللي كان بيخلي الشاشة تخرج برة الفورم على ٨٠٠×٦٠٠.
            MinimumSize = new Size(760, 560);

            // رجعنا للمقاس التصميمي: لما خليتها Dock=Fill المحتوى المرسوم بإحداثيات
            // مطلقة اتقصّ، لأن الحاوية بقت أضيق من لوحة التصميم.
            Size = new Size(1502, 1045);
        }

        #endregion

        #region دورة حياة الشاشة

        /// <summary>
        /// بتتنادى كل مرة الشاشة ترجع تظهر للمستخدم، والشاشات اللي بتعرض بيانات
        /// بتعيد تحميلها هنا عشان الأرقام ماتفضلش قديمة من أول فتحة.
        /// </summary>
        public virtual void OnScreenActivated()
        {
        }

        /// <summary>
        /// Ctrl+S: الشاشات اللي فيها حفظ بتعمل override وترجع true،
        /// وغيرها بيرجع false فالمفتاح بيتجاهل.
        /// </summary>
        public virtual bool RequestSave() => false;

        /// <summary>طلب تنقل لشاشة تانية من جوه شاشة (زي «مرتجع جديد» ← قائمة الفواتير).</summary>
        public event EventHandler<MenuScreen> NavigationRequested;

        protected void RequestNavigation(MenuScreen screen)
        {
            NavigationRequested?.Invoke(this, screen);
        }

        #endregion


        #region RTL

        private void RightToLeftLayout()
        {
            RightToLeft = RightToLeft.Yes;
        }

        #endregion

        #region Painting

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

            if (borderRadius <= 0)
                return;

            Rectangle rect = ClientRectangle;
            rect.Width--;
            rect.Height--;

            using GraphicsPath path = GetPath(rect, borderRadius);

            // بناء المنطقة في كل رسم كان بيسيب Region قديمة معلّقة؛
            // بنقارن الأول وبنستبدل مع Dispose.
            if (_appliedRegionRadius != borderRadius || _appliedRegionSize != ClientSize)
            {
                Region previous = Region;
                Region = new Region(path);
                previous?.Dispose();

                _appliedRegionRadius = borderRadius;
                _appliedRegionSize = ClientSize;
            }

            if (borderSize > 0)
            {
                using Pen pen = new(borderColor, borderSize);

                pen.Alignment = PenAlignment.Inset;

                e.Graphics.DrawPath(pen, path);
            }
        }

        private GraphicsPath GetPath(Rectangle rect, float radius)
        {
            GraphicsPath path = new();
            if (rect.Width < 2 || rect.Height < 2)
            {
                path.AddRectangle(new Rectangle(rect.X, rect.Y, Math.Max(1, rect.Width), Math.Max(1, rect.Height)));
                return path;
            }
            radius = Math.Max(1, Math.Min(radius, Math.Min(rect.Width, rect.Height) / 2));


            float curve = radius * 2;

            path.StartFigure();

            path.AddArc(rect.X, rect.Y, curve, curve, 180, 90);
            path.AddArc(rect.Right - curve, rect.Y, curve, curve, 270, 90);
            path.AddArc(rect.Right - curve, rect.Bottom - curve, curve, curve, 0, 90);
            path.AddArc(rect.X, rect.Bottom - curve, curve, curve, 90, 90);

            path.CloseFigure();

            return path;
        }

        #endregion

        #region Resize

        private bool _layoutLogged;

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            Invalidate();

            if (!_layoutLogged && Visible && ClientSize.Width > 0)
                LogLayoutExtents();
        }

        /// <summary>
        /// بيسجل في اللوج أكبر امتداد للكنترولز اللي بإحداثيات ثابتة (مش Dock)
        /// مقابل مساحة الشاشة الفعلية. كده أي شاشة فيها كنترول خارج الحد تبان
        /// بأرقام من جهاز المستخدم بدل تخمين.
        /// </summary>
        private void LogLayoutExtents()
        {
            _layoutLogged = true;

            try
            {
                int maxRight = 0;
                int maxBottom = 0;
                string widest = string.Empty;
                string lowest = string.Empty;

                foreach (Control child in Controls)
                {
                    if (child.Dock != DockStyle.None)
                        continue;

                    if (child.Right > maxRight)
                    {
                        maxRight = child.Right;
                        widest = child.Name;
                    }

                    if (child.Bottom > maxBottom)
                    {
                        maxBottom = child.Bottom;
                        lowest = child.Name;
                    }
                }

                // مش بنسجل قياسات كل شاشة بتفتح — اللوج كان بيتملى سطور تخطيط
                // مالهاش لزمة في الاستخدام العادي. بنكتب تحذير بس لما يكون
                // فعلاً فيه كنترول خارج حدود الشاشة، لأن ده اللي بيتشخص بيه.
                if (maxRight <= ClientSize.Width && maxBottom <= ClientSize.Height)
                    return;

                Sabra.DataLayer.clsLogger.Warning(
                    $"تخطيط {GetType().Name}: مساحة {ClientSize.Width}x{ClientSize.Height} — " +
                    $"أقصى يمين {maxRight} ({widest}) — أقصى أسفل {maxBottom} ({lowest})",
                    "layout");
            }
            catch
            {
                // القياسات معلوماتية بس
            }
        }

        #endregion
    }

}
