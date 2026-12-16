using System;
using System.Drawing;
using System.Windows.Forms;

namespace SabraForSpareParts
{
    /// <summary>
    /// إشعار صغير بيختفي لوحده، بدل صندوق رسالة بيوقف الشغل ويحتاج دوسة «موافق».
    ///
    /// القاعدة: أي عملية نجحت = إشعار. أي خطأ حقيقي أو تأكيد بيضيع شغل
    /// (حذف، استرجاع نسخة، خروج بشغل مش محفوظ) = صندوق حوار زي ما هو.
    /// </summary>
    internal static class SabraToast
    {
        private const int DurationMs = 2600;

        private static readonly Font ToastFont =
            new Font(clsAppFonts.FamilyName, 10F, FontStyle.Bold);

        public static void Success(Control anchor, string message)
            => Show(anchor, message, Color.FromArgb(37, 99, 235));

        public static void Info(Control anchor, string message)
            => Show(anchor, message, Color.FromArgb(71, 85, 105));

        public static void Warning(Control anchor, string message)
            => Show(anchor, message, Color.FromArgb(180, 83, 9));

        private static void Show(Control anchor, string message, Color accent)
        {
            if (string.IsNullOrWhiteSpace(message))
                return;

            Form owner = anchor?.FindForm();

            if (owner == null || !owner.Visible || owner.IsDisposed)
                return;

            int width = Math.Min(Math.Max(owner.Width - 120, 280), 560);

            // الارتفاع بيتحدد على قد النص: رسالة طويلة بتاخد سطرين بدل ما تتقطع.
            Size measured = TextRenderer.MeasureText(
                message,
                ToastFont,
                new Size(width - 24, 0),
                TextFormatFlags.WordBreak | TextFormatFlags.RightToLeft);

            int height = Math.Max(56, Math.Min(measured.Height + 26, 140));

            var toast = new ToastForm
            {
                BackColor = accent,
                Size = new Size(width, height)
            };

            var label = new Label
            {
                Text = message,
                Dock = DockStyle.Fill,
                ForeColor = Color.White,
                Font = ToastFont,
                TextAlign = ContentAlignment.MiddleCenter,
                RightToLeft = RightToLeft.Yes,
                Padding = new Padding(8, 0, 8, 0),
                Cursor = Cursors.Hand
            };

            toast.Controls.Add(label);

            Point origin = owner.PointToScreen(Point.Empty);

            toast.Location = new Point(
                origin.X + ((owner.Width - toast.Width) / 2),
                origin.Y + owner.Height - toast.Height - 24);

            var timer = new System.Windows.Forms.Timer { Interval = DurationMs };

            timer.Tick += (_, _) =>
            {
                timer.Stop();
                timer.Dispose();
                toast.Close();
            };

            toast.FormClosed += (_, _) =>
            {
                timer.Stop();
                timer.Dispose();
            };

            // كليك على الإشعار بيقفله بدري لو المستخدم مستعجل.
            toast.Click += (_, _) => toast.Close();
            label.Click += (_, _) => toast.Close();

            toast.Show(owner);
            timer.Start();
        }

        /// <summary>فورم شفاف مالوش إطار ومش بيسرق الفوكس من الشاشة اللي تحته.</summary>
        private sealed class ToastForm : Form
        {
            public ToastForm()
            {
                FormBorderStyle = FormBorderStyle.None;
                ShowInTaskbar = false;
                StartPosition = FormStartPosition.Manual;
                TopMost = true;
            }

            protected override bool ShowWithoutActivation => true;

            protected override CreateParams CreateParams
            {
                get
                {
                    CreateParams cp = base.CreateParams;
                    cp.ExStyle |= 0x08000000; // WS_EX_NOACTIVATE
                    return cp;
                }
            }
        }
    }
}
