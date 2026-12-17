using System;
using System.Windows.Forms;

namespace SabraForSpareParts
{
    /// <summary>
    /// إضافة كنترول لخلية في TableLayoutPanel من غير ما الشاشة تقع.
    ///
    /// المشكلة: TableLayoutControlCollection.Add(control, column, row) بيضيف
    /// الكنترول الأول وبيسجّل موضعه بعد كده. فأي كنترول جاي من جدول تاني لسه
    /// شايل موضعه وColumnSpan القديم، والـlayout بيقراهم قبل ما الموضع الجديد
    /// يتسجّل. لو الخلية أو الامتداد بره الشبكة والـGrowStyle = FixedSize،
    /// بيرمي ArgumentException («TableLayoutPanel cannot expand...») ويكسر
    /// الشاشة كلها قبل ما تفتح — ده اللي كان بيحصل في شاشة المخزون.
    ///
    /// الدالة دي بتعمل قبل أي إضافة:
    ///  ١. بتحوّل الـGrowStyle مؤقتاً لـAddRows، فالـlayout بيستوعب أي موضع قديم.
    ///  ٢. بتوسّع RowCount/ColumnCount (ومعاهم الـStyles) لحد ما تغطي الخلية،
    ///     وبتخلّي عدد الخلايا >= عدد الكنترولز (الشبكة المقفولة بترمي لو أقل).
    ///  ٣. بتضيف الكنترول، بتسجّل موضعه، وبتصفّر ColumnSpan/RowSpan، لأن امتداد
    ///     من شبكة قديمة مش ليه معنى في شبكة جديدة.
    ///  ٤. بتظبّط مواضع كل الكنترولز جوه الشبكة وبعدها بترجّع الـGrowStyle زي ما كان.
    ///
    /// ولو حصل أي استثناء، بتكتب تحذير في اللوج وتكمّل بدل ما ترمي.
    /// </summary>
    internal static class clsTableLayoutSafe
    {
        /// <summary>يضيف الكنترول في الخلية (column, row) بامتداد خلية واحدة.</summary>
        public static void Place(TableLayoutPanel panel, Control control, int column, int row)
            => Place(panel, control, column, row, 1, 1);

        /// <summary>يضيف الكنترول في الخلية (column, row) بامتداد محدد.</summary>
        public static void Place(TableLayoutPanel panel, Control control, int column, int row, int columnSpan, int rowSpan)
        {
            if (panel == null || control == null)
                return;

            if (column < 0)
                column = 0;

            if (row < 0)
                row = 0;

            if (columnSpan < 1)
                columnSpan = 1;

            if (rowSpan < 1)
                rowSpan = 1;

            TableLayoutPanelGrowStyle originalGrowStyle = panel.GrowStyle;

            try
            {
                // ١. الشبكة المقفولة بتفتح شوية هنا وبس، عشان أي موضع قديم
                //    أو امتداد قديم يعدّي من غير ما الـlayout يرمي.
                if (panel.GrowStyle == TableLayoutPanelGrowStyle.FixedSize)
                    panel.GrowStyle = TableLayoutPanelGrowStyle.AddRows;

                // ٢. الخلية المطلوبة والامتداد بتاعها لازم يكونوا موجودين.
                EnsureRoom(panel, column + columnSpan - 1, row + rowSpan - 1, control);

                // ٣. الكنترول بيتشال من الأب القديم قبل ما يتضاف، وإلا هيفضل
                //    تابع للجدول التاني ومش هيتحسب هنا.
                if (control.Parent != null && control.Parent != panel)
                    control.Parent.Controls.Remove(control);

                if (control.Parent != panel)
                    panel.Controls.Add(control);

                panel.SetCellPosition(control, new TableLayoutPanelCellPosition(column, row));
                panel.SetColumnSpan(control, columnSpan);
                panel.SetRowSpan(control, rowSpan);
            }
            catch (Exception ex)
            {
                Sabra.DataLayer.clsLogger.Warning(
                    $"تعذر وضع «{control.Name}» في الخلية ({column}, {row}) داخل {panel.Name}: {ex.Message}",
                    "clsTableLayoutSafe.Place");
            }
            finally
            {
                try
                {
                    // ٤. كل حاجة جوه الشبكة، وبعد كده نقفلها تاني زي ما كانت.
                    ClampChildren(panel);
                    panel.GrowStyle = originalGrowStyle;
                }
                catch (Exception ex)
                {
                    Sabra.DataLayer.clsLogger.Warning(
                        $"تعذر إرجاع GrowStyle للجدول {panel.Name}: {ex.Message}",
                        "clsTableLayoutSafe.Place");
                }
            }
        }

        /// <summary>
        /// بيظبّط مواضع كل كنترولز الجدول جوه الشبكة المعلنة، وبيقصر أي امتداد
        /// خارج عنها. النداء ده هو اللي بيضمن إن شبكة FixedSize مستحيل ترمي.
        /// </summary>
        public static void ClampChildren(TableLayoutPanel panel)
        {
            if (panel == null)
                return;

            int maxColumn = Math.Max(0, panel.ColumnCount - 1);
            int maxRow = Math.Max(0, panel.RowCount - 1);

            foreach (Control child in panel.Controls)
            {
                TableLayoutPanelCellPosition position = panel.GetCellPosition(child);

                int column = Math.Min(Math.Max(position.Column, 0), maxColumn);
                int row = Math.Min(Math.Max(position.Row, 0), maxRow);

                if (column != position.Column || row != position.Row)
                    panel.SetCellPosition(child, new TableLayoutPanelCellPosition(column, row));

                int columnSpan = Math.Max(1, Math.Min(panel.GetColumnSpan(child), maxColumn - column + 1));
                int rowSpan = Math.Max(1, Math.Min(panel.GetRowSpan(child), maxRow - row + 1));

                if (columnSpan != panel.GetColumnSpan(child))
                    panel.SetColumnSpan(child, columnSpan);

                if (rowSpan != panel.GetRowSpan(child))
                    panel.SetRowSpan(child, rowSpan);
            }
        }

        /// <summary>
        /// بيوسّع الشبكة لحد ما تغطي آخر خلية مطلوبة، وبيتأكد إن عدد الخلايا
        /// كافي لعدد الكنترولز (شبكة FixedSize بترمي لو الكنترولز أكتر من الخلايا).
        /// </summary>
        private static void EnsureRoom(TableLayoutPanel panel, int lastColumn, int lastRow, Control incoming)
        {
            if (panel.ColumnCount <= 0)
                GrowColumn(panel);

            if (panel.RowCount <= 0)
                GrowRow(panel);

            while (panel.ColumnCount <= lastColumn)
                GrowColumn(panel);

            while (panel.RowCount <= lastRow)
                GrowRow(panel);

            int neededCells = panel.Controls.Count + (incoming != null && incoming.Parent != panel ? 1 : 0);

            while (panel.ColumnCount * panel.RowCount < neededCells)
            {
                if (panel.ColumnCount <= 1)
                    GrowRow(panel);
                else
                    GrowColumn(panel);
            }
        }

        private static void GrowColumn(TableLayoutPanel panel)
        {
            int count = panel.ColumnCount + 1;

            panel.ColumnCount = count;

            while (panel.ColumnStyles.Count < count)
                panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F / count));
        }

        private static void GrowRow(TableLayoutPanel panel)
        {
            int count = panel.RowCount + 1;

            panel.RowCount = count;

            while (panel.RowStyles.Count < count)
                panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        }
    }
}
