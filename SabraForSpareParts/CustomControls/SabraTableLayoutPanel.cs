using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SabraForSpareParts
{

    public class SabraTableLayoutPanel : TableLayoutPanel
    {
        #region Fields

        private int columns = 12;
        private int rows = 3;

        #endregion

        #region Properties

        [Category("Sabra Layout")]
        [DefaultValue(12)]
        public int Columns
        {
            get => columns;
            set
            {
                if (value <= 0) return;

                columns = value;

                // مش بنعيد بناء الستايلات هنا: المصمم بيكتب Columns/ColumnCount
                // وبعدها بيضيف ColumnStyles بنفسه، فإعادة البناء كانت بتضاعف
                // عدد الستايلات (2N لـN أعمدة) وتخلي ستايلات المصمم هي اللي تتطبق غلط.
                // العدد هو المصدر الوحيد، والستايلات بتتظبط هنا مش في OnLayout.
                ColumnCount = value;

                NormalizeStyles();
            }
        }

        [Category("Sabra Layout")]
        [DefaultValue(3)]
        public int Rows
        {
            get => rows;
            set
            {
                if (value <= 0) return;

                rows = value;

                // العدد هو المصدر الوحيد، والستايلات بتتظبط هنا مش في OnLayout.
                RowCount = value;

                NormalizeStyles();
            }
        }

        #endregion

        #region Constructor

        public SabraTableLayoutPanel()
        {
            SuspendLayout();

            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw,
                true);

            DoubleBuffered = true;

            // Appearance
            BackColor = Color.Transparent;
            ForeColor = clsTheme.TextBodySoft;

            // Layout
            Dock = DockStyle.Fill;
            Margin = Padding.Empty;
            Padding = new Padding(30);

            // Behavior
            AutoScroll = true;
            AutoSize = false;
            GrowStyle = TableLayoutPanelGrowStyle.FixedSize;
            CellBorderStyle = TableLayoutPanelCellBorderStyle.None;

            // RTL
            RightToLeft = RightToLeft.Yes;

            // Default Grid
            BuildColumns();
            BuildRows();

            ResumeLayout(false);
        }

        #endregion

        #region Layout

        protected override void OnCreateControl()
        {
            // الستايلات بتتظبط مرة عند إنشاء الكنترول (وقت ما المصمم يكون خلّص)،
            // مش في كل OnLayout: تعديل مجموعة الستايلات أثناء القياس كان بيطلب
            // Layout جديد كل مرة ويخلي تعريف أول صف يتشال بدل الزيادة.
            NormalizeStyles();

            base.OnCreateControl();
        }

        /// <summary>
        /// بتخلي عدد الستايلات = RowCount/ColumnCount دايماً.
        /// لو فيه زيادة (ستايلات مبدئية + ستايلات المصمم) بنشيل الزيادة من الأول
        /// عشان ستايلات المصمم هي اللي تتطبق. ولو فيه نقص بنكمّل بنسب متساوية.
        /// </summary>
        private void NormalizeStyles()
        {
            TrimRows(RowCount);
            TrimColumns(ColumnCount);
        }

        private void TrimRows(int count)
        {
            if (count <= 0)
                return;

            while (RowStyles.Count > count)
                RowStyles.RemoveAt(0);

            float percent = 100F / count;

            while (RowStyles.Count < count)
                RowStyles.Add(new RowStyle(SizeType.Percent, percent));
        }

        private void TrimColumns(int count)
        {
            if (count <= 0)
                return;

            while (ColumnStyles.Count > count)
                ColumnStyles.RemoveAt(0);

            float percent = 100F / count;

            while (ColumnStyles.Count < count)
                ColumnStyles.Add(new ColumnStyle(SizeType.Percent, percent));
        }

        #endregion

        #region Private Methods

        private void BuildColumns()
        {
            SuspendLayout();

            ColumnCount = columns;
            ColumnStyles.Clear();

            float percent = 100f / columns;

            for (int i = 0; i < columns; i++)
            {
                ColumnStyles.Add(
                    new ColumnStyle(SizeType.Percent, percent));
            }

            ResumeLayout();
        }

        private void BuildRows()
        {
            SuspendLayout();

            RowCount = rows;
            RowStyles.Clear();

            float percent = 100f / rows;

            for (int i = 0; i < rows; i++)
            {
                RowStyles.Add(
                    new RowStyle(SizeType.Percent, percent));
            }

            ResumeLayout();
        }

        #endregion
    }

}
