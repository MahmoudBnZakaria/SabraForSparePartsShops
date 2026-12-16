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
                Text = "مفيش نتايج، جرّب كلمة تانية أو امسح الفلاتر.",
                Font = new Font("Cairo", 11F, FontStyle.Regular),
                ForeColor = Color.FromArgb(100, 116, 139),
                BackColor = grid.BackgroundColor,
                Visible = false
            };

            grid.Controls.Add(label);
            label.BringToFront();

            void Refresh2()
            {
                bool empty = grid.Rows.Cast<DataGridViewRow>().All(r => r.IsNewRow);
                label.Visible = empty;
            }

            grid.RowsAdded += (_, _) => Refresh2();
            grid.RowsRemoved += (_, _) => Refresh2();
            grid.DataSourceChanged += (_, _) => Refresh2();

            Refresh2();
        }
    }
}
