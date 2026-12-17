using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace SabraForSpareParts
{
    /// <summary>
    /// أداة تشخيص التخطيط: بتشتغل بس لما متغير البيئة SABRA_LAYOUT_DIAG = 1.
    ///
    /// بتلف على شجرة الكنترولز بعد ما الشاشة تخلص تخطيط، وبتكتب ملف نصي لكل شاشة
    /// فيه كل كنترول: اسمه ونوعه وحدوده، وحدود أبوه، وهل هو خارج حدود الأب،
    /// وهل نصه محتاج عرض أكبر من اللي عنده (مقصوص).
    ///
    /// الهدف إن العيوب تتشخص بأرقام بدل التخمين من اللقطات:
    ///   layout-diag-ucInventory.txt
    /// </summary>
    internal static class clsLayoutDiag
    {
        private const string EnvironmentVariable = "SABRA_LAYOUT_DIAG";

        private static readonly Dictionary<Control, System.Windows.Forms.Timer> _timers =
            new Dictionary<Control, System.Windows.Forms.Timer>();

        /// <summary>الأداة متشغلة ولا لأ.</summary>
        public static bool Enabled
        {
            get
            {
                try
                {
                    return string.Equals(
                        Environment.GetEnvironmentVariable(EnvironmentVariable),
                        "1",
                        StringComparison.OrdinalIgnoreCase);
                }
                catch
                {
                    return false;
                }
            }
        }

        /// <summary>بيربط الأداة على شاشة: تقرير بعد التحميل وبعد أي تغيير في المقاس.</summary>
        public static void Attach(Control screen)
        {
            if (screen == null || !Enabled)
                return;

            if (screen is UserControl userControl)
                userControl.Load += (_, _) => Schedule(screen);

            screen.SizeChanged += (_, _) => Schedule(screen);
        }

        /// <summary>بيكتب التقرير بعد ما التخطيط يهدى (مش مع كل بكسل في السحب).</summary>
        private static void Schedule(Control screen)
        {
            if (screen == null || screen.IsDisposed)
                return;

            lock (_timers)
            {
                if (!_timers.TryGetValue(screen, out System.Windows.Forms.Timer timer))
                {
                    timer = new System.Windows.Forms.Timer { Interval = 350 };

                    timer.Tick += (_, _) =>
                    {
                        timer.Stop();
                        Dump(screen);
                    };

                    _timers[screen] = timer;
                }

                timer.Stop();
                timer.Start();
            }
        }

        /// <summary>بيكتب ملف التقرير (بيكتب فوق القديم).</summary>
        public static void Dump(Control screen)
        {
            if (screen == null || screen.IsDisposed || !Enabled)
                return;

            try
            {
                string path = Path.Combine(
                    Sabra.DataLayer.clsLogger.LogFolder,
                    $"layout-diag-{screen.GetType().Name}.txt");

                var text = new StringBuilder();

                text.AppendLine($"الشاشة: {screen.GetType().FullName}");
                text.AppendLine($"المقاس: {screen.Width}x{screen.Height} — العميل: {screen.ClientSize.Width}x{screen.ClientSize.Height}");
                text.AppendLine($"الـDPI: {screen.DeviceDpi} — RTL: {screen.RightToLeft}");
                text.AppendLine($"الوقت: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
                text.AppendLine();

                int overflow = 0;
                int clipped = 0;

                Walk(screen, screen, 0, false, text, ref overflow, ref clipped);

                text.AppendLine();
                text.AppendLine($"الإجمالي: {overflow} كنترول خارج حدود الأب، {clipped} نص مقصوص.");

                File.WriteAllText(path, text.ToString(), Encoding.UTF8);

                Sabra.DataLayer.clsLogger.Info(
                    $"تقرير التخطيط: {path} — {overflow} خارج الحدود، {clipped} نص مقصوص",
                    "layout-diag");
            }
            catch (Exception ex)
            {
                Sabra.DataLayer.clsLogger.Warning("تعذر كتابة تقرير التخطيط: " + ex.Message, "layout-diag");
            }
        }

        private static void Walk(
            Control screen,
            Control parent,
            int depth,
            bool insideScroll,
            StringBuilder text,
            ref int overflow,
            ref int clipped)
        {
            // لو الحاوية نفسها بتسكرول، كل أبنائها في منطقة سكرول.
            bool parentScrolls = insideScroll ||
                                 (parent is ScrollableControl parentScrollable && parentScrollable.AutoScroll);

            foreach (Control child in parent.Controls)
            {
                // المخفي مش عيب بصري — مش بنقيسه.
                if (!child.Visible)
                    continue;

                Rectangle bounds = child.Bounds;
                Size parentClient = parent.ClientSize;

                bool isOut =
                    bounds.Right > parentClient.Width ||
                    bounds.Bottom > parentClient.Height ||
                    bounds.Left < 0 ||
                    bounds.Top < 0;

                // جوه منطقة سكرول: الكنترول بيتوصل بسكرول، مش مقصوص —
                // بنكتبه في التقرير للعلم بس مش بنعدّه عيب.
                bool scrollArea = isOut && parentScrolls;

                if (isOut && !parentScrolls)
                    overflow++;

                bool textClipped = IsTextClipped(child, out string measured);

                string narrow = null;
                bool tooNarrow = !textClipped && IsNarrowerThanText(child, out narrow);

                if (tooNarrow)
                    clipped++;

                if (textClipped)
                    clipped++;

                string cell = string.Empty;

                if (parent is TableLayoutPanel grid)
                {
                    try
                    {
                        cell = " [خلية " + grid.GetRow(child) + "," + grid.GetColumn(child) +
                               " من " + grid.RowCount + "x" + grid.ColumnCount + "]";
                    }
                    catch
                    {
                        cell = string.Empty;
                    }
                }

                if (isOut || textClipped || child is Label || child is Button || child is TextBoxBase)
                {
                    string indent = new string(' ', depth * 2);

                    text.Append(indent)
                        .Append(child.GetType().Name)
                        .Append(" «").Append(child.Name).Append('»')
                        .Append(" X=").Append(bounds.X)
                        .Append(" Y=").Append(bounds.Y)
                        .Append(" W=").Append(bounds.Width)
                        .Append(" H=").Append(bounds.Height)
                        .Append(" | الأب ").Append(parent.GetType().Name)
                        .Append(" «").Append(parent.Name).Append('»')
                        .Append(' ').Append(parentClient.Width).Append('x').Append(parentClient.Height)
                        .Append(child.Visible ? "" : " [مخفي]")
                        .Append(scrollArea ? " [SCROLL-AREA]" : isOut ? " [OUT-OF-BOUNDS]" : "")
                        .Append(textClipped ? " [TEXT-CLIPPED need " + measured + "]" : "")
                        .Append(tooNarrow ? " [NARROWER-THAN-TEXT need " + narrow + "]" : "")
                        .Append(cell)
                        .AppendLine();
                }

                if (child.Controls.Count > 0)
                {
                    Walk(screen, child, depth + 1, parentScrolls, text, ref overflow, ref clipped);
                }
            }
        }

        /// <summary>
        /// الليبل ممكن يكون أوسع من نصه أو أضيق منه حتى لو النص مرسوم جوه حدوده —
        /// بنقارن عرض الكنترول بالعرض اللي النص محتاجه فعلاً.
        /// </summary>
        private static bool IsNarrowerThanText(Control control, out string need)
        {
            need = null;

            if (control is not Label label || string.IsNullOrWhiteSpace(label.Text))
                return false;

            try
            {
                Size size = TextRenderer.MeasureText(label.Text, label.Font);

                if (label.ClientSize.Width < size.Width)
                {
                    need = size.Width + "px/" + label.ClientSize.Width + "px";

                    return true;
                }
            }
            catch
            {
            }

            return false;
        }

        /// <summary>
        /// هل نص الكنترول محتاج عرض أكبر من المتاح؟ بنقيس بـTextRenderer
        /// بنفس الخط، ومعانا الحشو الأفقي بتاع الكنترول.
        /// </summary>
        private static bool IsTextClipped(Control control, out string measured)
        {
            measured = null;

            string value = control.Text;

            if (string.IsNullOrWhiteSpace(value))
                return false;

            if (control is not Label && control is not Button && control is not CheckBox)
                return false;

            int available = control.Width - control.Padding.Horizontal;

            if (available <= 0)
                return false;

            try
            {
                Size size = TextRenderer.MeasureText(value, control.Font);

                if (size.Width > available)
                {
                    measured = size.Width + "px/" + available + "px";

                    return true;
                }
            }
            catch
            {
                // القياس مش سبب يكسر الأداة
            }

            return false;
        }
    }
}
