using System;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;

namespace SabraForSpareParts
{
    /// <summary>
    /// كليك يمين على أي صف في جدول فيه أزرار (تعديل/حذف...): بيحدد الصف اللي تحت الماوس
    /// وبعدين بينفّذ نفس فعل الزرار بالظبط (نفس الصلاحيات ونفس تأكيد الحذف)،
    /// لأننا بنرفع نفس حدث الكليك اللي الزرار بيرفعه.
    ///
    /// الأزرار الظاهرة في الصفوف فاضلة هي الطريق الأساسي؛ الكليك يمين اختصار زيادة.
    /// </summary>
    internal static class clsRowMenu
    {
        /// <summary>الجريدات اللي اتركب عليها الكليك يمين (مش بنستخدم Tag عشان مشاكل تعارض).</summary>
        private static readonly System.Collections.Generic.HashSet<DataGridView> _attached =
            new System.Collections.Generic.HashSet<DataGridView>();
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
            var buttonColumns = grid.Columns
                .Cast<DataGridViewColumn>()
                .Where(c => c is DataGridViewButtonColumn && c.Visible)
                .ToList();

            if (buttonColumns.Count == 0)
                return;

            if (!_attached.Add(grid))
                return;

            var menu = grid.ContextMenuStrip;

            if (menu == null)
            {
                menu = new ContextMenuStrip { RightToLeft = RightToLeft.Yes };
                grid.ContextMenuStrip = menu;
            }
            else if (menu.Items.Count > 0)
            {
                menu.Items.Add(new ToolStripSeparator());
            }

            foreach (DataGridViewColumn column in buttonColumns)
            {
                DataGridViewColumn captured = column;

                var item = new ToolStripMenuItem(LabelFor(grid, captured))
                {
                    Tag = captured.Index
                };

                item.Click += (_, _) => InvokeButtonAction(grid, captured.Index);

                menu.Items.Add(item);
            }

            // نحدد الصف اللي تحت الماوس قبل ما القايمة تظهر.
            grid.CellMouseDown -= Grid_CellMouseDown;
            grid.CellMouseDown += Grid_CellMouseDown;

            // فتح القايمة بالكيبورد (Shift+F10 / مفتاح القائمة) بيستخدم الصف المحدد،
            // والقايمة بتوضح هوية الصف اللي هيتأثر.
            menu.Opening -= Menu_Opening;
            menu.Opening += Menu_Opening;
        }

        private static void Menu_Opening(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (sender is not ContextMenuStrip menu || menu.SourceControl is not DataGridView grid)
                return;

            string rowName = RowIdentity(grid);

            foreach (ToolStripItem item in menu.Items)
            {
                if (item is ToolStripMenuItem menuItem && menuItem.Tag is int)
                {
                    // اسم الإجراء + الصف اللي بيتأثر، عشان ما يتنفذش على صف غلط.
                    if (!menuItem.Text.Contains("—"))
                        menuItem.ToolTipText = "الصف: " + rowName;
                }
            }
        }

        /// <summary>وصف قصير للصف المحدد (أول قيمة نصية غير فاضية).</summary>
        private static string RowIdentity(DataGridView grid)
        {
            var row = grid.CurrentRow;

            if (row == null)
                return "غير محدد";

            foreach (DataGridViewCell cell in row.Cells)
            {
                if (cell is DataGridViewButtonCell)
                    continue;

                string text = cell.FormattedValue?.ToString() ?? string.Empty;

                if (!string.IsNullOrWhiteSpace(text))
                    return text.Trim();
            }

            return $"صف {row.Index + 1}";
        }

        private static void Grid_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button != MouseButtons.Right || e.RowIndex < 0)
                return;

            var grid = (DataGridView)sender;

            grid.ClearSelection();
            grid.Rows[e.RowIndex].Selected = true;

            if (e.ColumnIndex >= 0)
                grid.CurrentCell = grid.Rows[e.RowIndex].Cells[e.ColumnIndex];
        }

        private static string LabelFor(DataGridView grid, DataGridViewColumn column)
        {
            if (!string.IsNullOrWhiteSpace(column.HeaderText))
                return column.HeaderText.Trim();

            // لو العمود ملوش عنوان، بناخد نص الخلية من أول صف فيه قيمة.
            foreach (DataGridViewRow row in grid.Rows)
            {
                if (row.IsNewRow)
                    continue;

                string text = Convert.ToString(row.Cells[column.Index].FormattedValue);

                if (!string.IsNullOrWhiteSpace(text))
                    return text.Trim();
            }

            return "تنفيذ";
        }

        /// <summary>
        /// بيرفع نفس حدث الكليك اللي زرار الصف بيرفعه، فالصلاحيات وتأكيد الحذف
        /// بيتنفذوا زي ما هما من غير أي تكرار منطق.
        /// </summary>
        private static void InvokeButtonAction(DataGridView grid, int columnIndex)
        {
            if (grid.CurrentRow == null)
                return;

            int rowIndex = grid.CurrentRow.Index;

            MethodInfo onCellContentClick = typeof(DataGridView).GetMethod(
                "OnCellContentClick",
                BindingFlags.NonPublic | BindingFlags.Instance);

            onCellContentClick?.Invoke(
                grid,
                new object[] { new DataGridViewCellEventArgs(columnIndex, rowIndex) });
        }
    }
}
