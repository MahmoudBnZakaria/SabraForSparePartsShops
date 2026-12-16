using System;
using System.Drawing;
using System.Windows.Forms;

namespace SabraForSpareParts
{
    /// <summary>
    /// لوحة بتظهر مكان أي شاشة فشلت وهي بتتبني.
    /// قبل كده الفشل كان بيسيب منطقة المحتوى فاضية تماماً ومحدش يعرف ليه؛
    /// دلوقتي بيظهر اسم الشاشة وسبب الفشل ومسار اللوج.
    /// </summary>
    public class ucScreenError : SabraUserControl
    {
        /// <summary>بيتنادى لما المستخدم يدوس «إعادة المحاولة» — الشاشة الأب بتعيد بناء الشاشة.</summary>
        public event EventHandler RetryRequested;

        public ucScreenError(string screenName, Exception error)
        {
            BackColor = clsTheme.SurfaceCream;
            Padding = clsMetrics.Screen;
            RightToLeft = RightToLeft.Yes;

            string reason = error == null
                ? "خطأ غير معروف"
                : error.Message;

            var title = new Label
            {
                Dock = DockStyle.Top,
                Height = 46,
                TextAlign = ContentAlignment.MiddleRight,
                Font = clsTheme.Font(13F, FontStyle.Bold),
                ForeColor = clsTheme.Danger,
                Text = $"الشاشة «{screenName}» ما فتحتش"
            };

            var details = new Label
            {
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.TopRight,
                Font = clsTheme.Font(10.5F, FontStyle.Regular),
                ForeColor = clsTheme.TextBody,
                Text =
                    reason + Environment.NewLine + Environment.NewLine +
                    "التفاصيل الكاملة في اللوج:" + Environment.NewLine +
                    Sabra.DataLayer.clsLogger.CurrentLogFile
            };

            var retry = new SabraButton
            {
                Text = "إعادة المحاولة",
                Dock = DockStyle.Bottom,
                Height = 44,
                Margin = clsMetrics.Row
            };

            retry.Click += (_, _) => RetryRequested?.Invoke(this, EventArgs.Empty);

            Controls.Add(details);
            Controls.Add(retry);
            Controls.Add(title);
        }
    }
}
