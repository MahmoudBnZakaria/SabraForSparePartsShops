using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SabraForSpareParts
{
    /// <summary>
    /// حالة فاضية لكل جدول: لما مفيش صفوف بيظهر وسط الجدول
    /// «مفيش نتايج، جرّب كلمة تانية أو امسح الفلاتر» بدل ما يبان فاضي.
    /// </summary>
    internal static class clsEmptyState
    {
        private const string LabelName = "clsEmptyStateLabel";

        public static void AttachAll(Control root)
        {
            if (root == null)
                return;

            if (root is DataGridView grid)
                Attach(grid);

            foreach (Control child in root.Controls)
                AttachAll(child);
        }

        private static void Attach(DataGridView grid)
        {
            if (grid == null || grid.Controls.Find(LabelName, false).Length > 0)
                return;

            var label = new Label
            {
                Name = LabelName,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,

                // الرسالة بقت تعرض الحالة الحقيقية: لا بيانات / لا نتائج / جاري التحميل.
                Text = "مفيش بيانات لعرضها.",
                Font = clsTheme.Font(11F, FontStyle.Regular),
                ForeColor = clsTheme.TextMuted,
                BackColor = grid.BackgroundColor,
                Visible = false
            };

            grid.Controls.Add(label);
            label.BringToFront();

            void Refresh2()
            {
                bool empty = grid.Rows.Cast<DataGridViewRow>().All(r => r.IsNewRow);

                // الرسالة بتتحدّث بعد ما الربط يخلص، مش في نص عملية التحميل.
                if (empty)
                {
                    label.Text = grid.DataSource == null
                        ? "جاري تحميل البيانات..."
                        : "مفيش نتائج مطابقة، جرّب كلمة تانية أو امسح الفلاتر.";
                }

                label.Visible = empty;

                // الرسالة بتتقصر على منطقة الصفوف فما تغطيش الهيدر.
                if (empty && grid.ColumnHeadersVisible && grid.Rows.Count == 0)
                    label.Padding = new Padding(0, Math.Max(0, grid.ColumnHeadersHeight), 0, 0);
            }

            grid.RowsAdded += (_, _) => Refresh2();
            grid.RowsRemoved += (_, _) => Refresh2();
            grid.DataSourceChanged += (_, _) => Refresh2();

            // الحالة النهائية بعد ما الربط يكتمل.
            grid.DataBindingComplete += (_, _) => Refresh2();

            Refresh2();
        }
    }
}
