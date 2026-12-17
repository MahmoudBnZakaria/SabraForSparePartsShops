using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace SabraForSpareParts
{
    /// <summary>
    /// نسخ بيانات أي جدول في البرنامج (Ctrl+C أو كليك يمين) كنص Tab-separated
    /// مع صف عناوين الأعمدة، جاهز يتلزق في Excel مظبوط.
    ///
    /// بياخد الأعمدة الظاهرة بس، بترتيب العرض على الشاشة، والقيم زي ما هي معروضة للمستخدم.
    /// </summary>
    internal static class clsGridCopy
    {
        /// <summary>أكتر من كده «نسخ الكل» بيبقى تقيل، فبنطلب من المستخدم يحدد.</summary>
        private const int MaxRowsForCopyAll = 5000;

        private static readonly HashSet<DataGridView> _attached = new HashSet<DataGridView>();

        private static bool _installed;

        #region التركيب

        /// <summary>بيفلتر Ctrl+C على مستوى البرنامج كله، فالاختصار شغال في أي جدول.</summary>
        public static void Install()
        {
            if (_installed)
                return;

            _installed = true;

            Application.AddMessageFilter(new GridCopyMessageFilter());
        }

        /// <summary>بيمشي على شجرة الكنترولز ويركّب القائمة على كل جدول فيها.</summary>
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
            if (grid == null || _attached.Contains(grid))
                return;

            // الزووم بيعيد بناء الشاشات، فبنشيل الجريدات اللي اتقفلت من القايمة.
            _attached.RemoveWhere(g => g == null || g.IsDisposed);

            _attached.Add(grid);

            ContextMenuStrip menu = EnsureMenu(grid);

            if (menu.Items.Count > 0)
                menu.Items.Add(new ToolStripSeparator());

            var copySelected = new ToolStripMenuItem("نسخ الصفوف المحددة")
            {
                Image = clsMenuIcons.Copy
            };

            copySelected.Click += (_, _) => CopySelected(grid);

            var copyAll = new ToolStripMenuItem("نسخ الكل")
            {
                Image = clsMenuIcons.CopyAll
            };

            copyAll.Click += (_, _) => CopyAll(grid);

            var refresh = new ToolStripMenuItem("تحديث")
            {
                Image = clsMenuIcons.Refresh
            };

            refresh.Click += (_, _) =>
                clsScreenActions.Refresh(grid.FindForm() ?? (Control)grid);

            menu.Items.Add(copySelected);
            menu.Items.Add(copyAll);
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(refresh);
        }

        /// <summary>
        /// كل الجريدات بتاخد نفس قايمة الكليك يمين الموحّدة (أيقونات، فواصل، RTL،
        /// hover واضح). لو الجدول عنده قايمة من الديزاينر بنستخدمها زي ما هي
        /// ونضيف عليها، عشان أي إجراء متعرّف عليها مايضيعش.
        /// </summary>
        internal static ContextMenuStrip EnsureMenu(DataGridView grid)
        {
            if (grid.ContextMenuStrip != null)
                return grid.ContextMenuStrip;

            var menu = new SabraForSpareParts.Controls.SabraContextMenu();

            grid.ContextMenuStrip = menu;

            return menu;
        }

        #endregion

        #region النسخ

        /// <summary>Ctrl+C: المحدد لو فيه تحديد، وإلا الكل (بشرط إن الجدول مش ضخم).</summary>
        public static void CopyFromShortcut(DataGridView grid)
        {
            List<DataGridViewRow> rows = GetSelectedRows(grid);

            if (rows.Count == 0)
            {
                if (grid.Rows.Count > MaxRowsForCopyAll)
                {
                    SabraToast.Warning(Anchor(grid), "مفيش صف محدد — اختار الصفوف اللي عايزها الأول.");
                    return;
                }

                rows = AllRows(grid);
            }

            Copy(grid, rows);
        }

        public static void CopySelected(DataGridView grid)
        {
            List<DataGridViewRow> rows = GetSelectedRows(grid);

            if (rows.Count == 0)
            {
                SabraToast.Warning(Anchor(grid), "مفيش صف محدد — اختار الصفوف اللي عايزها الأول.");
                return;
            }

            Copy(grid, rows);
        }

        public static void CopyAll(DataGridView grid)
        {
            // جدول أكبر من الحد: بنقول للمستخدم يصدّر بدل ما نبني نص ضخم على الواجهة.
            if (grid != null && grid.Rows.Count > MaxRowsForCopyAll)
            {
                MessageBox.Show(
                    $"الجدول فيه {grid.Rows.Count:N0} صف، والنسخ الكامل بيتقصر على {MaxRowsForCopyAll:N0} صف. " +
                    "استخدم «تصدير إلى Excel» للنتائج الكبيرة، أو حدد الصفوف المطلوبة وانسخها.",
                    "نسخ الكل",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            List<DataGridViewRow> rows = AllRows(grid);

            if (rows.Count == 0)
            {
                SabraToast.Warning(Anchor(grid), "الجدول فاضي.");
                return;
            }

            Copy(grid, rows);
        }

        private static void Copy(DataGridView grid, List<DataGridViewRow> rows)
        {
            List<DataGridViewColumn> columns = grid.Columns
                .Cast<DataGridViewColumn>()
                .Where(c => c.Visible)
                .OrderBy(c => c.DisplayIndex)
                .ToList();

            if (columns.Count == 0 || rows.Count == 0)
                return;

            var text = new StringBuilder();

            text.AppendLine(string.Join("\t", columns.Select(c => Clean(c.HeaderText))));

            foreach (DataGridViewRow row in rows)
            {
                text.AppendLine(string.Join("\t", columns.Select(c =>
                    Clean(Convert.ToString(row.Cells[c.Index].FormattedValue)))));
            }

            try
            {
                Clipboard.SetText(text.ToString().TrimEnd());

                SabraToast.Success(Anchor(grid), $"تم نسخ {rows.Count:N0} صف.");
            }
            catch (Exception ex)
            {
                SabraToast.Warning(Anchor(grid), "تعذر النسخ: " + ex.Message);
            }
        }

        private static List<DataGridViewRow> GetSelectedRows(DataGridView grid)
        {
            var indexes = new HashSet<int>();

            foreach (DataGridViewRow row in grid.SelectedRows)
            {
                if (!row.IsNewRow)
                    indexes.Add(row.Index);
            }

            foreach (DataGridViewCell cell in grid.SelectedCells)
            {
                if (cell.RowIndex >= 0)
                    indexes.Add(cell.RowIndex);
            }

            return indexes
                .OrderBy(i => i)
                .Select(i => grid.Rows[i])
                .Where(r => !r.IsNewRow)
                .ToList();
        }

        private static List<DataGridViewRow> AllRows(DataGridView grid)
        {
            return grid.Rows
                .Cast<DataGridViewRow>()
                .Where(r => !r.IsNewRow)
                .ToList();
        }

        /// <summary>
        /// الخلية اللي فيها أسطر كتير أو تاب بتكسر الصف في Excel،
        /// فبنحولها لمسافة واحدة.
        /// </summary>
        private static string Clean(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return string.Empty;

            string text = value
                .Replace("\r\n", " ")
                .Replace('\n', ' ')
                .Replace('\r', ' ')
                .Replace('\t', ' ');

            return Regex.Replace(text, @"\s{2,}", " ").Trim();
        }

        private static Control Anchor(DataGridView grid)
        {
            return grid.FindForm() ?? (Control)grid;
        }

        #endregion

        #region فلتر الكيبورد

        private sealed class GridCopyMessageFilter : IMessageFilter
        {
            private const int WM_KEYDOWN = 0x0100;

            public bool PreFilterMessage(ref Message m)
            {
                if (m.Msg != WM_KEYDOWN || (int)m.WParam != (int)Keys.C)
                    return false;

                if ((Control.ModifierKeys & Keys.Control) != Keys.Control)
                    return false;

                Control focused = Control.FromChildHandle(m.HWnd);

                if (focused == null)
                    return false;

                // لو المستخدم بيكتب جوه خلية، Ctrl+C ينسخ النص العادي مش الصف.
                if (focused is TextBoxBase || focused.GetType().Name.Contains("EditingControl"))
                    return false;

                Control current = focused;

                while (current != null && !(current is DataGridView))
                    current = current.Parent;

                if (!(current is DataGridView grid) || grid.IsCurrentCellInEditMode)
                    return false;

                CopyFromShortcut(grid);

                // منسيبش الجدول ينسخ بطريقته (من غير عناوين ولا تنسيق).
                return true;
            }
        }

        #endregion
    }
}
