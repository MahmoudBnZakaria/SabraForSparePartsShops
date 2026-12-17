using System;
using System.Drawing;
using System.Windows.Forms;

namespace SabraForSpareParts
{
    /// <summary>
    /// نافذة تفاصيل خطأ قابلة للنسخ.
    ///
    /// قبل كده رسالة الخطأ كانت MessageBox عادي: النص مش قابل للتحديد،
    /// فالمستخدم مكانش يقدر يبعت التفاصيل، وكان بيوصف الرسالة بكلامه.
    /// دلوقتي التفاصيل في خانة نص للقراءة فقط (تتحدد وتتنسخ بـCtrl+C)،
    /// وفيه زرار «نسخ التفاصيل» بينسخ النص كله مرة واحدة.
    /// </summary>
    public class frmErrorDetails : Form
    {
        private readonly string _details;

        public frmErrorDetails(string title, string message, Exception error, string context)
        {
            _details = clsErrorDetails.Build(error, context);

            Text = string.IsNullOrWhiteSpace(title) ? "تفاصيل الخطأ" : title;
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.Sizable;
            MinimumSize = new Size(620, 420);
            Size = new Size(760, 560);
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            BackColor = clsTheme.Surface;
            Font = clsTheme.Font(10F, FontStyle.Regular);
            ShowInTaskbar = false;
            KeyPreview = true;
            MinimizeBox = false;

            var header = new Label
            {
                Dock = DockStyle.Top,
                Height = 64,
                Padding = new Padding(16, 12, 16, 8),
                TextAlign = ContentAlignment.MiddleRight,
                ForeColor = clsTheme.Danger,
                Font = clsTheme.Font(11.5F, FontStyle.Bold),
                Text = string.IsNullOrWhiteSpace(message) ? "حصل خطأ غير متوقع." : message
            };

            var detailsBox = new TextBox
            {
                Dock = DockStyle.Fill,
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Both,
                WordWrap = false,
                RightToLeft = RightToLeft.Yes,
                BackColor = clsTheme.SurfaceAlt,
                ForeColor = clsTheme.TextBody,
                Font = clsTheme.Font(9.5F, FontStyle.Regular),
                Text = _details,
                Margin = new Padding(16, 0, 16, 0)
            };

            // أول ما النافذة تفتح، التفاصيل محددة جاهزة للنسخ لو المستخدم داس Ctrl+C.
            detailsBox.Enter += (_, _) => detailsBox.SelectAll();

            var buttons = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 60,
                FlowDirection = FlowDirection.RightToLeft,
                Padding = new Padding(16, 10, 16, 10),
                BackColor = clsTheme.Surface
            };

            var copy = new Button
            {
                Text = "نسخ التفاصيل",
                Width = 150,
                Height = 38,
                FlatStyle = FlatStyle.System
            };

            var openLog = new Button
            {
                Text = "فتح ملف اللوج",
                Width = 140,
                Height = 38,
                FlatStyle = FlatStyle.System
            };

            var close = new Button
            {
                Text = "إغلاق",
                Width = 110,
                Height = 38,
                FlatStyle = FlatStyle.System,
                DialogResult = DialogResult.OK
            };

            copy.Click += (_, _) => CopyAll();
            openLog.Click += (_, _) => OpenLog();
            close.Click += (_, _) => Close();

            buttons.Controls.Add(close);
            buttons.Controls.Add(openLog);
            buttons.Controls.Add(copy);

            Controls.Add(detailsBox);
            Controls.Add(header);
            Controls.Add(buttons);

            AcceptButton = close;
            CancelButton = close;

            // Ctrl+C في أي مكان في النافذة بينسخ التفاصيل كلها.
            KeyDown += (_, e) =>
            {
                if (e.Control && e.KeyCode == Keys.C)
                {
                    e.SuppressKeyPress = true;
                    CopyAll();
                }
            };
        }

        private void CopyAll()
        {
            if (clsErrorDetails.Copy(_details))
            {
                Text = "تفاصيل الخطأ — اتنسخت";
            }
        }

        private void OpenLog()
        {
            try
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = clsErrorDetails.LogPath(),
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                Sabra.DataLayer.clsLogger.Warning("تعذر فتح ملف اللوج: " + ex.Message, "frmErrorDetails.OpenLog");
            }
        }

        /// <summary>
        /// بتعرض نافذة التفاصيل، ولو إحنا مش على خيط الواجهة (خطأ من خيط تاني)
        /// بترجع لرسالة عادية بدل ما تفتح فورم من خيط غلط.
        /// </summary>
        public static void ShowError(IWin32Window owner, string title, string message, Exception error, string context)
        {
            try
            {
                if (Application.MessageLoop && !System.Threading.Thread.CurrentThread.IsBackground)
                {
                    using var dialog = new frmErrorDetails(title, message, error, context);

                    if (owner != null)
                        dialog.ShowDialog(owner);
                    else
                        dialog.ShowDialog();

                    return;
                }
            }
            catch (Exception ex)
            {
                Sabra.DataLayer.clsLogger.Error(ex, "frmErrorDetails.ShowError");
            }

            MessageBox.Show(
                (message ?? "حصل خطأ غير متوقع.") + Environment.NewLine + Environment.NewLine +
                "التفاصيل في اللوج: " + clsErrorDetails.LogPath(),
                string.IsNullOrWhiteSpace(title) ? "خطأ" : title,
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}
