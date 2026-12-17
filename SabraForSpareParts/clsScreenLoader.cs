using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SabraForSpareParts
{
    /// <summary>
    /// تحميل بيانات الشاشة بطريقة واحدة في البرنامج كله.
    ///
    /// المشكلة اللي بيحلها: الشاشات كانت بتحمّل بياناتها جوه الـconstructor،
    /// فالبرنامج كان بيفضل واقف على الشاشة البيضاء لحد ما كل الاستعلامات تخلص،
    /// ولو الداتابيز مش موجودة الشاشة كانت تعلّق من غير أي رسالة.
    ///
    /// القواعد:
    /// - الشاشة بتفتح الأول، وبعدين التحميل بيبدأ (حدث Load).
    /// - الاستعلام على خيط تاني (clsBusy.FetchAsync) والرسم على خيط الواجهة.
    /// - أثناء التحميل: طبقة انتظار والأزرار متعطّلة.
    /// - أول فشل بيوقف التحميل ويعرض بانر جوه الشاشة (الرسالة + مسار اللوج +
    ///   زرار «إعادة المحاولة») بدل تعليق أو MessageBox.
    /// </summary>
    internal static class clsScreenLoader
    {
        private const string BannerName = "clsScreenLoadBanner";

        /// <summary>أقل ارتفاع للبانر — النص بيلف لو الرسالة طويلة.</summary>
        private const int BannerHeight = 64;

        /// <summary>بيلف عملية تحميل كاملة: طبقة انتظار، تنفيذ، وبانر لو فشلت.</summary>
        public static async Task RunAsync(
            Control screen,
            Func<Task> work,
            string busyMessage,
            string context,
            Action retry = null)
        {
            if (screen == null || screen.IsDisposed)
                return;

            ClearBanner(screen);

            clsBusy.Begin(screen, busyMessage);

            try
            {
                await work();
            }
            catch (Exception ex)
            {
                Sabra.DataLayer.clsLogger.Error(ex, context);

                ShowBanner(screen, ex, retry);
            }
            finally
            {
                if (!screen.IsDisposed)
                    clsBusy.End(screen);
            }
        }

        /// <summary>رسالة الفشل جوه الشاشة — مش MessageBox ومش تعليق.</summary>
        public static void ShowBanner(Control screen, Exception error, Action retry)
        {
            if (screen == null || screen.IsDisposed)
                return;

            ClearBanner(screen);

            var banner = new Panel
            {
                Name = BannerName,
                Dock = DockStyle.Top,
                Height = BannerHeight,
                BackColor = clsTheme.DangerSurface,
                Padding = new Padding(clsTheme.Space16, clsTheme.Space8, clsTheme.Space16, clsTheme.Space8),
                RightToLeft = RightToLeft.Yes
            };

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = Color.Transparent,
                Margin = new Padding(0),
                RightToLeft = RightToLeft.Yes
            };

            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            var message = new Label
            {
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleRight,
                ForeColor = clsTheme.DangerInk,
                Font = clsTheme.Type.Subtitle,
                AutoEllipsis = true,
                Margin = new Padding(0),
                Text = "تعذر تحميل البيانات: " +
                       (error == null ? "خطأ غير معروف" : error.Message) +
                       " — التفاصيل في اللوج: " + clsErrorDetails.LogPath()
            };

            var retryButton = new Button
            {
                Text = "إعادة المحاولة",
                Dock = DockStyle.Fill,
                FlatStyle = FlatStyle.System,
                Margin = new Padding(clsTheme.Space8, 0, 0, 0),
                Visible = retry != null
            };

            if (retry != null)
            {
                retryButton.Click += (_, _) =>
                {
                    ClearBanner(screen);
                    retry();
                };
            }

            layout.Controls.Add(message, 0, 0);
            layout.Controls.Add(retryButton, 1, 0);

            banner.Controls.Add(layout);

            screen.Controls.Add(banner);
            banner.BringToFront();
        }

        public static void ClearBanner(Control screen)
        {
            if (screen == null || screen.IsDisposed)
                return;

            foreach (Control control in screen.Controls.Find(BannerName, false))
            {
                screen.Controls.Remove(control);
                control.Dispose();
            }
        }
    }
}
