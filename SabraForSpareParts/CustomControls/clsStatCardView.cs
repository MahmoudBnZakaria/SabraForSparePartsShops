using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SabraForSpareParts
{
    /// <summary>
    /// كارت الإحصائية زي الموك أب: أيقونة في دايرة، التسمية، الرقم الكبير،
    /// وحدة القياس، تلميح صغير، نسبة تغيّر بلون، وخط بياني صغير (sparkline).
    ///
    /// قبل كده كل كارت كان بانل من الديزاينر بلابل بإحداثيات ثابتة:
    /// التسمية ملزوقة في القاع، ومفيش مكان للرقم ولا للأيقونة، والكارت بيتقطع
    /// على المقاسات الصغيرة. الكارت ده بيحسب مقاسه من محتواه.
    /// </summary>
    public sealed class clsStatCardView : Panel
    {
        private string _label = string.Empty;
        private string _value = "—";
        private string _unit = string.Empty;
        private string _hint = string.Empty;
        private string _delta = string.Empty;
        private bool _deltaPositive = true;
        private string _icon = string.Empty;
        private Color _accent = clsTheme.Primary;
        private float[] _sparkline;

        private readonly Label _labelControl;
        private readonly Label _valueControl;
        private readonly Label _hintControl;
        private readonly Label _deltaControl;
        private readonly Panel _iconCircle;

        public clsStatCardView()
        {
            DoubleBuffered = true;
            BackColor = Color.White;
            Margin = new Padding(0);
            Padding = new Padding(clsTheme.Space12);
            MinimumSize = new Size(110, 88);

            _iconCircle = new Panel
            {
                Width = 40,
                Height = 40,
                BackColor = Color.Transparent,
                Dock = DockStyle.Top
            };

            _iconCircle.Paint += IconCircle_Paint;

            _labelControl = new Label
            {
                Dock = DockStyle.Top,
                AutoSize = false,
                Height = 22,
                TextAlign = ContentAlignment.MiddleRight,
                Font = clsTheme.Type.CardLabel,
                ForeColor = clsTheme.TextMuted,
                BackColor = Color.Transparent
            };

            _valueControl = new Label
            {
                Dock = DockStyle.Fill,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleRight,
                Font = clsTheme.Type.CardValue,
                ForeColor = clsTheme.TextHeading,
                BackColor = Color.Transparent
            };

            _hintControl = new Label
            {
                Dock = DockStyle.Bottom,
                AutoSize = false,
                Height = 18,
                TextAlign = ContentAlignment.MiddleRight,
                Font = clsTheme.Type.CardHint,
                ForeColor = clsTheme.TextMutedLight,
                BackColor = Color.Transparent
            };

            _deltaControl = new Label
            {
                Dock = DockStyle.Bottom,
                AutoSize = false,
                Height = 18,
                TextAlign = ContentAlignment.MiddleRight,
                Font = clsTheme.Type.CardHint,
                BackColor = Color.Transparent,
                Visible = false
            };

            // ترتيب الإضافة من فوق لتحت: الأيقونة، التسمية، الرقم، التلميح، النسبة.
            Controls.Add(_valueControl);
            Controls.Add(_deltaControl);
            Controls.Add(_hintControl);
            Controls.Add(_labelControl);
            Controls.Add(_iconCircle);

            Paint += Card_Paint;
        }

        /// <summary>ارتفاع الكارت الافتراضي (المخزون والفواتير).</summary>
        public int CardHeight { get; set; } = 112;

        public void SetData(
            string label,
            string value,
            string unit = null,
            string hint = null,
            string delta = null,
            bool deltaPositive = true,
            string icon = null,
            Color? accent = null,
            IEnumerable<float> sparkline = null)
        {
            _label = label ?? string.Empty;
            _value = string.IsNullOrWhiteSpace(value) ? "—" : value;
            _unit = unit ?? string.Empty;
            _hint = hint ?? string.Empty;
            _delta = delta ?? string.Empty;
            _deltaPositive = deltaPositive;
            _icon = icon ?? string.Empty;
            _accent = accent ?? clsTheme.Primary;

            var points = sparkline == null ? null : new List<float>(sparkline).ToArray();

            _sparkline = points != null && points.Length > 1 ? points : null;

            _labelControl.Text = _label;
            _valueControl.Text = string.IsNullOrWhiteSpace(_unit) ? _value : _value + " " + _unit;
            _hintControl.Text = _hint;

            _deltaControl.Visible = !string.IsNullOrWhiteSpace(_delta);
            _deltaControl.Text = _delta;
            _deltaControl.ForeColor = _deltaPositive ? clsTheme.SuccessInk : clsTheme.DangerInk;

            Invalidate();
        }

        protected override void OnResize(EventArgs eventargs)
        {
            base.OnResize(eventargs);

            // الرقم بيكبر مع الكارت: ٣٠ في الكروت العادية و٣٨ في اللوحة.
            _valueControl.Font = Height >= 160 ? clsTheme.Type.CardValueLarge : clsTheme.Type.CardValue;

            Invalidate();
        }

        private void Card_Paint(object sender, PaintEventArgs e)
        {
            Graphics graphics = e.Graphics;

            graphics.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle rect = new Rectangle(0, 0, Width - 1, Height - 1);

            using GraphicsPath path = Rounded(rect, clsTheme.RadiusCard);

            using (var fill = new SolidBrush(BackColor))
                graphics.FillPath(fill, path);

            using (var border = new Pen(clsTheme.Border))
                graphics.DrawPath(border, path);

            DrawSparkline(graphics, rect);

            DrawIcon(graphics);
        }

        private void DrawSparkline(Graphics graphics, Rectangle card)
        {
            if (_sparkline == null || _sparkline.Length < 2)
                return;

            float min = float.MaxValue;
            float max = float.MinValue;

            foreach (float value in _sparkline)
            {
                min = Math.Min(min, value);
                max = Math.Max(max, value);
            }

            if (Math.Abs(max - min) < 0.0001f)
                return;

            int left = Padding.Left + 40;
            int width = Math.Max(20, card.Width - left - Padding.Right);
            int bottom = card.Height - Padding.Bottom - 6;
            int top = bottom - 26;

            var points = new PointF[_sparkline.Length];

            for (int i = 0; i < _sparkline.Length; i++)
            {
                float ratio = (_sparkline[i] - min) / (max - min);

                points[i] = new PointF(
                    left + (width * i / (float)(_sparkline.Length - 1)),
                    bottom - (ratio * (bottom - top)));
            }

            using var pen = new Pen(_accent, 2f) { LineJoin = LineJoin.Round };

            graphics.DrawLines(pen, points);
        }

        private void DrawIcon(Graphics graphics)
        {
            if (string.IsNullOrWhiteSpace(_icon))
                return;

            var circle = new Rectangle(Width - Padding.Right - 40, Padding.Top, 40, 40);

            using (var background = new SolidBrush(Color.FromArgb(24, _accent)))
                graphics.FillEllipse(background, circle);

            using var font = clsTheme.FontExact(17F, FontStyle.Bold);
            using var brush = new SolidBrush(_accent);

            var format = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };

            graphics.DrawString(_icon, font, brush, circle, format);
        }

        private void IconCircle_Paint(object sender, PaintEventArgs e)
        {
            // الدايرة مرسومة على الكارت نفسه (عشان تتحاذى مع الحد)، فالمكان ده فاضي.
        }

        private static GraphicsPath Rounded(Rectangle rect, int radius)
        {
            var path = new GraphicsPath();

            int diameter = Math.Max(1, Math.Min(radius * 2, Math.Min(rect.Width, rect.Height)));

            path.AddArc(rect.X, rect.Y, diameter, diameter, 180, 90);
            path.AddArc(rect.Right - diameter, rect.Y, diameter, diameter, 270, 90);
            path.AddArc(rect.Right - diameter, rect.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(rect.X, rect.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();

            return path;
        }
    }
}
