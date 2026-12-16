using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SabraForSpareParts
{
    /// <summary>
    /// صف الفلاتر اللي فوق الجدول كان مرسوم بإحداثيات مطلقة (Location/Size)،
    /// فأي تغيير في حجم الشاشة أو في الخط كان بيضغط الحقول فتظهر كخطوط رفيعة فاضية.
    /// الدالة دي بتعيد بناء الصف في مربعات (TableLayoutPanel) بصف واحد بارتفاع ثابت،
    /// والترتيب البصري ونِسب العروض بتتحفظ من الشكل الأصلي.
    /// </summary>
    internal static class clsFilterRow
    {
        /// <summary>ارتفاع آخر صف اتبنى (بالبكسل) — الشاشات بتستخدمه تحدد ارتفاع الصف.</summary>
        public static int LastBuiltHeight { get; private set; }

        public static bool Build(Control panel, int rowHeight = 0, int maxSpread = 25)
        {
            if (panel == null || panel.Controls.Count < 2)
                return false;

            // لو اتعمل قبل كده، مانعملوش تاني.
            if (panel.Controls.OfType<TableLayoutPanel>().Any())
                return false;

            // كل الأبناء بندخلهم، حتى المخفي منهم: الكنترول اللي بيتشال من الأب
            // مش بيرجع يظهر لو حد ظبط Visible = true بعد كده.
            var children = panel.Controls.Cast<Control>().ToList();

            if (children.Count < 2)
                return false;

            // بنجمع الكنترولز في صفوف حسب موضعها الرأسي (تسامح ٢٠px).
            var rows = new List<List<Control>>();

            foreach (Control child in children.OrderBy(c => c.Top).ThenByDescending(c => c.Left))
            {
                List<Control> row = rows.LastOrDefault();

                if (row == null || child.Top - row.Min(c => c.Top) > 20)
                {
                    row = new List<Control>();
                    rows.Add(row);
                }

                row.Add(child);
            }

            // لو الصفوف أكتر من ٣ يبقى ده فورم كامل مش صف فلاتر — مانلمسهاش.
            if (rows.Count > 3)
                return false;

            int tallest = children.Max(c => c.Height);

            // ارتفاع كل صف على قد أطول كنترول جواه: صف العناوين القصير ماياخدش
            // نفس ارتفاع صف الحقول، وده اللي كان بيعمل فراغ فوق الكنترولز.
            if (rowHeight <= 0)
                rowHeight = Math.Max(36, Math.Min(tallest, 64));

            var weights = children
                .Select(c => (float)Math.Max(c.Width, 60))
                .ToList();

            float total = weights.Sum();

            int columnCount = rows.Max(r => r.Count);

            var table = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RightToLeft = RightToLeft.Yes,
                BackColor = Color.Transparent,
                ColumnCount = columnCount,
                RowCount = rows.Count,
                Padding = new Padding(16, 8, 16, 8),
                Margin = Padding.Empty
            };

            int[] rowHeights = new int[rows.Count];

            for (int i = 0; i < rows.Count; i++)
            {
                int needed = rows[i].Max(c => c.Height);

                rowHeights[i] = rowHeight > 0
                    ? rowHeight
                    : Math.Max(30, Math.Min(Math.Max(needed, 30), 64));

                table.RowStyles.Add(new RowStyle(SizeType.Absolute, rowHeights[i]));
            }

            // الارتفاع اللي الصف محتاجه فعلاً: صفوف + حشو فوق وتحت.
            LastBuiltHeight = rowHeights.Sum() + 16;

            for (int i = 0; i < columnCount; i++)
                table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / columnCount));

            panel.Controls.Clear();

            for (int r = 0; r < rows.Count; r++)
            {
                List<Control> rowChildren = rows[r]
                    .OrderByDescending(c => c.Right)
                    .ToList();

                for (int c = 0; c < rowChildren.Count; c++)
                {
                    Control child = rowChildren[c];

                    child.Dock = DockStyle.Fill;
                    child.Margin = new Padding(4, 0, 4, 0);

                    table.Controls.Add(child, c, r);
                }
            }

            panel.Controls.Add(table);

            return true;
        }
    }
}
