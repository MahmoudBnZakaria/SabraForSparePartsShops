using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace SabraForSpareParts.Screens
{
    public partial class ucItemsRow : UserControl
    {
        public ucItemsRow()
        {
            InitializeComponent();

            // الصف كان بإحداثيات ثابتة؛ بقى جدول بنسب من التصميم الأصلي.
            clsAutoGrid.Build(this);

            this.Cursor = Cursors.Hand;

            this.MouseEnter += ucBestSellingItemsRow_MouseEnter;
            this.MouseLeave += ucBestSellingItemsRow_MouseLeave;

            lblItem.MouseEnter += Child_MouseEnter;
            lblNumberOfSelledUnites.MouseEnter += Child_MouseEnter;

            lblItem.MouseLeave += Child_MouseLeave;
            lblNumberOfSelledUnites.MouseLeave += Child_MouseLeave;

            this.Click += Row_Click;
            lblItem.Click += Row_Click;
            lblNumberOfSelledUnites.Click += Row_Click;

            // الصف كان بيتفتح بالماوس بس. بقى TabStop وبيرد على Enter/Space
            // زي أي زرار، فالوصول لتفاصيل الصنف مش محتاج ماوس.
            this.TabStop = true;
            this.KeyDown += Row_KeyDown;

            this.GotFocus += (_, _) => this.BackColor = HoverBackColor;
            this.LostFocus += (_, _) => this.BackColor = NormalBackColor;
        }

        #region Properties

        private string _itemName = "فلتر زيت تويوتا";

        [Category("Best Selling Item")]
        [Description("اسم الصنف")]
        public string ItemName
        {
            get => _itemName;
            set
            {
                _itemName = value;
                lblItem.Text = value;
            }
        }

        private int _soldUnits;

        [Category("Best Selling Item")]
        [Description("عدد الوحدات المباعة")]
        public int SoldUnits
        {
            get => _soldUnits;
            set
            {
                _soldUnits = value;
                lblNumberOfSelledUnites.Text = $"{value:N0} وحدة";
            }
        }

        private string _soldUnitsText;

        [Category("Best Selling Item")]
        [Description("النص المعروض لعدد الوحدات")]
        public string SoldUnitsText
        {
            get => _soldUnitsText;
            set
            {
                _soldUnitsText = value;
                lblNumberOfSelledUnites.Text = value;
            }
        }

        #endregion

        #region Styling

        private Color _hoverBackColor =
            clsTheme.SurfaceAlt;

        private Color _normalBackColor =
            clsTheme.Surface;

        [Category("Appearance")]
        [Description("لون الخلفية عند مرور الماوس")]
        public Color HoverBackColor
        {
            get => _hoverBackColor;
            set => _hoverBackColor = value;
        }

        [Category("Appearance")]
        [Description("لون الخلفية الطبيعي")]
        public Color NormalBackColor
        {
            get => _normalBackColor;
            set
            {
                _normalBackColor = value;
                this.BackColor = value;
            }
        }

        #endregion

        #region Set Data

        public void SetData(string itemName, int soldUnits)
        {
            ItemName = itemName;
            SoldUnits = soldUnits;
        }

        public void SetData(string itemName, string soldUnitsText)
        {
            ItemName = itemName;
            SoldUnitsText = soldUnitsText;
        }

        #endregion

        private void Row_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter && e.KeyCode != Keys.Space)
                return;

            e.SuppressKeyPress = true;

            RowClicked?.Invoke(this, EventArgs.Empty);
        }

        #region Hover

        private void ucBestSellingItemsRow_MouseEnter(
            object sender,
            EventArgs e)
        {
            SetHoverState(true);
        }

        private void ucBestSellingItemsRow_MouseLeave(
            object sender,
            EventArgs e)
        {
            SetHoverState(false);
        }

        private void Child_MouseEnter(
            object sender,
            EventArgs e)
        {
            SetHoverState(true);
        }

        private void Child_MouseLeave(
            object sender,
            EventArgs e)
        {
            Point mousePosition = PointToClient(
                Cursor.Position
            );

            if (!ClientRectangle.Contains(mousePosition))
            {
                SetHoverState(false);
            }
        }

        private void SetHoverState(bool isHover)
        {
            if (isHover)
            {
                this.BackColor = HoverBackColor;

                lblItem.BackColor = HoverBackColor;
                lblNumberOfSelledUnites.BackColor = HoverBackColor;
            }
            else
            {
                this.BackColor = NormalBackColor;

                lblItem.BackColor = Color.Transparent;
                lblNumberOfSelledUnites.BackColor = Color.Transparent;
            }
        }

        #endregion

        #region Click

        public event EventHandler RowClicked;

        private void Row_Click(
            object sender,
            EventArgs e)
        {
            RowClicked?.Invoke(this, e);
        }

        #endregion

        #region Helpers

        public override string ToString()
        {
            return $"{ItemName} - {SoldUnits:N0} وحدة";
        }

        #endregion
    }
}