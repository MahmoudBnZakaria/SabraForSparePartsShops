using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SabraForSpareParts
{


    public class SabraNumericUpDown : NumericUpDown
    {
        #region Fields

        private Color _borderColor = clsTheme.BorderLight;
        private Color _borderFocusColor = clsTheme.AccentSky;
        private bool _isFocused = false;

        #endregion

        #region Properties

        [Category("Sabra Properties")]
        public Color BorderColor
        {
            get => _borderColor;
            set { _borderColor = value; Invalidate(); }
        }

        [Category("Sabra Properties")]
        public Color BorderFocusColor
        {
            get => _borderFocusColor;
            set { _borderFocusColor = value; Invalidate(); }
        }

        #endregion

        #region Constructor

        public SabraNumericUpDown()
        {
            // خط الثيم بدل Segoe UI ثابت، عشان الأرقام تبقى بنفس خط باقي الحقول العربية.
            this.Font = clsTheme.Font(10.5F, FontStyle.Regular);
            this.ForeColor = clsTheme.TextBody;
            this.BackColor = clsTheme.Surface;
        }

        #endregion

        #region Overrides & Painting

        protected override void OnGotFocus(EventArgs e)
        {
            base.OnGotFocus(e);
            _isFocused = true;
            this.Invalidate();
        }

        protected override void OnLostFocus(EventArgs e)
        {
            base.OnLostFocus(e);
            _isFocused = false;
            this.Invalidate();
        }

        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);

            // رسم الإطار الخارجي المخصص فوق الأداة الأصلية عند حدوث إعادة رسم (WM_PAINT)
            if (m.Msg == 0x000F)
            {
                using (Graphics g = Graphics.FromHwnd(this.Handle))
                {
                    g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                    // في وضع التباين العالي بنستخدم ألوان النظام بدل ألوان الثيم.
                    Color currentBorder = SystemInformation.HighContrast
                        ? SystemColors.WindowText
                        : (_isFocused ? _borderFocusColor : _borderColor);

                    using (Pen pen = new Pen(currentBorder, 1.5f))
                    {
                        g.DrawRectangle(pen, 0, 0, this.Width - 1, this.Height - 1);
                    }
                }
            }
        }

        #endregion
    }

}
