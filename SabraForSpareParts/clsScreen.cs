using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SabraForSpareParts
{
    /// <summary>
    /// قواعد التخطيط الواحدة لكل الشاشات.
    ///
    /// كل شاشة عندها حاوية واحدة (TableLayoutPanel بعمود واحد):
    /// الهيدر، الكروت، الفلاتر، شريط الشيبس، والجدول — بالترتيب ده.
    /// القاعدة: كل صف بارتفاع محتواه + حشو clsMetrics، والجدول وحده اللي
    /// بياخد الباقي. مفيش صف تاني بيتمدد، ومفيش صف بياخد ارتفاع أكبر من محتواه.
    /// </summary>
    internal static class clsScreen
    {
        /// <summary>أقصى ارتفاع مسموح لصف مش جدول (حماية من أي انتفاخ).</summary>
        private const int MaxRowHeight = 320;

        /// <summary>
        /// بتظبط قواعد التخطيط على حاوية الشاشة. بتتنادى بعد ما الشاشة تبني حاويتها،
        /// فالقواعد بتتطبق على كل الشاشات من مكان واحد.
        /// </summary>
        public static void Normalize(Control host)
        {
            if (host == null || host.IsDisposed)
                return;

            TableLayoutPanel root = FindRoot(host);

            if (root == null)
                return;

            root.SuspendLayout();

            try
            {
                for (int i = 0; i < root.RowStyles.Count; i++)
                {
                    RowStyle style = root.RowStyles[i];

                    var children = root.Controls
                        .Cast<Control>()
                        .Where(c => root.GetRow(c) == i)
                        .ToList();

                    if (children.Count == 0)
                        continue;

                    // صف الجدول هو الوحيد اللي بيمتد.
                    if (children.Any(c => c is DataGridView))
                    {
                        if (style.SizeType != SizeType.Percent)
                        {
                            style.SizeType = SizeType.Percent;
                            style.Height = 100F;
                        }

                        continue;
                    }

                    if (style.SizeType == SizeType.Absolute &&
                        children.All(c => c is FlowLayoutPanel || c is Panel && c.Controls.OfType<FlowLayoutPanel>().Any()))
                    {
                        // صف كروت: ارتفاع ثابت من المقاييس.
                        style.Height = clsMetrics.StatCardRow;
                        Pin(children, clsMetrics.StatCardHeight);
                        continue;
                    }

                    if (style.SizeType != SizeType.Absolute)
                    {
                        style.SizeType = SizeType.Absolute;
                        style.Height = Math.Min(MaxRowHeight, NeededHeight(children) + clsMetrics.RowGap);
                        Pin(children, (int)style.Height - clsMetrics.RowGap);
                        continue;
                    }

                    // أي صف ثابت تاني: نضبطه على قد محتواه بالظبط.
                    int needed = Math.Min(MaxRowHeight, NeededHeight(children) + clsMetrics.RowGap);

                    style.Height = needed;
                    Pin(children, needed - clsMetrics.RowGap);
                }
            }
            finally
            {
                root.ResumeLayout(true);
            }
        }

        private static void Pin(System.Collections.Generic.List<Control> children, int height)
        {
            if (height <= 0)
                return;

            foreach (Control child in children)
            {
                child.MinimumSize = new Size(0, height);
                child.MaximumSize = new Size(0, height);
            }
        }

        /// <summary>أطول محتوى داخل الكنترولز بتاعة الصف.</summary>
        private static int NeededHeight(System.Collections.Generic.List<Control> children)
        {
            int needed = 0;

            foreach (Control child in children)
            {
                if (child is DataGridView)
                    continue;

                needed = Math.Max(needed, clsMeasure.ContentHeight(child, 0));
            }

            return needed;
        }

        /// <summary>حاوية الشاشة: أول TableLayoutPanel ممتد على الكل.</summary>
        private static TableLayoutPanel FindRoot(Control host)
        {
            return host.Controls
                .OfType<TableLayoutPanel>()
                .FirstOrDefault(t => t.Dock == DockStyle.Fill);
        }
    }
}
