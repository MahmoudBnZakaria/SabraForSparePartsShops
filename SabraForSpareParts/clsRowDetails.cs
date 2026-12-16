using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SabraForSpareParts
{
    /// <summary>
    /// شاشة تفاصيل بسيطة لأي صف في أي جدول: بتعرض كل الأعمدة الظاهرة بعناوينها
    /// وقيمها المعروضة للمستخدم. بتستخدم في الكروت/الصفوف اللي ملهاش شاشة تفاصيل
    /// مخصصة، بدل ما الكليك يبقى من غير أي رد فعل.
    /// </summary>
    internal static class clsRowDetails
    {
        public static void Show(DataGridView grid, int rowIndex, string title = "تفاصيل السجل")
        {
            if (grid == null || rowIndex < 0 || rowIndex >= grid.Rows.Count)
                return;

            DataGridViewRow row = grid.Rows[rowIndex];

            if (row.IsNewRow)
                return;

            var columns = grid.Columns
                .Cast<DataGridViewColumn>()
                .Where(c => c.Visible)
                .OrderBy(c => c.DisplayIndex)
                .ToList();

            using var form = new Form
            {
                Text = title,
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MinimizeBox = false,
                MaximizeBox = false,
                Width = 520,
                Height = Math.Min(140 + (columns.Count * 34), 640),
                RightToLeft = RightToLeft.Yes,
                Font = new Font("Cairo", 10F)
            };

            var table = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                AutoScroll = true,
                Padding = new Padding(12),
                RightToLeft = RightToLeft.Yes
            };

            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65));

            foreach (DataGridViewColumn column in columns)
            {
                table.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));

                table.Controls.Add(new Label
                {
                    Text = column.HeaderText,
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleRight,
                    ForeColor = Color.FromArgb(100, 116, 139)
                });

                table.Controls.Add(new Label
                {
                    Text = Convert.ToString(row.Cells[column.Index].FormattedValue) ?? string.Empty,
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleRight,
                    Font = new Font("Cairo", 10F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(30, 41, 59)
                });
            }

            var close = new Button
            {
                Text = "إغلاق",
                Width = 100,
                DialogResult = DialogResult.OK,
                Dock = DockStyle.Bottom,
                Height = 38
            };

            form.Controls.Add(table);
            form.Controls.Add(close);
            form.AcceptButton = close;
            form.CancelButton = close;
            form.ShowDialog(grid.FindForm());
        }
    }
}
