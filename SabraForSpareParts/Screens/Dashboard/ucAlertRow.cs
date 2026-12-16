using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SabraForSpareParts.Screens
{
    public partial class ucAlertRow : UserControl
    {
        public ucAlertRow()
        {
            InitializeComponent();

            // الصف كان بإحداثيات ثابتة؛ بقى جدول بنسب من التصميم الأصلي.
            clsAutoGrid.Build(this);
        }

        /// <summary>رقم القطعة اللي الصف بيمثلها (0 لو مش معروف).</summary>
        public int PartID { get; private set; }

        /// <summary>الرصيد الحالي كرقم — الصف كان بيخزن النص المعروض بس.</summary>
        public int StockQuantity { get; private set; }

        public string ProductName { get; private set; } = string.Empty;

        public void SetData(string productName, int stockQty, int partID = 0)
        {
            ProductName = productName ?? string.Empty;
            PartID = partID;
            StockQuantity = stockQty;

            lblProductName.Text = productName;
            lblStock.Text = $"المخزون: {stockQty}";

            if (stockQty == 0)
            {
                lblStock.ForeColor = clsTheme.Danger;
            }
            else if (stockQty <= 2)
            {
                lblStock.ForeColor = clsTheme.Danger;
            }
            else
            {
                lblStock.ForeColor = clsTheme.Warning;
            }
        }
    }
}
