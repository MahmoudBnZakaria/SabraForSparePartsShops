using System;
using System.Drawing;
using System.Windows.Forms;

namespace SabraForSpareParts
{
    /// <summary>
    /// لوحة بتظهر مكان أي شاشة فشلت وهي بتتبني.
    /// قبل كده الفشل كان بيسيب منطقة المحتوى فاضية تماماً ومحدش يعرف ليه.
    ///
    /// دلوقتي بتعرض نوع الخطأ ورسالته والـstack ومسار اللوج في خانة نص
    /// للقراءة فقط (تتحدد وتتنسخ بـCtrl+C)، وفوقهم زرار «نسخ التفاصيل»
    /// بينسخ كل حاجة مرة واحدة عشان المستخدم يبعتها للدعم.
    /// </summary>
    public class ucScreenError : SabraUserControl
    {
        /// <summary>بيتنادى لما المستخدم يدوس «إعادة المحاولة» — الشاشة الأب بتعيد بناء الشاشة.</summary>
        public event EventHandler RetryRequested;

        private readonly string _details;

        public ucScreenError(string screenName, Exception error)
        {
            BackColor = clsTheme.SurfaceCream;
            Padding = clsMetrics.Screen;
            RightToLeft = RightToLeft.Yes;

            string name = string.IsNullOrWhiteSpace(screenName) ? "الشاشة" : screenName;

            _details = clsErrorDetails.Build(error, name);

            var root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                BackColor = Color.Transparent,
                RightToLeft = RightToLeft.Yes,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };

            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));

            var title = new Label
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                TextAlign = ContentAlignment.MiddleRight,
                Font = clsTheme.Font(13F, FontStyle.Bold),
                ForeColor = clsTheme.Danger,
                Margin = new Padding(0, 0, 0, 10),
                Text = $"الشاشة «{name}» ما فتحتش"
            };

            var reason = new Label
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                TextAlign = ContentAlignment.TopRight,
                Font = clsTheme.Font(10.5F, FontStyle.Regular),
                ForeColor = clsTheme.TextBody,
                Margin = new Padding(0, 0, 0, 8),
                Text = error == null
                    ? "مفيش تفاصيل عن الخطأ."
                    : error.GetType().Name + ": " + error.Message
            };

            // التفاصيل كاملة في خانة نص قابلة للتحديد والنسخ.
            var detailsBox = new TextBox
            {
                Dock = DockStyle.Fill,
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Both,
                WordWrap = false,
                RightToLeft = RightToLeft.Yes,
                BackColor = clsTheme.Surface,
                ForeColor = clsTheme.TextBody,
                Font = clsTheme.Font(9.5F, FontStyle.Regular),
                Text = _details,
                Margin = new Padding(0)
            };

            var buttons = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft,
                BackColor = Color.Transparent,
                Margin = new Padding(0, 10, 0, 0),
                Padding = new Padding(0)
            };

            var copy = new SabraButton
            {
                Text = "نسخ التفاصيل",
                Width = 160,
                Height = 44,
                Margin = clsMetrics.Row
            };

            var retry = new SabraButton
            {
                Text = "إعادة المحاولة",
                Width = 160,
                Height = 44,
                Margin = clsMetrics.Row
            };

            copy.Click += (_, _) => CopyDetails();
            retry.Click += (_, _) => RetryRequested?.Invoke(this, EventArgs.Empty);

            buttons.Controls.Add(retry);
            buttons.Controls.Add(copy);

            var header = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                AutoSize = true,
                BackColor = Color.Transparent,
                Margin = new Padding(0)
            };

            header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            header.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            header.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            header.Controls.Add(title, 0, 0);
            header.Controls.Add(reason, 0, 1);

            root.Controls.Add(header, 0, 0);
            root.Controls.Add(detailsBox, 0, 1);
            root.Controls.Add(buttons, 0, 2);

            Controls.Add(root);

            // Ctrl+C في أي مكان في الشاشة بينسخ التفاصيل.
            KeyDown += (_, e) =>
            {
                if (e.Control && e.KeyCode == Keys.C && !detailsBox.Focused)
                {
                    e.SuppressKeyPress = true;
                    CopyDetails();
                }
            };
        }

        private void CopyDetails()
        {
            if (clsErrorDetails.Copy(_details))
                SabraToast.Success(this, "اتنسخت تفاصيل الخطأ.");
            else
                SabraToast.Warning(this, "تعذر النسخ — حدد النص من الخانة وانسخه بـCtrl+C.");
        }
    }
}
