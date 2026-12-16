using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SabraForSpareParts
{
    /// <summary>
    /// مؤشر انتظار بسيط للشاشات اللي بتحمّل بيانات: طبقة شفافة فوق الشاشة
    /// فيها «جارٍ تحميل البيانات...» والأزرار بتتعطل لحد ما التحميل يخلص.
    /// </summary>
    internal static class clsBusy
    {
        private const string OverlayName = "clsBusyOverlay";

        public static void Begin(Control screen, string message = "جارٍ تحميل البيانات...")
        {
            if (screen == null || screen.Controls.Find(OverlayName, false).Length > 0)
                return;

            var overlay = new Panel
            {
                Name = OverlayName,
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(235, 248, 250, 252)
            };

            var label = new Label
            {
                Text = message,
                AutoSize = false,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = clsTheme.Font(12F, FontStyle.Bold),
                ForeColor = clsTheme.Primary
            };

            overlay.Controls.Add(label);

            foreach (Control button in screen.Controls.Cast<Control>()
                .Where(c => c.GetType().Name.Contains("Button")))
            {
                button.Enabled = false;
            }

            screen.Controls.Add(overlay);
            overlay.BringToFront();

            screen.Cursor = Cursors.WaitCursor;

            // الطبقة بتترسم بـInvalidate + Update بدل Application.DoEvents:
            // DoEvents كان بيسيب رسائل الواجهة تشتغل جوه التحميل، فأي ضغطة زرار
            // أثناء الانتظار كانت تقدر تبدأ عملية تانية أو تفتح الزرار المقفول.
            screen.PerformLayout();
            overlay.Invalidate();
            overlay.Update();
        }

        public static void End(Control screen)
        {
            if (screen == null)
                return;

            var overlays = screen.Controls.Find(OverlayName, false);

            foreach (Control overlay in overlays)
            {
                screen.Controls.Remove(overlay);
                overlay.Dispose();
            }

            foreach (Control button in screen.Controls.Cast<Control>()
                .Where(c => c.GetType().Name.Contains("Button")))
            {
                button.Enabled = true;
            }

            screen.Cursor = Cursors.Default;
        }

        /// <summary>بيلف عملية تحميل كاملة بمؤشر الانتظار.</summary>
        public static void Run(Control screen, Action work, string message = "جارٍ تحميل البيانات...")
        {
            Begin(screen, message);

            try
            {
                work();
            }
            finally
            {
                End(screen);
            }
        }
    }
}
