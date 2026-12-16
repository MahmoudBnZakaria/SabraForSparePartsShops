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

            // لو الكنترولز موزعة على أكتر من صف (فورم مش صف واحد)، مانلمسهاش.
            int minY = children.Min(c => c.Top);
            int maxY = children.Max(c => c.Bottom);
            int tallest = children.Max(c => c.Height);

            if (maxY - minY > tallest + maxSpread)
                return false;

            // ارتفاع الصف بيجي من أطول كنترول، بحد أدنى 44 وبحد أقصى 64.
            if (rowHeight <= 0)
                rowHeight = Math.Max(44, Math.Min(tallest, 64));

            // من اليمين للشمال زي الترتيب البصري في الشاشة.
            children = children.OrderByDescending(c => c.Right).ToList();

            var weights = children
                .Select(c => (float)Math.Max(c.Width, 60))
                .ToList();

            float total = weights.Sum();

            var row = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RightToLeft = RightToLeft.Yes,
                BackColor = Color.Transparent,
                ColumnCount = children.Count,
                RowCount = 1,
                Padding = new Padding(16, 16, 16, 16),
                Margin = Padding.Empty
            };

            row.RowStyles.Add(new RowStyle(SizeType.Absolute, rowHeight));

            foreach (float weight in weights)
                row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, (weight / total) * 100f));

            panel.Controls.Clear();

            for (int i = 0; i < children.Count; i++)
            {
                Control child = children[i];

                child.Dock = DockStyle.Fill;
                child.Margin = new Padding(4, 0, 4, 0);

                row.Controls.Add(child, i, 0);
            }

            panel.Controls.Add(row);

            return true;
        }
    }
}
