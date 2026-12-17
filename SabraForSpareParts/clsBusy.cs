using System;
using System.Collections.Generic;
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

            // كل الأزرار في الشاشة (حتى اللي جوّه بانلات أو صفوف) بتتعطل
            // وقت التحميل، مع حفظ اللي كان متعطّل أصلاً عشان مايتفتحش غلط بعد كده.
            var disabled = new List<Control>();

            foreach (Control button in AllButtons(screen))
            {
                if (!button.Enabled)
                    continue;

                button.Enabled = false;
                disabled.Add(button);
            }

            overlay.Tag = disabled;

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
                // بنرجّع بس الأزرار اللي إحنا عطّلناها، فالزرار المتعطّل بصلاحيات
                // مايتفتحش بعد التحميل.
                if (overlay.Tag is List<Control> disabled)
                {
                    foreach (Control button in disabled)
                    {
                        if (!button.IsDisposed)
                            button.Enabled = true;
                    }
                }

                screen.Controls.Remove(overlay);
                overlay.Dispose();
            }

            foreach (Control button in AllButtons(screen))
                button.Enabled = true;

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

        /// <summary>
        /// نفس Run بس لشغل غير متزامن: الأزرار بتتعطل والطبقة بتظهر،
        /// والشغل التقيل (داتابيز) بيحصل على خيط تاني، والواجهة مايتجمّدش.
        /// </summary>
        public static async System.Threading.Tasks.Task RunAsync(
            Control screen,
            Func<System.Threading.Tasks.Task> work,
            string message = "جارٍ تحميل البيانات...")
        {
            Begin(screen, message);

            try
            {
                await work();
            }
            finally
            {
                End(screen);
            }
        }

        /// <summary>بينفّذ استعلام أو أي شغل تقيل على خيط تاني ويرجّع نتيجته.</summary>
        public static System.Threading.Tasks.Task<T> FetchAsync<T>(Func<T> work)
            => System.Threading.Tasks.Task.Run(work);

        /// <summary>كل الأزرار تحت الكنترول (بأي عمق).</summary>
        private static IEnumerable<Control> AllButtons(Control root)
        {
            if (root == null)
                yield break;

            foreach (Control child in root.Controls)
            {
                if (child.GetType().Name.Contains("Button"))
                    yield return child;

                foreach (Control nested in AllButtons(child))
                    yield return nested;
            }
        }
    }
}
